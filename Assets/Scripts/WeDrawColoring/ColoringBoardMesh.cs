using UnityEngine;
using UnityEngine.UI;

namespace WeDraw.Coloring
{
    // Scene-authored effect; maintains the artwork aspect as the paper changes shape.
    [RequireComponent(typeof(RawImage))]
    public sealed class ColoringBoardMesh : BaseMeshEffect
    {
        public Rect artworkUv;
        public static Rect DisplayArtwork(Rect source, Vector2 paper, float textureAspect)
        {
            float aspect = source.width / source.height * textureAspect;
            Vector2 limit = Vector2.Scale(paper, new Vector2(.88f, .92f));
            Vector2 art = limit.x / limit.y > aspect
                ? new Vector2(limit.y * aspect, limit.y) : new Vector2(limit.x, limit.x / aspect);
            Vector2 extent = art / paper;
            return new Rect((Vector2.one - extent) * .5f, extent);
        }
        static float Map(float v, float a, float b, float c, float d)
        {
            if (v < a) return v / a * c;
            if (v > b) return d + (v - b) / (1 - b) * (1 - d);
            return c + (v - a) / (b - a) * (d - c);
        }
        public Vector2 PaintUv(Vector2 uv)
        {
            var raw = (RawImage)graphic;
            Rect d = DisplayArtwork(artworkUv, graphic.rectTransform.rect.size, raw.texture.width / (float)raw.texture.height);
            return new Vector2(Map(uv.x, d.xMin, d.xMax, artworkUv.xMin, artworkUv.xMax),
                Map(uv.y, d.yMin, d.yMax, artworkUv.yMin, artworkUv.yMax));
        }
        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive() || artworkUv.width <= 0) return;
            var raw = (RawImage)graphic;
            if (raw.texture == null) return;
            Rect r = graphic.rectTransform.rect;
            Rect d = DisplayArtwork(artworkUv, r.size, raw.texture.width / (float)raw.texture.height);
            float[] xs = {0,d.xMin,d.xMax,1}, ys = {0,d.yMin,d.yMax,1};
            float[] us = {0,artworkUv.xMin,artworkUv.xMax,1}, vs = {0,artworkUv.yMin,artworkUv.yMax,1};
            mesh.Clear();
            for(int y=0;y<4;y++) for(int x=0;x<4;x++)
                mesh.AddVert(new Vector3(r.xMin+xs[x]*r.width,r.yMin+ys[y]*r.height),graphic.color,new Vector2(us[x],vs[y]));
            for(int y=0;y<3;y++) for(int x=0;x<3;x++)
            {int at=y*4+x;mesh.AddTriangle(at,at+4,at+5);mesh.AddTriangle(at,at+5,at+1);}
        }
    }
}
