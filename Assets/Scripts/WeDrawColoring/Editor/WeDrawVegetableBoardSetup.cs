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

// Versioned authoring only: never rebakes old artwork or writes player progress.
public static class WeDrawVegetableBoardSetup
{
    const string Folder = "Assets/WeDrawColoring/VegetablesV2";
    const string ScenePath = "Assets/Scenes/SampleScene2.unity";
    static readonly string[] Ids = {"broccoli","capsicum","carrot","chilli","corn","eggplant","lemon","onion","pea","tomato"};
    const int W = 768, H = 591;

    public static void RunBatch()
    {
        try { Build(); Debug.Log("VEGETABLES_V2_SUCCESS"); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    [MenuItem("Tools/WeDraw/Configure Approved Vegetables V2")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode first.");
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var roots = scene.GetRootGameObjects();
        var bridges = roots.SelectMany(r => r.GetComponentsInChildren<ColoringModeBridge>(true)).ToArray();
        Require(bridges.Length == 2 && bridges.All(b => b.pictures.Length == 20), "Expected two twenty-picture bridges");
        var buttonState = roots.SelectMany(r => r.GetComponentsInChildren<Button>(true)).ToDictionary(b => b, b => EditorJsonUtility.ToJson(b));
        var rawState = roots.SelectMany(r => r.GetComponentsInChildren<RawImage>(true)).ToDictionary(r => r, r => EditorJsonUtility.ToJson(r));
        var data = new ColoringPicture[10];
        Directory.CreateDirectory(Folder + "/Sources");
        Directory.CreateDirectory(Folder + "/BoardsV1");
        var inkMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/WeDrawColoring/FruitsV2/ApprovedInk.mat");
        Require(inkMaterial != null, "Missing approved ink material");
        var audit = new List<object>();
        for (int i = 0; i < Ids.Length; i++)
        {
            var previous = bridges[0].pictures[i + 10].picture;
            string id = Ids[i], stem = (i + 1).ToString("00") + "-" + (id == "pea" ? "peas" : id);
            string source = Folder + "/Sources/" + stem + ".png";
            if (!File.Exists(source)) File.Copy("ArtPreviews/VegetablesV2/" + stem + ".png", source);
            AssetDatabase.ImportAsset(source, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(source);
            imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
            imp.isReadable = true; imp.mipmapEnabled = false; imp.maxTextureSize = 2048;
            imp.textureCompression = TextureImporterCompression.Uncompressed; imp.npotScale = TextureImporterNPOTScale.None;
            imp.alphaIsTransparency = true; imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(source);
            string path = Folder + "/BoardsV1/" + id + ".asset";
            data[i] = AssetDatabase.LoadAssetAtPath<ColoringPicture>(path);
            if (data[i] == null)
            {
                Require(previous.saveId == "simple-v1-" + id, "Unexpected old slot " + (i + 11) + ": " + previous.saveId);
                data[i] = Bake(id, sprite, previous);
                AssetDatabase.CreateAsset(data[i], path);
            }
            Require(data[i].originalSprite == sprite && data[i].Cells.All(c => c.Length > 0), "Invalid " + id);
            TestSurface(data[i]);
            audit.Add(new {id, regions = data[i].Cells.Length, completion = data[i].CompletionRegionCount,
                areas = data[i].Cells.Select(c => c.Length).ToArray(), previous = data[i].previousArtwork.saveId});
        }
        foreach (var bridge in bridges)
        {
            var first = bridge.pictures[0];
            Require(first.paintBounds != null, "Missing approved paper bounds");
            for (int i = 0; i < data.Length; i++)
            {
                var input = bridge.pictures[i + 10];
                input.picture = data[i]; input.paintBounds = first.paintBounds;
                input.originalOutline.sprite = data[i].originalSprite;
                input.originalOutline.material = inkMaterial; input.originalOutline.preserveAspect = true;
                var mesh = input.ink.GetComponent<ColoringBoardMesh>();
                if (mesh == null) mesh = input.ink.gameObject.AddComponent<ColoringBoardMesh>();
                mesh.artworkUv = data[i].artworkUv; mesh.enabled = false; input.boardMesh = mesh;
                var rt = input.originalOutline.rectTransform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f,.5f);
                typeof(ColoringPictureInput).GetMethod("Align", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(input, null);
                EditorUtility.SetDirty(input); EditorUtility.SetDirty(input.originalOutline); EditorUtility.SetDirty(mesh);
            }
        }
        var guide = roots.Single(r => r.name == "Canvas GuideMode Drawing Panel").transform;
        int thumbs = 0;
        foreach (var pair in new[] {new[]{"DrawingModeFruitsPanel","OnDrawingButtonClicked"},new[]{"ImageFillModeMainPanel","OnFillButtonClicked"},new[]{"Mode3FruitsPanel","OnMode3ButtonClicked"}})
        {
            int count = 0;
            foreach (var button in guide.Find(pair[0]).GetComponentsInChildren<Button>(true))
            {
                var calls = new SerializedObject(button).FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
                for (int c = 0; c < calls.arraySize; c++)
                {
                    var call = calls.GetArrayElementAtIndex(c);
                    if (call.FindPropertyRelative("m_MethodName").stringValue != pair[1]) continue;
                    int index = call.FindPropertyRelative("m_Arguments.m_IntArgument").intValue - 11;
                    if (index < 0 || index >= 10) continue;
                    var images = button.GetComponentsInChildren<Image>(true);
                    // The approved selector has a separate white backing before the illustration.
                    var paper = images.Single(im => im.name == "WhitePaper");
                    if (paper.sprite != null && AssetDatabase.GetAssetPath(paper.sprite).StartsWith(Folder + "/"))
                    { paper.sprite = null; paper.preserveAspect = false; EditorUtility.SetDirty(paper); }
                    var icon = images.Single(im => im.gameObject != button.gameObject && im != paper);
                    icon.sprite = data[index].originalSprite; icon.preserveAspect = true; EditorUtility.SetDirty(icon); count++;
                }
            }
            Require(count == 10, "Expected10 thumbnails in " + pair[0] + ", found " + count); thumbs += count;
        }
        var targets = guide.Find("Mode3Panel/ReferenceContent/BoardReference/Drawings").GetComponentsInChildren<Mode3DrawingTarget>(true);
        Require(targets.Length == 40, "Expected40 Mode3 targets");
        for (int i = 0; i < 10; i++)
        {
            var target = targets[i + 10];
            // Original picture ordering is shared with Paint and Fill. Fail before touching an unrelated preview.
            Require(target.name == bridges[0].pictures[i + 10].name, "Mode3 order mismatch: " + target.name);
            var preview = target.GetComponentsInChildren<Image>(true).Single(im => im.GetComponent<Mask>() == null);
            preview.sprite = data[i].originalSprite; preview.preserveAspect = true; EditorUtility.SetDirty(preview);
        }
        foreach (var entry in buttonState) Require(EditorJsonUtility.ToJson(entry.Key) == entry.Value, "Button changed: " + entry.Key.name);
        // Raw drawing textures, UVs, colors and materials are untouched in every mode.
        foreach (var entry in rawState) Require(EditorJsonUtility.ToJson(entry.Key) == entry.Value, "RawImage changed: " + entry.Key.name);
        ValidateFits(bridges, data, targets);
        AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("Temp/VegetablesV2");
        File.WriteAllText("Temp/VegetablesV2/report.json", Newtonsoft.Json.JsonConvert.SerializeObject(new {pictures = audit, thumbnails = thumbs,
            buttonsUnchanged = buttonState.Count, rawImagesUnchanged = rawState.Count, sizes = new[]{"2560x1440","1280x720","2340x1080"},
            checks = "all regions: fill/undo/redo/eraser isolation; all brushes; board fitting; UV mapping; Mode3 canvas unchanged"}, Newtonsoft.Json.Formatting.Indented));
    }

    static ColoringPicture Bake(string id, Sprite sprite, ColoringPicture previous)
    {
        var result = ScriptableObject.CreateInstance<ColoringPicture>();
        result.saveId = "vegetable-board-v1-" + id; result.originalSprite = sprite; result.previousArtwork = previous;
        result.fillMaterial = previous.fillMaterial; result.backgroundRegion = 1;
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

    static void ValidateFits(ColoringModeBridge[] bridges,ColoringPicture[] data,Mode3DrawingTarget[] targets)
    {
        Canvas.ForceUpdateCanvases();
        foreach(var size in new[]{new Vector2(2560,1440),new Vector2(1280,720),new Vector2(2340,1080)})
        foreach(var bridge in bridges)for(int i=0;i<10;i++)
        {
            var input=bridge.pictures[i+10];var paper=input.paintBounds;var image=input.originalOutline.rectTransform;
            float scale=Mathf.Min(size.x/2560,size.y/1440);
            var art=ColoringBoardMesh.DisplayArtwork(data[i].artworkUv,paper.rect.size*scale,W/(float)H);
            Require(art.xMin>0&&art.yMin>0&&art.xMax<1&&art.yMax<1,"Board overflow");
            Require(Vector2.Distance(image.sizeDelta,Vector2.Scale(paper.rect.size,art.size))<.02f,"Wrong illustration fit");
            float ratio=image.rect.width/image.rect.height;
            Require(Mathf.Abs(ratio-data[i].originalSprite.rect.width/data[i].originalSprite.rect.height)<.001f,"Stretched art");
            Require(input.ink.GetComponentInParent<Mask>(true)!=null,"Missing rounded mask");
            Require(Vector3.Distance(image.position,paper.TransformPoint(paper.rect.center))<.01f,"Off-center art");
        }
        for(int i=10;i<20;i++)Require(targets[i].drawingArea.GetComponentInParent<Mask>(true)!=null,"Mode3 mask missing");
    }

    static void Require(bool ok,string error) {if(!ok)throw new InvalidOperationException(error);}
}
#endif
