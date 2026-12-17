#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Coloring;

public static class WeDrawFirstFiveSetup
{
    const string Folder = "Assets/WeDrawColoring/FirstFive";
    [MenuItem("Tools/WeDraw/Configure First Five Coloring")]
    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode before authoring.");
        if (File.Exists(WeDrawSimpleTwentySetup.Folder + "/Outlines/tomato.png")) return WeDrawSimpleTwentySetup.Build();
        var paint = Resources.FindObjectsOfTypeAll<DrawingManager>().Single(x => x.gameObject.scene.IsValid());
        var fill = Resources.FindObjectsOfTypeAll<ImageFillManager>().Single(x => x.gameObject.scene.IsValid());
        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();
        var shader = Shader.Find("WeDraw/ColoringRipple");
        if (shader == null) throw new System.InvalidOperationException("Fill shader is missing.");
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/WeDrawColoring/FillRipple.mat");
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, "Assets/WeDrawColoring/FillRipple.mat");
        }
        var data = new ColoringPicture[5];
        var notes = new List<string>();
        var targets = paint.transform.parent.Find("Drawings");
        for (int i = 0; i < 5; i++)
        {
            string id = new[] { "apple", "banana", "cherry", "grapes", "mango" }[i];
            string path = Folder + "/" + id + ".asset";
            data[i] = AssetDatabase.LoadAssetAtPath<ColoringPicture>(path);
            if (data[i] == null)
            {
                data[i] = ScriptableObject.CreateInstance<ColoringPicture>();
                data[i].saveId = id;
                data[i].originalSprite = targets.GetChild(i).GetComponentInChildren<Image>(true).sprite;
                data[i].regions = Bake(data[i].originalSprite, Folder + "/" + id + "_Regions.png", notes);
                AssetDatabase.CreateAsset(data[i], path);
            }
            data[i].fillMaterial = material;
            EditorUtility.SetDirty(data[i]);
        }
        Configure(paint.gameObject, false, data, paint, null);
        Configure(fill.gameObject, true, data, null, fill);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(paint.gameObject.scene);
        EditorSceneManager.SaveScene(paint.gameObject.scene);
        return string.Join("; ", notes);
    }

    public static void Configure(GameObject manager, bool tap, ColoringPicture[] data, DrawingManager paint, ImageFillManager fill)
    {
        var bridge = manager.GetComponent<ColoringModeBridge>();
        if (bridge == null) bridge = Undo.AddComponent<ColoringModeBridge>(manager);
        Undo.RecordObject(bridge, "Configure coloring bridge");
        bridge.tapFill = tap;
        bridge.drawingContainer = manager.transform.parent.Find("Drawings");
        bridge.legacyPaint = paint;
        bridge.legacyFill = fill;
        bridge.paintSound = paint != null ? paint.soundManager : null;
        bridge.fillSound = fill != null ? fill.soundManager : null;
        bridge.brushSize = paint != null ? paint.brushSizeSlider : null;
        var canvas = manager.transform.parent.parent;
        var names = new[] { "SettingOpenPanel", tap ? "PauseFillPanel" : "PauseDrawingPanel",
            "FirstTimeDrawingPanel", "DrawingPanelQuit" };
        bridge.blockers = names.Select(x => canvas.Find(x)).Where(x => x != null).Select(x => x.gameObject).ToArray();
        bridge.pictures = new ColoringPictureInput[data.Length];
        for (int i = 0; i < data.Length; i++)
        {
            var target = bridge.drawingContainer.GetChild(i);
            var input = target.GetComponent<ColoringPictureInput>();
            if (input == null) input = Undo.AddComponent<ColoringPictureInput>(target.gameObject);
            Undo.RecordObject(input, "Configure coloring input");
            input.picture = data[i];
            input.ink = target.GetComponentInChildren<RawImage>(true);
            input.originalOutline = target.GetComponentInChildren<Image>(true);
            input.owner = bridge;
            bridge.pictures[i] = input;
            EditorUtility.SetDirty(input);
        }
        EditorUtility.SetDirty(bridge);
    }

    public static Texture2D Bake(Sprite sprite, string path, List<string> notes, int outlineBleed = 0)
    {
        // Read the existing outline without changing its importer or pixels.
        var original = sprite.texture;
        var rt = RenderTexture.GetTemporary(original.width, original.height, 0, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        Texture2D copy = null;
        Color32[] source;
        try
        {
            Graphics.Blit(original, rt); RenderTexture.active = rt;
            copy = new Texture2D(original.width, original.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, original.width, original.height), 0, 0); copy.Apply();
            source = copy.GetPixels32();
        }
        finally
        {
            RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt);
            if (copy != null) Object.DestroyImmediate(copy);
        }
        Rect rect = sprite.rect;
        int width = Mathf.RoundToInt(rect.width), height = Mathf.RoundToInt(rect.height);
        int[] labels = new int[width * height];
        var linePixels = new bool[labels.Length];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            var c = source[(y + (int)rect.y) * original.width + x + (int)rect.x];
            bool line = c.a > 32 && (.2126f * c.r + .7152f * c.g + .0722f * c.b) < 140;
            linePixels[y * width + x] = line;
            labels[y * width + x] = line ? -1 : 0;
        }
        var queue = new int[labels.Length];
        int count = 0;
        for (int start = 0; start < labels.Length; start++)
        {
            if (labels[start] != 0) continue;
            int head = 0, tail = 1;
            queue[0] = start; labels[start] = -2;
            bool edge = false;
            while (head < tail)
            {
                int at = queue[head++], x = at % width, y = at / width;
                edge |= x == 0 || y == 0 || x == width - 1 || y == height - 1;
                if (x > 0) Visit(at - 1, labels, queue, ref tail);
                if (x + 1 < width) Visit(at + 1, labels, queue, ref tail);
                if (y > 0) Visit(at - width, labels, queue, ref tail);
                if (y + 1 < height) Visit(at + width, labels, queue, ref tail);
            }
            int label = !edge && tail >= 12 ? ++count : -1;
            for (int k = 0; k < tail; k++) labels[queue[k]] = label;
        }
        if (count == 0) throw new System.InvalidOperationException("No enclosed regions: " + sprite.name);
        if (outlineBleed > 0)
        {
            // Extend ownership under existing black ink only, closing antialias halos.
            // Transparent exterior pixels and neighbouring regions are never painted over.
            var expanded = (int[])labels.Clone();
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int at = y * width + x;
                if (!linePixels[at]) continue;
                int nearest = outlineBleed * outlineBleed + 1;
                for (int py = Mathf.Max(0, y - outlineBleed); py <= Mathf.Min(height - 1, y + outlineBleed); py++)
                for (int px = Mathf.Max(0, x - outlineBleed); px <= Mathf.Min(width - 1, x + outlineBleed); px++)
                {
                    int region = labels[py * width + px];
                    int distance = (px - x) * (px - x) + (py - y) * (py - y);
                    if (region > 0 && distance < nearest) { nearest = distance; expanded[at] = region; }
                }
            }
            labels = expanded;
        }
        var colors = new Color32[labels.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            int n = Mathf.Max(0, labels[i]);
            colors[i] = new Color32((byte)(n & 255), (byte)(n >> 8), 0, 255);
        }
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
        texture.SetPixels32(colors); texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Default;
        importer.isReadable = true; importer.sRGBTexture = false; importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.filterMode = FilterMode.Point; importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        notes.Add(sprite.name + ": " + count + " regions");
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
    static void Visit(int at, int[] labels, int[] queue, ref int tail)
    {
        if (labels[at] != 0) return;
        labels[at] = -2; queue[tail++] = at;
    }
}
#endif
