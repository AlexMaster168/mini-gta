// Shaded open water: animated world-space ripples break up flat colour and catch the sun.
Shader "Sunset/Water"
{
    Properties
    {
        _Color ("Deep", Color) = (0.08,0.36,0.48,1)
        _Shallow ("Highlight", Color) = (0.32,0.66,0.72,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 150
        CGPROGRAM
        #pragma surface surf BlinnPhong
        #pragma target 3.0
        fixed4 _Color,_Shallow;
        struct Input { float3 worldPos; };
        void surf(Input input, inout SurfaceOutput output)
        {
            float2 p=input.worldPos.xz;float t=_Time.y;
            float a=sin(p.x*0.045+t*0.9)+sin(p.y*0.061-t*0.7);
            float b=sin((p.x+p.y)*0.11+t*1.6)*0.5+sin((p.x-p.y)*0.017+t*0.4);
            output.Normal=normalize(float3(a*0.09,b*0.09,1));
            float mixv=saturate(0.35+0.18*(a+b));
            output.Albedo=lerp(_Color.rgb,_Shallow.rgb,mixv*0.55);
            output.Specular=0.35;output.Gloss=0.85;output.Alpha=1;
        }
        ENDCG
    }
    Fallback "Diffuse"
}
