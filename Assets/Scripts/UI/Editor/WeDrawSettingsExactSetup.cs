#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

/// <summary>Reference-art extraction through Sprite metadata and authored GPU masks. PNG bytes stay unchanged.</summary>
public static class WeDrawSettingsExactSetup
{
    const string Folder=WeDrawSettingsPanelSetup.Folder;
    const string Evidence="ArtPreviews/Settings/ExactMatch/";
    static readonly Vector2 Design=new Vector2(1672,941);
    static readonly Dictionary<string,Rect> Boxes=new Dictionary<string,Rect>
    {
        {"SkyTop",new Rect(0,0,1672,164)},
        {"SkyLeft",new Rect(0,164,244,710)},
        {"SkyRight",new Rect(1431,164,241,710)},
        {"SkyBottom",new Rect(0,874,1672,67)},
        {"PanelBackground",new Rect(244,164,1187,710)},
        {"Header",new Rect(499,101,680,185)},
        {"MusicCard",new Rect(321,312,1029,220)},
        {"SoundCard",new Rect(321,551,1029,220)},
        {"MusicMedallion",new Rect(353,336,175,177)},
        {"SoundMedallion",new Rect(353,575,175,177)},
        {"MusicLabel",new Rect(536,374,225,86)},
        {"SoundLabel",new Rect(534,614,235,86)},
        {"ButtonOn",new Rect(994,350,324,143)},
        {"ButtonOff",new Rect(994,589,324,143)},
        {"Close",new Rect(1250,134,151,150)}
    };

