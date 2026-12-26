#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using WeDraw.Coloring;

public static class WeDrawGoldenGliderSetup
{
 const string Folder="Assets/NewUI/PaintPens/GoldenGlider";
 [MenuItem("Tools/WeDraw/Configure Golden Glider (First Three Drawing Modes)")]
 public static void ApplyMenu(){Debug.Log(Build());}
 public static string Build()
 {
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  if(EditorApplication.isPlaying||scene.isDirty||scene.path!="Assets/Scenes/SampleScene2.unity")throw new Exception("Open clean SampleScene2 in Edit Mode first");
  var roots=scene.GetRootGameObjects();
  var buttons=roots.SelectMany(r=>r.GetComponentsInChildren<Button>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
  var rects=roots.SelectMany(r=>r.GetComponentsInChildren<RectTransform>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
  var images=roots.SelectMany(r=>r.GetComponentsInChildren<Image>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
  var raws=roots.SelectMany(r=>r.GetComponentsInChildren<RawImage>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
  var shader=AssetDatabase.LoadAssetAtPath<Shader>(Folder+"/SelectedPenGoldenGlider.shader");if(shader==null||!shader.isSupported)throw new Exception("Missing supported glider shader");
  var glider=MaterialAt("Glider",shader,false);var halo=MaterialAt("GoldRim",shader,true);
  var guide=roots.Single(r=>r.name=="Canvas GuideMode Drawing Panel").transform;
  var panels=new[]{roots.Single(r=>r.name=="Canvas Alphabet Selection").transform.Find("DrawingPanel"),guide.Find("FillModePanel"),guide.Find("Mode3Panel")};
  var changedParents=new List<long>();
  foreach(var panel in panels)
  {
   var state=panel.GetComponent<SelectedPenGoldenGlider>();if(state==null)state=panel.gameObject.AddComponent<SelectedPenGoldenGlider>();
   var so=new SerializedObject(state);so.FindProperty("gliderTemplate").objectReferenceValue=glider;
   so.FindProperty("coloring").objectReferenceValue=panel.GetComponentInChildren<ColoringModeBridge>(true);
   so.FindProperty("painting").objectReferenceValue=panel.GetComponentInChildren<DrawingManager>(true);
   so.FindProperty("filling").objectReferenceValue=panel.GetComponentInChildren<ImageFillManager>(true);
   so.FindProperty("drawing").objectReferenceValue=panel.GetComponentInChildren<Mode3Manager>(true);
   var array=so.FindProperty("pens");array.arraySize=5;
   string[] names={"Solid","Crayon","Marker","Spray","Pencil"};
   for(int i=0;i<5;i++)
   {
    var pen=panel.GetComponentsInChildren<Button>(true).Single(b=>b.name==names[i]).GetComponent<Image>();
    var root=pen.transform.Find("PenSelectionFX") as RectTransform;
    if(root==null){var go=new GameObject("PenSelectionFX",typeof(RectTransform));root=(RectTransform)go.transform;root.SetParent(pen.transform,false);go.layer=pen.gameObject.layer;}
    root.gameObject.layer=pen.gameObject.layer;
    root.anchorMin=Vector2.zero;root.anchorMax=Vector2.one;root.pivot=new Vector2(.5f,.5f);root.offsetMin=root.offsetMax=Vector2.zero;root.localScale=Vector3.one;
    var entry=array.GetArrayElementAtIndex(i);entry.FindPropertyRelative("source").objectReferenceValue=pen;entry.FindPropertyRelative("effectRoot").objectReferenceValue=root.gameObject;
    var haloArray=entry.FindPropertyRelative("halos");haloArray.arraySize=3;
    float[] scale={1.045f,1.028f,1.013f},alpha={.10f,.18f,.65f};
    for(int j=0;j<3;j++)
    {
     var im=ImageAt(root,"Halo"+j,pen.sprite,halo,scale[j]);im.color=new Color(1,.72f,.19f,alpha[j]);haloArray.GetArrayElementAtIndex(j).objectReferenceValue=im;
    }
    var overlay=ImageAt(root,"Glider",pen.sprite,glider,1);entry.FindPropertyRelative("glider").objectReferenceValue=overlay;
    root.gameObject.SetActive(false);changedParents.Add((long)GlobalObjectId.GetGlobalObjectIdSlow(pen.rectTransform).targetObjectId);
   }
   so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(state);
  }
  foreach(var e in buttons)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("Button changed: "+e.Key.name);
  foreach(var e in images)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("Original Image changed: "+e.Key.name);
  foreach(var e in raws)if(EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("RawImage changed");
  // Only m_Children is allowed to change on the15 original pen transforms.
  foreach(var e in rects)
  {
   if(!changedParents.Contains((long)GlobalObjectId.GetGlobalObjectIdSlow(e.Key).targetObjectId) && EditorJsonUtility.ToJson(e.Key)!=e.Value)throw new Exception("Unrelated Rect changed: "+e.Key.name);
  }
  AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene save failed");
  Directory.CreateDirectory("Temp/GoldenGlider");File.WriteAllText("Temp/GoldenGlider/authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{originalButtons=buttons.Count,originalImages=images.Count,originalRawImages=raws.Count,originalRects=rects.Count,changedParents,controllers=3,effects=15,haloImages=45,gliderImages=15},Newtonsoft.Json.Formatting.Indented));
  return "Authored15 selected-only FX groups,45 halos,15 gliders and3 state controllers; original actions/sprites retained";
 }
 static Material MaterialAt(string name,Shader shader,bool silhouette)
 {
  string path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(m==null){m=new Material(shader){name=name};m.SetFloat("_Silhouette",silhouette?1:0);AssetDatabase.CreateAsset(m,path);}return m;
 }
 static Image ImageAt(RectTransform parent,string name,Sprite sprite,Material material,float scale)
 {
  var child=parent.Find(name);Image image;
  if(child==null){var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));go.transform.SetParent(parent,false);go.layer=parent.gameObject.layer;image=go.GetComponent<Image>();}else image=child.GetComponent<Image>();
  image.gameObject.layer=parent.gameObject.layer;
  image.sprite=sprite;image.material=material;image.raycastTarget=false;image.preserveAspect=true;image.type=Image.Type.Simple;image.color=Color.white;
  var rect=image.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;rect.localScale=Vector3.one*scale;rect.localRotation=Quaternion.identity;
  return image;
 }
}
#endif
