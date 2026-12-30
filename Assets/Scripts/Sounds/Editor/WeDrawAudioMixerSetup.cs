#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>Edit-time creation/routing only; runtime scripts never construct sources or UI.</summary>
public static class WeDrawAudioMixerSetup
{
    public const string MixerPath="Assets/Sounds/Mixers/WeDrawAudio.mixer";
    const BindingFlags Flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;

    [MenuItem("Tools/WeDraw/Configure Music and Gameplay Audio Mixer")]
    public static void Menu() { Debug.Log(Build()); }

    public static string Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying||scene.isDirty||scene.path!="Assets/Scenes/SampleScene2.unity")
            throw new InvalidOperationException("Open clean SampleScene2 in Edit Mode first.");
        var roots=scene.GetRootGameObjects();
        var background=roots.SelectMany(r=>r.GetComponentsInChildren<BackgroundSoundManager>(true)).Single();
        var music=new HashSet<AudioSource>(new[]{background.bgAudioSource,background.paintModeAudioSource,background.imageFillModeAudioSource,background.drawingModeAudioSource});
        if(music.Count!=4 || music.Contains(null))throw new Exception("Expected four assigned music sources");
        var sources=roots.SelectMany(r=>r.GetComponentsInChildren<AudioSource>(true)).ToArray();
        var before=sources.ToDictionary(s=>s,s=>EditorJsonUtility.ToJson(s));
        var changed=new HashSet<ulong>();
        Action<UnityEngine.Object> track=o=>changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId);
        var mixer=CreateMixer();
        var musicGroup=mixer.FindMatchingGroups("BG Music").Single();var sfxGroup=mixer.FindMatchingGroups("Gameplay SFX").Single();
        foreach(var source in sources)
        {
            Undo.RecordObject(source,"Route existing sound through mixer");
            var old=source.outputAudioMixerGroup;source.outputAudioMixerGroup=music.Contains(source)?musicGroup:sfxGroup;
            var target=source.outputAudioMixerGroup;source.outputAudioMixerGroup=old;
            if(EditorJsonUtility.ToJson(source)!=before[source])throw new Exception("Original source settings changed");
            source.outputAudioMixerGroup=target;track(source);EditorUtility.SetDirty(source);
        }
        // Start background playback only after the saved mixer state is applied in Start.
        background.bgAudioSource.playOnAwake=false;
        var controller=background.GetComponent<GameAudioMixer>();
        if(controller==null)controller=Undo.AddComponent<GameAudioMixer>(background.gameObject);
        var settings=new SerializedObject(controller);settings.FindProperty("mixer").objectReferenceValue=mixer;settings.ApplyModifiedProperties();
        var legacy=new SerializedObject(background);legacy.FindProperty("audioMixer").objectReferenceValue=controller;legacy.ApplyModifiedProperties();
        track(background);track(background.gameObject);if(GlobalObjectId.GetGlobalObjectIdSlow(controller).targetObjectId!=0)track(controller);
        // The old Music slider must not attenuate selection SFX a second time.
        int selectionControllers=0;
        foreach(var selection in roots.SelectMany(r=>r.GetComponentsInChildren<ChooseLetterAnimationController>(true)))
        {
            var data=new SerializedObject(selection);var source=(AudioSource)data.FindProperty("selectionAudio").objectReferenceValue;
            if(source==null || source.outputAudioMixerGroup!=sfxGroup)throw new Exception("Selection SFX source is not routed");
            data.FindProperty("masterVolume").objectReferenceValue=null;data.ApplyModifiedProperties();track(selection);selectionControllers++;
        }
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new Exception("Scene not saved");
        Directory.CreateDirectory("ArtPreviews/AudioMixer");
        File.WriteAllText("ArtPreviews/AudioMixer/authoring.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{musicSources=music.Count,sfxSources=sources.Length-music.Count,selectionControllers,allowedOriginalBlocks=changed,sourceVolumesPreserved=true,routes=sources.Select(s=>new{name=s.name,group=s.outputAudioMixerGroup.name,volume=s.volume,clip=s.clip==null?null:s.clip.name,loop=s.loop,playOnAwake=s.playOnAwake})},Newtonsoft.Json.Formatting.Indented));
        return music.Count+" music and "+(sources.Length-music.Count)+" gameplay sources routed; clips/loops/source gains preserved. No Settings UI added.";
    }

    static AudioMixer CreateMixer()
    {
        // Unity's mixer asset authoring API is Editor-only; keep it out of the player assembly.
        var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.Audio.AudioMixerController",true);
        var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
        if(mixer==null)mixer=(AudioMixer)type.GetMethod("CreateMixerControllerAtPath",Flags).Invoke(null,new object[]{MixerPath});
        var groupType=assembly.GetType("UnityEditor.Audio.AudioMixerGroupController",true);
        var master=type.GetProperty("masterGroup",Flags).GetValue(mixer,null);
        var children=groupType.GetProperty("children",Flags);var groups=((Array)children.GetValue(master,null)).Cast<object>().ToList();
        var volumes=new List<object>();
        foreach(string name in new[]{"BG Music","Gameplay SFX"})
        {
            var group=groups.FirstOrDefault(g=>((AudioMixerGroup)g).name==name);
            if(group==null)
            {
                group=AssetDatabase.LoadAllAssetsAtPath(MixerPath).OfType<AudioMixerGroup>().FirstOrDefault(g=>g.name==name);
                if(group==null)group=type.GetMethod("CreateNewGroup",Flags).Invoke(mixer,new object[]{name,false});
                groups.Add(group);
            }
            volumes.Add(group);
        }
        var array=Array.CreateInstance(groupType,groups.Count);for(int i=0;i<groups.Count;i++)array.SetValue(groups[i],i);children.SetValue(master,array,null);
        var views=type.GetProperty("views",Flags);
        if(((Array)views.GetValue(mixer,null)).Length==0)
        {
            var viewType=assembly.GetType("UnityEditor.Audio.MixerGroupView",true);var view=Activator.CreateInstance(viewType);
            var ids=Array.CreateInstance(groupType.GetProperty("groupID",Flags).PropertyType,groups.Count+1);
            ids.SetValue(groupType.GetProperty("groupID",Flags).GetValue(master,null),0);
            for(int i=0;i<groups.Count;i++)ids.SetValue(groupType.GetProperty("groupID",Flags).GetValue(groups[i],null),i+1);
            viewType.GetField("name",Flags).SetValue(view,"All Sounds");viewType.GetField("guids",Flags).SetValue(view,ids);
            var viewArray=Array.CreateInstance(viewType,1);viewArray.SetValue(view,0);views.SetValue(mixer,viewArray,null);
        }
        // Keep faders unique if the setup is applied more than once.
        var currentViews=(Array)views.GetValue(mixer,null);
        for(int i=0;i<currentViews.Length;i++)
        {
            var view=currentViews.GetValue(i);var field=view.GetType().GetField("guids",Flags);var oldIds=(Array)field.GetValue(view);
            var unique=oldIds.Cast<object>().Distinct().ToArray();var ids=Array.CreateInstance(oldIds.GetType().GetElementType(),unique.Length);
            for(int j=0;j<unique.Length;j++)ids.SetValue(unique[j],j);field.SetValue(view,ids);currentViews.SetValue(view,i);
        }
        views.SetValue(mixer,currentViews,null);
        var parameterType=assembly.GetType("UnityEditor.Audio.ExposedAudioParameter",true);var parameters=Array.CreateInstance(parameterType,2);
        for(int i=0;i<2;i++)
        {
            var parameter=Activator.CreateInstance(parameterType);parameterType.GetField("guid",Flags).SetValue(parameter,groupType.GetMethod("GetGUIDForVolume",Flags).Invoke(volumes[i],null));
            parameterType.GetField("name",Flags).SetValue(parameter,i==0?GameAudioMixer.MusicParameter:GameAudioMixer.SfxParameter);parameters.SetValue(parameter,i);
            var groupId=groupType.GetProperty("groupID",Flags).GetValue(volumes[i],null);
            if(!(bool)type.GetMethod("CurrentViewContainsGroup",Flags).Invoke(mixer,new[]{groupId}))
                type.GetMethod("AddGroupToCurrentView",Flags).Invoke(mixer,new[]{volumes[i]});
        }
        type.GetProperty("exposedParameters",Flags).SetValue(mixer,parameters,null);
        EditorUtility.SetDirty((UnityEngine.Object)master);
        foreach(var group in groups)EditorUtility.SetDirty((UnityEngine.Object)group);
        EditorUtility.SetDirty(mixer);AssetDatabase.SaveAssets();
        if(mixer.FindMatchingGroups("BG Music").Length!=1||mixer.FindMatchingGroups("Gameplay SFX").Length!=1)throw new Exception("Mixer groups missing");
        return mixer;
    }
}
#endif
