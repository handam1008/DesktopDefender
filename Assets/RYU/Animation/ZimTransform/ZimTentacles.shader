Shader "Zim/Pixel Tentacles"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _End0 ("Top", Vector) = (0,0.6,0,0)
        _End1 ("Left", Vector) = (-0.7,0,0,0)
        _End2 ("Bottom", Vector) = (0,-0.6,0,0)
        _End3 ("Right", Vector) = (0.7,0,0,0)
        _Phase ("Phase", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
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
                float4 _End0, _End1, _End2, _End3;
                float _Phase;
            CBUFFER_END
            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            Varyings Vert(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.uv = input.uv;
                output.color = input.color * _Color * unity_SpriteColor;
                return output;
            }
            float Distance(float2 p, float2 end, float phase)
            {
                float2 c1 = float2(cos(phase), sin(phase)) * 0.18;
                float2 c2 = end * 0.65 + float2(sin(phase), cos(phase)) * 0.13;
                float2 previous = 0;
                float distance = 100;
                for (int i=1; i<=24; i++)
                {
                    float t = i/24.0;
                    float u = 1-t;
                    float2 next = 3*u*u*t*c1 + 3*u*t*t*c2 + t*t*t*end;
                    float2 segment = next-previous;
                    float k = saturate(dot(p-previous,segment)/max(dot(segment,segment),0.00001));
                    distance = min(distance,length(p-previous-k*segment));
                    previous = next;
                }
                return distance;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float2 size = float2(128,96);
                float2 p = (floor(input.uv*size)+0.5-size*0.5)/50;
                float d = min(min(Distance(p,_End0.xy,_Phase),Distance(p,_End1.xy,_Phase+1.57)),
                              min(Distance(p,_End2.xy,_Phase+3.14),Distance(p,_End3.xy,_Phase+4.71)));
                clip(0.055-d);
                half3 color = d<0.03 ? half3(190,57,48)/255 : half3(62,70,78)/255;
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = SRGBToLinear(color);
                #endif
                return half4(color,1)*input.color;
            }
            ENDHLSL
        }
    }
}
