using UnityEngine;
using WeDraw.Coloring;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Random = UnityEngine.Random;

public class Mode3Manager : MonoBehaviour
{
    bool presentationBlocked, awaitPointerRelease;

    public void SetPresentationBlocked(bool blocked)
    {
        if (blocked)
        {
            if (isDrawingStroke) CommitStroke();
            isBrushing = false;
            hasFirstPoint = false;
            lastMousePos = null;
            soundManager?.StopBrushingSound();
        }
        else if (presentationBlocked)
            awaitPointerRelease = Input.GetMouseButton(0) || Input.touchCount > 0;
        presentationBlocked = blocked;
    }
    // =========================================================================
    // ENUMS
    // =========================================================================

    public enum BrushType
    {
        None,
        Solid,
        Crayon,
        Marker,
        Spray,
        Pencil
    }


    // =========================================================================
    // INSPECTOR FIELDS
    // =========================================================================

    [Header("Sound")]
    public Mode3SoundManager soundManager;

    [Header("UI Elements")]
    public Slider brushSizeSlider;

    [Header("Brush Settings")]
    public Color brushColor = Color.black;
    [Tooltip("Saved slots: Solid = Paint, Crayon = Marker, Marker = Pastel, Spray = Pencil, Pencil = Crayon.")]
    public BrushType currentBrush = BrushType.Solid;
    public bool IsEraserSelected { get; private set; }

    [Header("UI – Brush Buttons")]
    public RectTransform[] brushButtons;
    [SerializeField] private float activeOffset = -20f;


    // =========================================================================
    // PRIVATE STATE
    // =========================================================================

    // --- Drawing ---
    private RawImage drawingArea;
    private Texture2D drawingTexture;
    private RectTransform drawingRect;
    private Color[] drawingPixels;

    // --- Stroke tracking ---
    private bool isBrushing = false;
    private bool isDrawingStroke = false;
    readonly KidsBrushStroke strokeInk = new KidsBrushStroke();

    /// <summary>
    /// Set to true once the FIRST valid mouse position of a stroke has been
    /// recorded.  Drawing is deferred until we have a second point so no
    /// stray dot is stamped at (0,0) on the first frame.
    /// </summary>
    private bool hasFirstPoint = false;
    private Vector2 firstPoint;          // stored first point of each stroke
    private Vector2? lastMousePos = null;

    private bool hasDrawnThisFrame = false;

    // --- Brush size preview ---
    private Color savedColor;
    private BrushType savedBrushType;
    private bool isAdjustingBrush = false;

    private readonly int textureScale = 1;

    // --- Undo system ---
    private struct PixelChange
    {
        public int index;
        public Color previousColor;
    }

    private Stack<List<PixelChange>> undoStack = new Stack<List<PixelChange>>();
    private Dictionary<int, Color> currentStrokeSnapshot = new Dictionary<int, Color>();

    // Save format version – bump when binary layout changes
    private const int SAVE_VERSION = 1;


    // =========================================================================
    // HELPERS
    // =========================================================================

    private int GetIndex(int x, int y)
    {
        if (drawingTexture == null) return -1;
        if (x < 0 || x >= drawingTexture.width || y < 0 || y >= drawingTexture.height) return -1;
        return y * drawingTexture.width + x;
    }

    /// <summary>
    /// Records the pixel's colour BEFORE this stroke touched it (once only).
    /// </summary>
    private void SnapshotPixel(int index)
    {
        if (index == -1) return;
        if (!currentStrokeSnapshot.ContainsKey(index))
            currentStrokeSnapshot[index] = drawingPixels[index];
    }


    // =========================================================================
    // INITIALIZATION
    // =========================================================================

    void OnEnable()
    {
        InitializeDrawing();
        HighlightActiveBrush((int)currentBrush);
    }

