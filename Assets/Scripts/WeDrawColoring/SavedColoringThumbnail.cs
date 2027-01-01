using UnityEngine;
using UnityEngine.UI;

namespace WeDraw.Coloring
{
    // Authored on selection cards; reads the same progress as the drawing board.
    public sealed class SavedColoringThumbnail : MonoBehaviour
    {
        [SerializeField] ColoringPicture picture;
        [SerializeField] bool fillMode = true;
        [SerializeField] RawImage ink;
        [SerializeField] Image outline;
        Texture2D ownedTexture;

        void OnEnable()
        {
            if (Application.isPlaying) Refresh();
        }

        public void Refresh()
        {
            Release();
            if (picture == null || ink == null || outline == null) return;
            var pixels = new Color32[picture.Width * picture.Height];
            bool loaded = ColoringProgressStore.Load(fillMode, picture, pixels);
            bool visible = false;
            if (loaded)
                foreach (var pixel in pixels)
                    if (pixel.a > 0) { visible = true; break; }
            if (!visible) return;
            ownedTexture = new Texture2D(picture.Width, picture.Height, TextureFormat.RGBA32, false)
            {
                name = "Saved coloring thumbnail", filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            ownedTexture.SetPixels32(pixels);
            ownedTexture.Apply(false, true);
            ink.texture = ownedTexture;
            ink.enabled = true;
        }

        void OnDisable() => Release();
        void OnDestroy() => Release();
        void Release()
        {
            if (ink != null) { ink.texture = null; ink.enabled = false; }
            if (ownedTexture != null) Destroy(ownedTexture);
            ownedTexture = null;
        }
    }
}
