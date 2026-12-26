using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
using WeDraw.Coloring;

/// <summary>Presentation only: follows existing brush state and animates scene-authored effects.</summary>
[DisallowMultipleComponent]
public sealed class SelectedPenGoldenGlider : MonoBehaviour
{
    [Serializable]
    public sealed class Pen
    {
        public Image source;
        public GameObject effectRoot;
        public Image glider;
        public Image[] halos;
        [NonSerialized] public Vector2 restPosition;
        [NonSerialized] public Vector3 restScale;
        [NonSerialized] public bool poseCaptured, selected;
        [NonSerialized] public Tween motion;
    }

    [Header("Existing brush state")]
    [SerializeField] ColoringModeBridge coloring;
    [SerializeField] DrawingManager painting;
    [SerializeField] ImageFillManager filling;
    [SerializeField] Mode3Manager drawing;
    [Tooltip("Original order: Solid, Crayon, Marker, Spray, Pencil")]
    [SerializeField] Pen[] pens;
    [SerializeField] Material gliderTemplate;

    [Header("Selected pen movement")]
    [SerializeField] bool motionEnabled = true;
    [SerializeField, Range(1,1.5f)] float selectedScale = 1.2f;
    [SerializeField, Min(0)] float selectedSlideDistance = 64f;
    [SerializeField, Min(.05f)] float selectionDuration = .28f;
    [SerializeField] Ease slideEase = Ease.OutCubic;
    [SerializeField] Ease scaleEase = Ease.OutBack;
    [SerializeField, Range(0,1)] float scaleOvershoot = .5f;

    [Header("Premium selection effect")]
    [SerializeField] bool effectEnabled = true;
    [SerializeField, Min(.2f)] float cycleDuration = 2.4f;
    [SerializeField, Min(.1f)] float sweepDuration = 1.25f;
    [SerializeField, Range(0,1)] float sweepStrength = .27f;
    [SerializeField, Range(0,1)] float twinkleStrength = .75f;
    [SerializeField] Color goldColor = new Color(1,.79f,.32f,1);
    [SerializeField] Color rimColor = new Color(1,.72f,.19f,1);
    [SerializeField, Range(0,1)] float outerHaloOpacity = .10f;
    [SerializeField, Range(0,1)] float middleHaloOpacity = .18f;
    [SerializeField, Range(0,1)] float rimOpacity = .65f;

    static readonly int Phase = Shader.PropertyToID("_Phase");
    static readonly int Clock = Shader.PropertyToID("_Clock");
    static readonly int SourceRect = Shader.PropertyToID("_SourceRect");
    static readonly int Aspect = Shader.PropertyToID("_Aspect");
    static readonly int Sweep = Shader.PropertyToID("_SweepStrength");
    static readonly int Twinkle = Shader.PropertyToID("_TwinkleStrength");
    static readonly int Gold = Shader.PropertyToID("_GoldColor");
    Material ownedMaterial;
    Tween cycle;
    int active = -1;

    public int ActivePenIndex => active;
    public bool IsAnimating => cycle != null && cycle.IsActive();

    void OnEnable()
    {
        CapturePoses();ResetMotion();HideAll();
        if(Application.isPlaying)RefreshSelection();
    }

    void LateUpdate()
    {
        if(!Application.isPlaying)return;
        RefreshSelection();
        SyncPresentation();
    }

    int ReadSelection()
    {
        if(coloring != null && coloring.OwnsDrawing)
        {
            if(coloring.IsErasing)return -1;
            switch(coloring.SelectedBrush)
            {
                case ColoringBrush.Solid:return 0;
                case ColoringBrush.Crayon:return 1;
                case ColoringBrush.Marker:return 2;
                case ColoringBrush.Spray:return 3;
                case ColoringBrush.Pencil:return 4;
                default:return -1;
            }
        }
        if(painting != null)return painting.IsEraserSelected ? -1 : (int)painting.currentBrush-1;
        if(filling != null)return filling.currentMarkerType==ImageFillManager.MarkerType.Eraser ? -1 : (int)filling.currentMarkerType-1;
        if(drawing != null)return drawing.IsEraserSelected ? -1 : (int)drawing.currentBrush-1;
        return -1;
    }