    void InitializeDrawing()
    {
        int selectedImageIndex = PlayerPrefs.GetInt("Mode3Image", 0);
        if (selectedImageIndex <= 0)
        {
            Debug.LogError("Mode3Manager: Invalid or unset Mode3Image PlayerPref.");
            return;
        }

        string objectName = GetObjectNameFromIndex(selectedImageIndex);
        GameObject activeObject = GameObject.Find(objectName);
        if (activeObject == null)
        {
            Debug.LogError("Mode3Manager: No GameObject found with name: " + objectName);
            return;
        }

        drawingArea = activeObject.GetComponentInChildren<RawImage>();
        drawingRect = drawingArea?.rectTransform;

        Texture2D sourceTexture = drawingArea.texture as Texture2D;
        if (sourceTexture == null)
        {
            Debug.LogError("Mode3Manager: RawImage texture is not a readable Texture2D – using blank fallback.");
            sourceTexture = new Texture2D(512, 512, TextureFormat.RGBA32, false);
            Color[] white = new Color[512 * 512];
            for (int i = 0; i < white.Length; i++) white[i] = Color.white;
            sourceTexture.SetPixels(white);
            sourceTexture.Apply();
        }

        drawingTexture = new Texture2D(
            sourceTexture.width / textureScale,
            sourceTexture.height / textureScale,
            TextureFormat.RGBA32, false);

        drawingPixels = sourceTexture.GetPixels();
        drawingTexture.SetPixels(drawingPixels);
        drawingTexture.Apply();

        drawingArea.texture = drawingTexture;

        // Reset stroke state
        undoStack.Clear();
        currentStrokeSnapshot.Clear();
        strokeInk.Clear();
        isDrawingStroke = false;
        hasFirstPoint = false;
        lastMousePos = null;

        // Restore previously saved canvas + full undo history
        LoadDrawingState(selectedImageIndex);
    }


    // =========================================================================
    // MAIN DRAWING LOOP
    // =========================================================================