    public static string Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.isDirty||scene.path!="Assets/Scenes/SampleScene2.unity")throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var panel=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<RectTransform>(true)).Single(t=>t.name=="SettingOpenPanel");
        var content=(RectTransform)panel.Find("PremiumContent");var view=panel.GetComponent<SettingsPanelView>();
        if(view==null||content==null)throw new Exception("Existing Settings UI not found");
        var buttons=panel.GetComponentsInChildren<Button>(true).ToDictionary(b=>b,b=>EditorJsonUtility.ToJson(b));
        var allowed=panel.GetComponentsInChildren<Component>(true).Where(c=>c!=null).Select(c=>GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId).ToArray();
        var sprites=Import();
        var sky=panel.Find("SkyBackground").GetComponent<Image>();Undo.RecordObject(sky,"Reference sky edge fill");sky.sprite=null;sky.color=Color.white;
        sky.GetComponent<AspectRatioFitter>().enabled=false;Stretch(sky.rectTransform);
        var edge=Mask("ExactSkyEdges",sprites["SkyTop"],Boxes["SkyTop"],0);edge.SetFloat("_EdgeExtend",1);edge.SetFloat("_Aspect",Design.x/Design.y);edge.SetTexture("_EdgeTex",sprites["SkyTop"].texture);sky.material=edge;
        foreach(string name in new[]{"SkyBottom","SkyRight","SkyLeft","SkyTop"})
        {
            var band=Picture(content,name,sprites[name]);Place(band.rectTransform,Boxes[name],Design);band.transform.SetAsFirstSibling();
            if(name=="SkyTop")band.material=Mask("ExactSkyTop",sprites[name],Boxes[name],0,new[]{Boxes["Header"],Boxes["Close"]});
        }
        Undo.RecordObject(content.GetComponent<AspectRatioFitter>(),"Match approved reference aspect");content.GetComponent<AspectRatioFitter>().aspectRatio=Design.x/Design.y;
        var body=Picture(content,"PanelFrame",sprites["PanelBackground"]);Place(body.rectTransform,Boxes["PanelBackground"],Design);
        body.material=Mask("ExactPanelBackground",sprites["PanelBackground"],Boxes["PanelBackground"],0,new[]{Boxes["MusicCard"],Boxes["SoundCard"],Boxes["Header"],Boxes["Close"]});
        var header=Picture(content,"TitlePlaque",sprites["Header"]);Place(header.rectTransform,Boxes["Header"],Design);
        // Painted lettering is an independent sprite asset instead of a substituted font.
        content.Find("Title").gameObject.SetActive(false);
        ApplyRow(content,"MusicRow","MusicCard","MusicMedallion","MusicLabel",sprites);
        ApplyRow(content,"SoundRow","SoundCard","SoundMedallion","SoundLabel",sprites);
        var close=Picture(content,"Close",sprites["Close"]);Place(close.rectTransform,Boxes["Close"],Design);close.raycastTarget=true;
        var data=new SerializedObject(view);data.FindProperty("buttonOn").objectReferenceValue=sprites["ButtonOn"];data.FindProperty("buttonOff").objectReferenceValue=sprites["ButtonOff"];
        data.FindProperty("buttonOnMaterial").objectReferenceValue=Mask("ExactButtonOn",sprites["ButtonOn"],Boxes["ButtonOn"],.49f);
        data.FindProperty("buttonOffMaterial").objectReferenceValue=Mask("ExactButtonOff",sprites["ButtonOff"],Boxes["ButtonOff"],.49f);
        data.ApplyModifiedPropertiesWithoutUndo();
        foreach(var item in buttons)if(EditorJsonUtility.ToJson(item.Key)!=item.Value)throw new Exception("Existing Settings callback/button state changed");
        panel.gameObject.SetActive(false);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Save failed");
        File.WriteAllText(Evidence+"authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{allowedOriginalBlocks=allowed,buttonsPreserved=buttons.Count,source="ArtPreviews/Settings/v2/Settings-Premium-Preview.png",spriteSlices=Boxes.Select(p=>new{name=p.Key,x=p.Value.x,y=p.Value.y,width=p.Value.width,height=p.Value.height}),note="Reference PNG unchanged; independently masked background,header,cards,medallions,labels and state buttons. Original runtime callbacks retained."},Newtonsoft.Json.Formatting.Indented));
        return "Approved reference artwork extracted and positioned exactly; painted lettering restored, original controls preserved.";
    }

    static void ApplyRow(Transform content,string rowName,string cardName,string iconName,string labelName,Dictionary<string,Sprite> sprites)
    {
        var row=(RectTransform)content.Find(rowName);var box=Boxes[cardName];Place(row,box,Design);
        var buttonBox=rowName=="MusicRow"?Boxes["ButtonOn"]:Boxes["ButtonOff"];
        var back=Picture(row,"RowBacking",sprites[cardName]);Stretch(back.rectTransform);
        back.material=Mask("Exact"+cardName,sprites[cardName],box,0,new[]{Boxes[iconName],Boxes[labelName]});
        var icon=Picture(row,"Medallion",sprites[iconName]);Place(icon.rectTransform,Relative(Boxes[iconName],box),box.size);
        row.Find("Label").gameObject.SetActive(false);
        var label=Picture(row,"PaintedLabel",sprites[labelName]);Place(label.rectTransform,Relative(Boxes[labelName],box),box.size);
        var button=row.Find("AudioButton").GetComponent<Image>();Undo.RecordObject(button,"Exact painted state artwork");Place(button.rectTransform,Relative(buttonBox,box),box.size);button.preserveAspect=true;button.type=Image.Type.Simple;
        button.sprite=sprites["ButtonOn"];button.material=Mask("ExactButtonOn",sprites["ButtonOn"],Boxes["ButtonOn"],.49f);
        button.transform.Find("Speaker").gameObject.SetActive(false);button.transform.Find("State").gameObject.SetActive(false);
    }
    static Rect Relative(Rect item,Rect parent)=>new Rect(item.x-parent.x,item.y-parent.y,item.width,item.height);
    static void Stretch(RectTransform r){Undo.RecordObject(r,"Reference art fit");r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;r.localScale=Vector3.one;}
    static void Place(RectTransform r,Rect box,Vector2 parent){Undo.RecordObject(r,"Approved pixel positions");r.anchorMin=new Vector2(box.x/parent.x,1-(box.y+box.height)/parent.y);r.anchorMax=new Vector2((box.x+box.width)/parent.x,1-box.y/parent.y);r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;r.localScale=Vector3.one;}
    static Image Picture(Transform parent,string name,Sprite sprite)
    {
        var t=parent.Find(name);if(t==null){var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));Undo.RegisterCreatedObjectUndo(go,"Authored exact Settings art");go.transform.SetParent(parent,false);go.layer=5;t=go.transform;}
        var image=t.GetComponent<Image>();Undo.RecordObject(image,"Approved art sprite");image.sprite=sprite;image.material=null;image.preserveAspect=true;image.type=Image.Type.Simple;image.color=Color.white;if(image.GetComponent<Button>()==null)image.raycastTarget=false;return image;
    }
    static Material Mask(string name,Sprite sprite,Rect box,float round,Rect[] holes=null,Vector4 radii=default)
    {
        string path=Folder+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);if(mat==null){mat=new Material(Shader.Find("WeDraw/UI/SettingsArtMask"));AssetDatabase.CreateAsset(mat,path);}
        var uv=DataUtility.GetOuterUV(sprite);mat.SetVector("_SourceRect",new Vector4(uv.x,uv.y,uv.z-uv.x,uv.w-uv.y));mat.SetFloat("_Aspect",box.width/box.height);mat.SetFloat("_Roundness",round);mat.SetVector("_CutoutRadii",radii);
        mat.SetFloat("_EdgeExtend",0);
        for(int i=0;i<4;i++){var value=Vector4.zero;if(holes!=null&&i<holes.Length){var h=holes[i];value=new Vector4((h.x-box.x)/box.width,1-(h.y-box.y+h.height)/box.height,h.width/box.width,h.height/box.height);}mat.SetVector("_Cutout"+(i+1),value);}
        EditorUtility.SetDirty(mat);return mat;
    }
    static Dictionary<string,Sprite> Import()
    {
        string path=Folder+"SettingsApprovedParts-v2.png";AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        var factories=new SpriteDataProviderFactories();factories.Init();var provider=factories.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();
        var slices=Boxes.Select(p=>new SpriteRect{name=p.Key,rect=new Rect(p.Value.x,Design.y-p.Value.yMax,p.Value.width,p.Value.height),alignment=SpriteAlignment.Center,pivot=Vector2.one*.5f,spriteID=old.FirstOrDefault(s=>s.name==p.Key)?.spriteID??GUID.Generate()}).ToArray();
        provider.SetSpriteRects(slices);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(slices.Select(s=>new SpriteNameFileIdPair(s.name,s.spriteID)));provider.Apply();importer.SaveAndReimport();return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s=>s.name);
    }
}
#endif
