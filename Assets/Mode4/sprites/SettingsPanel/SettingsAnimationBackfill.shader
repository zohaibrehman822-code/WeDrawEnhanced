Shader "WeDraw/UI/SettingsAnimationBackfill"
{
 Properties
 {
  [PerRendererData] _MainTex ("UI texture", 2D) = "white" {}
  _Atlas ("Approved artwork", 2D) = "white" {}
  _Box ("Reference UV area", Vector) = (0,0,1,1)
  _SampleX ("Neighbouring background columns", Vector) = (0,1,0,0)
  _StencilComp ("Stencil Comparison", Float) = 8
  _Stencil ("Stencil ID", Float) = 0
  _StencilOp ("Stencil Operation", Float) = 0
  _StencilWriteMask ("Stencil Write Mask", Float) = 255
  _StencilReadMask ("Stencil Read Mask", Float) = 255
  _ColorMask ("Color Mask", Float) = 15
  [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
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
   struct appdata {float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct v2f {float4 vertex:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; float4 local:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO};
   sampler2D _Atlas; float4 _Box, _SampleX, _ClipRect;
   v2f vert(appdata v)
   {
    v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.local=v.vertex; o.vertex=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color; return o;
   }
   fixed4 frag(v2f i):SV_Target
   {
    float2 uv = _Box.xy + i.uv * _Box.zw;
    float blend = saturate((uv.x - _SampleX.x) / max(.00001, _SampleX.y - _SampleX.x));
    // Animation-only background reconstruction from the approved atlas's neighbouring pixels.
    fixed4 c = lerp(tex2D(_Atlas, float2(_SampleX.x, uv.y)), tex2D(_Atlas, float2(_SampleX.y, uv.y)), blend) * i.color;
    #ifdef UNITY_UI_CLIP_RECT
    c.a *= UnityGet2DClipping(i.local.xy, _ClipRect);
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
