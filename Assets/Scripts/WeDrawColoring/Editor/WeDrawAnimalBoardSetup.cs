#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Coloring;

// Approved art only. New save IDs retain incompatible legacy saves unchanged.
public static class WeDrawAnimalBoardSetup
{
    const string Folder = "Assets/WeDrawColoring/AnimalsV1";
    const string ScenePath = "Assets/Scenes/SampleScene2.unity";
    static readonly string[] Ids = {"cat","deer","dog","elephant","giraffe","lion","monkey","rabbit","sheep","tiger"};
    const int W = 768, H = 591;

    public static void RunBatch()
    {
        try
        {
            EditorSceneManager.OpenScene(ScenePath);
            Build();
            Debug.Log("ANIMALS_V1_AUTHORING_SUCCESS");
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }

    [MenuItem("Tools/WeDraw/Configure Approved Animals V1")]
    public static void Build()
    {
        Require(!EditorApplication.isPlaying, "Stop Play mode first.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Require(scene.path == ScenePath && !scene.isDirty, "Open clean SampleScene2 before authoring.");
        var roots = scene.GetRootGameObjects();
        var bridges = roots.SelectMany(r=>r.GetComponentsInChildren<ColoringModeBridge>(true)).ToArray();
        Require(bridges.Length==2 && bridges.All(b=>b.pictures.Length==30 || b.pictures.Length==40), "Unexpected bridges");
        var buttons=roots.SelectMany(r=>r.GetComponentsInChildren<Button>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var proxies=roots.SelectMany(r=>r.GetComponentsInChildren<PictureSelectionButtonMotion>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var raws=roots.SelectMany(r=>r.GetComponentsInChildren<RawImage>(true)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        var firstThirty=bridges.SelectMany(b=>b.pictures.Take(30)).ToDictionary(x=>x,x=>EditorJsonUtility.ToJson(x));
        Directory.CreateDirectory(Folder+"/Sources");Directory.CreateDirectory(Folder+"/BoardsV1");
        var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/WeDrawColoring/FillRipple.mat");
        var ink=AssetDatabase.LoadAssetAtPath<Material>("Assets/WeDrawColoring/FruitsV2/ApprovedInk.mat");
        Require(material!=null && ink!=null,"Missing shared materials");
        var data=new ColoringPicture[10];var audit=new List<object>();
        for(int i=0;i<10;i++)
        {
            string id=Ids[i],stem=(i+31).ToString("00")+"-"+id,source=Folder+"/Sources/"+stem+".png";
            string approved="ArtPreviews/Animals/v1/"+stem+".png";
            if(!File.Exists(source))File.Copy(approved,source);
            Require(File.ReadAllBytes(source).SequenceEqual(File.ReadAllBytes(approved)),"Source differs from approved "+id);
            AssetDatabase.ImportAsset(source,ImportAssetOptions.ForceSynchronousImport);
            var imp=(TextureImporter)AssetImporter.GetAtPath(source);
            imp.textureType=TextureImporterType.Sprite;imp.spriteImportMode=SpriteImportMode.Single;
            imp.isReadable=true;imp.mipmapEnabled=false;imp.maxTextureSize=2048;imp.spritePixelsPerUnit=100;
            imp.textureCompression=TextureImporterCompression.Uncompressed;imp.npotScale=TextureImporterNPOTScale.None;
            imp.alphaIsTransparency=true;imp.wrapMode=TextureWrapMode.Clamp;imp.SaveAndReimport();
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(source);
            string path=Folder+"/BoardsV1/"+id+".asset";
            data[i]=AssetDatabase.LoadAssetAtPath<ColoringPicture>(path);
            if(data[i]==null){data[i]=Bake(id,sprite,material);AssetDatabase.CreateAsset(data[i],path);}
            Require(data[i].originalSprite==sprite && data[i].Cells.All(c=>c.Length>0),"Invalid "+id);
            TestSurface(data[i]);
            audit.Add(new{id,regions=data[i].Cells.Length,completion=data[i].CompletionRegionCount,areas=data[i].Cells.Select(c=>c.Length).ToArray()});
            imp.isReadable=false;imp.SaveAndReimport();
        }
        foreach(var bridge in bridges)
        {
            var list=bridge.pictures.ToList();while(list.Count<40)list.Add(null);
            var first=bridge.pictures[0];Require(first.paintBounds!=null,"Missing paper");
            for(int i=0;i<10;i++)
            {
                var target=bridge.drawingContainer.GetChild(i+30);
                string[] names={"Cat","Deer","Dog","Elephant","graph","Lion","Monkey","Rabbit","Sheep","Tiger"};
                Require(target.name==names[i],"Unexpected animal order: "+target.name);
                target.localScale=Vector3.one; // Remove legacy per-picture magnification before shared paper alignment.
                var input=target.GetComponent<ColoringPictureInput>();if(input==null)input=target.gameObject.AddComponent<ColoringPictureInput>();
                input.owner=bridge;input.picture=data[i];input.paintBounds=first.paintBounds;
                input.ink=target.GetComponentsInChildren<RawImage>(true).Single();
                input.originalOutline=target.GetComponentsInChildren<Image>(true).Single(x=>x.GetComponent<Mask>()==null);
                input.originalOutline.sprite=data[i].originalSprite;input.originalOutline.material=ink;input.originalOutline.preserveAspect=true;
                var rt=input.originalOutline.rectTransform;rt.anchorMin=rt.anchorMax=rt.pivot=new Vector2(.5f,.5f);
                rt.localScale=Vector3.one;rt.localRotation=Quaternion.identity;
                var art=ColoringBoardMesh.DisplayArtwork(data[i].artworkUv,first.paintBounds.rect.size,W/(float)H);
                rt.position=first.paintBounds.TransformPoint(first.paintBounds.rect.center);rt.sizeDelta=Vector2.Scale(first.paintBounds.rect.size,art.size);
                var mesh=input.ink.GetComponent<ColoringBoardMesh>();if(mesh==null)mesh=input.ink.gameObject.AddComponent<ColoringBoardMesh>();
                mesh.artworkUv=data[i].artworkUv;mesh.enabled=false;input.boardMesh=mesh;list[i+30]=input;
                EditorUtility.SetDirty(input);EditorUtility.SetDirty(mesh);EditorUtility.SetDirty(input.originalOutline);
            }
            bridge.pictures=list.ToArray();EditorUtility.SetDirty(bridge);
        }
        var guide=roots.Single(r=>r.name=="Canvas GuideMode Drawing Panel").transform;
        int thumbs=0;
        foreach(var pair in new[]{new[]{"DrawingModeFruitsPanel","OnDrawingButtonClicked"},new[]{"ImageFillModeMainPanel","OnFillButtonClicked"},new[]{"Mode3FruitsPanel","OnMode3ButtonClicked"}})
        {
            int count=0;
            foreach(var button in guide.Find(pair[0]).GetComponentsInChildren<Button>(true))
            {
                var proxy=button.GetComponent<PictureSelectionButtonMotion>();
                var calls=new SerializedObject(proxy!=null?(UnityEngine.Object)proxy:button).FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
                for(int c=0;c<calls.arraySize;c++)
                {
                    var call=calls.GetArrayElementAtIndex(c);if(call.FindPropertyRelative("m_MethodName").stringValue!=pair[1])continue;
                    int index=call.FindPropertyRelative("m_Arguments.m_IntArgument").intValue-31;if(index<0||index>=10)continue;
                    var images=button.GetComponentsInChildren<Image>(true);var paper=images.Single(im=>im.name=="WhitePaper");
                    var icon=images.Single(im=>im.gameObject!=button.gameObject && im!=paper);
                    icon.sprite=data[index].originalSprite;icon.preserveAspect=true;EditorUtility.SetDirty(icon);count++;
                }
            }
            Require(count==10,"Expected10 thumbnails in "+pair[0]+", found "+count);thumbs+=count;
        }
        var targets=guide.Find("Mode3Panel/ReferenceContent/BoardReference/Drawings").GetComponentsInChildren<Mode3DrawingTarget>(true);
        Require(targets.Length==40,"Expected40 Mode3 targets");
        for(int i=0;i<10;i++)
        {
            var target=targets[i+30];Require(target.name==bridges[0].pictures[i+30].name,"Mode3 order mismatch");
            var preview=target.GetComponentsInChildren<Image>(true).Single(im=>im.GetComponent<Mask>()==null);
            preview.sprite=data[i].originalSprite;preview.preserveAspect=true;EditorUtility.SetDirty(preview);
        }
        foreach(var e in buttons)Require(EditorJsonUtility.ToJson(e.Key)==e.Value,"Button changed: "+e.Key.name);
        foreach(var e in proxies)Require(EditorJsonUtility.ToJson(e.Key)==e.Value,"Proxy changed: "+e.Key.name);
        foreach(var e in raws)Require(EditorJsonUtility.ToJson(e.Key)==e.Value,"RawImage changed: "+e.Key.name);
        foreach(var e in firstThirty)Require(EditorJsonUtility.ToJson(e.Key)==e.Value,"Existing input changed: "+e.Key.name);
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);Require(EditorSceneManager.SaveScene(scene),"Save failed");
        Directory.CreateDirectory("Temp/Animals");
        File.WriteAllText("Temp/Animals/report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{pictures=audit,thumbnails=thumbs,buttonsUnchanged=buttons.Count,proxiesUnchanged=proxies.Count,rawImagesUnchanged=raws.Count,firstThirtyInputsUnchanged=firstThirty.Count,checks="Every region: Paint/Fill, isolation, Undo/Redo, eraser; all brushes; source byte identity"},Newtonsoft.Json.Formatting.Indented));
    }

    static ColoringPicture Bake(string id, Sprite sprite, Material material)
    {
        var result = ScriptableObject.CreateInstance<ColoringPicture>();
        result.saveId = "animal-board-v1-" + id; result.originalSprite = sprite; result.previousArtwork = null;
        result.fillMaterial = material; result.backgroundRegion = 1;
        var paper = new Vector2(W,H); float aspect = sprite.rect.width / sprite.rect.height;
        var limit = Vector2.Scale(paper,new Vector2(.88f,.92f));
        var art = limit.x/limit.y > aspect ? new Vector2(limit.y*aspect,limit.y) : new Vector2(limit.x,limit.x/aspect);
        result.artworkUv = new Rect((Vector2.one-art/paper)*.5f,art/paper);
        var labels = new int[W*H]; var lines = new bool[labels.Length];
        for (int y=0;y<H;y++) for(int x=0;x<W;x++)
        {
            int at=y*W+x; var uv=new Vector2((x+.5f)/W,(y+.5f)/H);
            if (!result.artworkUv.Contains(uv)) continue;
            var local=(uv-result.artworkUv.position)/result.artworkUv.size;
            Color c=sprite.texture.GetPixelBilinear(local.x,local.y);
            lines[at]=c.a*(1-(.2126f*c.r+.7152f*c.g+.0722f*c.b))>.45f;
            if(lines[at]) labels[at]=-1;
        }
        var queue=new int[labels.Length]; var parts=new List<int[]>();
        // All paper edges belong to one optional background region.
        for(int at=0;at<labels.Length;at++)
        {
            if(labels[at]!=0)continue;
            int label=parts.Count+1,head=0,tail=1; queue[0]=at; labels[at]=label;
            while(head<tail)
            {
                int p=queue[head++],x=p%W,y=p/W;
                if(x>0) Visit(p-1,label,labels,queue,ref tail);
                if(x<W-1) Visit(p+1,label,labels,queue,ref tail);
                if(y>0) Visit(p-W,label,labels,queue,ref tail);
                if(y<H-1) Visit(p+W,label,labels,queue,ref tail);
            }
            var cells=new int[tail]; Array.Copy(queue,cells,tail);parts.Add(cells);
        }
        Require(parts.Count>1 && labels[0]==1 && labels[W*H-1]==1, id+": missing enclosed silhouette");
        result.completionRegions=parts.Select((p,i)=>new{p,i}).Where(a=>a.i>0&&a.p.Length>=120).Select(a=>a.i+1).ToArray();
        Require(result.completionRegions.Length>0,id+": missing main regions");
        var expanded=(int[])labels.Clone();
        for(int y=0;y<H;y++)for(int x=0;x<W;x++)
        {
            int at=y*W+x;if(!lines[at])continue;int best=10,label=0;
            for(int yy=Mathf.Max(0,y-3);yy<=Mathf.Min(H-1,y+3);yy++)
            for(int xx=Mathf.Max(0,x-3);xx<=Mathf.Min(W-1,x+3);xx++)
            {int near=labels[yy*W+xx],d=(xx-x)*(xx-x)+(yy-y)*(yy-y);if(near>0&&d<best){best=d;label=near;}}
            expanded[at]=label;
        }
        var pixels=expanded.Select(n=>new Color32((byte)(Mathf.Max(n,0)&255),(byte)(Mathf.Max(n,0)>>8),0,255)).ToArray();
        string path=Folder+"/BoardsV1/"+id+"_Regions.png";
        var texture=new Texture2D(W,H,TextureFormat.RGBA32,false,true);texture.SetPixels32(pixels);texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Default;
        importer.isReadable=true;importer.sRGBTexture=false;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;
        importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Point;importer.wrapMode=TextureWrapMode.Clamp;
        importer.SaveAndReimport();result.regions=AssetDatabase.LoadAssetAtPath<Texture2D>(path);return result;
    }

    static void Visit(int at,int label,int[] labels,int[] queue,ref int tail)
    {if(labels[at]!=0)return;labels[at]=label;queue[tail++]=at;}

    static Vector2 Center(ColoringPicture data,int label)
    {
        int[] cells=data.Cells[label-1]; int at=cells[cells.Length/2];
        return new Vector2((at%data.Width+.5f)/data.Width,(at/data.Width+.5f)/data.Height);
    }

    static void TestSurface(ColoringPicture data)
    {
        // Ephemeral ID and no previousArtwork: test never loads/writes real player drawings.
        var copy=UnityEngine.Object.Instantiate(data);copy.saveId="qa-"+Guid.NewGuid().ToString("N");copy.previousArtwork=null;
        var dirty=typeof(ColoringSurface).GetField("dirtySave",BindingFlags.NonPublic|BindingFlags.Instance);
        var state=typeof(ColoringSurface).GetField("pixels",BindingFlags.NonPublic|BindingFlags.Instance);
        foreach(bool fill in new[]{false,true})
        {
            var surface=new ColoringSurface(copy,fill);
            try
            {
                surface.SetDisplaySize(new Vector2(W,H));surface.SetRadius(.01f);surface.SetColor(Color.red);
                for(int label=1;label<=copy.Cells.Length;label++)
                {
                    var uv=Center(copy,label);
                    if(fill) Require(surface.Fill(uv),"Fill rejected "+data.name+" region"+label);
                    else {Require(surface.BeginStroke(uv),"Paint rejected region"+label);surface.ContinueStroke(uv);surface.EndStroke();}
                    surface.Upload();var pixels=(Color32[])state.GetValue(surface);
                    Require(pixels.Any(c=>c.a>0),"No pixels painted");
                    for(int p=0;p<pixels.Length;p++) if(pixels[p].a>0) Require(copy.LabelAt(p)==label,"Region leak");
                    surface.Undo();Require(((Color32[])state.GetValue(surface)).All(c=>c.a==0),"Undo failed");
                    surface.Redo();Require(((Color32[])state.GetValue(surface)).Any(c=>c.a>0),"Redo failed");
                    surface.Undo();
                }
                if(!fill) foreach(ColoringBrush brush in Enum.GetValues(typeof(ColoringBrush)))
                {
                    surface.SetBrush(brush);var uv=Center(copy,copy.completionRegions[0]);surface.BeginStroke(uv);surface.EndStroke();
                    surface.Undo();
                }
                surface.SetBrush(ColoringBrush.Solid);surface.SetColor(Color.red);
                var eraseUv=Center(copy,copy.completionRegions[0]);
                if(fill)surface.Fill(eraseUv);else {surface.BeginStroke(eraseUv);surface.EndStroke();}
                surface.SetEraser();
                if(fill)surface.Fill(eraseUv);else {surface.BeginStroke(eraseUv);surface.EndStroke();}
                Require(((Color32[])state.GetValue(surface)).All(c=>c.a==0),"Eraser failed");
            }
            finally
            {
                dirty.SetValue(surface,false);
                UnityEngine.Object.DestroyImmediate(surface.Texture);
                var previousTexture=(Texture2D)typeof(ColoringSurface).GetField("previousTexture",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(surface);
                if(previousTexture!=null)UnityEngine.Object.DestroyImmediate(previousTexture);
                if(surface.Material!=null)UnityEngine.Object.DestroyImmediate(surface.Material);
            }
        }
        UnityEngine.Object.DestroyImmediate(copy);
    }

    static void Require(bool ok,string error){if(!ok)throw new InvalidOperationException(error);}
}
#endif

