#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public static class AudioMixerQA
{
    const string Dir="ArtPreviews/AudioMixer/";
    const string Prefix="WeDraw.AudioMixerQA.Isolated";
    static readonly string[] Keys={"Music.Volume","Music.Muted","Music.LastVolume","SFX.Volume","SFX.Muted","SFX.LastVolume"};
    const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Instance;
    static IEnumerator routine;static int checks,frame=-1;
    static void Check(bool ok,string message){checks++;if(!ok)throw new Exception(message);}
    static void Near(float actual,float expected,string message){Check(Mathf.Abs(actual-expected)<.001f,message+": "+actual+" expected "+expected);}
    static float Parameter(GameAudioMixer a,string name){float value;Check(a.Mixer.GetFloat(name,out value),"Missing exposed "+name);return value;}
    static void Verify(GameAudioMixer a,float music,float sfx)
    {Near(Parameter(a,GameAudioMixer.MusicParameter),music,"Music gain");Near(Parameter(a,GameAudioMixer.SfxParameter),sfx,"SFX gain");}

    [InitializeOnLoadMethod] static void Register()
    {EditorApplication.playModeStateChanged-=Mode;EditorApplication.playModeStateChanged+=Mode;}

    public static string Prepare()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.isDirty)throw new Exception("Save existing work/stop Play before isolated QA");
        foreach(string key in Keys)if(PlayerPrefs.HasKey(Prefix+"."+key))throw new Exception("Existing QA preferences; do not overwrite");
        var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(WeDrawAudioMixerSetup.MixerPath);
        var sourceMusic=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<BackgroundSoundManager>(true)).Single().bgAudioSource.clip;
        scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("QA Camera",typeof(Camera),typeof(AudioListener));new GameObject("QA Light",typeof(Light));
        var root=new GameObject("QA Primary");var audio=root.AddComponent<GameAudioMixer>();Configure(audio,mixer);
        var bg=root.AddComponent<BackgroundSoundManager>();bg.enabled=false;
        var legacy=new SerializedObject(bg);legacy.FindProperty("audioMixer").objectReferenceValue=audio;legacy.ApplyModifiedPropertiesWithoutUndo();
        var music=mixer.FindMatchingGroups("BG Music").Single();
        var sources=Enumerable.Range(0,4).Select(i=>{var go=new GameObject("QA Music "+i,typeof(AudioSource));go.transform.SetParent(root.transform);var a=go.GetComponent<AudioSource>();a.outputAudioMixerGroup=music;a.volume=.467f;a.playOnAwake=false;a.loop=true;return a;}).ToArray();
        bg.bgAudioSource=sources[0];bg.drawingModeAudioSource=sources[1];bg.imageFillModeAudioSource=sources[2];bg.paintModeAudioSource=sources[3];sources[0].clip=sourceMusic;
        var slider=new GameObject("QA Existing Music Slider",typeof(RectTransform),typeof(Slider));slider.transform.SetParent(root.transform);bg.volumeSlider=slider.GetComponent<Slider>();bg.volumeSlider.minValue=0;bg.volumeSlider.maxValue=1;bg.volumeSlider.value=1;
        bg.muteButton=new GameObject("QA Muted UI");bg.muteButton.transform.SetParent(root.transform);bg.unmuteButton=new GameObject("QA Unmuted UI");bg.unmuteButton.transform.SetParent(root.transform);
        var fxGo=new GameObject("QA Gameplay Source",typeof(AudioSource));fxGo.transform.SetParent(root.transform);var fx=fxGo.GetComponent<AudioSource>();fx.outputAudioMixerGroup=mixer.FindMatchingGroups("Gameplay SFX").Single();fx.playOnAwake=false;fx.loop=true;fx.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/BrushingSound3.mp3");
        var reload=new GameObject("QA Reload");Configure(reload.AddComponent<GameAudioMixer>(),mixer);reload.SetActive(false);
        EditorSceneManager.SaveScene(scene,"Assets/Scripts/Sounds/Editor/AudioMixerQA.unity");
        PlayerPrefs.SetFloat(Prefix+".Music.Volume",.42f);PlayerPrefs.SetFloat(Prefix+".Music.LastVolume",.42f);PlayerPrefs.SetInt(Prefix+".Music.Muted",1);
        PlayerPrefs.SetFloat(Prefix+".SFX.Volume",.35f);PlayerPrefs.SetFloat(Prefix+".SFX.LastVolume",.35f);PlayerPrefs.SetInt(Prefix+".SFX.Muted",0);
        File.WriteAllText(Dir+"play-request.txt","run");return "Isolated mixer fixture ready; production drawing managers/UI/save data not loaded.";
    }
    static void Configure(GameAudioMixer audio,AudioMixer mixer)
    {var data=new SerializedObject(audio);data.FindProperty("mixer").objectReferenceValue=mixer;data.FindProperty("preferencesPrefix").stringValue=Prefix;data.ApplyModifiedPropertiesWithoutUndo();}
    static void Mode(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.EnteredPlayMode&&File.Exists(Dir+"play-request.txt"))
        {File.Move(Dir+"play-request.txt",Dir+"play-started.txt");Application.runInBackground=true;checks=0;routine=Run();EditorApplication.update+=Step;}
        if(state==PlayModeStateChange.EnteredEditMode&&File.Exists(Dir+"play-report.json"))
        {
            foreach(string key in Keys)PlayerPrefs.DeleteKey(Prefix+"."+key);PlayerPrefs.Save();
            Application.runInBackground=PlayerSettings.runInBackground;EditorSceneManager.OpenScene("Assets/Scenes/SampleScene2.unity");
        }
    }
    static void Step()
    {
        if(!EditorApplication.isPlaying||frame==Time.frameCount)return;frame=Time.frameCount;
        try{if(routine.MoveNext())return;Finish(null);}catch(Exception e){Finish(e.ToString());}
    }
    static void Finish(string error)
    {
        EditorApplication.update-=Step;Time.timeScale=1;
        foreach(var source in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))source.Stop();
        var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(WeDrawAudioMixerSetup.MixerPath);mixer.ClearFloat(GameAudioMixer.MusicParameter);mixer.ClearFloat(GameAudioMixer.SfxParameter);
        File.WriteAllText(Dir+"play-report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{success=error==null,checks,error},Newtonsoft.Json.Formatting.Indented));EditorApplication.isPlaying=false;
    }
    static IEnumerator Run()
    {
        yield return null;yield return null;
        var root=GameObject.Find("QA Primary");var a=root.GetComponent<GameAudioMixer>();var bg=root.GetComponent<BackgroundSoundManager>();var music=new[]{bg.bgAudioSource,bg.drawingModeAudioSource,bg.imageFillModeAudioSource,bg.paintModeAudioSource};var fx=root.GetComponentsInChildren<AudioSource>().Single(s=>s.name=="QA Gameplay Source");
        int count=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length;
        Check(a.IsInitialized&&a.MusicMuted&&!a.SfxMuted,"Saved startup mute not loaded");Near(a.MusicVolume,.42f,"Saved music volume");Near(a.SfxVolume,.35f,"Saved SFX volume");Verify(a,-80,GameAudioMixer.ToDecibels(.35f));
        bg.enabled=true;yield return null;yield return null;
        Check(bg.bgAudioSource.isPlaying,"Existing music start no longer works");Verify(a,-80,GameAudioMixer.ToDecibels(.35f));bg.StopBGSound();
        Check(bg.muteButton.activeSelf&&!bg.unmuteButton.activeSelf,"Legacy mute UI not synced");Near(bg.volumeSlider.value,0,"Muted slider");
        a.SetMusicVolume(.25f);Check(a.MusicMuted,"Changing muted volume unmuted music");Verify(a,-80,GameAudioMixer.ToDecibels(.35f));a.UnmuteMusic();Verify(a,GameAudioMixer.ToDecibels(.25f),GameAudioMixer.ToDecibels(.35f));
        a.MuteSfx();Verify(a,GameAudioMixer.ToDecibels(.25f),-80);fx.Play();yield return null;Check(fx.isPlaying,"Muted gameplay loop did not keep playback state");
        a.SetSfxVolume(.12f);Verify(a,GameAudioMixer.ToDecibels(.25f),-80);Check(fx.isPlaying,"Mixer volume stopped gameplay source");fx.Stop();a.UnmuteSfx();Verify(a,GameAudioMixer.ToDecibels(.25f),GameAudioMixer.ToDecibels(.12f));
        a.SetMusicVolume(0);Verify(a,-80,GameAudioMixer.ToDecibels(.12f));a.UnmuteMusic();Near(a.MusicVolume,.25f,"Restore last nonzero music");
        a.SetSfxVolume(0);a.UnmuteSfx();Near(a.SfxVolume,.12f,"Restore last nonzero SFX");
        a.SetMusicVolume(float.NaN);a.SetMusicVolume(float.PositiveInfinity);Near(a.MusicVolume,.25f,"Invalid music input");a.SetSfxVolume(float.NaN);Near(a.SfxVolume,.12f,"Invalid SFX input");
        a.SetMusicVolume(3);Near(a.MusicVolume,1,"Clamp upper");a.SetMusicVolume(-2);Near(a.MusicVolume,0,"Clamp lower");a.UnmuteMusic();Near(a.MusicVolume,1,"Restore after clamp");
        Near(GameAudioMixer.ToDecibels(.5f),-6.0206f,"Half linear gain conversion");Near(GameAudioMixer.ToDecibels(.001f),-60,"Small volume conversion");Near(GameAudioMixer.ToDecibels(0),-80,"Safe zero");Near(GameAudioMixer.ToDecibels(1),0,"Unity gain");
        bg.SetAllVolumes(.6f);Near(a.MusicVolume,.6f,"Legacy volume API");Near(a.SfxVolume,.12f,"Music API touched SFX");bg.Mute();Verify(a,-80,GameAudioMixer.ToDecibels(.12f));Near(a.MusicVolume,.6f,"Mute erased volume");bg.Unmute();Verify(a,GameAudioMixer.ToDecibels(.6f),GameAudioMixer.ToDecibels(.12f));
        bg.volumeSlider.value=.3f;Near(a.MusicVolume,.3f,"Existing slider callback");Near(a.SfxVolume,.12f,"Music slider touched SFX");bg.Mute();bg.volumeSlider.value=.5f;Check(!a.MusicMuted,"Slider did not unmute Music");Near(a.MusicVolume,.5f,"Slider from mute");
        for(int i=0;i<30;i++){a.SetMusicMuted(i%2==0);a.SetSfxMuted(i%3==0);}a.UnmuteMusic();a.UnmuteSfx();
        foreach(var source in music){Near(source.volume,.467f,"Authored source gain changed");Check(source.outputAudioMixerGroup.name=="BG Music","Music routing lost");}
        Check(fx.outputAudioMixerGroup.name=="Gameplay SFX","Gameplay routing lost");
        Time.timeScale=0;a.SetMusicVolume(.7f);a.MuteMusic();a.SetSfxVolume(.2f);a.UnmuteSfx();Verify(a,-80,GameAudioMixer.ToDecibels(.2f));Time.timeScale=1;a.SaveSettings();
        Near(PlayerPrefs.GetFloat(Prefix+".Music.Volume"),.7f,"Persist music volume");Check(PlayerPrefs.GetInt(Prefix+".Music.Muted")==1,"Persist music mute");Near(PlayerPrefs.GetFloat(Prefix+".SFX.Volume"),.2f,"Persist SFX volume");Check(PlayerPrefs.GetInt(Prefix+".SFX.Muted")==0,"Persist SFX mute");
        root.SetActive(false);var reload=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Single(g=>g.name=="QA Reload");reload.SetActive(true);yield return null;yield return null;
        var b=reload.GetComponent<GameAudioMixer>();Check(b.IsInitialized&&b.MusicMuted&&!b.SfxMuted,"Reload independent mute states");Near(b.MusicVolume,.7f,"Reload music volume");Near(b.SfxVolume,.2f,"Reload SFX volume");Verify(b,-80,GameAudioMixer.ToDecibels(.2f));
        Check(UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length==count,"Runtime UI/source objects created");
    }
}
#endif
