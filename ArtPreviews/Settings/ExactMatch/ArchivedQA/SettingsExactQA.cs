#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class SettingsExactQA
{
    const string Dir="ArtPreviews/Settings/ExactMatch/";
    const string Prefix="WeDraw.SettingsExact.QA";
    static readonly string[] Prefs={"Music.Volume","Music.Muted","Music.LastVolume","SFX.Volume","SFX.Muted","SFX.LastVolume"};
    const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
    static int checks,hits,renders,frame=-1;static IEnumerator routine;
    static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
    static void Near(float a,float b,string why){Check(Mathf.Abs(a-b)<.002f,why+" "+a+" expected "+b);}
    static RectTransform Panel(GameObject[] roots)=>roots.SelectMany(r=>r.GetComponentsInChildren<RectTransform>(true)).Single(t=>t.name=="SettingOpenPanel");
    static SettingsPanelView.AudioRow Row(SettingsPanelView view,string name)=>(SettingsPanelView.AudioRow)typeof(SettingsPanelView).GetField(name,F).GetValue(view);

    public static string Visual(bool reverse=false)
    {
        checks=hits=renders=0;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var source=Panel(scene.GetRootGameObjects());
        var original=source.parent.GetComponentInParent<Canvas>().gameObject;
        var clone=UnityEngine.Object.Instantiate(original);clone.SetActive(false);
        var panel=Panel(new[]{clone});
        foreach(Transform child in clone.transform)child.gameObject.SetActive(child==panel);
        foreach(var script in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(script is UIBehaviour))script.enabled=false;
        panel.gameObject.SetActive(true);
        var fixture=new GameObject("Settings Visual State",typeof(GameAudioMixer));var state=fixture.GetComponent<GameAudioMixer>();var settings=new SerializedObject(state);settings.FindProperty("musicMuted").boolValue=reverse;settings.FindProperty("sfxMuted").boolValue=!reverse;settings.ApplyModifiedPropertiesWithoutUndo();
        var view=panel.GetComponent<SettingsPanelView>();typeof(SettingsPanelView).GetField("audioMixer",F).SetValue(view,state);view.Refresh();
        var camGo=new GameObject("Settings Preview Camera",typeof(Camera));var camera=camGo.GetComponent<Camera>();camera.orthographic=true;camera.transform.position=new Vector3(0,0,-100);camera.nearClipPlane=.1f;camera.farClipPlane=300;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.magenta;
        var canvas=clone.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=10;panel.GetComponent<Canvas>().worldCamera=camera;
        var eventGo=new GameObject("Settings Preview Events",typeof(EventSystem));var events=eventGo.GetComponent<EventSystem>();
        var content=(RectTransform)panel.Find("PremiumContent");var reference=new Dictionary<string,Vector2>();
        try
        {
            clone.SetActive(true);
            foreach(var size in new[]{new Vector2Int(1672,941),new Vector2Int(2560,1440),new Vector2Int(1280,720),new Vector2Int(2340,1080),new Vector2Int(1920,1440),new Vector2Int(2560,1600),new Vector2Int(1080,1920)}.Take(reverse?1:7))
            {
                var rt=new RenderTexture(size.x,size.y,24);camera.targetTexture=rt;camera.pixelRect=new Rect(0,0,size.x,size.y);camera.Render();
                typeof(CanvasScaler).GetMethod("Handle",F).Invoke(clone.GetComponent<CanvasScaler>(),null);
                Canvas.ForceUpdateCanvases();foreach(var fitter in panel.GetComponentsInChildren<AspectRatioFitter>(true)){fitter.SetLayoutHorizontal();fitter.SetLayoutVertical();}LayoutRebuilder.ForceRebuildLayoutImmediate(panel);Canvas.ForceUpdateCanvases();
                Near(content.rect.width/content.rect.height,16f/9f,"Content aspect");
                Check(!panel.Find("LegacySettingsContent").gameObject.activeSelf,"Old UI visible");
                foreach(var image in content.GetComponentsInChildren<Image>(true))
                {
                    Check(image.preserveAspect&&image.type==Image.Type.Simple,"Sprite stretch mode");
                    Near(image.transform.lossyScale.x/image.transform.lossyScale.y,1,"Nonuniform sprite scale");
                    using(var mesh=new VertexHelper())
                    {
                        typeof(Image).GetMethod("OnPopulateMesh",F,null,new[]{typeof(VertexHelper)},null).Invoke(image,new object[]{mesh});
                        Check(mesh.currentVertCount==4,"Unexpected sprite mesh");float minX=float.MaxValue,minY=float.MaxValue,maxX=float.MinValue,maxY=float.MinValue;
                        for(int i=0;i<4;i++){var v=new UIVertex();mesh.PopulateUIVertex(ref v,i);minX=Mathf.Min(minX,v.position.x);maxX=Mathf.Max(maxX,v.position.x);minY=Mathf.Min(minY,v.position.y);maxY=Mathf.Max(maxY,v.position.y);var point=camera.WorldToScreenPoint(image.transform.TransformPoint(v.position));Check(point.x>=-.5f&&point.x<=size.x+.5f&&point.y>=-.5f&&point.y<=size.y+.5f,"Clipped UI sprite: "+image.name+" "+size);}
                        Near((maxX-minX)/(maxY-minY),image.sprite.rect.width/image.sprite.rect.height,"Sprite aspect changed");
                    }
                    var local=content.InverseTransformPoint(image.rectTransform.TransformPoint(image.rectTransform.rect.center));var normalized=new Vector2((local.x-content.rect.xMin)/content.rect.width,(local.y-content.rect.yMin)/content.rect.height);var key=AnimationUtility.CalculateTransformPath(image.transform,content);
                    if(!reference.ContainsKey(key))reference.Add(key,normalized);else Check(Vector2.Distance(reference[key],normalized)<.0001f,"Anchored position drift: "+key);
                }
                foreach(var text in content.GetComponentsInChildren<TMP_Text>(true).Where(t=>t.gameObject.activeInHierarchy))
                {
                    text.ForceMeshUpdate(true,true);Check(text.textInfo.characterCount==text.text.Length,"Text glyph missing");
                    Check(text.textBounds.size.x<=text.rectTransform.rect.width+2&&text.textBounds.size.y<=text.rectTransform.rect.height+2,"Text exceeds rect: "+text.name+" "+text.text+" bounds="+text.textBounds.size+" rect="+text.rectTransform.rect+" font="+text.fontSize+" size="+size);
                }
                foreach(var button in content.GetComponentsInChildren<Button>(true))
                {
                    var rect=(RectTransform)button.transform;var point=RectTransformUtility.WorldToScreenPoint(camera,rect.TransformPoint(rect.rect.center));var result=new List<RaycastResult>();panel.GetComponent<GraphicRaycaster>().Raycast(new PointerEventData(events){position=point},result);
                    Check(result.Count>0&&result[0].gameObject==button.gameObject,"Button blocked: "+button.name+" by "+(result.Count==0?"none":result[0].gameObject.name));hits++;
                }
                camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var texture=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,size.x,size.y),0,0);texture.Apply();File.WriteAllBytes(Dir+"Settings-"+size.x+"x"+size.y+(reverse?"-Reverse":"")+".png",texture.EncodeToPNG());RenderTexture.active=previous;UnityEngine.Object.DestroyImmediate(texture);camera.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);renders++;
            }
            File.WriteAllText(Dir+(reverse?"reverse-visual-report.json":"visual-report.json"),Newtonsoft.Json.JsonConvert.SerializeObject(new{checks,hits,renders,referencePositions=reference.Select(p=>new{name=p.Key,x=p.Value.x,y=p.Value.y})},Newtonsoft.Json.Formatting.Indented));return checks+" visual checks / "+hits+" hit checks / "+renders+" native renders passed";
        }
        finally{UnityEngine.Object.DestroyImmediate(clone);UnityEngine.Object.DestroyImmediate(camGo);UnityEngine.Object.DestroyImmediate(eventGo);UnityEngine.Object.DestroyImmediate(fixture);}
    }

    [InitializeOnLoadMethod] static void Register(){EditorApplication.playModeStateChanged-=Mode;EditorApplication.playModeStateChanged+=Mode;}
    public static string Prepare()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(EditorApplication.isPlaying||scene.isDirty)throw new Exception("Play/unsaved scene");
        foreach(string key in Prefs)if(PlayerPrefs.HasKey(Prefix+"."+key))throw new Exception("Existing QA preferences");
        var panel=Panel(scene.GetRootGameObjects());var clone=UnityEngine.Object.Instantiate(panel.parent.GetComponentInParent<Canvas>().gameObject);clone.SetActive(false);clone.name="QA Settings Canvas";var p=Panel(new[]{clone});
        foreach(var child in clone.transform.Cast<Transform>().ToArray())if(child!=p)UnityEngine.Object.DestroyImmediate(child.gameObject);
        foreach(var script in clone.GetComponentsInChildren<MonoBehaviour>(true))if(!(script is UIBehaviour)&&!(script is SettingsPanelView))script.enabled=false;
        var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(WeDrawAudioMixerSetup.MixerPath);
        var qa=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(clone,qa);EditorSceneManager.CloseScene(scene,true);UnityEngine.SceneManagement.SceneManager.SetActiveScene(qa);
        var backend=new GameObject("QA Settings Audio",typeof(GameAudioMixer)).GetComponent<GameAudioMixer>();var data=new SerializedObject(backend);data.FindProperty("mixer").objectReferenceValue=mixer;data.FindProperty("preferencesPrefix").stringValue=Prefix;data.ApplyModifiedPropertiesWithoutUndo();
        data=new SerializedObject(p.GetComponent<SettingsPanelView>());data.FindProperty("audioMixer").objectReferenceValue=backend;data.ApplyModifiedPropertiesWithoutUndo();
        new GameObject("QA Camera",typeof(Camera),typeof(AudioListener));new GameObject("QA Light",typeof(Light));new GameObject("QA Events",typeof(EventSystem));
        EditorSceneManager.SaveScene(qa,"Assets/Scripts/UI/Editor/SettingsExactQA.unity");
        PlayerPrefs.SetFloat(Prefix+".Music.Volume",.7f);PlayerPrefs.SetFloat(Prefix+".SFX.Volume",.6f);PlayerPrefs.SetInt(Prefix+".Music.Muted",0);PlayerPrefs.SetInt(Prefix+".SFX.Muted",1);File.WriteAllText(Dir+"play-request.txt","run");return "Isolated Settings mixer/UI fixture prepared";
    }
    static void Mode(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode&&File.Exists(Dir+"play-request.txt")){File.Move(Dir+"play-request.txt",Dir+"play-started.txt");Application.runInBackground=true;checks=0;routine=Run();EditorApplication.update+=Step;}
        if(state==PlayModeStateChange.EnteredEditMode&&File.Exists(Dir+"play-report.json")){foreach(var key in Prefs)PlayerPrefs.DeleteKey(Prefix+"."+key);PlayerPrefs.Save();Application.runInBackground=PlayerSettings.runInBackground;EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");}
    }
    static void Step(){if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;try{if(routine.MoveNext())return;Finish(null);}catch(Exception e){Finish(e.ToString());}}
    static void Finish(string error){EditorApplication.update-=Step;Time.timeScale=1;var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(WeDrawAudioMixerSetup.MixerPath);mixer.ClearFloat(GameAudioMixer.MusicParameter);mixer.ClearFloat(GameAudioMixer.SfxParameter);File.WriteAllText(Dir+"play-report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{success=error==null,checks,error},Newtonsoft.Json.Formatting.Indented));EditorApplication.isPlaying=false;}
    static int Subscribers(GameAudioMixer a){var d=(Delegate)typeof(GameAudioMixer).GetField("SettingsChanged",F).GetValue(a);return d==null?0:d.GetInvocationList().Length;}
    static void State(SettingsPanelView view,GameAudioMixer backend)
    {
        foreach(string name in new[]{"music","sound"})
        {
            var row=Row(view,name);bool enabled=name=="music"?!backend.MusicSilent:!backend.SfxSilent;
            Check(row.stateLabel.text==(enabled?"ON":"OFF"),"Wrong state label");var sprite=(Sprite)typeof(SettingsPanelView).GetField(enabled?"buttonOn":"buttonOff",F).GetValue(view);Check(row.background.sprite==sprite,"Wrong button colour");sprite=(Sprite)typeof(SettingsPanelView).GetField(enabled?"speakerOn":"speakerOff",F).GetValue(view);Check(row.speaker.sprite==sprite,"Wrong speaker state");
            Check(row.background.material==(Material)typeof(SettingsPanelView).GetField(enabled?"buttonOnMaterial":"buttonOffMaterial",F).GetValue(view),"Wrong exact-art UV material");
        }
    }
    static IEnumerator Run()
    {
        yield return null;yield return null;
        var roots=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();var clone=roots.Single(g=>g.name=="QA Settings Canvas");clone.SetActive(true);var panel=Panel(new[]{clone});panel.gameObject.SetActive(true);yield return null;yield return null;
        var view=panel.GetComponent<SettingsPanelView>();var backend=roots.Single(g=>g.name=="QA Settings Audio").GetComponent<GameAudioMixer>();Check(backend.IsInitialized,"Mixer startup");State(view,backend);Check(Subscribers(backend)==1,"Duplicate/missing subscription");
        ScreenCapture.CaptureScreenshot(Dir+"GameView-ApprovedStates.png");yield return null;yield return null;
        int count=roots.Sum(r=>r.GetComponentsInChildren<Transform>(true).Length);var music=Row(view,"music");var sound=Row(view,"sound");var musicPosition=music.button.transform.localPosition;var soundPosition=sound.button.transform.localPosition;
        for(int i=0;i<24;i++)
        {
            bool previousSound=backend.SfxMuted;music.button.onClick.Invoke();Check(backend.SfxMuted==previousSound,"Music control changed Sound");State(view,backend);
            bool previousMusic=backend.MusicMuted;sound.button.onClick.Invoke();Check(backend.MusicMuted==previousMusic,"Sound control changed Music");State(view,backend);
            Check(music.button.transform.localPosition==musicPosition&&sound.button.transform.localPosition==soundPosition,"Toggling moved UI");
        }
        backend.SetMusicVolume(0);State(view,backend);music.button.onClick.Invoke();Check(!backend.MusicSilent&&backend.MusicVolume>0,"Unmute zero music");State(view,backend);
        backend.SetSfxVolume(0);State(view,backend);sound.button.onClick.Invoke();Check(!backend.SfxSilent&&backend.SfxVolume>0,"Unmute zero Sound");State(view,backend);
        for(int i=0;i<6;i++){panel.gameObject.SetActive(false);Check(Subscribers(backend)==0,"Subscription retained after close");backend.SetMusicMuted(i%2==0);backend.SetSfxMuted(i%2!=0);panel.gameObject.SetActive(true);Check(Subscribers(backend)==1,"Reopen duplicated subscriptions");State(view,backend);}
        Time.timeScale=0;music.button.onClick.Invoke();sound.button.onClick.Invoke();State(view,backend);Time.timeScale=1;
        var close=panel.Find("PremiumContent/Close").GetComponent<Button>();close.onClick.Invoke();Check(!panel.gameObject.activeSelf,"Original close callback failed");Check(Subscribers(backend)==0,"Close did not unsubscribe");
        Check(PlayerPrefs.GetInt(Prefix+".Music.Muted")== (backend.MusicMuted?1:0),"Music preference not saved");Check(PlayerPrefs.GetInt(Prefix+".SFX.Muted")== (backend.SfxMuted?1:0),"Sound preference not saved");
        Check(roots.Sum(r=>r.GetComponentsInChildren<Transform>(true).Length)==count,"Runtime UI objects created");Check(!panel.Find("LegacySettingsContent").gameObject.activeSelf,"Legacy UI reactivated");
    }
}
#endif