    public void RefreshSelection(bool restart = false)
    {
        CapturePoses();
        int selected = ReadSelection();
        if(pens==null || selected<0 || selected>=pens.Length || pens[selected].source==null || !pens[selected].source.isActiveAndEnabled)selected=-1;
        RefreshMotion(selected,restart);
        int next = effectEnabled ? selected : -1;
        if(pens==null || next<0 || next>=pens.Length || pens[next].source==null || !pens[next].source.isActiveAndEnabled)next=-1;
        if(!restart && next==active)return;
        StopCycle();HideAll();
        if(next<0 || gliderTemplate==null)return;
        var pen=pens[next];
        if(pen.effectRoot==null || pen.glider==null)return;
        if(ownedMaterial==null)ownedMaterial=new Material(gliderTemplate){name="Selected Pen Golden Glider (Owned)",hideFlags=HideFlags.HideAndDontSave};
        var uv=DataUtility.GetOuterUV(pen.source.sprite);
        ownedMaterial.SetVector(SourceRect,new Vector4(uv.x,uv.y,uv.z-uv.x,uv.w-uv.y));
        ownedMaterial.SetFloat(Aspect,pen.source.sprite.rect.width/pen.source.sprite.rect.height);
        ownedMaterial.SetColor(Gold,goldColor);ownedMaterial.SetFloat(Sweep,sweepStrength);ownedMaterial.SetFloat(Twinkle,twinkleStrength);
        active=next;pen.glider.material=ownedMaterial;pen.effectRoot.SetActive(true);
        SetEffectTime(0);SyncPresentation();
        if(Application.isPlaying)
            cycle=DOVirtual.Float(0,Mathf.Max(.2f,cycleDuration),Mathf.Max(.2f,cycleDuration),SetEffectTime)
                .SetEase(Ease.Linear).SetLoops(-1,LoopType.Restart).SetUpdate(true).SetTarget(this);
    }

    void SetEffectTime(float seconds)
    {
        if(ownedMaterial==null)return;
        float period=Mathf.Max(.2f,cycleDuration);
        float progress=Mathf.Clamp01(seconds/Mathf.Clamp(sweepDuration,.1f,period));
        ownedMaterial.SetFloat(Phase,Mathf.Lerp(-.16f,1.16f,Mathf.SmoothStep(0,1,progress)));
        ownedMaterial.SetFloat(Clock,seconds/period*2.4f);
    }

    void SyncPresentation()
    {
        if(active<0 || ownedMaterial==null)return;
        var pen=pens[active];
        Color tint=pen.source.color*pen.source.canvasRenderer.GetColor();
        pen.glider.color=tint;
        for(int i=0;i<pen.halos.Length;i++)
        {
            var color=rimColor*tint;
            color.a*=i==0?outerHaloOpacity:i==1?middleHaloOpacity:rimOpacity;
            pen.halos[i].color=color;
        }
        // MaskableGraphic caches stencil materials; update animated uniforms on that cached copy too.
        var rendered=pen.glider.materialForRendering;
        if(rendered!=null && rendered!=ownedMaterial)
        {
            rendered.SetFloat(Phase,ownedMaterial.GetFloat(Phase));rendered.SetFloat(Clock,ownedMaterial.GetFloat(Clock));
            rendered.SetFloat(Sweep,sweepStrength);rendered.SetFloat(Twinkle,twinkleStrength);rendered.SetColor(Gold,goldColor);
            rendered.SetVector(SourceRect,ownedMaterial.GetVector(SourceRect));rendered.SetFloat(Aspect,ownedMaterial.GetFloat(Aspect));
        }
    }

    void CapturePoses()
    {
        if(pens==null)return;
        foreach(var pen in pens)
        {
            if(pen.poseCaptured || pen.source==null)continue;
            pen.restPosition=pen.source.rectTransform.anchoredPosition;
            pen.restScale=pen.source.rectTransform.localScale;
            pen.poseCaptured=true;
        }
    }

    void RefreshMotion(int index,bool restart)
    {
        if(pens==null)return;
        for(int i=0;i<pens.Length;i++)
        {
            var pen=pens[i];if(!pen.poseCaptured)continue;
            bool selected=motionEnabled && i==index;
            if(!restart && pen.selected==selected)continue;
            pen.selected=selected;pen.motion?.Kill();pen.motion=null;
            var rect=pen.source.rectTransform;
            var position=pen.restPosition+(selected?Vector2.left*selectedSlideDistance:Vector2.zero);
            var scale=pen.restScale*(selected?selectedScale:1f);
            if(!Application.isPlaying){rect.anchoredPosition=position;rect.localScale=scale;continue;}
            pen.motion=DOTween.Sequence()
                .Join(rect.DOAnchorPos(position,selectionDuration).SetEase(slideEase))
                .Join(rect.DOScale(scale,selectionDuration).SetEase(scaleEase,scaleOvershoot))
                .SetUpdate(true).SetTarget(this);
        }
    }

    void ResetMotion()
    {
        if(pens==null)return;
        foreach(var pen in pens)
        {
            pen.motion?.Kill();pen.motion=null;pen.selected=false;
            if(!pen.poseCaptured || pen.source==null)continue;
            pen.source.rectTransform.anchoredPosition=pen.restPosition;
            pen.source.rectTransform.localScale=pen.restScale;
        }
    }

    void StopCycle(){if(cycle!=null){cycle.Kill();cycle=null;}}
    void HideAll()
    {
        active=-1;
        if(pens==null)return;
        foreach(var pen in pens)
        {
            if(pen.effectRoot!=null)pen.effectRoot.SetActive(false);
            if(pen.glider!=null)pen.glider.material=gliderTemplate;
        }
    }
    void Cleanup()
    {
        StopCycle();HideAll();ResetMotion();
        if(ownedMaterial==null)return;
        if(Application.isPlaying)Destroy(ownedMaterial);else DestroyImmediate(ownedMaterial);
        ownedMaterial=null;
    }
    void OnDisable()=>Cleanup();
    void OnDestroy()=>Cleanup();
}
