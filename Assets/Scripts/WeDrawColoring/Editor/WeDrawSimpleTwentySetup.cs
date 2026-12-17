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

public static class WeDrawSimpleTwentySetup
{
    public const string Folder = "Assets/WeDrawColoring/SimpleArt";
    public static readonly string[] Ids = { "apple", "banana", "cherry", "grapes", "mango",
        "orange", "pear", "guava", "strawberry", "pineapple", "broccoli", "capsicum",
        "carrot", "chilli", "corn", "eggplant", "lemon", "onion", "pea", "tomato" };

    [MenuItem("Tools/WeDraw/Configure Simple First Twenty Coloring")]
    public static void ConfigureMenu() { Debug.Log(Build()); }

    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode before authoring.");
        if (File.Exists(WeDrawApprovedFruitSetup.Folder + "/Sources/01-apple.png")) return WeDrawApprovedFruitSetup.Build();
        var paint = Resources.FindObjectsOfTypeAll<DrawingManager>().Single(x => x.gameObject.scene.IsValid());
        var fill = Resources.FindObjectsOfTypeAll<ImageFillManager>().Single(x => x.gameObject.scene.IsValid());
        Directory.CreateDirectory(Folder + "/Data");
        AssetDatabase.Refresh();
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/WeDrawColoring/FillRipple.mat");
        if (material == null) throw new InvalidOperationException("Existing fill material is missing.");
        var pictures = new ColoringPicture[Ids.Length];
        var notes = new List<string>();
        // Validate/create all data before changing any saved scene wiring.
        for (int i = 0; i < Ids.Length; i++)
        {
            string id = Ids[i];
            var sprite = ImportOutline(id);
            string path = Folder + "/Data/" + id + ".asset";
            var data = AssetDatabase.LoadAssetAtPath<ColoringPicture>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<ColoringPicture>();
                // Different geometry gets a new artwork version; existing user saves stay safe.
                data.saveId = "simple-v1-" + id;
                data.originalSprite = sprite;
                data.regions = WeDrawFirstFiveSetup.Bake(sprite, Folder + "/Data/" + id + "_Regions.png", notes, 2);
                data.fillMaterial = material;
                AssetDatabase.CreateAsset(data, path);
            }
            if (data.originalSprite != sprite || data.regions.width != Mathf.RoundToInt(sprite.rect.width) ||
                data.regions.height != Mathf.RoundToInt(sprite.rect.height))
            {
                data.originalSprite = sprite;
                data.regions = WeDrawFirstFiveSetup.Bake(sprite, Folder + "/Data/" + id + "_Regions.png", notes, 2);
                data.InvalidateRegionCache();
                EditorUtility.SetDirty(data);
            }
            if (data.Cells.Length == 0 || data.Cells.Any(region => region.Length < 1800))
                throw new InvalidOperationException(id + " contains a small coloring pocket. Refine its source outline.");
            pictures[i] = data;
        }
        WeDrawFirstFiveSetup.Configure(paint.gameObject, false, pictures, paint, null);
        WeDrawFirstFiveSetup.Configure(fill.gameObject, true, pictures, null, fill);
        foreach (var manager in new[] { paint.gameObject, fill.gameObject })
        {
            var bridge = manager.GetComponent<ColoringModeBridge>();
            foreach (var input in bridge.pictures)
            {
                Undo.RecordObject(input.originalOutline, "Use simple coloring outline");
                input.originalOutline.sprite = input.picture.originalSprite;
                input.originalOutline.preserveAspect = true;
                EditorUtility.SetDirty(input.originalOutline);
            }
        }
        var guideCanvas = paint.gameObject.scene.GetRootGameObjects().Single(x => x.name == "Canvas GuideMode Drawing Panel");
        ConfigureThumbnails(guideCanvas.transform.Find("DrawingModeFruitsPanel"), "OnDrawingButtonClicked", pictures);
        ConfigureThumbnails(guideCanvas.transform.Find("ImageFillModeMainPanel"), "OnFillButtonClicked", pictures);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(paint.gameObject.scene);
        EditorSceneManager.SaveScene(paint.gameObject.scene);
        return "Configured20 pictures in both modes; " + string.Join("; ", notes);
    }

    public static string RefreshMasks()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode before baking masks.");
        var notes = new List<string>();
        foreach (string id in Ids)
        {
            var data = AssetDatabase.LoadAssetAtPath<ColoringPicture>(Folder + "/Data/" + id + ".asset");
            data.regions = WeDrawFirstFiveSetup.Bake(data.originalSprite, Folder + "/Data/" + id + "_Regions.png", notes, 2);
            data.InvalidateRegionCache();
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
        return string.Join("; ", notes);
    }

    static Sprite ImportOutline(string id)
    {
        string path = Folder + "/Outlines/" + id + ".png";
        if (!File.Exists(path)) throw new FileNotFoundException("Missing generated outline", path);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault(sprite => sprite.name == id);
        if (existing != null && importer.maxTextureSize == 512 && importer.spriteImportMode == SpriteImportMode.Multiple) return existing;
        // Sprite metadata trims transparent padding, without altering the generated PNG.
        var source = new Texture2D(2, 2);
        Rect rect;
        try
        {
            ImageConversion.LoadImage(source, File.ReadAllBytes(path));
            var pixels = source.GetPixels32();
            int minX = source.width, minY = source.height, maxX = 0, maxY = 0;
            for (int y = 0; y < source.height; y++)
            for (int x = 0; x < source.width; x++)
            {
                if (pixels[y * source.width + x].a < 32) continue;
                minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
            }
            int pad = Mathf.Max(8, Mathf.RoundToInt(Mathf.Min(source.width, source.height) * .02f));
            minX = Mathf.Max(0, minX - pad); minY = Mathf.Max(0, minY - pad);
            maxX = Mathf.Min(source.width - 1, maxX + pad); maxY = Mathf.Min(source.height - 1, maxY + pad);
            rect = new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }
        finally { UnityEngine.Object.DestroyImmediate(source); }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.isReadable = false;
        importer.maxTextureSize = 512;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
#pragma warning disable 0618
        importer.spritesheet = new[] { new SpriteMetaData { name = id, rect = rect,
            alignment = (int)SpriteAlignment.Center, pivot = new Vector2(.5f, .5f) } };
#pragma warning restore 0618
        importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Single();
    }

    static void ConfigureThumbnails(Transform panel, string method, ColoringPicture[] data)
    {
        int assigned = 0;
        foreach (var button in panel.GetComponentsInChildren<Button>(true))
        {
            var so = new SerializedObject(button);
            var calls = so.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            for (int c = 0; c < calls.arraySize; c++)
            {
                var call = calls.GetArrayElementAtIndex(c);
                if (call.FindPropertyRelative("m_MethodName").stringValue != method) continue;
                int index = call.FindPropertyRelative("m_Arguments.m_IntArgument").intValue - 1;
                if (index < 0 || index >= data.Length) continue;
                var icon = button.GetComponentsInChildren<Image>(true).FirstOrDefault(image => image.gameObject != button.gameObject);
                if (icon == null) throw new InvalidOperationException("Missing thumbnail on " + button.name);
                Undo.RecordObject(icon, "Use simple coloring thumbnail");
                icon.sprite = data[index].originalSprite;
                icon.preserveAspect = true;
                // Generated silhouettes have little padding: fit the illustration inside its card.
                var iconRect = icon.rectTransform;
                Undo.RecordObject(iconRect, "Fit simple coloring thumbnail");
                iconRect.anchorMin = iconRect.anchorMax = iconRect.pivot = new Vector2(.5f, .5f);
                iconRect.anchoredPosition = Vector2.zero;
                iconRect.sizeDelta = ((RectTransform)button.transform).rect.size - new Vector2(24f, 20f);
                EditorUtility.SetDirty(iconRect);
                EditorUtility.SetDirty(icon);
                assigned++;
            }
        }
        if (assigned != data.Length) throw new InvalidOperationException(panel.name + ": expected20 matching thumbnail callbacks, found" + assigned);
    }
}
#endif
