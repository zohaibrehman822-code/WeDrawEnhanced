using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WeDraw.Coloring
{
    [DisallowMultipleComponent]
    public sealed class ColoringPictureInput : MonoBehaviour, IPointerDownHandler,
        IInitializePotentialDragHandler, IDragHandler, IPointerUpHandler, IPointerClickHandler
    {
        public ColoringPicture picture;
        public RawImage ink;
        public Image originalOutline;
        public ColoringModeBridge owner;
        public RectTransform paintBounds;
        public ColoringBoardMesh boardMesh;
        int pointerId = int.MinValue;
        bool captured;
        Texture originalTexture;
        Material originalMaterial;
        Vector2 anchorsMin, anchorsMax, pivot, size;
        Vector3 position, scale;
        Quaternion rotation;
        Rect uv;
        bool recorded;

        void Remember()
        {
            if (recorded) return;
            var rect = ink.rectTransform;
            originalTexture = ink.texture; originalMaterial = ink.material;
            anchorsMin = rect.anchorMin; anchorsMax = rect.anchorMax; pivot = rect.pivot;
            size = rect.sizeDelta; position = rect.anchoredPosition3D; scale = rect.localScale;
            rotation = rect.localRotation; uv = ink.uvRect; recorded = true;
        }

        public void Bind(ColoringSurface surface)
        {
            Remember();
            Align();
            ink.uvRect = new Rect(0, 0, 1, 1);
            ink.texture = surface.Texture;
            ink.material = surface.Material != null ? surface.Material : originalMaterial;
            if (boardMesh != null) { boardMesh.artworkUv = picture.artworkUv; boardMesh.enabled = true; }
            SetDisplaySize(surface);
        }

        void LateUpdate()
        {
            if (owner != null && owner.ActiveInput == this && owner.Surface.Material != null)
                FillRipplePresentation.SyncMask(ink, owner.Surface.Material);
            if (paintBounds == null || owner == null || owner.ActiveInput != this) return;
            Align(); SetDisplaySize(owner.Surface);
        }

        void SetDisplaySize(ColoringSurface surface)
        {
            if (surface == null) return;
            var size = ink.rectTransform.rect.size;
            if (boardMesh != null)
                size = Vector2.Scale(ColoringBoardMesh.DisplayArtwork(picture.artworkUv, size,
                    picture.Width / (float)picture.Height).size / picture.artworkUv.size, size);
            surface.SetDisplaySize(size);
        }

        void Align()
        {
            if (paintBounds != null)
            {
                var full = ink.rectTransform;
                var center = paintBounds.TransformPoint(paintBounds.rect.center);
                Rect art = ColoringBoardMesh.DisplayArtwork(picture.artworkUv, paintBounds.rect.size,
                    picture.Width / (float)picture.Height);
                var image = originalOutline.rectTransform;
                var artSize = Vector2.Scale(paintBounds.rect.size, art.size);
                if ((full.sizeDelta - paintBounds.rect.size).sqrMagnitude < .000001f &&
                    (full.position - center).sqrMagnitude < .000001f &&
                    (image.sizeDelta - artSize).sqrMagnitude < .000001f &&
                    (image.position - center).sqrMagnitude < .000001f) return;
                full.anchorMin = full.anchorMax = full.pivot = new Vector2(.5f, .5f);
                full.localPosition = full.parent.InverseTransformPoint(center);
                full.localRotation = paintBounds.localRotation;
                full.localScale = paintBounds.localScale;
                full.sizeDelta = paintBounds.rect.size;
                image.localPosition = image.parent.InverseTransformPoint(center);
                image.sizeDelta = artSize;
                return;
            }
            var outline = originalOutline.rectTransform;
            Rect drawing = originalOutline.GetPixelAdjustedRect();
            if (originalOutline.preserveAspect && originalOutline.sprite != null)
            {
                float aspect = originalOutline.sprite.rect.width / originalOutline.sprite.rect.height;
                Vector2 next = drawing.width / drawing.height > aspect
                    ? new Vector2(drawing.height * aspect, drawing.height)
                    : new Vector2(drawing.width, drawing.width / aspect);
                drawing.position += Vector2.Scale(drawing.size - next, outline.pivot);
                drawing.size = next;
            }
            var rect = ink.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.localPosition = rect.parent.InverseTransformPoint(outline.TransformPoint(drawing.center));
            rect.localRotation = outline.localRotation;
            rect.localScale = outline.localScale;
            rect.sizeDelta = drawing.size;
        }

        public void Restore()
        {
            CancelInput();
            if (boardMesh != null) boardMesh.enabled = false;
            if (!recorded) return;
            ink.texture = originalTexture; ink.material = originalMaterial; ink.uvRect = uv;
            var rect = ink.rectTransform;
            rect.anchorMin = anchorsMin; rect.anchorMax = anchorsMax; rect.pivot = pivot;
            rect.sizeDelta = size; rect.anchoredPosition3D = position;
            rect.localScale = scale; rect.localRotation = rotation;
        }

        bool Point(PointerEventData data, out Vector2 value)
        {
            value = default;
            if (owner == null || !owner.InteractionAllowed || owner.ActiveInput != this) return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                ink.rectTransform, data.position, data.pressEventCamera, out Vector2 local)) return false;
            Rect rect = ink.rectTransform.rect;
            if (!rect.Contains(local)) return false;
            value = new Vector2((local.x - rect.xMin) / rect.width, (local.y - rect.yMin) / rect.height);
            if (boardMesh != null && boardMesh.enabled) value = boardMesh.PaintUv(value);
            return true;
        }

        public void OnInitializePotentialDrag(PointerEventData data) { data.useDragThreshold = owner == null || owner.tapFill; }
        public void OnPointerDown(PointerEventData data)
        {
            if (owner == null || owner.tapFill || captured || data.button != PointerEventData.InputButton.Left) return;
            if (!Point(data, out var point) || !owner.BeginStroke(point)) return;
            pointerId = data.pointerId; captured = true;
        }
        public void OnDrag(PointerEventData data)
        {
            if (!captured || data.pointerId != pointerId) return;
            if (Point(data, out var point)) owner.ContinueStroke(point);
            else owner.BreakSegment();
        }
        public void OnPointerUp(PointerEventData data)
        {
            if (!captured || data.pointerId != pointerId) return;
            if (Point(data, out var point)) owner.ContinueStroke(point);
            CancelInput();
        }
        public void OnPointerClick(PointerEventData data)
        {
            if (owner == null || !owner.tapFill || data.button != PointerEventData.InputButton.Left) return;
            if (Point(data, out var point)) owner.Fill(point);
        }
        public void CancelInput()
        {
            if (captured) owner?.EndStroke();
            captured = false; pointerId = int.MinValue;
        }
        void OnDisable() { CancelInput(); }
    }
}
