#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Coloring;

// Edit-mode authoring only. Nothing is created at runtime.
public static class WeDrawBoardFrameSetup
{
    public const string SpritePath = "Assets/NewUI/BoardFrames/HoneyWoodFrame-v1.png";
    public const float PaperInset = 18f;
    [MenuItem("Tools/WeDraw/Apply Honey Wood Boards (First Three Modes)")]
    public static void Configure() { Debug.Log(Build()); }

    public static string Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play before authoring.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != "Assets/Scenes/SampleScene2.unity") throw new InvalidOperationException("Open SampleScene2 first.");
        var sprite = ImportSprite();
        foreach (var path in new[]{"Canvas/DrawingPanel/PaintReference/BG", "Canvas/FillModePanel/BoardReference/BG", "Canvas/Mode3Panel/BoardReference/BG"})
        {
            var board = Resources.FindObjectsOfTypeAll<Image>().Single(i => i.gameObject.scene == scene && AnimationUtility.CalculateTransformPath(i.transform,null) == path);
            Undo.RecordObject(board,"Replace board frame");
            board.sprite = sprite; board.type = Image.Type.Sliced; board.preserveAspect = false;
            board.pixelsPerUnitMultiplier = 1; board.fillCenter = true;
            EditorUtility.SetDirty(board);
            var paper = board.transform.Cast<Transform>().Select(t=>t.GetComponent<Image>()).FirstOrDefault(i=>i!=null);
            if (paper == null)
            {
                var go = new GameObject("BoardPaper",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
                Undo.RegisterCreatedObjectUndo(go,"Add saved board paper");
                go.transform.SetParent(board.transform,false); paper=go.GetComponent<Image>();
                paper.color=Color.white; paper.raycastTarget=false;
            }
            var rect=paper.rectTransform;
            Undo.RecordObject(rect,"Fit board paper");
            rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.pivot=Vector2.one*.5f;
            rect.offsetMin=Vector2.one*PaperInset;rect.offsetMax=Vector2.one*-PaperInset;
            EditorUtility.SetDirty(rect);
            Canvas.ForceUpdateCanvases();
            // Keep authored outlines consistent with the engine's paper-to-art mapping.
            foreach(var input in Resources.FindObjectsOfTypeAll<ColoringPictureInput>().Where(i=>i.gameObject.scene==scene && i.paintBounds==rect && i.picture!=null && i.picture.saveId.StartsWith("fruit-board-v1-")))
            {
                var art=input.originalOutline.rectTransform;
                Undo.RecordObject(art,"Fit outline to board paper");
                art.localPosition=art.parent.InverseTransformPoint(rect.TransformPoint(rect.rect.center));
                var display=ColoringBoardMesh.DisplayArtwork(input.picture.artworkUv,rect.rect.size,input.picture.Width/(float)input.picture.Height);
                art.sizeDelta=Vector2.Scale(rect.rect.size,display.size);EditorUtility.SetDirty(art);
            }
        }
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        return "Honey wood sliced frame saved on Paint, Color Fill and Drawing. Guided boards unchanged.";
    }

    public static Sprite ImportSprite()
    {
        AssetDatabase.ImportAsset(SpritePath,ImportAssetOptions.ForceSynchronousImport);
        var tex=new Texture2D(2,2);tex.LoadImage(System.IO.File.ReadAllBytes(SpritePath));
        int minX=tex.width,minY=tex.height,maxX=0,maxY=0;
        var pixels=tex.GetPixels32();
        for(int y=0;y<tex.height;y++)for(int x=0;x<tex.width;x++)if(pixels[y*tex.width+x].a>2){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
        UnityEngine.Object.DestroyImmediate(tex);
        var importer=(TextureImporter)AssetImporter.GetAtPath(SpritePath);
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit=500;importer.alphaIsTransparency=true;importer.mipmapEnabled=false;
        importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Bilinear;
        importer.SaveAndReimport();
        var factories=new SpriteDataProviderFactories();factories.Init();
        var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
        var old=provider.GetSpriteRects();
        var id=old.Length>0?old[0].spriteID:UnityEngine.GUID.Generate();
        provider.SetSpriteRects(new[]{new SpriteRect{name="HoneyWoodFrame",spriteID=id,rect=new Rect(minX,minY,maxX-minX+1,maxY-minY+1),border=new Vector4(125,125,125,125),alignment=SpriteAlignment.Center,pivot=Vector2.one*.5f}});
        var names=provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        names.SetNameFileIdPairs(new[]{new SpriteNameFileIdPair("HoneyWoodFrame",id)});
        provider.Apply();importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(SpritePath).OfType<Sprite>().Single();
    }
}
#endif


