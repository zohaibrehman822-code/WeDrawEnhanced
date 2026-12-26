#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;

// Edit-time sprite replacement only. Approved raster pixels and existing UI geometry stay intact.
public static class WeDrawPremiumPensSetup
{
    const string Folder="Assets/NewUI/PaintPens/PremiumV1";
    const string OldAtlas="Assets/NewUI/PaintPens/ApprovedTools.png";
    static readonly string[] Files={"01-red-brush","02-blue-crayon","03-pink-marker","04-green-pencil","05-yellow-crayon"};
    static readonly string[] Names={"Paint_Brush","Paint_CrayonBlue","Paint_MarkerPink","Paint_PencilGreen","Paint_CrayonYellow"};
    // Alpha>=4 content bounds plus8px soft-edge margin. Metadata slices only; original PNGs remain unchanged.
    static readonly Rect[] Bounds={new Rect(56,159,2060,384),new Rect(38,194,2005,344),new Rect(69,209,2012,308),new Rect(56,170,2061,360),new Rect(57,178,2061,337)};

    [MenuItem("Tools/WeDraw/Apply Approved Premium Pens V1 (First Three Modes)")]
    public static void ApplyMenu() { Debug.Log(Build()); }

    public static string Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || scene.isDirty || scene.path!="Assets/Scenes/SampleScene2.unity")throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var roots=scene.GetRootGameObjects();
        var rects=roots.SelectMany(r=>r.GetComponentsInChildren<RectTransform>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var buttons=roots.SelectMany(r=>r.GetComponentsInChildren<Button>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var raws=roots.SelectMany(r=>r.GetComponentsInChildren<RawImage>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var controllers=roots.SelectMany(r=>r.GetComponentsInChildren<MonoBehaviour>(true)).Where(x=>x!=null && new[]{"DrawingManager","ImageFillManager","Mode3Manager","ColoringModeBridge","PaintScreenAnimationController","PaintScreenNavigation"}.Contains(x.GetType().Name)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        Directory.CreateDirectory(Folder);
        var sprites=new Dictionary<string,Sprite>();
        var slices=new List<object>();
        for(int i=0;i<Files.Length;i++)
        {
            string path=Folder+"/"+Files[i]+".png",approved="ArtPreviews/PremiumPens/v1/"+Files[i]+".png";
            if(!File.Exists(path))File.Copy(approved,path);
            if(!File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(approved)))throw new Exception("Approved source differs: "+path);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit=100;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;
            importer.maxTextureSize=4096;importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;
            importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Bilinear;importer.isReadable=false;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var factories=new SpriteDataProviderFactories();factories.Init();
            var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
            var old=provider.GetSpriteRects().FirstOrDefault(r=>r.name==Names[i]);
            var rect=new SpriteRect{name=Names[i],rect=Bounds[i],alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),border=Vector4.zero,spriteID=old!=null?old.spriteID:GUID.Generate()};
            provider.SetSpriteRects(new[]{rect});
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(rect.name,rect.spriteID)});
            provider.Apply();importer.SaveAndReimport();
            var sprite=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Single();
            if(sprite.name!=Names[i] || sprite.rect!=Bounds[i])throw new Exception("Incorrect slice: "+path);
            sprites.Add(Names[i],sprite);slices.Add(new{path,name=sprite.name,rect=sprite.rect.ToString(),id=rect.spriteID.ToString()});
        }
        var guide=roots.Single(r=>r.name=="Canvas GuideMode Drawing Panel").transform;
        var panels=new[]{roots.Single(r=>r.name=="Canvas Alphabet Selection").transform.Find("DrawingPanel"),guide.Find("FillModePanel"),guide.Find("Mode3Panel")};
        var changed=new List<long>();
        foreach(var panel in panels)
        {
            int count=0;
            foreach(var image in panel.GetComponentsInChildren<Image>(true))
            {
                if(image.sprite==null || image.GetComponent<Button>()==null)continue;
                var path=AssetDatabase.GetAssetPath(image.sprite);
                if(path!=OldAtlas && !path.StartsWith(Folder+"/"))continue;
                if(!sprites.ContainsKey(image.sprite.name))throw new Exception("Unknown pen sprite "+image.sprite.name);
                if(image.type!=Image.Type.Simple || !image.preserveAspect)throw new Exception("Unexpected original Image type/aspect");
                var old=image.sprite;string before=EditorJsonUtility.ToJson(image);var replacement=sprites[old.name];
                Undo.RecordObject(image,"Apply approved premium pen art");image.sprite=replacement;
                image.sprite=old;if(EditorJsonUtility.ToJson(image)!=before)throw new Exception("Image settings changed");image.sprite=replacement;
                changed.Add((long)GlobalObjectId.GetGlobalObjectIdSlow(image).targetObjectId);
                EditorUtility.SetDirty(image);count++;
            }
            if(count!=5)throw new Exception("Expected5 pens in "+panel.name+", found "+count);
        }
        foreach(var e in rects)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("Rect changed: "+e.Key.name);
        foreach(var e in buttons)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("Button changed: "+e.Key.name);
        foreach(var e in raws)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("RawImage changed: "+e.Key.name);
        foreach(var e in controllers)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("Controller changed: "+e.Key.name);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene save failed");
        Directory.CreateDirectory("Temp/PremiumPens");
        File.WriteAllText("Temp/PremiumPens/authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{slices,changedImages=changed,rectsUnchanged=rects.Count,buttonsUnchanged=buttons.Count,rawsUnchanged=raws.Count,controllersUnchanged=controllers.Count},Newtonsoft.Json.Formatting.Indented));
        return "15 pen sprite references updated; rectangles, callbacks and gameplay settings unchanged";
    }
}
#endif
