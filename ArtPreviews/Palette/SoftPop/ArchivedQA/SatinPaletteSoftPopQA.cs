#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using WeDraw.Coloring;
using DG.Tweening;
public static class SatinPaletteSoftPopQA
{
 const string Dir="ArtPreviews/Palette/SoftPop/";
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
 static int checks,hits,renders,frame=-1;static IEnumerator routine;
 static void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
 static SatinPaletteSelection.Swatch[] Slots(SatinPaletteSelection s)=>(SatinPaletteSelection.Swatch[])typeof(SatinPaletteSelection).GetField("swatches",F).GetValue(s);
 static Transform[] Panels(GameObject[] roots)
 {
  var guide=roots.Single(r=>r.name=="Canvas GuideMode Drawing Panel").transform;
  return new[]{roots.Single(r=>r.name=="Canvas Alphabet Selection").transform.Find("DrawingPanel"),guide.Find("FillModePanel"),guide.Find("Mode3Panel")};
 }
 [InitializeOnLoadMethod] static void Queue()
 {
  EditorApplication.playModeStateChanged-=Mode;EditorApplication.playModeStateChanged+=Mode;
  if(!File.Exists(Dir+"qa-request.txt"))return;
  EditorApplication.delayCall+=()=>
  {
   try
   {
    if(EditorApplication.isPlaying||UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty)throw new Exception("Play/unsaved scene");
    File.Move(Dir+"qa-request.txt",Dir+"qa-started.txt");EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
    if(!File.Exists(Dir+"visual-report.json"))Visual();EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");Prepare();File.WriteAllText(Dir+"play-request.txt","run");EditorApplication.isPlaying=true;
   }
   catch(Exception e){File.WriteAllText(Dir+"qa-failure.txt",e.ToString());}
  };
 }
 static void Visual()
 {
  checks=hits=renders=0;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var roots=scene.GetRootGameObjects();var ev=roots.SelectMany(r=>r.GetComponentsInChildren<EventSystem>(true)).First();
  foreach(var originalPanel in Panels(roots))
  {
   var original=originalPanel.GetComponentInParent<Canvas>().gameObject;var clone=UnityEngine.Object.Instantiate(original);clone.SetActive(false);
   var camGo=new GameObject("SatinPreviewCamera",typeof(Camera));var cam=camGo.GetComponent<Camera>();cam.orthographic=true;cam.transform.position=new Vector3(0,0,-100);cam.nearClipPlane=.1f;cam.farClipPlane=300;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.magenta;
   var canvas=clone.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=10;
   try
   {
    var panel=clone.transform.Find(originalPanel.name);foreach(Transform child in clone.transform)child.gameObject.SetActive(child==panel);
    foreach(var b in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(b is UIBehaviour)&&!(b is WeDraw.Mode4.AlphabetBoardLayout))b.enabled=false;
    foreach(var g in panel.GetComponentsInChildren<CanvasGroup>(true)){g.alpha=1;g.interactable=true;g.blocksRaycasts=true;}clone.SetActive(true);
    var presenter=panel.GetComponent<SatinPaletteSelection>();var slots=Slots(presenter);Check(slots.Length==25,"Missing colours");
    var selected=slots[4].colourSource.color;
    var paint=panel.GetComponentInChildren<DrawingManager>(true);if(paint!=null)paint.brushColor=selected;
    var fill=panel.GetComponentInChildren<ImageFillManager>(true);if(fill!=null)fill.brushColor=selected;
    var drawing=panel.GetComponentInChildren<Mode3Manager>(true);if(drawing!=null)drawing.brushColor=selected;
    presenter.RefreshSelection();Verify(presenter,4);
    var motion=new SerializedObject(panel.GetComponent<PaintScreenAnimationController>());var pieces=motion.FindProperty("palette");
    for(int p=0;p<pieces.arraySize;p++)Check(!slots.Any(s=>s.colourSource.rectTransform==pieces.GetArrayElementAtIndex(p).FindPropertyRelative("rect").objectReferenceValue),"Entrance and selection scale share a transform");
    foreach(var size in new[]{new Vector2Int(2560,1440),new Vector2Int(1280,720),new Vector2Int(2340,1080),new Vector2Int(1920,1440)})
    {
     var rt=new RenderTexture(size.x,size.y,24);cam.targetTexture=rt;cam.pixelRect=new Rect(0,0,size.x,size.y);cam.Render();
     typeof(CanvasScaler).GetMethod("Handle",F).Invoke(clone.GetComponent<CanvasScaler>(),null);Canvas.ForceUpdateCanvases();
     foreach(var l in panel.GetComponentsInChildren<WeDraw.Mode4.AlphabetBoardLayout>(true).Where(l=>l.enabled))l.FitToParent();Canvas.ForceUpdateCanvases();
     foreach(var slot in slots)
     {
      var im=slot.colourSource;Check(im.preserveAspect&&im.sprite.rect.width==im.sprite.rect.height,"Well stretched");
      Check(Mathf.Abs(im.transform.lossyScale.x/im.transform.lossyScale.y-1)<.001f,"Nonuniform well");
      foreach(var deco in slot.selectionRoot.GetComponentsInChildren<Image>(true))Check(!deco.raycastTarget&&deco.preserveAspect,"Decoration blocks input");
      var corners=new Vector3[4];im.rectTransform.GetWorldCorners(corners);
      foreach(var corner in corners){var p=cam.WorldToScreenPoint(corner);Check(p.x>=0&&p.x<=size.x&&p.y>=0&&p.y<=size.y,"Colour clipped "+panel.name+" "+size);}
      var point=RectTransformUtility.WorldToScreenPoint(cam,im.rectTransform.TransformPoint(im.rectTransform.rect.center));var results=new List<RaycastResult>();clone.GetComponent<GraphicRaycaster>().Raycast(new PointerEventData(ev){position=point},results);
      Check(results.Count>0&&results[0].gameObject==slot.button.gameObject,"Blocked colour "+panel.name+" "+slot.button.name+" by "+(results.Count>0?results[0].gameObject.name:"none"));hits++;
      var gloss=slot.button.transform.Find("Gloss");Check(gloss==null||!gloss.gameObject.activeSelf,"Gloss still active");
     }
     cam.Render();var old=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,size.x,size.y),0,0);tex.Apply();File.WriteAllBytes(Dir+originalPanel.name+"-"+size.x+"x"+size.y+".png",tex.EncodeToPNG());RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(tex);cam.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);renders++;
    }
   }
   finally{UnityEngine.Object.DestroyImmediate(clone);UnityEngine.Object.DestroyImmediate(camGo);}
  }
  File.WriteAllText(Dir+"visual-report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{checks,hits,renders},Newtonsoft.Json.Formatting.Indented));
 }
 static void Prepare()
 {
  var source=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var roots=source.GetRootGameObjects();var clones=new List<GameObject>();
  foreach(var p in Panels(roots))
  {
   var clone=UnityEngine.Object.Instantiate(p.GetComponentInParent<Canvas>().gameObject);clone.SetActive(false);clone.name="QA_"+p.name;
   var panel=clone.transform.Find(p.name);foreach(var child in clone.transform.Cast<Transform>().ToArray())if(child!=panel)UnityEngine.Object.DestroyImmediate(child.gameObject);panel.gameObject.SetActive(true);
   foreach(var b in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(b is UIBehaviour)&&!(b is SatinPaletteSelection)&&!(b is ColorButton)&&!(b is ColorButtonFillMode)&&!(b is Mode3ColorButton))b.enabled=false;
   foreach(var m in clone.GetComponentsInChildren<DrawingManager>(true))m.soundManager=null;
   foreach(var m in clone.GetComponentsInChildren<ImageFillManager>(true))m.soundManager=null;
   foreach(var m in clone.GetComponentsInChildren<Mode3Manager>(true))m.soundManager=null;
   foreach(var g in panel.GetComponentsInChildren<CanvasGroup>(true)){g.alpha=1;g.interactable=true;g.blocksRaycasts=true;}
   clones.Add(clone);
  }
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);foreach(var clone in clones)UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(clone,scene);EditorSceneManager.CloseScene(source,true);UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
  new GameObject("QA Camera",typeof(Camera));new GameObject("QA EventSystem",typeof(EventSystem));EditorSceneManager.SaveScene(scene,"Assets/Scripts/UI/Editor/SatinPaletteSoftPopQA.unity");
 }
 static void Mode(PlayModeStateChange state)
 {
  if(state==PlayModeStateChange.EnteredPlayMode&&File.Exists(Dir+"play-request.txt"))
  {File.Move(Dir+"play-request.txt",Dir+"play-started.txt");Application.runInBackground=true;checks=0;routine=Play();EditorApplication.update+=Step;}
  if(state==PlayModeStateChange.EnteredEditMode&&File.Exists(Dir+"play-report.json"))
  {Application.runInBackground=PlayerSettings.runInBackground;EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");}
 }
 static void Step()
 {
  if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
  try{if(routine.MoveNext())return;Finish(null);}catch(Exception e){Finish(e.ToString());}
 }
 static void Finish(string error)
 {
  EditorApplication.update-=Step;Time.timeScale=1;File.WriteAllText(Dir+"play-report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{success=error==null,checks,error},Newtonsoft.Json.Formatting.Indented));EditorApplication.isPlaying=false;
 }
 static void Verify(SatinPaletteSelection presenter,int index)
 {
  DOTween.Complete(presenter);
  var slots=Slots(presenter);Check(presenter.ActiveSwatchIndex==index,"Wrong selection "+presenter.ActiveSwatchIndex+", expected "+index);
  Check(slots.Count(s=>s.selectionRoot.activeSelf)==(index>=0?1:0),"More than one ring/tick");
  for(int i=0;i<slots.Length;i++)
  {
   Check(slots[i].selectionRoot.activeSelf==(i==index),"Wrong decorated slot");
   Check(Vector3.Distance(slots[i].colourSource.rectTransform.localScale,Vector3.Scale(slots[i].restScale,new Vector3(i==index?1.1f:1,i==index?1.1f:1,1)))<.0001f,"Wrong scale or another swatch moved");
  }
 }
 static IEnumerator Play()
 {
  foreach(var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Where(r=>r.name.StartsWith("QA_")))root.SetActive(true);
  yield return null;yield return null;
  foreach(var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Where(r=>r.name.StartsWith("QA_")))
  {
   var presenter=root.GetComponentInChildren<SatinPaletteSelection>(true);var slots=Slots(presenter);
   var paint=root.GetComponentInChildren<DrawingManager>(true);var fill=root.GetComponentInChildren<ImageFillManager>(true);var drawing=root.GetComponentInChildren<Mode3Manager>(true);var bridge=root.GetComponentInChildren<ColoringModeBridge>(true);
   int count=root.GetComponentsInChildren<Transform>(true).Length;
   for(int backend=0;backend<(bridge!=null?2:1);backend++)
   {
    if(bridge!=null)typeof(ColoringModeBridge).GetProperty("OwnsDrawing").SetValue(bridge,backend==1);
    for(int i=0;i<slots.Length;i++)
    {
     var colour=slots[i].colourSource.color;slots[i].button.onClick.Invoke();yield return null;yield return null;
     Verify(presenter,i);Color actual=bridge!=null&&bridge.OwnsDrawing?bridge.SelectedColor:paint!=null?paint.brushColor:fill!=null?fill.brushColor:drawing.brushColor;
     Check(actual==colour,"Original colour callback changed RGB");Check(slots[i].colourSource.color==colour,"Source tint changed");
    }
    if(paint!=null)paint.UseEraser();else if(fill!=null)fill.SelectEraser();else drawing.UseEraser();yield return null;yield return null;Verify(presenter,-1);
    slots[4].button.onClick.Invoke();yield return null;yield return null;
    if(fill!=null && (bridge==null||!bridge.OwnsDrawing))
    {Verify(presenter,-1);Check(fill.currentMarkerType==ImageFillManager.MarkerType.Eraser,"Legacy fill eraser behaviour changed");fill.SelectSolid();slots[4].button.onClick.Invoke();yield return null;yield return null;}
    Verify(presenter,4);
    for(int i=0;i<50;i++)slots[i%25].button.onClick.Invoke();yield return null;yield return null;Verify(presenter,24);
    presenter.enabled=false;Verify(presenter,-1);presenter.enabled=true;yield return null;yield return null;Verify(presenter,24);
    Time.timeScale=0;slots[6].button.onClick.Invoke();yield return null;yield return null;Verify(presenter,6);Time.timeScale=1;
    Check(root.GetComponentsInChildren<Transform>(true).Length==count,"Runtime UI created");
   }
   slots[9].button.onClick.Invoke();presenter.RefreshSelection();
   float started=Time.realtimeSinceStartup;bool sawMotion=false;
   while(Time.realtimeSinceStartup-started<.32f)
   {
    float ratio=slots[9].colourSource.rectTransform.localScale.x/slots[9].restScale.x;
    Check(ratio>=1&&ratio<=1.12f,"Pop too strong");if(ratio>1.001f&&ratio<1.099f)sawMotion=true;
    for(int i=0;i<25;i++)if(i!=9)Check(Vector3.Distance(slots[i].colourSource.rectTransform.localScale,slots[i].restScale)<.0001f,"Unselected swatch moving");
    yield return null;
   }
   Check(sawMotion,"No smooth intermediate pop frames");Verify(presenter,9);
   slots[11].button.onClick.Invoke();yield return null;presenter.RefreshSelection();presenter.enabled=false;Verify(presenter,-1);
   Check(!DOTween.IsTweening(presenter),"Tween leaked on disable");presenter.enabled=true;yield return null;Verify(presenter,11);
   Time.timeScale=0;slots[15].button.onClick.Invoke();yield return null;yield return null;
   started=Time.realtimeSinceStartup;while(Time.realtimeSinceStartup-started<.32f)yield return null;
   Check(Vector3.Distance(slots[15].colourSource.rectTransform.localScale,Vector3.Scale(slots[15].restScale,new Vector3(1.1f,1.1f,1)))<.0001f,"Pop not unscaled");Verify(presenter,15);Time.timeScale=1;
   var opening=presenter.GetComponent<PaintScreenAnimationController>();opening.enabled=true;
   started=Time.realtimeSinceStartup;while(!opening.IsReady && Time.realtimeSinceStartup-started<4f)yield return null;
   Check(opening.IsReady,"Opening never finished");Verify(presenter,15);
   var pieces=new SerializedObject(opening).FindProperty("palette");
   for(int i=0;i<pieces.arraySize;i++)Check(Vector3.Distance(((RectTransform)pieces.GetArrayElementAtIndex(i).FindPropertyRelative("rect").objectReferenceValue).localScale,Vector3.one)<.0001f,"Opening captured selected scale");
   bool closed=false;opening.Close(()=>closed=true);started=Time.realtimeSinceStartup;
   while(!closed && Time.realtimeSinceStartup-started<3f)yield return null;
   Check(closed,"Closing callback not reached");Verify(presenter,15);opening.enabled=false;Verify(presenter,15);
  }
 }
}
#endif