    void Update()
    {
        if (presentationBlocked) return;
        if (awaitPointerRelease)
        {
            awaitPointerRelease = Input.GetMouseButton(0) || Input.touchCount > 0;
            return;
        }
        bool mouseDown = Input.GetMouseButton(0);

        if (mouseDown && drawingRect != null)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    drawingRect, Input.mousePosition, null, out Vector2 localMousePos))
            {
                if (drawingRect.rect.Contains(localMousePos))
                {
                    // ── Start brushing sound ──────────────────────────────
                    if (!isBrushing)
                    {
                        isBrushing = true;
                        soundManager?.PlayBrushingSound();
                    }

                    // ── Begin a new stroke ────────────────────────────────
                    if (!isDrawingStroke)
                    {
                        currentStrokeSnapshot.Clear();
                        strokeInk.Clear();
                        isDrawingStroke = true;
                    }

                    // The validated local point gives immediate rounded feedback for a child's tap.
                    if (!hasFirstPoint)
                    {
                        firstPoint = localMousePos;
                        lastMousePos = localMousePos;
                        hasFirstPoint = true;
                        DrawStrokeAt(firstPoint);
                        hasDrawnThisFrame = true;
                        return;
                    }

                    // ── Interpolated draw ─────────────────────────────────
                    Vector2 prev = lastMousePos.Value;
                    Vector2 curr = localMousePos;
                    float distance = Vector2.Distance(prev, curr);
                    float nibRadius = Mathf.Max(1f, brushSizeSlider.value);
                    if (!IsEraserSelected) nibRadius *= KidsBrushTexture.RadiusScale(KidsBrushTexture.FromSlot((int)currentBrush - 1));
                    float unitsPerPixel = Mathf.Min(drawingRect.rect.width / drawingTexture.width, drawingRect.rect.height / drawingTexture.height);
                    int steps = Mathf.Max(1, Mathf.CeilToInt(distance / Mathf.Max(.25f, nibRadius * unitsPerPixel * .3f)));

                    for (int i = 0; i <= steps; i++)
                    {
                        Vector2 lerped = Vector2.Lerp(prev, curr, i / (float)steps);
                        DrawStrokeAt(lerped);
                    }

                    hasDrawnThisFrame = true;
                    lastMousePos = curr;
                    return;
                }
            }
        }

        // ── Mouse released or left the rect ──────────────────────────────────
        if (isBrushing)
        {
            isBrushing = false;
            soundManager?.StopBrushingSound();
        }

        if (isDrawingStroke)
            CommitStroke();

        // Reset stroke-start guard every time the button is released
        hasFirstPoint = false;
        lastMousePos = null;
    }

    void OnDisable()
    {
        isBrushing = false;
        soundManager?.StopBrushingSound();

        if (isDrawingStroke)
            CommitStroke();

        hasFirstPoint = false;
        lastMousePos = null;
    }

    void LateUpdate()
    {
        if (hasDrawnThisFrame)
        {
            drawingTexture.SetPixels(drawingPixels);
            drawingTexture.Apply();
            hasDrawnThisFrame = false;
        }
    }


    // ── Commit current stroke to the undo stack ───────────────────────────────
    private void CommitStroke()
    {
        if (!isDrawingStroke || currentStrokeSnapshot.Count == 0)
        {
            isDrawingStroke = false;
            return;
        }

        List<PixelChange> changes = new List<PixelChange>(currentStrokeSnapshot.Count);
        foreach (var kv in currentStrokeSnapshot)
            changes.Add(new PixelChange { index = kv.Key, previousColor = kv.Value });

        undoStack.Push(changes);
        currentStrokeSnapshot.Clear();
        strokeInk.Clear();
        isDrawingStroke = false;

        // Auto-save after every completed stroke
        SaveDrawingState(PlayerPrefs.GetInt("Mode3Image", 0));

        Debug.Log($"Stroke committed ✅ | {changes.Count} pixels | Undo steps: {undoStack.Count}");
    }


    // =========================================================================
    // BRUSH IMPLEMENTATIONS
    // =========================================================================

    void DrawStrokeAt(Vector2 localPos)
    {
        if (presentationBlocked || awaitPointerRelease || currentBrush == BrushType.None) return;
        float centerX = (localPos.x / drawingRect.rect.width + .5f) * drawingTexture.width;
        float centerY = (localPos.y / drawingRect.rect.height + .5f) * drawingTexture.height;
        DrawKidsBrush(centerX, centerY, brushSizeSlider.value, KidsBrushTexture.FromSlot((int)currentBrush - 1));
    }

    // ── Solid ─────────────────────────────────────────────────────────────────
    void FinishKidsStroke()
    {
        if (isDrawingStroke) CommitStroke();
        hasFirstPoint = false; lastMousePos = null;
        strokeInk.Clear();
    }

    void DrawKidsBrush(float centerX, float centerY, float radius, KidsBrushMedium medium)
    {
        radius = Mathf.Max(1f, radius * (IsEraserSelected ? 1f : KidsBrushTexture.RadiusScale(medium)));
        strokeInk.BeginSample(new Vector2(centerX, centerY), radius);
        int width = drawingTexture.width, height = drawingTexture.height;
        for (int py = Mathf.Max(0, Mathf.FloorToInt(centerY - radius)); py <= Mathf.Min(height - 1, Mathf.CeilToInt(centerY + radius)); py++)
            for (int px = Mathf.Max(0, Mathf.FloorToInt(centerX - radius)); px <= Mathf.Min(width - 1, Mathf.CeilToInt(centerX + radius)); px++)
            {
                float dx = (px - centerX) / radius, dy = (py - centerY) / radius;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                if (distance > 1f) continue;
                int index = GetIndex(px, py);
                if (IsEraserSelected)
                {
                    SnapshotPixel(index); drawingPixels[index] = Color.white;
                    continue;
                }
                float coverage = KidsBrushTexture.Coverage(medium, px, py, distance, radius);
                if (!strokeInk.TryPaint(index, drawingPixels[index], brushColor, coverage, medium, out Color next)) continue;
                SnapshotPixel(index); drawingPixels[index] = next;
            }
    }

    void DrawSolidBrush(int centerX, int centerY, int radius)
    {
        DrawKidsBrush(centerX, centerY, radius, KidsBrushTexture.FromSlot(0));
    }

    // ── Crayon ────────────────────────────────────────────────────────────────
    void DrawCrayonBrush(int centerX, int centerY, int radius)
    {
        DrawKidsBrush(centerX, centerY, radius, KidsBrushTexture.FromSlot(1));
    }

    // ── Marker ────────────────────────────────────────────────────────────────
    void DrawMarkerBrush(int centerX, int centerY, int radius)
    {
        DrawKidsBrush(centerX, centerY, radius, KidsBrushTexture.FromSlot(2));
    }

    // ── Pencil ────────────────────────────────────────────────────────────────
    void DrawPencilBrush(int centerX, int centerY, int radius)
    {
        DrawKidsBrush(centerX, centerY, radius, KidsBrushTexture.FromSlot(4));
    }

    // ── Spray ─────────────────────────────────────────────────────────────────
    void DrawSprayBrush(int centerX, int centerY, int radius)
    {
        DrawKidsBrush(centerX, centerY, radius, KidsBrushTexture.FromSlot(3));
    }


    // =========================================================================
    // UNDO
    // =========================================================================

    /// <summary>
    /// Undoes the last committed stroke, restoring every changed pixel to its
    /// colour before that stroke began.  Wire your Undo button to this method.
    /// </summary>
    public void UndoLastStroke()
    {
        // Safety: commit any in-progress stroke first
        if (isDrawingStroke)
            CommitStroke();

        if (undoStack.Count == 0)
        {
            Debug.Log("Nothing to undo ❌");
            return;
        }

        List<PixelChange> changes = undoStack.Pop();
        foreach (var change in changes)
            drawingPixels[change.index] = change.previousColor;

        drawingTexture.SetPixels(drawingPixels);
        drawingTexture.Apply();

        // Persist reverted state
        SaveDrawingState(PlayerPrefs.GetInt("Mode3Image", 0));

        Debug.Log($"Undo ✅ | Restored {changes.Count} pixels | Remaining steps: {undoStack.Count}");
    }


    // =========================================================================
    // SAVE / LOAD
    // =========================================================================

    private string GetSavePath(int imageIndex)
        => Path.Combine(Application.persistentDataPath, $"mode3_save_{imageIndex}.dat");

    /// <summary>
    /// Saves current pixels AND the full undo stack so every individual stroke
    /// survives a game restart.
    ///
    /// Binary layout (SAVE_VERSION = 1):
    ///   int32       SAVE_VERSION
    ///   int32       texWidth
    ///   int32       texHeight
    ///   int32       pixelCount
    ///   float*4     per pixel          ← current canvas
    ///   int32       undoEntryCount
    ///   per entry (written bottom→top):
    ///     int32     changeCount
    ///     per change: int32 pixelIndex, float*4 previousColor
    /// </summary>
    private void SaveDrawingState(int imageIndex)
    {
        if (drawingPixels == null || drawingTexture == null) return;

        string path = GetSavePath(imageIndex);

        try
        {
            using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                // Header
                bw.Write(SAVE_VERSION);
                bw.Write(drawingTexture.width);
                bw.Write(drawingTexture.height);
                bw.Write(drawingPixels.Length);

                // Current canvas pixels
                foreach (Color c in drawingPixels)
                { bw.Write(c.r); bw.Write(c.g); bw.Write(c.b); bw.Write(c.a); }

                // Undo stack – saved bottom→top so on load we push in that
                // order and the most-recent stroke ends up on top (correct).
                var entries = new List<PixelChange>[undoStack.Count];
                undoStack.CopyTo(entries, 0);   // top→bottom
                System.Array.Reverse(entries);  // now bottom→top

                bw.Write(entries.Length);
                foreach (var entry in entries)
                {
                    bw.Write(entry.Count);
                    foreach (var pc in entry)
                    {
                        bw.Write(pc.index);
                        bw.Write(pc.previousColor.r); bw.Write(pc.previousColor.g);
                        bw.Write(pc.previousColor.b); bw.Write(pc.previousColor.a);
                    }
                }
            }

            Debug.Log($"[Mode3Manager] Saved ✅  undo steps: {undoStack.Count}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Mode3Manager] Save failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Restores canvas pixels and the complete undo stack exactly as they
    /// were when the game was closed.
    /// </summary>
    private void LoadDrawingState(int imageIndex)
    {
        string path = GetSavePath(imageIndex);

        if (!File.Exists(path))
        {
            Debug.Log("[Mode3Manager] No save file — starting fresh.");
            return;
        }

        try
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var br = new BinaryReader(fs))
            {
                // Header
                int version = br.ReadInt32();
                if (version != SAVE_VERSION)
                {
                    Debug.LogWarning($"[Mode3Manager] Save version mismatch ({version} vs {SAVE_VERSION}) — deleting old save.");
                    fs.Close();
                    File.Delete(path);
                    return;
                }

                int savedW = br.ReadInt32();
                int savedH = br.ReadInt32();
                int pixelCount = br.ReadInt32();

                if (savedW != drawingTexture.width || savedH != drawingTexture.height)
                {
                    Debug.LogWarning("[Mode3Manager] Texture size mismatch — ignoring save.");
                    return;
                }

                // Canvas pixels
                for (int i = 0; i < pixelCount; i++)
                    drawingPixels[i] = new Color(
                        br.ReadSingle(), br.ReadSingle(),
                        br.ReadSingle(), br.ReadSingle());

                drawingTexture.SetPixels(drawingPixels);
                drawingTexture.Apply(false);

                // Undo stack (entries were saved bottom→top; push in that order
                // so the most-recent stroke ends up on top)
                int entryCount = br.ReadInt32();
                undoStack.Clear();

                for (int e = 0; e < entryCount; e++)
                {
                    int changeCount = br.ReadInt32();
                    var changes = new List<PixelChange>(changeCount);

                    for (int c = 0; c < changeCount; c++)
                    {
                        changes.Add(new PixelChange
                        {
                            index = br.ReadInt32(),
                            previousColor = new Color(
                                br.ReadSingle(), br.ReadSingle(),
                                br.ReadSingle(), br.ReadSingle())
                        });
                    }
                    undoStack.Push(changes);
                }
            }

            Debug.Log($"[Mode3Manager] Loaded ✅  undo steps: {undoStack.Count}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Mode3Manager] Load failed: {ex.Message}");
        }
    }

    /// <summary>Deletes the save file for the current image (wire to a Reset button if needed).</summary>
    public void DeleteSavedProgress()
    {
        int idx = PlayerPrefs.GetInt("Mode3Image", 0);
        if (idx <= 0) return;

        string path = GetSavePath(idx);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"[Mode3Manager] Save deleted: {path}");
        }
    }


    // =========================================================================
    // PUBLIC API
    // =========================================================================

    public void SetBrushColor(Color color) { FinishKidsStroke(); IsEraserSelected = false; brushColor = color; }

    public void ClearCanvas()
    {
        if (drawingTexture == null || drawingArea == null) return;

        // Snapshot entire canvas as one undoable step
        var changes = new List<PixelChange>(drawingPixels.Length);
        for (int i = 0; i < drawingPixels.Length; i++)
        {
            if (drawingPixels[i] == Color.white) continue;
            changes.Add(new PixelChange { index = i, previousColor = drawingPixels[i] });
            drawingPixels[i] = Color.white;
        }

        if (changes.Count > 0)
            undoStack.Push(changes);

        drawingTexture.SetPixels(drawingPixels);
        drawingTexture.Apply();

        SaveDrawingState(PlayerPrefs.GetInt("Mode3Image", 0));
        Debug.Log("✅ Canvas cleared");
    }

    public void UseEraser()
    {
        FinishKidsStroke();
        IsEraserSelected = true;
        currentBrush = BrushType.Solid;
        brushColor = Color.white;
        HighlightActiveBrush(0);
    }

    public void SaveFullScreenScreenshot() => StartCoroutine(CaptureFullScreenScreenshot());


    // ── Brush switch buttons ──────────────────────────────────────────────────

    public void SetBrushToNone()
    {
        FinishKidsStroke();
        IsEraserSelected = false;
        currentBrush = BrushType.None;
        if (soundManager != null) { soundManager.allowBrushingSound = false; soundManager.StopBrushingSound(); }
        HighlightActiveBrush(-1);
    }

    public void SetBrushToSolid()
    {
        FinishKidsStroke();
        IsEraserSelected = false;
        brushColor = KidsBrushTexture.DefaultColor(KidsBrushTexture.FromSlot(0));
        currentBrush = BrushType.Solid;
        if (soundManager != null) soundManager.allowBrushingSound = true;
        HighlightActiveBrush(0);
    }

    public void SetBrushToCrayon()
    {
        FinishKidsStroke();
        IsEraserSelected = false;
        brushColor = KidsBrushTexture.DefaultColor(KidsBrushTexture.FromSlot(1));
        currentBrush = BrushType.Crayon;
        if (soundManager != null) soundManager.allowBrushingSound = true;
        HighlightActiveBrush(1);
    }

    public void SetBrushToMarker()
    {
        FinishKidsStroke();
        IsEraserSelected = false;
        brushColor = KidsBrushTexture.DefaultColor(KidsBrushTexture.FromSlot(2));
        currentBrush = BrushType.Marker;
        if (soundManager != null) soundManager.allowBrushingSound = true;
        HighlightActiveBrush(2);
    }

    public void SetBrushToSpray()
    {
        FinishKidsStroke();
        IsEraserSelected = false;
        brushColor = KidsBrushTexture.DefaultColor(KidsBrushTexture.FromSlot(3));
        currentBrush = BrushType.Spray;
        if (soundManager != null) soundManager.allowBrushingSound = true;
        HighlightActiveBrush(3);
    }

    public void SetBrushToPencil()
    {
        FinishKidsStroke();
        IsEraserSelected = false;
        brushColor = KidsBrushTexture.DefaultColor(KidsBrushTexture.FromSlot(4));
        currentBrush = BrushType.Pencil;
        if (soundManager != null) soundManager.allowBrushingSound = true;
        HighlightActiveBrush(4);
    }


    // ── Brush size preview ────────────────────────────────────────────────────

    public void OnBrushSizeDragStart()
    {
        if (!isAdjustingBrush)
        {
            savedColor = brushColor;
            savedBrushType = currentBrush;
            brushColor = Color.white;
            currentBrush = BrushType.Solid;
            isAdjustingBrush = true;
        }
    }

    public void OnBrushSizeDragEnd()
    {
        if (isAdjustingBrush)
            StartCoroutine(RestoreBrushAfterDelay(0.1f));
    }

    private IEnumerator RestoreBrushAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        brushColor = savedColor;
        currentBrush = savedBrushType;
        isAdjustingBrush = false;
        HighlightActiveBrush((int)currentBrush);
    }


    // =========================================================================
    // PRIVATE UTILITIES
    // =========================================================================

    string GetObjectNameFromIndex(int index)
    {
        switch (index)
        {
            case 1: return "Apple";
            case 2: return "Banana";
            case 3: return "Cherry";
            case 4: return "Grappes";
            case 5: return "Mango";
            case 6: return "Orange";
            case 7: return "Pear";
            case 8: return "Gauva";
            case 9: return "Strawberry";
            case 10: return "Pineapple";
            case 11: return "brocolli";
            case 12: return "Capsicum";
            case 13: return "Carrot";
            case 14: return "Chilli";
            case 15: return "Corn";
            case 16: return "EggPlant";
            case 17: return "Lemon";
            case 18: return "Onion";
            case 19: return "Pea";
            case 20: return "Tomato";
            case 21: return "Crab";
            case 22: return "Fish";
            case 23: return "JellyFish";
            case 24: return "Octupus";
            case 25: return "Shark";
            case 26: return "SmallFIsh";
            case 27: return "StarFish";
            case 28: return "StingRay";
            case 29: return "Turtle";
            case 30: return "Whale";
            case 31: return "Cat";
            case 32: return "Deer";
            case 33: return "Dog";
            case 34: return "Elephant";
            case 35: return "graph";
            case 36: return "Lion";
            case 37: return "Monkey";
            case 38: return "Rabbit";
            case 39: return "Sheep";
            case 40: return "Tiger";
            default: return "";
        }
    }

    private void HighlightActiveBrush(int activeIndex)
    {
            // The shared selection presenter owns pen movement when configured.
            if(GetComponentInParent<SelectedPenGoldenGlider>() != null)return;
        for (int i = 0; i < brushButtons.Length; i++)
        {
            if (brushButtons[i] == null) continue;
            float targetX = (i == activeIndex) ? activeOffset : 0f;
            StopCoroutine("SlideButton");
            StartCoroutine(SlideButton(brushButtons[i], targetX));
        }
    }

    private IEnumerator CaptureFullScreenScreenshot()
    {
        yield return new WaitForEndOfFrame();

        var screenTex = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenTex.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenTex.Apply();

        byte[] bytes = screenTex.EncodeToPNG();
        Destroy(screenTex);

        string filename = "Mode3_Screenshot_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";

#if UNITY_EDITOR || UNITY_STANDALONE
        string desktopPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
        string filePath = Path.Combine(desktopPath, filename);
        File.WriteAllBytes(filePath, bytes);
        Debug.Log("✅ Screenshot saved: " + filePath);

#elif UNITY_ANDROID
        string path = Path.Combine(Application.persistentDataPath, filename);
        File.WriteAllBytes(path, bytes);

        using (AndroidJavaClass mediaScanner = new AndroidJavaClass("android.media.MediaScannerConnection"))
        using (AndroidJavaClass unityPlayer  = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            AndroidJavaObject context = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            mediaScanner.CallStatic("scanFile", context, new string[] { path }, null, null);
        }
        Debug.Log("✅ Screenshot saved to Gallery: " + path);

#elif UNITY_IOS
        string path = Path.Combine(Application.persistentDataPath, filename);
        File.WriteAllBytes(path, bytes);
        Debug.Log("✅ Screenshot saved: " + path);
#endif
    }

    private IEnumerator SlideButton(RectTransform btn, float targetX)
    {
        Vector2 startPos = btn.anchoredPosition;
        Vector2 endPos = new Vector2(targetX, startPos.y);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / 0.2f;
            btn.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
            yield return null;
        }

        btn.anchoredPosition = endPos;
    }
}
