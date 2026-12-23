using System;
using UnityEngine;
using UnityEngine.UI;

namespace WeDraw.Coloring
{
    /// <summary>Visual reveal only. The committed texture, region rules and save/Undo data stay unchanged.</summary>
    public sealed class FillRipplePresentation : IDisposable
    {
        static readonly int Previous = Shader.PropertyToID("_PreviousTex");
        static readonly int Center = Shader.PropertyToID("_Center");
        static readonly int Radius = Shader.PropertyToID("_Radius");
        static readonly int Aspect = Shader.PropertyToID("_Aspect");
        readonly RawImage image;
        readonly Material original, material;
        readonly Texture2D previous;
        float elapsed, duration, maximum;
        bool active;

        // MaskableGraphic caches a stencil copy of the base material. Updating the base alone
        // leaves its reveal radius at 10 (instant fill). Copy only ripple properties, never stencil state.
        public static void SyncMask(RawImage image, Material source)
        {
            if (image == null || source == null) return;
            var rendered = image.materialForRendering;
            if (rendered == null || rendered == source) return;
            rendered.SetTexture(Previous, source.GetTexture(Previous));
            rendered.SetVector(Center, source.GetVector(Center));
            rendered.SetFloat(Radius, source.GetFloat(Radius));
            rendered.SetFloat(Aspect, source.GetFloat(Aspect));
        }

        public FillRipplePresentation(RawImage target, Texture2D texture)
        {
            image = target; original = target.material;
            var shader = Shader.Find("WeDraw/ColoringRipple");
            if (shader == null) return;
            material = new Material(shader) { name = "Legacy Fill Ripple" };
            previous = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false)
            { filterMode = texture.filterMode, wrapMode = TextureWrapMode.Clamp };
            material.SetTexture(Previous, previous); material.SetFloat(Radius, 10f);
            image.material = material;
        }
        public void Snapshot(Color[] pixels)
        {
            if (material == null) return;
            Finish(); previous.SetPixels(pixels); previous.Apply(false);
        }
        public void Play(Vector2 origin, float aspect, float maxRadius, float seconds)
        {
            if (material == null) return;
            elapsed = 0f; duration = Mathf.Max(.05f, seconds); maximum = maxRadius + .025f; active = true;
            material.SetVector(Center, origin); material.SetFloat(Aspect, aspect);
            material.SetFloat(Radius, 0f); SyncMask(image, material);
        }
        public void Tick(float deltaTime)
        {
            if (material == null) return;
            if (active)
            {
                elapsed += deltaTime;
                material.SetFloat(Radius, maximum * Mathf.Clamp01(elapsed / duration));
                if (elapsed >= duration) Finish();
            }
            SyncMask(image, material);
        }
        public void Finish()
        {
            active = false;
            if (material != null) { material.SetFloat(Radius, 10f); SyncMask(image, material); }
        }
        public void Dispose()
        {
            if (image != null && image.material == material) image.material = original;
            if (material != null) UnityEngine.Object.Destroy(material);
            if (previous != null) UnityEngine.Object.Destroy(previous);
        }
    }
}
