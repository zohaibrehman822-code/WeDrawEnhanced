using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WeDraw.Coloring
{
    [DisallowMultipleComponent]
    public sealed class ColoringModeBridge : MonoBehaviour
    {
        public bool tapFill;
        public Transform drawingContainer;
        [UnityEngine.Serialization.FormerlySerializedAs("firstFive")]
        public ColoringPictureInput[] pictures;
        public GameObject[] blockers;
        public Slider brushSize;
        public DrawingManager legacyPaint;
        public ImageFillManager legacyFill;
        public DrawingPanelSoundManager paintSound;
        public FillModeSoundManager fillSound;

        ColoringSurface surface;
        readonly HashSet<int> visited = new HashSet<int>();
        Color selectedColor = KidsBrushTexture.DefaultColor(KidsBrushMedium.Paint);
        ColoringBrush selectedBrush;
        bool erasing, wasBlocked;
        ColoringPictureInput activeInput;
        bool presentationBlocked, awaitPointerRelease;

        public void SetPresentationBlocked(bool blocked)
        {
            if (blocked) Suspend();
            else if (presentationBlocked)
                awaitPointerRelease = Input.GetMouseButton(0) || Input.touchCount > 0;
            presentationBlocked = blocked;
        }

        public bool OwnsDrawing { get; private set; }
        public ColoringBrush SelectedBrush => selectedBrush;
        public Color SelectedColor => selectedColor;
        public bool IsErasing => erasing;
        public ColoringPictureInput ActiveInput => activeInput;
        public ColoringSurface Surface => surface;
        public bool InteractionAllowed
        {
            get
            {
                if (!isActiveAndEnabled || surface == null || presentationBlocked || awaitPointerRelease) return false;
                if (blockers != null) foreach (var item in blockers)
                    if (item != null && item.activeInHierarchy) return false;
                return true;
            }
        }

        public bool TryOpen(int index)
        {
            if (surface != null && index >= 1 && index <= pictures.Length && activeInput == pictures[index - 1]) return true;
            Close();
            OwnsDrawing = index >= 1 && index <= pictures.Length && pictures[index - 1] != null;
            if (!OwnsDrawing) return false;
            activeInput = pictures[index - 1];
            foreach (Transform target in drawingContainer) target.gameObject.SetActive(target == activeInput.transform);
            surface = new ColoringSurface(activeInput.picture, tapFill);
            surface.SetColor(selectedColor); surface.SetBrush(selectedBrush);
            if (erasing) surface.SetEraser();
            activeInput.Bind(surface);
            RebuildVisited();
            surface.StrokeStarted += StartStrokeAudio;
            surface.StrokeEnded += StopStrokeAudio;
            surface.RegionFilled += Filled;
            ApplySize(); SyncLegacyState(); Highlight(); wasBlocked = !InteractionAllowed;
            return true;
        }

        void StartStrokeAudio() { paintSound?.PlayBrushingSound(); }
        void StopStrokeAudio() { paintSound?.StopBrushingSound(); }
        void Filled(int region)
        {
            if (!surface.Picture.CountsForCompletion(region))
            {
                if (!surface.IsErasing) fillSound?.PlayFilledSound();
                return;
            }
            if (surface.IsErasing) { visited.Remove(region); return; }
            if (!visited.Add(region)) return;
            fillSound?.PlayFilledSound();
            if (visited.Count == surface.Picture.CompletionRegionCount) fillSound?.PlayCompletedSound();
        }

        public void Close()
        {
            if (surface == null) return;
            surface.EndStroke(); surface.Save();
            activeInput?.Restore();
            surface.Dispose();
            surface = null; activeInput = null;
            paintSound?.StopBrushingSound();
        }

        void Update()
        {
            if (awaitPointerRelease && !Input.GetMouseButton(0) && Input.touchCount == 0) awaitPointerRelease = false;
            if (surface == null) return;
            bool blocked = !InteractionAllowed;
            if (blocked && !wasBlocked) { activeInput.CancelInput(); surface.EndStroke(); }
            if (!blocked && wasBlocked) SyncLegacyState();
            wasBlocked = blocked;
            surface.Tick(blocked ? 0f : Time.unscaledDeltaTime);
        }
        void LateUpdate() { surface?.Upload(); }
        void OnEnable() { if (brushSize != null) brushSize.onValueChanged.AddListener(SizeChanged); }
        void SizeChanged(float value) { ApplySize(); }
        void OnDisable() { if (brushSize != null) brushSize.onValueChanged.RemoveListener(SizeChanged); Close(); }
        void OnApplicationPause(bool paused) { if (paused) { Suspend(); surface?.Save(); ColoringProgressStore.Flush(); } }
        void OnApplicationQuit() { surface?.Save(); ColoringProgressStore.Flush(); }

        public bool BeginStroke(Vector2 uv) => InteractionAllowed && surface.BeginStroke(uv);
        public void ContinueStroke(Vector2 uv) { if (InteractionAllowed) surface.ContinueStroke(uv); }
        public void BreakSegment() { surface?.BreakSegment(); }
        public void EndStroke() { surface?.EndStroke(); }
        public void Fill(Vector2 uv) { if (InteractionAllowed) surface.Fill(uv); }

        public void SelectColor(Color color)
        {
            selectedColor = color; erasing = false; surface?.SetColor(color); SyncLegacyState();
        }
        public void SelectBrush(ColoringBrush brush)
        {
            selectedColor = KidsBrushTexture.DefaultColor(KidsBrushTexture.FromBrush(brush));
            selectedBrush = brush; erasing = false; surface?.SetBrush(brush);
            surface?.SetColor(selectedColor); SyncLegacyState(); Highlight();
        }
        public void SelectEraser()
        {
            erasing = true; surface?.SetEraser(); SyncLegacyState();
        }
        public void Suspend()
        {
            activeInput?.CancelInput(); surface?.EndStroke(); paintSound?.StopBrushingSound();
        }
        public void Undo() { surface?.Undo(); RebuildVisited(); }
        public void Clear() { surface?.Clear(); visited.Clear(); }
        public void Save() { surface?.Save(); }
        void RebuildVisited()
        {
            visited.Clear();
            if (surface == null || !tapFill) return;
            for (int region = 1; region <= surface.Picture.Cells.Length; region++)
                if (surface.Picture.CountsForCompletion(region) && surface.IsRegionColored(region)) visited.Add(region);
        }

        public void ApplySize()
        {
            if (surface == null) return;
            float value = brushSize != null
                ? Mathf.InverseLerp(brushSize.minValue, brushSize.maxValue, brushSize.value) : .28f;
            surface.SetRadius(Mathf.Lerp(.005f, .08f, value));
        }

        void SyncLegacyState()
        {
            if (legacyPaint != null)
            {
                legacyPaint.brushColor = erasing ? Color.white : selectedColor;
                legacyPaint.currentBrush = (DrawingManager.BrushType)(selectedBrush == ColoringBrush.Solid ? 1 :
                    selectedBrush == ColoringBrush.Crayon ? 2 : selectedBrush == ColoringBrush.Marker ? 3 :
                    selectedBrush == ColoringBrush.Spray ? 4 : 5);
            }
            if (legacyFill != null)
            {
                legacyFill.brushColor = selectedColor;
                legacyFill.currentMarkerType = erasing ? ImageFillManager.MarkerType.Eraser :
                    selectedBrush == ColoringBrush.Solid ? ImageFillManager.MarkerType.Solid :
                    selectedBrush == ColoringBrush.Crayon ? ImageFillManager.MarkerType.Glitter :
                    selectedBrush == ColoringBrush.Spray ? ImageFillManager.MarkerType.Spray :
                    selectedBrush == ColoringBrush.Marker ? ImageFillManager.MarkerType.Marker : ImageFillManager.MarkerType.Pencil;
            }
            if (paintSound != null) paintSound.allowBrushingSound = true;
            if (fillSound != null) fillSound.allowFillSound = true;
        }

        void Highlight()
        {
            // The shared selection presenter owns pen movement when configured.
            if(GetComponentInParent<SelectedPenGoldenGlider>() != null)return;
            var buttons = legacyPaint != null ? legacyPaint.brushButtons : legacyFill.brushButtons;
            int active = (int)selectedBrush;
            // Existing button order is Solid, Crayon, Marker, Spray, Pencil.
            if (selectedBrush == ColoringBrush.Spray) active = 3;
            if (selectedBrush == ColoringBrush.Marker) active = 2;
            float offset = -20f;
            if (legacyFill != null) offset = legacyFill.activeOffset;
            else
            {
                var field = typeof(DrawingManager).GetField("activeOffset",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (field != null) offset = (float)field.GetValue(legacyPaint);
            }
            if (buttons == null) return;
            StopAllCoroutines();
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] != null) StartCoroutine(Slide(buttons[i], i == active ? offset : 0));
        }

        System.Collections.IEnumerator Slide(RectTransform button, float x)
        {
            Vector2 start = button.anchoredPosition; float elapsed = 0;
            while (elapsed < .2f)
            {
                elapsed += Time.unscaledDeltaTime;
                button.anchoredPosition = Vector2.Lerp(start, new Vector2(x, start.y), Mathf.Clamp01(elapsed / .2f));
                yield return null;
            }
        }
    }
}
