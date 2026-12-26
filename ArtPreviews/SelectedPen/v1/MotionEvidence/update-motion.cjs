const fs=require('fs');const path='Assets/Scripts/UI/SelectedPenGoldenGlider.cs';let s=fs.readFileSync(path,'utf8');
s=s.replace('        public Image[] halos;','        public Image[] halos;\n        [NonSerialized] public Vector2 restPosition;\n        [NonSerialized] public Vector3 restScale;\n        [NonSerialized] public bool poseCaptured, selected;\n        [NonSerialized] public Tween motion;');
s=s.replace('    [Header("Premium selection effect")]','    [Header("Selected pen movement")]\n    [SerializeField] bool motionEnabled = true;\n    [SerializeField, Range(1,1.5f)] float selectedScale = 1.2f;\n    [SerializeField, Min(0)] float selectedSlideDistance = 64f;\n    [SerializeField, Min(.05f)] float selectionDuration = .28f;\n    [SerializeField] Ease slideEase = Ease.OutCubic;\n    [SerializeField] Ease scaleEase = Ease.OutBack;\n    [SerializeField, Range(0,1)] float scaleOvershoot = .5f;\n\n    [Header("Premium selection effect")]');
s=s.replace('        HideAll();\n        if(Application.isPlaying)RefreshSelection();','        CapturePoses();ResetMotion();HideAll();\n        if(Application.isPlaying)RefreshSelection();');
s=s.replace('        int next = effectEnabled ? ReadSelection() : -1;','        CapturePoses();\n        int selected = ReadSelection();\n        if(pens==null || selected<0 || selected>=pens.Length || pens[selected].source==null || !pens[selected].source.isActiveAndEnabled)selected=-1;\n        RefreshMotion(selected,restart);\n        int next = effectEnabled ? selected : -1;');
const methods=`    void CapturePoses()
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

`;
s=s.replace('    void StopCycle()',methods+'    void StopCycle()');s=s.replace('        StopCycle();HideAll();\n        if(ownedMaterial==null)return;','        StopCycle();HideAll();ResetMotion();\n        if(ownedMaterial==null)return;');fs.writeFileSync(path,s);
for(const [p,method] of [['Assets/DrawingManager.cs','private void HighlightActiveBrush(int activeIndex)'],['Assets/Scripts/Mode3/Mode3Manager.cs','private void HighlightActiveBrush(int activeIndex)'],['Assets/Scripts/ImageFill/ImageFillManager.cs','private void HighlightActiveBrush(int activeIndex)'],['Assets/Scripts/WeDrawColoring/ColoringModeBridge.cs','void Highlight()']]){
 let t=fs.readFileSync(p,'utf8');const rx=new RegExp('('+method.replace(/[.*+?^${}()|[\]\\]/g,'\\$&')+'\\s*\\{)');if(!rx.test(t))throw Error('Missing '+p);t=t.replace(rx,'$1\n            // The shared selection presenter owns pen movement when configured.\n            if(GetComponentInParent<SelectedPenGoldenGlider>() != null)return;');fs.writeFileSync(p,t);
}
