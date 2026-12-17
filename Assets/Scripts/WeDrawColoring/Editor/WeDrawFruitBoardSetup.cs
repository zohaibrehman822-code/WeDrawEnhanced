#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using WeDraw.Coloring;

public static class WeDrawFruitBoardSetup
{
    public const string Folder = "Assets/WeDrawColoring/FruitsV2/BoardsV1";
    static readonly string[] Ids = {"apple","banana","cherry","grapes","mango","orange","pear","guava","strawberry","pineapple"};
    sealed class Part
    {
        public int[] cells;
        public readonly Dictionary<int,int> overlaps = new Dictionary<int,int>();
        public int label;
    }

    [MenuItem("Tools/WeDraw/Configure First Ten Fruit Boards")]
    public static void Configure() { Debug.Log(Build()); }

    public static string Build()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play mode before authoring.");
        var bridges=Resources.FindObjectsOfTypeAll<ColoringModeBridge>().Where(b=>b.gameObject.scene.IsValid()).ToArray();
        if(bridges.Length!=2||bridges.Any(b=>b.pictures.Length<10))throw new InvalidOperationException("Expected existing Paint/Fill bridges.");
        Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
        var data=new ColoringPicture[10];var audit=new List<object>();
        for(int i=0;i<10;i++)
        {
            string id=Ids[i],path=Folder+"/"+id+".asset";
            data[i]=AssetDatabase.LoadAssetAtPath<ColoringPicture>(path);
            if(data[i]==null)
            {
                var previous=AssetDatabase.LoadAssetAtPath<ColoringPicture>(i==0
                    ?"Assets/WeDrawColoring/FruitsV2/AppleBoard/apple.asset"
                    :"Assets/WeDrawColoring/FruitsV2/Data/"+id+".asset");
                data[i]=Bake(previous,id);
                AssetDatabase.CreateAsset(data[i],path);
            }
            audit.Add(new{id=id,regions=data[i].Cells.Length,main=data[i].CompletionRegionCount,
                smallest=data[i].Cells.Where((c,index)=>index+1!=data[i].backgroundRegion).Min(c=>c.Length)});
        }
        foreach(var bridge in bridges)for(int i=0;i<10;i++)
        {
            var input=bridge.pictures[i];var paper=bridge.transform.parent.Find(bridge.tapFill?"BG/Image":"BG/White").GetComponent<RectTransform>();
            Undo.RecordObject(input,"Configure fruit board");input.picture=data[i];input.paintBounds=paper;
            var mesh=input.ink.GetComponent<ColoringBoardMesh>();
            if(mesh==null)mesh=Undo.AddComponent<ColoringBoardMesh>(input.ink.gameObject);
            Undo.RecordObject(mesh,"Configure fruit mapping");mesh.artworkUv=data[i].artworkUv;mesh.enabled=false;input.boardMesh=mesh;
            var image=input.originalOutline;var rect=image.rectTransform;
            Undo.RecordObject(rect,"Fit fruit illustration");rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
            rect.localPosition=rect.parent.InverseTransformPoint(paper.TransformPoint(paper.rect.center));
            rect.sizeDelta=Vector2.Scale(paper.rect.size,ColoringBoardMesh.DisplayArtwork(data[i].artworkUv,paper.rect.size,data[i].Width/(float)data[i].Height).size);
            image.preserveAspect=true;EditorUtility.SetDirty(input);EditorUtility.SetDirty(rect);EditorUtility.SetDirty(mesh);
        }
        AssetDatabase.SaveAssets();var scene=bridges[0].gameObject.scene;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("Temp/FruitBoards");
        File.WriteAllText("Temp/FruitBoards/maps.json",Newtonsoft.Json.JsonConvert.SerializeObject(audit));
        return "Configured first10 fruit boards in both modes; static thumbnails retained.";
    }

    static ColoringPicture Bake(ColoringPicture previous,string id)
    {
        if(previous==null)throw new InvalidOperationException("Missing previous fruit "+id);
        var result=ScriptableObject.CreateInstance<ColoringPicture>();
        result.saveId="fruit-board-v1-"+id;result.previousArtwork=previous;
        result.originalSprite=previous.originalSprite;result.fillMaterial=previous.fillMaterial;
        // Canonical 16:9 board paper. Runtime mesh fits other paper shapes without stretching art.
        int w=768,h=591;
        var paper=new Vector2(w,h);var sprite=previous.originalSprite;
        float aspect=sprite.rect.width/sprite.rect.height;
        var limit=Vector2.Scale(paper,new Vector2(.88f,.92f));
        var art=limit.x/limit.y>aspect?new Vector2(limit.y*aspect,limit.y):new Vector2(limit.x,limit.x/aspect);
        var extent=art/paper;result.artworkUv=new Rect((Vector2.one-extent)*.5f,extent);
        var labels=new int[w*h];var oldLabels=new int[labels.Length];var lines=new bool[labels.Length];
        var source=Read(sprite.texture);
        try
        {
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                int at=y*w+x;var uv=new Vector2((x+.5f)/w,(y+.5f)/h);
                if(!result.artworkUv.Contains(uv))continue;
                var local=(uv-result.artworkUv.position)/result.artworkUv.size;
                var c=source.GetPixelBilinear((sprite.rect.x+local.x*sprite.rect.width)/source.width,
                    (sprite.rect.y+local.y*sprite.rect.height)/source.height);
                float ink=c.a*(1-(.2126f*c.r+.7152f*c.g+.0722f*c.b));
                lines[at]=ink>.45f;labels[at]=lines[at]?-1:0;
                var oldUv=previous.backgroundRegion>0
                    ?previous.artworkUv.position+Vector2.Scale(local,previous.artworkUv.size):local;
                int ox=Mathf.Clamp((int)(oldUv.x*previous.Width),0,previous.Width-1);
                int oy=Mathf.Clamp((int)(oldUv.y*previous.Height),0,previous.Height-1);
                oldLabels[at]=previous.LabelAt(oy*previous.Width+ox);
            }
        }finally{UnityEngine.Object.DestroyImmediate(source);}
        int bg=previous.backgroundRegion>0?previous.backgroundRegion:previous.Cells.Length+1;
        result.backgroundRegion=bg;
        var queue=new int[labels.Length];int head=0,tail=0;
        Action<int> visit=at=>{if(labels[at]!=0)return;labels[at]=bg;queue[tail++]=at;};
        for(int x=0;x<w;x++){visit(x);visit((h-1)*w+x);}
        for(int y=0;y<h;y++){visit(y*w);visit(y*w+w-1);}
        Flood(labels,queue,w,h,bg,ref head,ref tail);
        var parts=new List<Part>();
        for(int start=0;start<labels.Length;start++)
        {
            if(labels[start]!=0)continue;
            head=0;tail=1;queue[0]=start;labels[start]=-2;
            Flood(labels,queue,w,h,-2,ref head,ref tail);
            var part=new Part{cells=new int[tail]};Array.Copy(queue,part.cells,tail);
            foreach(int at in part.cells)
            {
                int old=oldLabels[at];if(old==0||old==previous.backgroundRegion)continue;
                int count;part.overlaps.TryGetValue(old,out count);part.overlaps[old]=count+1;
            }
            parts.Add(part);
        }
        var used=new HashSet<int>();int next=Mathf.Max(bg,previous.Cells.Length)+1;
        foreach(var part in parts.OrderByDescending(p=>p.cells.Length))
        {
            int[] matches=part.overlaps.Where(kv=>kv.Value>8&&kv.Value>part.cells.Length*.02f).Select(kv=>kv.Key).ToArray();
            if(matches.Length>1)throw new InvalidOperationException(id+": merged original regions "+string.Join(",",matches));
            int old=part.overlaps.OrderByDescending(kv=>kv.Value).Select(kv=>kv.Key).FirstOrDefault();
            if(old>0&&!used.Contains(old)){part.label=old;used.Add(old);}
            else part.label=next++;
            foreach(int at in part.cells)labels[at]=part.label;
        }
        var required=Enumerable.Range(1,previous.Cells.Length).Where(r=>r!=previous.backgroundRegion&&previous.CountsForCompletion(r)).ToArray();
        if(required.Any(r=>!used.Contains(r)))throw new InvalidOperationException(id+": original region missing");
        result.completionRegions=required;
        var expanded=(int[])labels.Clone();
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            int at=y*w+x;if(!lines[at])continue;int best=10,label=0;
            for(int yy=Mathf.Max(0,y-3);yy<=Mathf.Min(h-1,y+3);yy++)
            for(int xx=Mathf.Max(0,x-3);xx<=Mathf.Min(w-1,x+3);xx++)
            {
                int near=labels[yy*w+xx],d=(xx-x)*(xx-x)+(yy-y)*(yy-y);
                if(near>0&&d<best){best=d;label=near;}
            }
            expanded[at]=label;
        }
        var pixels=new Color32[labels.Length];
        for(int at=0;at<labels.Length;at++){int label=Mathf.Max(0,expanded[at]);pixels[at]=new Color32((byte)(label&255),(byte)(label>>8),0,255);}
        result.regions=WriteMap(id,w,h,pixels);
        if(result.Cells.Any(c=>c.Length==0))throw new InvalidOperationException(id+": empty region ID");
        return result;
    }

    static void Flood(int[] labels,int[] queue,int w,int h,int mark,ref int head,ref int tail)
    {
        while(head<tail)
        {
            int at=queue[head++],x=at%w,y=at/w;
            if(x>0)Visit(at-1,labels,queue,mark,ref tail);
            if(x+1<w)Visit(at+1,labels,queue,mark,ref tail);
            if(y>0)Visit(at-w,labels,queue,mark,ref tail);
            if(y+1<h)Visit(at+w,labels,queue,mark,ref tail);
        }
    }
    static void Visit(int at,int[] labels,int[] queue,int mark,ref int tail)
    {if(labels[at]!=0)return;labels[at]=mark;queue[tail++]=at;}
    static Texture2D Read(Texture texture)
    {
        var rt=RenderTexture.GetTemporary(texture.width,texture.height,0,RenderTextureFormat.ARGB32);
        var old=RenderTexture.active;
        try
        {
            Graphics.Blit(texture,rt);RenderTexture.active=rt;
            var copy=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false);
            copy.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);copy.Apply();return copy;
        }finally{RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);}
    }
    static Texture2D WriteMap(string id,int w,int h,Color32[] pixels)
    {
        string path=Folder+"/"+id+"_Regions.png";
        var texture=new Texture2D(w,h,TextureFormat.RGBA32,false,true);texture.SetPixels32(pixels);texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var imp=(TextureImporter)AssetImporter.GetAtPath(path);imp.textureType=TextureImporterType.Default;
        imp.isReadable=true;imp.sRGBTexture=false;imp.mipmapEnabled=false;imp.npotScale=TextureImporterNPOTScale.None;
        imp.textureCompression=TextureImporterCompression.Uncompressed;imp.filterMode=FilterMode.Point;
        imp.wrapMode=TextureWrapMode.Clamp;imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
#endif
