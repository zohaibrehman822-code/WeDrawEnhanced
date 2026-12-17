Shader "WeDraw/ColoringRipple"
{
 Properties
 {
  [PerRendererData] _MainTex ("Paint", 2D) = "white" {}
  _PreviousTex ("Previous", 2D) = "white" {}
  _Color ("Tint", Color) = (1,1,1,1)
  _Center ("Center", Vector) = (.5,.5,0,0)
  _Radius ("Radius", Float) = 10
  _Aspect ("Aspect", Float) = 1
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
  Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
  Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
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
   struct appdata { float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; };
   struct v2f { float4 vertex:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; float4 world:TEXCOORD1; };
   sampler2D _MainTex, _PreviousTex;
   fixed4 _Color;
   float4 _Center, _ClipRect;
   float _Radius, _Aspect;
   v2f vert(appdata input)
   {
    v2f output; output.world=input.vertex;
    output.vertex=UnityObjectToClipPos(input.vertex);
    output.uv=input.uv; output.color=input.color*_Color; return output;
   }
   fixed4 frag(v2f input):SV_Target
   {
    float2 delta=input.uv-_Center.xy; delta.x*=_Aspect;
    float reveal=1-smoothstep(_Radius-.012,_Radius+.012,length(delta));
    fixed4 color=lerp(tex2D(_PreviousTex,input.uv),tex2D(_MainTex,input.uv),reveal)*input.color;
    #ifdef UNITY_UI_CLIP_RECT
    color.a*=UnityGet2DClipping(input.world.xy,_ClipRect);
    #endif
    #ifdef UNITY_UI_ALPHACLIP
    clip(color.a-.001);
    #endif
    return color;
   }
   ENDCG
  }
 }
}
