#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
using WeDraw.Coloring;

/// <summary>Edit-time authoring. All wells and selection decorations persist in the scene.</summary>
public static class WeDrawSatinPaletteSetup
{
    const string Folder="Assets/NewUI/Palette/SatinV1/";
    const string Evidence="ArtPreviews/Palette/Implementation/";
    [MenuItem("Tools/WeDraw/Apply Approved Satin Palette (First Three Modes)")]
    public static void Menu() { Debug.Log(Build()); }

    public static string Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || scene.isDirty || scene.path!="Assets/Scenes/SampleScene2.unity")
            throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var roots=scene.GetRootGameObjects();
        var buttons=roots.SelectMany(r=>r.GetComponentsInChildren<Button>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var raws=roots.SelectMany(r=>r.GetComponentsInChildren<RawImage>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var controllers=roots.SelectMany(r=>r.GetComponentsInChildren<MonoBehaviour>(true)).Where(x=>x!=null && new[]{"DrawingManager","ImageFillManager","Mode3Manager","ColoringModeBridge","PaintScreenAnimationController","PaintScreenNavigation","SelectedPenGoldenGlider"}.Contains(x.GetType().Name)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var well=Import("SatinWell",true);var ring=Import("SelectedGoldRing",true);
        var tick=Import("SelectedTick",false);var dock=Import("PaletteDock",false,new Vector4(120,140,120,140));
        var material=AssetDatabase.LoadAssetAtPath<Material>(Folder+"SatinColourWell.mat");
        if(material==null){material=new Material(Shader.Find("WeDraw/UI/SatinColourWell"));AssetDatabase.CreateAsset(material,Folder+"SatinColourWell.mat");}
        var uv=DataUtility.GetOuterUV(well);material.SetVector("_SourceRect",new Vector4(uv.x,uv.y,uv.z-uv.x,uv.w-uv.y));EditorUtility.SetDirty(material);
        var guide=roots.Single(r=>r.name=="Canvas GuideMode Drawing Panel").transform;
        var panels=new[]{roots.Single(r=>r.name=="Canvas Alphabet Selection").transform.Find("DrawingPanel"),guide.Find("FillModePanel"),guide.Find("Mode3Panel")};
        var changed=new HashSet<ulong>();int count=0;
        Action<UnityEngine.Object> track=o=>changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId);
        foreach(var panel in panels)
        {
            var motion=new SerializedObject(panel.GetComponent<PaintScreenAnimationController>());
            var backing=(RectTransform)motion.FindProperty("paletteBacking.rect").objectReferenceValue;
            var image=backing.GetComponent<Image>();Undo.RecordObject(image,"Satin palette tray");
            image.sprite=dock;image.type=Image.Type.Sliced;image.preserveAspect=false;image.pixelsPerUnitMultiplier=3;image.fillCenter=true;
            EditorUtility.SetDirty(image);track(image);
            var palette=panel.GetComponentsInChildren<Button>(true).Where(b=>b.GetComponent<ColorButton>()!=null||b.GetComponent<ColorButtonFillMode>()!=null||b.GetComponent<Mode3ColorButton>()!=null).ToArray();
            if(palette.Length!=25)throw new Exception("Expected 25 colours: "+panel.name);
            var presenter=panel.GetComponent<SatinPaletteSelection>();if(presenter==null)presenter=Undo.AddComponent<SatinPaletteSelection>(panel.gameObject);
            var data=new SerializedObject(presenter);
            data.FindProperty("painting").objectReferenceValue=panel.GetComponentInChildren<DrawingManager>(true);
            data.FindProperty("filling").objectReferenceValue=panel.GetComponentInChildren<ImageFillManager>(true);
            data.FindProperty("drawing").objectReferenceValue=panel.GetComponentInChildren<Mode3Manager>(true);
            data.FindProperty("coloring").objectReferenceValue=panel.GetComponentInChildren<ColoringModeBridge>(true);
            var list=data.FindProperty("swatches");list.arraySize=palette.Length;track(panel.gameObject);
            for(int i=0;i<palette.Length;i++)
            {
                var button=palette[i];var source=button.GetComponent<Image>();Color original=source.color;
                Undo.RecordObject(source,"Matte palette well");source.sprite=well;source.material=material;source.type=Image.Type.Simple;source.preserveAspect=true;
                if(source.color!=original)throw new Exception("Paint value changed");EditorUtility.SetDirty(source);track(source);
                var gloss=button.transform.Find("Gloss");if(gloss!=null){Undo.RecordObject(gloss.gameObject,"Remove colour shine");gloss.gameObject.SetActive(false);track(gloss.gameObject);}
                var group=button.transform.Find("SelectedColour");
                if(group==null)
                {
                    var go=new GameObject("SelectedColour",typeof(RectTransform));Undo.RegisterCreatedObjectUndo(go,"Authored selected colour marker");
                    group=go.transform;group.SetParent(button.transform,false);
                }
                var rect=(RectTransform)group;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;rect.localScale=Vector3.one;group.gameObject.layer=5;
                var rim=Decoration(group,"GoldRing",ring);rim.rectTransform.anchorMin=Vector2.one*.5f;rim.rectTransform.anchorMax=Vector2.one*.5f;
                rim.rectTransform.anchoredPosition=Vector2.zero;rim.rectTransform.sizeDelta=((RectTransform)button.transform).rect.size*1.08f;
                var mark=Decoration(group,"Tick",tick);mark.rectTransform.anchorMin=new Vector2(.72f,.28f);mark.rectTransform.anchorMax=mark.rectTransform.anchorMin;
                mark.rectTransform.anchoredPosition=Vector2.zero;mark.rectTransform.sizeDelta=((RectTransform)button.transform).rect.size*.31f;
                var outline=mark.GetComponent<Outline>();if(outline==null)outline=Undo.AddComponent<Outline>(mark.gameObject);
                outline.effectColor=new Color(.48f,.29f,.04f,.95f);outline.effectDistance=new Vector2(1.2f,-1.2f);outline.useGraphicAlpha=true;
                group.gameObject.SetActive(false);track(button.transform);
                var slot=list.GetArrayElementAtIndex(i);slot.FindPropertyRelative("button").objectReferenceValue=button;
                slot.FindPropertyRelative("colourSource").objectReferenceValue=source;slot.FindPropertyRelative("selectionRoot").objectReferenceValue=group.gameObject;count++;
            }
            data.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(presenter);
        }
        foreach(var p in buttons)if(EditorJsonUtility.ToJson(p.Key)!=p.Value)throw new Exception("Button callback/state changed: "+p.Key.name);
        foreach(var p in raws)if(EditorJsonUtility.ToJson(p.Key)!=p.Value)throw new Exception("Artwork RawImage changed");
        foreach(var p in controllers)if(EditorJsonUtility.ToJson(p.Key)!=p.Value)throw new Exception("Existing controller changed: "+p.Key.GetType().Name);
        foreach(var panel in panels) WeDrawPaletteMotionSetup.EnsureSeparated(panel);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene not saved");
        Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{count,allowedOriginalBlocks=changed,buttonsUnchanged=buttons.Count,rawsUnchanged=raws.Count,controllersUnchanged=controllers.Count},Newtonsoft.Json.Formatting.Indented));
        return "75 matte wells and authored gold ring/tick markers saved across 3 modes; original colours/actions preserved.";
    }

    static Image Decoration(Transform parent,string name,Sprite sprite)
    {
        var child=parent.Find(name);if(child==null){var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));Undo.RegisterCreatedObjectUndo(go,"Palette decoration");child=go.transform;child.SetParent(parent,false);}
        child.gameObject.layer=5;var image=child.GetComponent<Image>();image.sprite=sprite;image.color=Color.white;image.raycastTarget=false;image.preserveAspect=true;image.type=Image.Type.Simple;return image;
    }

    static Sprite Import(string name,bool square,Vector4 border=default)
    {
        string path=Folder+name+".png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var texture=new Texture2D(2,2);texture.LoadImage(File.ReadAllBytes(path));var pixels=texture.GetPixels32();
        int minX=texture.width,minY=texture.height,maxX=0,maxY=0;
        for(int y=0;y<texture.height;y++)for(int x=0;x<texture.width;x++)if(pixels[y*texture.width+x].a>=100){minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
        minX=Math.Max(0,minX-6);minY=Math.Max(0,minY-6);maxX=Math.Min(texture.width-1,maxX+6);maxY=Math.Min(texture.height-1,maxY+6);
        int width=maxX-minX+1,height=maxY-minY+1;
        if(square){int size=Math.Max(width,height);minX=Math.Max(0,Math.Min(texture.width-size,(minX+maxX+1-size)/2));minY=Math.Max(0,Math.Min(texture.height-size,(minY+maxY+1-size)/2));width=height=size;}
        var bounds=new Rect(minX,minY,width,height);UnityEngine.Object.DestroyImmediate(texture);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit=100;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;
        importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Bilinear;importer.isReadable=false;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        var factories=new SpriteDataProviderFactories();factories.Init();var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
        var old=provider.GetSpriteRects().FirstOrDefault(r=>r.name==name);var rect=new SpriteRect{name=name,rect=bounds,alignment=SpriteAlignment.Center,pivot=Vector2.one*.5f,border=border,spriteID=old!=null?old.spriteID:GUID.Generate()};
        provider.SetSpriteRects(new[]{rect});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(name,rect.spriteID)});provider.Apply();importer.SaveAndReimport();
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Single();
    }
}
#endif
