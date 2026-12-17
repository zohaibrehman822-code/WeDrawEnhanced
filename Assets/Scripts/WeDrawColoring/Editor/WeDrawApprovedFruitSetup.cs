#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Coloring;

public static class WeDrawApprovedFruitSetup
{
    public const string Folder = "Assets/WeDrawColoring/FruitsV2";
    static readonly string[] Ids = { "apple", "banana", "cherry", "grapes", "mango",
        "orange", "pear", "guava", "strawberry", "pineapple" };
    static readonly List<string> Audit = new List<string>();

    [MenuItem("Tools/WeDraw/Configure Approved First Ten Fruits")]
    public static void ConfigureMenu() { Debug.Log(Build()); }

    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode before authoring.");
        var bridges = Resources.FindObjectsOfTypeAll<ColoringModeBridge>()
            .Where(b => b.gameObject.scene.IsValid()).ToArray();
        if (bridges.Length != 2 || bridges.Any(b => b.pictures == null || b.pictures.Length < 10))
            throw new InvalidOperationException("Expected the existing Paint and Color Fill bridges.");
        Directory.CreateDirectory(Folder + "/Data");
        AssetDatabase.Refresh();
        var shader = Shader.Find("WeDraw/ApprovedInk");
        if (shader == null) throw new InvalidOperationException("Approved ink shader is missing.");
        var material = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/ApprovedInk.mat");
        if (material == null) { material = new Material(shader); AssetDatabase.CreateAsset(material, Folder + "/ApprovedInk.mat"); }
        var fill = AssetDatabase.LoadAssetAtPath<Material>("Assets/WeDrawColoring/FillRipple.mat");
        var data = new ColoringPicture[10];
        Audit.Clear();
        for (int i = 0; i < 10; i++)
        {
            string id = Ids[i], path = Folder + "/Data/" + id + ".asset";
            var sprite = Import(id, i);
            data[i] = AssetDatabase.LoadAssetAtPath<ColoringPicture>(path);
            if (data[i] == null)
            {
                data[i] = ScriptableObject.CreateInstance<ColoringPicture>();
                data[i].saveId = "fruit-v2-" + id;
                data[i].originalSprite = sprite;
                data[i].regions = Bake(sprite, Folder + "/Data/" + id + "_Regions.png");
                data[i].fillMaterial = fill;
                AssetDatabase.CreateAsset(data[i], path);
            }
            if (data[i].originalSprite == null || data[i].regions == null || data[i].Cells.Length == 0)
                throw new InvalidOperationException("Invalid approved fruit data: " + id);
        }
        foreach (var bridge in bridges)
        for (int i = 0; i < 10; i++)
        {
            var input = bridge.pictures[i];
            Undo.RecordObject(input, "Use approved fruit data");
            input.picture = data[i];
            Undo.RecordObject(input.originalOutline, "Use approved fruit drawing");
            input.originalOutline.sprite = data[i].originalSprite;
            input.originalOutline.material = material;
            input.originalOutline.preserveAspect = true;
            EditorUtility.SetDirty(input); EditorUtility.SetDirty(input.originalOutline);
        }
        var scene = bridges[0].gameObject.scene;
        var guide = scene.GetRootGameObjects().Single(root => root.name == "Canvas GuideMode Drawing Panel").transform;
        Thumbnails(guide.Find("DrawingModeFruitsPanel"), "OnDrawingButtonClicked", data, material);
        Thumbnails(guide.Find("ImageFillModeMainPanel"), "OnFillButtonClicked", data, material);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("Temp/ApprovedFruitsV2");
        if (Audit.Count > 0) File.WriteAllLines("Temp/ApprovedFruitsV2/mask-audit.txt", Audit);
        if (File.Exists(WeDrawAppleBoardSetup.Folder + "/apple.asset")) WeDrawAppleBoardSetup.Build();
        return "Applied approved10 fruits in both modes; " + string.Join("; ", Audit);
    }

    static Sprite Import(string id, int index)
    {
        string path = Folder + "/Sources/" + (index + 1).ToString("00") + "-" + id + ".png";
        if (!File.Exists(path)) throw new FileNotFoundException("Missing approved drawing", path);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        string name = "fruit-v2-" + id;
        var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault(s => s.name == name);
        if (existing != null && importer.maxTextureSize == 1024) return existing;
        var source = new Texture2D(2, 2); Rect rect;
        try
        {
            ImageConversion.LoadImage(source, File.ReadAllBytes(path));
            var pixels = source.GetPixels32();
            int left = source.width, bottom = source.height, right = 0, top = 0;
            for (int y = 0; y < source.height; y++)
            for (int x = 0; x < source.width; x++)
            {
                var c = pixels[y * source.width + x];
                if (c.a < 32 || Luma(c) > 200) continue;
                left = Mathf.Min(left, x); right = Mathf.Max(right, x);
                bottom = Mathf.Min(bottom, y); top = Mathf.Max(top, y);
            }
            int pad = Mathf.Max(8, Mathf.RoundToInt(Mathf.Min(source.width, source.height) * .02f));
            left = Mathf.Max(0, left - pad); bottom = Mathf.Max(0, bottom - pad);
            right = Mathf.Min(source.width - 1, right + pad); top = Mathf.Min(source.height - 1, top + pad);
            rect = new Rect(left, bottom, right - left + 1, top - bottom + 1);
        }
        finally { UnityEngine.Object.DestroyImmediate(source); }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.maxTextureSize = 1024;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = false;
        importer.isReadable = false;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.filterMode = FilterMode.Bilinear; importer.wrapMode = TextureWrapMode.Clamp;
        var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect; importer.SetTextureSettings(settings);
#pragma warning disable 0618
        importer.spritesheet = new[] { new SpriteMetaData { name = name, rect = rect,
            alignment = (int)SpriteAlignment.Center, pivot = new Vector2(.5f, .5f) } };
#pragma warning restore 0618
        importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Single();
    }

    static float Luma(Color32 c) { return .2126f * c.r + .7152f * c.g + .0722f * c.b; }

    static Texture2D Bake(Sprite sprite, string path)
    {
        // Read approved source pixels only; no creative raster edits or replacement artwork.
        var original = sprite.texture;
        var rt = RenderTexture.GetTemporary(original.width, original.height, 0, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active; Texture2D read = null; Color32[] source;
        try
        {
            Graphics.Blit(original, rt); RenderTexture.active = rt;
            read = new Texture2D(original.width, original.height, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, original.width, original.height), 0, 0); read.Apply();
            source = read.GetPixels32();
        }
        finally
        {
            RenderTexture.active = previous; RenderTexture.ReleaseTemporary(rt);
            if (read != null) UnityEngine.Object.DestroyImmediate(read);
        }
        var rect = sprite.rect;
        float scale = Mathf.Min(1f, 512f / Mathf.Max(rect.width, rect.height));
        int w = Mathf.Max(1, Mathf.RoundToInt(rect.width * scale));
        int h = Mathf.Max(1, Mathf.RoundToInt(rect.height * scale));
        var labels = new int[w * h]; var lines = new bool[labels.Length];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int sx = Mathf.Clamp(Mathf.FloorToInt(rect.x + (x + .5f) * rect.width / w), 0, original.width - 1);
            int sy = Mathf.Clamp(Mathf.FloorToInt(rect.y + (y + .5f) * rect.height / h), 0, original.height - 1);
            var c = source[sy * original.width + sx];
            bool line = c.a > 32 && Luma(c) < 140;
            lines[y * w + x] = line; labels[y * w + x] = line ? -1 : 0;
        }
        var queue = new int[labels.Length]; var areas = new List<int>();
        int count = 0;
        for (int start = 0; start < labels.Length; start++)
        {
            if (labels[start] != 0) continue;
            int head = 0, tail = 1; queue[0] = start; labels[start] = -2; bool edge = false;
            while (head < tail)
            {
                int at = queue[head++], x = at % w, y = at / w;
                edge |= x == 0 || y == 0 || x == w - 1 || y == h - 1;
                if (x > 0) Visit(at - 1, labels, queue, ref tail);
                if (x + 1 < w) Visit(at + 1, labels, queue, ref tail);
                if (y > 0) Visit(at - w, labels, queue, ref tail);
                if (y + 1 < h) Visit(at + w, labels, queue, ref tail);
            }
            int label = edge ? -1 : ++count;
            if (!edge) areas.Add(tail);
            for (int k = 0; k < tail; k++) labels[queue[k]] = label;
        }
        // Measure region thickness. Small enclosed background gaps and hollow stem
        // details stay decorative instead of becoming difficult child touch targets.
        var distance = new int[labels.Length]; int front = 0, back = 0;
        for (int at = 0; at < labels.Length; at++)
        {
            if (labels[at] < 1) { queue[back++] = at; distance[at] = 0; }
            else distance[at] = -1;
        }
        while (front < back)
        {
            int at = queue[front++], x = at % w, y = at / w;
            if (x > 0) Distance(at, at - 1, distance, queue, ref back);
            if (x + 1 < w) Distance(at, at + 1, distance, queue, ref back);
            if (y > 0) Distance(at, at - w, distance, queue, ref back);
            if (y + 1 < h) Distance(at, at + w, distance, queue, ref back);
        }
        var inset = new int[count];
        for (int at = 0; at < labels.Length; at++)
            if (labels[at] > 0) inset[labels[at] - 1] = Mathf.Max(inset[labels[at] - 1], distance[at]);
        var remap = new int[count]; int accepted = 0, ignored = 0;
        for (int i = 0; i < count; i++)
        {
            if (areas[i] >= 1800 && inset[i] >= 14) remap[i] = ++accepted;
            else ignored++;
        }
        if (accepted == 0) throw new InvalidOperationException("No child-sized region in " + sprite.name);
        for (int at = 0; at < labels.Length; at++)
            labels[at] = labels[at] > 0 ? remap[labels[at] - 1] : 0;
        // Bleed under existing ink, never into exterior white paper.
        var expanded = (int[])labels.Clone();
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int at = y * w + x; if (!lines[at]) continue; int nearest = 5;
            for (int py = Mathf.Max(0, y - 2); py <= Mathf.Min(h - 1, y + 2); py++)
            for (int px = Mathf.Max(0, x - 2); px <= Mathf.Min(w - 1, x + 2); px++)
            {
                int region = labels[py * w + px], d = (px - x) * (px - x) + (py - y) * (py - y);
                if (region > 0 && d < nearest) { nearest = d; expanded[at] = region; }
            }
        }
        var colors = new Color32[labels.Length];
        for (int at = 0; at < colors.Length; at++)
        { int n = expanded[at]; colors[at] = new Color32((byte)(n & 255), (byte)(n >> 8), 0, 255); }
        var texture = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
        texture.SetPixels32(colors); texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Default; importer.isReadable = true;
        importer.sRGBTexture = false; importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.filterMode = FilterMode.Point; importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        Audit.Add(sprite.name + ": " + accepted + " main regions, " + ignored + " decorative gaps");
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static void Visit(int at, int[] labels, int[] queue, ref int tail)
    { if (labels[at] != 0) return; labels[at] = -2; queue[tail++] = at; }
    static void Distance(int from, int at, int[] distance, int[] queue, ref int tail)
    { if (distance[at] != -1) return; distance[at] = distance[from] + 1; queue[tail++] = at; }

    static void Thumbnails(Transform panel, string method, ColoringPicture[] data, Material ink)
    {
        int assigned = 0;
        foreach (var button in panel.GetComponentsInChildren<Button>(true))
        {
            var calls = new SerializedObject(button).FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            for (int c = 0; c < calls.arraySize; c++)
            {
                var call = calls.GetArrayElementAtIndex(c);
                if (call.FindPropertyRelative("m_MethodName").stringValue != method) continue;
                int index = call.FindPropertyRelative("m_Arguments.m_IntArgument").intValue - 1;
                if (index < 0 || index >= 10) continue;
                var icon = button.GetComponentsInChildren<Image>(true).First(img => img.gameObject != button.gameObject);
                Undo.RecordObject(icon, "Use approved fruit thumbnail");
                icon.sprite = data[index].originalSprite; icon.material = ink; icon.preserveAspect = true;
                EditorUtility.SetDirty(icon); assigned++;
            }
        }
        if (assigned != 10) throw new InvalidOperationException("Expected10 fruit thumbnails in " + panel.name);
    }
}
#endif
