Shader "WeDraw/UI/SettingsArtMask"
{
 Properties
 {
  [PerRendererData] _MainTex ("Sprite",2D)="white" {}
  _SourceRect ("Sprite UV",Vector)=(0,0,1,1)
  _Aspect ("Sprite aspect",Float)=1
  _Roundness ("Outer capsule radius",Float)=0
  _EdgeExtend ("Extend reference sky edges only",Float)=0
  _EdgeTex ("Reference sky edge texture",2D)="white" {}
  _Cutout1 ("Extracted element 1",Vector)=(0,0,0,0)
  _Cutout2 ("Extracted element 2",Vector)=(0,0,0,0)
  _Cutout3 ("Extracted element 3",Vector)=(0,0,0,0)
  _Cutout4 ("Extracted element 4",Vector)=(0,0,0,0)
  _CutoutRadii ("Cutout radii",Vector)=(0,0,0,0)
  _StencilComp ("Stencil Comparison",Float)=8
  _Stencil ("Stencil ID",Float)=0
  _StencilOp ("Stencil Operation",Float)=0
  _StencilWriteMask ("Stencil Write Mask",Float)=255
  _StencilReadMask ("Stencil Read Mask",Float)=255
  _ColorMask ("Color Mask",Float)=15
  [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip",Float)=0
 }
 SubShader
 {
  Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="False"}
  Stencil {Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask]}
  Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
  Blend SrcAlpha OneMinusSrcAlpha
  ColorMask [_ColorMask]
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
   #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
   #include "UnityCG.cginc"
   #include "UnityUI.cginc"
   struct appdata {float4 vertex:POSITION;fixed4 color:COLOR;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct v2f {float4 vertex:SV_POSITION;fixed4 color:COLOR;float2 uv:TEXCOORD0;float4 local:TEXCOORD1;UNITY_VERTEX_OUTPUT_STEREO};
   sampler2D _MainTex,_EdgeTex;float4 _SourceRect,_ClipRect,_Cutout1,_Cutout2,_Cutout3,_Cutout4,_CutoutRadii;float _Roundness,_Aspect,_EdgeExtend;fixed4 _TextureSampleAdd;
   v2f vert(appdata v){v2f o;UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.local=v.vertex;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o;}
   float shape(float2 uv,float aspect,float radius)
   {
    float2 q=abs((uv-.5)*float2(aspect,1))-(float2(aspect,1)*.5-radius);
    return length(max(q,0))+min(max(q.x,q.y),0)-radius;
   }
   float cutout(float2 uv,float4 area,float radius)
   {
    if(area.z<=0||area.w<=0)return 0;
    float2 p=(uv-area.xy)/area.zw;
    if(radius<=0)return step(0,p.x)*step(p.x,1)*step(0,p.y)*step(p.y,1);
    return 1-step(0,shape(p,area.z/area.w*_Aspect,radius));
   }
   fixed4 frag(v2f i):SV_Target
   {
    float2 uv=(i.uv-_SourceRect.xy)/_SourceRect.zw;
    fixed4 c=(tex2D(_MainTex,i.uv)+_TextureSampleAdd)*i.color;
    if(_EdgeExtend>.5)
    {
     float a=_ScreenParams.x/_ScreenParams.y;
     float2 fit=a>_Aspect?float2(_Aspect/a,1):float2(1,a/_Aspect);
     float2 q=(i.uv-.5)/fit+.5;
     float2 edge=saturate(q);
     // Only sky edge samples are used; the reference UI is rendered by separate components.
     if(q.x>0&&q.x<1&&q.y>0&&q.y<1)edge.y=q.y>.5?1:0;
     c=tex2D(_EdgeTex,edge)*i.color;
    }
    if(_Roundness>0){float d=shape(uv,_Aspect,_Roundness);float aa=max(fwidth(d),.0001);c.a*=1-smoothstep(-aa,aa,d);}
    c.a*=1-cutout(uv,_Cutout1,_CutoutRadii.x);c.a*=1-cutout(uv,_Cutout2,_CutoutRadii.y);c.a*=1-cutout(uv,_Cutout3,_CutoutRadii.z);c.a*=1-cutout(uv,_Cutout4,_CutoutRadii.w);
    #ifdef UNITY_UI_CLIP_RECT
    c.a*=UnityGet2DClipping(i.local.xy,_ClipRect);
    #endif
    #ifdef UNITY_UI_ALPHACLIP
    clip(c.a-.001);
    #endif
    return c;
   }
   ENDCG
  }
 }
}
