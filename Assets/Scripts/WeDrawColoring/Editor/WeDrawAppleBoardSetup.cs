#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using WeDraw.Coloring;

public static class WeDrawAppleBoardSetup
{
    public const string Folder = "Assets/WeDrawColoring/FruitsV2/AppleBoard";
    [MenuItem("Tools/WeDraw/Configure Apple Background")]
    public static void Configure() { Debug.Log(Build()); }
    public static string Build()
    {
        if(EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play mode first.");
        if(File.Exists(WeDrawFruitBoardSetup.Folder+"/apple.asset")) return WeDrawFruitBoardSetup.Build();
        var bridges=Resources.FindObjectsOfTypeAll<ColoringModeBridge>().Where(b=>b.gameObject.scene.IsValid()).ToArray();
        if(bridges.Length!=2)throw new InvalidOperationException("Expected the two existing coloring bridges.");
        Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
        var data=AssetDatabase.LoadAssetAtPath<ColoringPicture>(Folder+"/apple.asset");
        if(data==null)
        {
            var previous=AssetDatabase.LoadAssetAtPath<ColoringPicture>("Assets/WeDrawColoring/FruitsV2/Data/apple.asset");
            data=Bake(previous,Paper(bridges.Single(b=>!b.tapFill)).rect.size);
            AssetDatabase.CreateAsset(data,Folder+"/apple.asset");
        }
        foreach(var bridge in bridges)
        {
            var input=bridge.pictures[0];var paper=Paper(bridge);
            Undo.RecordObject(input,"Configure Apple board");
            input.picture=data;input.paintBounds=paper;
            var mesh=input.ink.GetComponent<ColoringBoardMesh>();
            if(mesh==null)mesh=Undo.AddComponent<ColoringBoardMesh>(input.ink.gameObject);
            mesh.artworkUv=data.artworkUv;mesh.enabled=false;input.boardMesh=mesh;
            var image=input.originalOutline;var rect=image.rectTransform;
            Undo.RecordObject(rect,"Fit Apple illustration");
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
            rect.localPosition=rect.parent.InverseTransformPoint(paper.TransformPoint(paper.rect.center));
            rect.sizeDelta=Vector2.Scale(paper.rect.size,ColoringBoardMesh.DisplayArtwork(data.artworkUv,paper.rect.size,data.Width/(float)data.Height).size);
            image.preserveAspect=true;
            EditorUtility.SetDirty(rect);EditorUtility.SetDirty(input);EditorUtility.SetDirty(mesh);
        }
        var scene=bridges[0].gameObject.scene;
        var guide=scene.GetRootGameObjects().Single(g=>g.name=="Canvas GuideMode Drawing Panel").transform;
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        return "Configured only Apple (picture1) in Paint and Color Fill.";
    }
    static RectTransform Paper(ColoringModeBridge bridge) =>
        bridge.transform.parent.Find(bridge.tapFill?"BG/Image":"BG/White").GetComponent<RectTransform>();

    static ColoringPicture Bake(ColoringPicture previous,Vector2 paper)
    {
        var result=ScriptableObject.CreateInstance<ColoringPicture>();
        result.saveId="apple-board-v1";result.previousArtwork=previous;
        result.originalSprite=previous.originalSprite;result.fillMaterial=previous.fillMaterial;
        paper = new Vector2(512, Mathf.RoundToInt(512 * paper.y / paper.x));
        float aspect=previous.originalSprite.rect.width/previous.originalSprite.rect.height;
        var available=Vector2.Scale(paper,new Vector2(.88f,.92f));
        var art=available.x/available.y>aspect?new Vector2(available.y*aspect,available.y):new Vector2(available.x,available.x/aspect);
        var extent=art/paper;result.artworkUv=new Rect((Vector2.one-extent)*.5f,extent);
        int w=512,h=Mathf.RoundToInt(w*paper.y/paper.x);
        var labels=new int[w*h];var ink=new Color32[labels.Length];
        var sprite=previous.originalSprite;var source=Read(sprite.texture);
        try
        {
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            {
                int at=y*w+x;var uv=new Vector2((x+.5f)/w,(y+.5f)/h);
                if(!result.artworkUv.Contains(uv))continue;
                var local=(uv-result.artworkUv.position)/result.artworkUv.size;
                int px=Mathf.Clamp((int)(local.x*previous.Width),0,previous.Width-1);
                int py=Mathf.Clamp((int)(local.y*previous.Height),0,previous.Height-1);
                labels[at]=previous.LabelAt(py*previous.Width+px);
                var c=source.GetPixelBilinear((sprite.rect.x+local.x*sprite.rect.width)/source.width,
                    (sprite.rect.y+local.y*sprite.rect.height)/source.height);
                ink[at]=new Color32(0,0,0,(byte)Mathf.RoundToInt(255*c.a*(1-(.2126f*c.r+.7152f*c.g+.0722f*c.b))));
            }
        } finally {UnityEngine.Object.DestroyImmediate(source);}
        int bg=previous.Cells.Length+1;var queue=new int[labels.Length];int head=0,tail=0;
        Action<int> visit=at=>{if(labels[at]!=0||ink[at].a>64)return;labels[at]=bg;queue[tail++]=at;};
        for(int x=0;x<w;x++){visit(x);visit((h-1)*w+x);}
        for(int y=0;y<h;y++){visit(y*w);visit(y*w+w-1);}
        while(head<tail)
        {
            int at=queue[head++],x=at%w,y=at/w;
            if(x>0)visit(at-1);if(x+1<w)visit(at+1);if(y>0)visit(at-w);if(y+1<h)visit(at+w);
        }
        var expanded=(int[])labels.Clone();
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
        {
            int at=y*w+x;if(labels[at]!=0||ink[at].a==0)continue;int best=5;
            for(int yy=Mathf.Max(0,y-2);yy<=Mathf.Min(h-1,y+2);yy++)
            for(int xx=Mathf.Max(0,x-2);xx<=Mathf.Min(w-1,x+2);xx++)
            {
                int label=labels[yy*w+xx],d=(xx-x)*(xx-x)+(yy-y)*(yy-y);
                if(label>0&&d<best){best=d;expanded[at]=label;}
            }
        }
        var map=new Color32[labels.Length];var blank=new Color32[labels.Length];
        for(int at=0;at<labels.Length;at++)
        {
            int label=expanded[at];map[at]=new Color32((byte)(label&255),(byte)(label>>8),0,255);
            byte white=(byte)(255-ink[at].a);blank[at]=new Color32(white,white,white,255);
        }
        result.backgroundRegion=bg;
        result.regions=WriteTexture("Regions",w,h,map,true);
        result.thumbnailInk=WriteTexture("Ink",w,h,ink,false);
        result.blankPreview=WriteTexture("Blank",w,h,blank,false);
        if(result.Cells.Length!=4||result.Cells.Any(c=>c.Length==0))throw new InvalidOperationException("Incomplete Apple board map.");
        return result;
    }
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
    static Texture2D WriteTexture(string name,int w,int h,Color32[] pixels,bool labels)
    {
        string path=Folder+"/Apple_"+name+".png";
        var texture=new Texture2D(w,h,TextureFormat.RGBA32,false,true);texture.SetPixels32(pixels);texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Default;
        importer.isReadable=true;importer.sRGBTexture=!labels;importer.mipmapEnabled=false;
        importer.npotScale=TextureImporterNPOTScale.None;importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.filterMode=labels?FilterMode.Point:FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
#endif
