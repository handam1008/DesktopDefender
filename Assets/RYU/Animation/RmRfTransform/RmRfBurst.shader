Shader "RmRf/Pixel Burst"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Progress ("Progress", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "DisableBatching"="True" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Progress;
            CBUFFER_END
            struct Attributes { float3 positionOS:POSITION; half4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0; half4 color:COLOR; };
            Varyings Vert(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                Varyings output;
                output.positionCS=TransformObjectToHClip(input.positionOS);
                output.positionWS=TransformObjectToWorld(input.positionOS);
                output.color=input.color*_Color*unity_SpriteColor;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                clip(_Progress-0.00001);
                clip(0.9999-_Progress);
                float3 world=input.positionWS;
                world.xy=(floor(world.xy*50)+0.5)/50;
                float2 p=TransformWorldToObject(world).xy;
                half3 color;
                if(_Progress<0.42)
                {
                    float radius=lerp(0.12,1.2,saturate(_Progress*4));
                    float edge=radius*(0.8+0.2*cos(atan2(p.y,p.x+0.000001)*8));
                    float d=length(p);
                    clip(edge-d);
                    color=half3(62,70,78)/255;
                    if(d<edge-0.04)color=half3(242,91,30)/255;
                    if(d<edge*0.64)color=half3(255,197,43)/255;
                    if(d<edge*0.34)color=half3(255,246,204)/255;
                }
                else
                {
                    float t=saturate((_Progress-0.42)/0.58);
                    float nearest=10;
                    for(int i=0;i<8;i++)
                    {
                        float a=i*0.785398;
                        float2 center=float2(cos(a),sin(a))*lerp(0.3,0.8,t)*(1+0.18*cos(i*2.3));
                        center.y+=t*0.35;
                        nearest=min(nearest,length(p-center)/(0.9+0.1*sin(i*1.7)));
                    }
                    float radius=lerp(0.40,0.12,t);
                    clip(radius-nearest);
                    color=nearest<radius-0.04?half3(123,126,134)/255:half3(62,70,78)/255;
                }
                #ifndef UNITY_COLORSPACE_GAMMA
                    color=SRGBToLinear(color);
                #endif
                return half4(color,1)*input.color;
            }
            ENDHLSL
        }
    }
}
