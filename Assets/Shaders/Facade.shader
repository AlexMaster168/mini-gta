// Procedural building facade: UVs are in metres (x along the wall, y up the wall).
// Windows are drawn per floor/bay cell, and a hashed subset glows when _SunsetNight rises.
Shader "Sunset/Facade"
{
    Properties
    {
        _MainTex ("Unused", 2D) = "white" {}
        _Color ("Wall", Color) = (0.6,0.6,0.55,1)
        _Glass ("Glass", Color) = (0.16,0.27,0.31,1)
        _Floor ("Floor height", Float) = 3.4
        _Bay ("Bay width", Float) = 3.2
        _Fill ("Window fraction", Range(0.2,0.95)) = 0.62
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 150
        CGPROGRAM
        #pragma surface surf Lambert addshadow
        #pragma target 3.0
        fixed4 _Color,_Glass;
        float _Floor,_Bay,_Fill,_SunsetNight;
        struct Input { float2 uv_MainTex; float3 worldPos; };
        sampler2D _MainTex;
        float Hash(float2 p){ return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
        void surf(Input input, inout SurfaceOutput output)
        {
            float2 uv=input.uv_MainTex;
            // Roof and floor faces carry negative V and never get windows.
            if(uv.y<0){ output.Albedo=_Color.rgb*0.82; return; }
            float2 cell=float2(uv.x/_Bay,uv.y/_Floor);
            float2 local=frac(cell);
            float groundFloor=step(uv.y,_Floor);
            float2 size=lerp(float2(_Fill,_Fill*0.78),float2(0.86,0.7),groundFloor);
            float2 edge=abs(local-float2(0.5,0.52))*2;
            float window=step(edge.x,size.x)*step(edge.y,size.y);
            float2 id=floor(cell)+floor(input.worldPos.xz*0.37);
            float rnd=Hash(id);
            float3 glass=_Glass.rgb*(0.75+rnd*0.45);
            float3 wall=_Color.rgb*(0.94+0.06*step(0.92,local.y));
            output.Albedo=lerp(wall,glass,window);
            float lit=step(0.55,rnd)*window*saturate(_SunsetNight);
            output.Emission=lit*float3(1.0,0.82,0.52)*(0.55+rnd*0.4);
        }
        ENDCG
    }
    Fallback "Diffuse"
}
