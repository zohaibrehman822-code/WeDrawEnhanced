Shader "WeDraw/UI/SelectedPenGoldenGlider"
{
 Properties
 {
  [PerRendererData] _MainTex("Sprite",2D)="white"{}
  _Color("Tint",Color)=(1,1,1,1)
  _Phase("Glider",Float)=-.16
  _Clock("Cycle clock",Float)=0
  _Silhouette("Halo mode",Float)=0
  _SourceRect("Art UV",Vector)=(0,0,1,1)
  _Aspect("Art aspect",Float)=5.8
  _SweepStrength("Gold sweep",Range(0,1))=.27
  _TwinkleStrength("Twinkles",Range(0,1))=.75
  _GoldColor("Gold",Color)=(1,.79,.32,1)
  _StencilComp("Stencil Comparison",Float)=8
  _Stencil("Stencil ID",Float)=0
  _StencilOp("Stencil Operation",Float)=0
  _StencilWriteMask("Stencil Write Mask",Float)=255
  _StencilReadMask("Stencil Read Mask",Float)=255
  _ColorMask("Color Mask",Float)=15
  [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip("Use Alpha Clip",Float)=0
 }
 SubShader
 {
  Tags{"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
  Stencil{Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask]}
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
   struct appdata{float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
   struct v2f{float4 vertex:SV_POSITION;fixed4 color:COLOR;float2 uv:TEXCOORD0;float4 world:TEXCOORD1;};
   sampler2D _MainTex;
   fixed4 _Color,_GoldColor;
   float4 _SourceRect,_ClipRect;
   float _Phase,_Clock,_Silhouette,_Aspect,_SweepStrength,_TwinkleStrength;
   v2f vert(appdata v){v2f o;o.world=v.vertex;o.vertex=UnityObjectToClipPos(v.vertex);o.color=v.color*_Color;o.uv=v.uv;return o;}
   float star(float2 uv,float2 center,float seed)
   {
    float2 d=abs((uv-center)*float2(_Aspect,1));
    float core=exp(-dot(d,d)*18000);
    float rays=exp(-d.x*d.x*150000-d.y*d.y*1300)+exp(-d.y*d.y*150000-d.x*d.x*1300);
    return saturate(core+rays*.6)*pow(.5+.5*sin(_Clock*2.6179939+seed),8);
   }
   fixed4 frag(v2f i):SV_Target
   {
    fixed4 c=tex2D(_MainTex,i.uv);
    if(_Silhouette>.5)c=fixed4(i.color.rgb,c.a*i.color.a);
    else
    {
     float2 uv=(i.uv-_SourceRect.xy)/max(_SourceRect.zw,float2(.000001,.000001));
     float d=uv.x-_Phase-(uv.y-.5)*.085;
     float sweep=exp(-d*d/.0038),fine=exp(-d*d/.0002);
     float gold=star(uv,float2(.36,.64),0)+star(uv,float2(.64,.38),2.0944)+star(uv,float2(.86,.72),4.1888);
     c.rgb=lerp(c.rgb,_GoldColor.rgb,sweep*_SweepStrength);
     c.rgb+=_GoldColor.rgb*(sweep*.12+fine*.11)*(_SweepStrength/.27)+gold*float3(1,.88,.48)*_TwinkleStrength;
     c*=i.color;
    }
    #ifdef UNITY_UI_CLIP_RECT
    c.a*=UnityGet2DClipping(i.world.xy,_ClipRect);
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
