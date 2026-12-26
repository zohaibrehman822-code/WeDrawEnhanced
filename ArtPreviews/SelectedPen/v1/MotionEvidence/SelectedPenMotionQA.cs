#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DG.Tweening;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using WeDraw.Coloring;
public static class SelectedPenMotionQA
{
 [InitializeOnLoadMethod]
 static void Auto()
 {
  EditorApplication.playModeStateChanged-=ModeChanged;EditorApplication.playModeStateChanged+=ModeChanged;
  if(!File.Exists("ArtPreviews/SelectedPen/v1/MotionEvidence/run-request.txt"))return;
  EditorApplication.delayCall+=()=>
  {
   try
   {
    if(EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Save existing work/stop Play before QA");
    File.Move("ArtPreviews/SelectedPen/v1/MotionEvidence/run-request.txt","ArtPreviews/SelectedPen/v1/MotionEvidence/run-started.txt");
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
    File.WriteAllText("ArtPreviews/SelectedPen/v1/MotionEvidence/visual-result.txt",SelectedPenMotionVisualQA.Run());
    UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
    Prepare();File.WriteAllText("ArtPreviews/SelectedPen/v1/MotionEvidence/play-request.txt","run");EditorApplication.isPlaying=true;
   }
   catch(Exception e){File.WriteAllText("ArtPreviews/SelectedPen/v1/MotionEvidence/failure.txt",e.ToString());}
  };
 }
 static void ModeChanged(PlayModeStateChange state)
 {
  string dir="ArtPreviews/SelectedPen/v1/MotionEvidence/";
  if(state==PlayModeStateChange.EnteredPlayMode && File.Exists(dir+"play-request.txt"))
  {File.Move(dir+"play-request.txt",dir+"play-started.txt");Application.runInBackground=true;Begin();}
  if(state==PlayModeStateChange.EnteredEditMode && File.Exists(dir+"play-report.json"))
  {Application.runInBackground=PlayerSettings.runInBackground;EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");}
 }
 static IEnumerator Settle(){float end=Time.realtimeSinceStartup+.36f;while(Time.realtimeSinceStartup<end)yield return null;}
 static void VerifyMotion(SelectedPenGoldenGlider state,int expected)
 {
  foreach(var pen in Pens(state))
  {
   bool selected=pen==Pens(state).ElementAtOrDefault(expected);
   Check(Vector3.Distance(pen.source.rectTransform.localScale,pen.restScale*(selected?1.2f:1))<.001f,"Wrong selected scale / compounded scale");
   Check(Vector2.Distance(pen.source.rectTransform.anchoredPosition,pen.restPosition+(selected?Vector2.left*64:Vector2.zero))<.01f,"Wrong selected slide/reset");
  }
 }
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static IEnumerator routine,waiting;static int frame=-1,checks;static readonly List<string> cases=new List<string>();
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
 public static string Prepare()
 {
  var source=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var roots=source.GetRootGameObjects();var clones=new List<GameObject>();
  foreach(string mode in new[]{"Paint","Fill","Drawing"})
  {
   var root=roots.Single(r=>r.name==(mode=="Paint"?"Canvas Alphabet Selection":"Canvas GuideMode Drawing Panel"));
   var clone=UnityEngine.Object.Instantiate(root);clone.name="QA_"+mode;clone.SetActive(false);
   var panel=clone.transform.Find(mode=="Paint"?"DrawingPanel":mode=="Fill"?"FillModePanel":"Mode3Panel");
   foreach(var child in clone.transform.Cast<Transform>().ToArray())if(child!=panel)UnityEngine.Object.DestroyImmediate(child.gameObject);
   panel.gameObject.SetActive(true);
   foreach(var b in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(b is UnityEngine.EventSystems.UIBehaviour)&&!(b is WeDraw.Mode4.AlphabetBoardLayout)&&!(b is SelectedPenGoldenGlider))b.enabled=false;
   foreach(var m in clone.GetComponentsInChildren<DrawingManager>(true))m.soundManager=null;
   foreach(var m in clone.GetComponentsInChildren<ImageFillManager>(true))m.soundManager=null;
   foreach(var m in clone.GetComponentsInChildren<Mode3Manager>(true))m.soundManager=null;
   foreach(var g in panel.GetComponentsInChildren<CanvasGroup>(true)){g.alpha=1;g.blocksRaycasts=true;g.interactable=true;}
   clones.Add(clone);
  }
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
  foreach(var clone in clones)UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(clone,scene);
  EditorSceneManager.CloseScene(source,true);
  var camera=new GameObject("QA Camera",typeof(Camera));camera.transform.position=new Vector3(0,0,-100);
  var light=new GameObject("QA Light",typeof(Light));light.GetComponent<Light>().type=LightType.Directional;
  new GameObject("QA EventSystem",typeof(EventSystem));
  UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
  EditorSceneManager.SaveScene(scene,"Assets/Scripts/UI/Editor/SelectedPenMotionQA.unity");
  return "Isolated scene prepared: gameplay managers disabled, no artwork initialization or player prefs touched";
 }
 public static string Begin()
 {
  if(!EditorApplication.isPlaying)throw new Exception("Enter Play first");
  checks=0;cases.Clear();routine=Checks();EditorApplication.update+=Step;return "Selection/lifecycle Play checks running";
 }
 static void Step()
 {
  if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
  try{if(waiting!=null){if(waiting.MoveNext())return;waiting=null;}if(routine.MoveNext()){waiting=routine.Current as IEnumerator;return;}Finish(null);}catch(Exception e){Finish(e.ToString());}
 }
 static void Finish(string error)
 {
  EditorApplication.update-=Step;Time.timeScale=1;
  foreach(var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())if(r.name.StartsWith("QA_"))r.SetActive(false);
  File.WriteAllText("ArtPreviews/SelectedPen/v1/MotionEvidence/play-report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{success=error==null,checks,cases,error},Newtonsoft.Json.Formatting.Indented));EditorApplication.isPlaying=false;
 }
 static GameObject Root(string mode)=>UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Single(r=>r.name=="QA_"+mode);
 static SelectedPenGoldenGlider.Pen[] Pens(SelectedPenGoldenGlider state)=>(SelectedPenGoldenGlider.Pen[])typeof(SelectedPenGoldenGlider).GetField("pens",F).GetValue(state);
 static void Verify(SelectedPenGoldenGlider state,int expected)
 {
  Check(state.ActivePenIndex==expected,"Wrong active pen: "+state.ActivePenIndex+" expected "+expected);
  var pens=Pens(state);Check(pens.Count(p=>p.effectRoot.activeSelf)==(expected<0?0:1),"Multiple/no FX groups");
  for(int i=0;i<5;i++)
  {
   Check(pens[i].glider.raycastTarget==false && pens[i].halos.All(h=>!h.raycastTarget),"FX intercepts taps");
   Check(pens[i].source.sprite==pens[i].glider.sprite && pens[i].source.preserveAspect && pens[i].glider.preserveAspect,"Sprite/aspect mismatch");
   if(i!=expected)Check(pens[i].glider.material.name=="Glider","Unselected material retained");
  }
  Check(state.IsAnimating==(expected>=0),"Cycle lifecycle incorrect");
 }
 static void Select(SelectedPenGoldenGlider state,int index)
 {
  var paint=state.GetComponentInChildren<DrawingManager>(true);var fill=state.GetComponentInChildren<ImageFillManager>(true);var free=state.GetComponentInChildren<Mode3Manager>(true);
  string[] methods=paint!=null||free!=null?new[]{"SetBrushToSolid","SetBrushToCrayon","SetBrushToMarker","SetBrushToSpray","SetBrushToPencil"}:new[]{"SelectSolid","SelectGlitter","SelectMarker","SelectSpray","SelectPencil"};
  object manager=paint!=null?(object)paint:fill!=null?(object)fill:free;manager.GetType().GetMethod(methods[index]).Invoke(manager,null);
 }
 static void Erase(SelectedPenGoldenGlider state)
 {
  var p=state.GetComponentInChildren<DrawingManager>(true);var f=state.GetComponentInChildren<ImageFillManager>(true);var d=state.GetComponentInChildren<Mode3Manager>(true);
  if(p!=null)p.UseEraser();else if(f!=null)f.SelectEraser();else d.UseEraser();
 }
 static IEnumerator Checks()
 {
  foreach(string mode in new[]{"Paint","Fill","Drawing"})
  {
   var root=Root(mode);root.SetActive(true);var state=root.GetComponentInChildren<SelectedPenGoldenGlider>(true);
   for(int i=0;i<5;i++){Select(state,i);yield return Settle();Verify(state,i);VerifyMotion(state,i);}
   Erase(state);yield return null;yield return null;Verify(state,-1);
   if(mode=="Drawing")state.GetComponentInChildren<Mode3Manager>(true).SetBrushColor(Color.white);
   else if(mode=="Paint")state.GetComponentInChildren<DrawingManager>(true).SetBrushColor(Color.white);
   else state.GetComponentInChildren<ImageFillManager>(true).SelectSolid();
   yield return null;yield return null;Verify(state,mode=="Paint"?4:0);
   for(int i=0;i<30;i++)Select(state,i%5);yield return null;yield return null;Verify(state,4);yield return Settle();VerifyMotion(state,4);
   var material=(Material)typeof(SelectedPenGoldenGlider).GetField("ownedMaterial",F).GetValue(state);
   float before=material.GetFloat("_Clock");Time.timeScale=0;
   float until=Time.realtimeSinceStartup+.25f;while(Time.realtimeSinceStartup<until)yield return null;
   Check(material.GetFloat("_Clock")!=before,"Glider freezes at timeScale0");Time.timeScale=1;
   var allocated=root.GetComponentsInChildren<Transform>(true).Length;until=Time.realtimeSinceStartup+.35f;while(Time.realtimeSinceStartup<until)yield return null;
   Check(root.GetComponentsInChildren<Transform>(true).Length==allocated,"Runtime UI created");
   var old=material;state.enabled=false;yield return null;Verify(state,-1);VerifyMotion(state,-1);Check(old==null,"Owned material leaked on disable");
   state.enabled=true;yield return Settle();Verify(state,4);VerifyMotion(state,4);
   typeof(SelectedPenGoldenGlider).GetField("effectEnabled",F).SetValue(state,false);yield return null;Verify(state,-1);
   typeof(SelectedPenGoldenGlider).GetField("effectEnabled",F).SetValue(state,true);yield return null;Verify(state,4);
   var bridge=root.GetComponentInChildren<ColoringModeBridge>(true);
   if(bridge!=null)
   {
    typeof(ColoringModeBridge).GetProperty("OwnsDrawing").GetSetMethod(true).Invoke(bridge,new object[]{true});
    for(int i=0;i<5;i++){Select(state,i);yield return Settle();Verify(state,i);VerifyMotion(state,i);}
    Erase(state);yield return null;yield return null;Verify(state,-1);
    bridge.SelectColor(Color.white);yield return null;yield return null;Verify(state,4);
    Check(bridge.Surface==null,"QA unexpectedly created artwork");
   }
   cases.Add(mode+":all brushes,eraser/white,rapid30,paused time,stable UI count,disable/re-enable,toggle"+(bridge!=null?",configured bridge":""));
   root.SetActive(false);yield return null;
  }
 }
}
#endif
