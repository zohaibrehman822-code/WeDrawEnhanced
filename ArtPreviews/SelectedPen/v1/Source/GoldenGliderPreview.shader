Shader "UI/PreviewOnlyGoldenGlider"
{
 Properties
 {
  [PerRendererData] _MainTex("Sprite",2D)="white"{}
  _Color("Tint",Color)=(1,1,1,1)
  _Phase("Glider",Float)=-.2
  _Clock("Preview clock",Float)=0
  _Silhouette("Halo mode",Float)=0
  _SourceRect("Art UV",Vector)=(0,0,1,1)
 }
 SubShader
 {
  Tags{"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
  Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
  Blend SrcAlpha OneMinusSrcAlpha
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct appdata{float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
   struct v2f{float4 vertex:SV_POSITION;fixed4 color:COLOR;float2 uv:TEXCOORD0;};
   sampler2D _MainTex;fixed4 _Color;float4 _SourceRect;float _Phase,_Clock,_Silhouette;
   v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.color=v.color*_Color;o.uv=v.uv;return o;}
   float star(float2 uv,float2 center,float seed)
   {
    float2 d=abs((uv-center)*float2(5.8,1));
    float core=exp(-dot(d,d)*18000);
    float cross=exp(-d.x*d.x*150000-d.y*d.y*1300)+exp(-d.y*d.y*150000-d.x*d.x*1300);
    float pulse=pow(.5+.5*sin(_Clock*2.6179939+seed),8);
    return saturate(core+cross*.6)*pulse;
   }
   fixed4 frag(v2f i):SV_Target
   {
    fixed4 c=tex2D(_MainTex,i.uv);
    if(_Silhouette>.5)return fixed4(i.color.rgb,c.a*i.color.a);
    float2 uv=(i.uv-_SourceRect.xy)/_SourceRect.zw;
    float d=uv.x-_Phase-(uv.y-.5)*.085;
    float sweep=exp(-d*d/0.0038);
    float fine=exp(-d*d/0.0002);
    float gold=star(uv,float2(.36,.64),0)+star(uv,float2(.64,.38),2.0944)+star(uv,float2(.86,.72),4.1888);
    c.rgb=lerp(c.rgb,float3(1,.79,.32),sweep*.27);
    c.rgb+=float3(1,.79,.3)*(sweep*.12+fine*.11)+gold*float3(1,.88,.48)*.75;
    return c*i.color;
   }
   ENDCG
  }
 }
}
