Shader "VLC/Planted Cone"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Bend ("Upper Bend", Float) = 0
        _Press ("Upper Compression", Float) = 0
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
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Bend;
                float _Press;
            CBUFFER_END
            struct Attributes
            {
                float3 positionOS : POSITION;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                Varyings output;
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                float3 position=UnityFlipSprite(input.positionOS,unity_SpriteProps.xy);
                output.positionCS=TransformObjectToHClip(position);
                output.positionWS=TransformObjectToWorld(position);
                output.color=input.color*_Color*unity_SpriteColor;
                return output;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 position=input.positionWS;
                position.xy=(floor(position.xy*50)+0.5)/50;
                float2 local=TransformWorldToObject(position).xy;
                if(local.y>-0.4)
                {
                    local.y=-0.4+(local.y+0.4)/max(0.2,1-_Press);
                    local.x-=_Bend*(local.y+0.4);
                }
                float2 uv=local*50*_MainTex_TexelSize.xy+0.5;
                clip(min(min(uv.x,uv.y),min(1-uv.x,1-uv.y)));
                half4 color=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*input.color;
                clip(color.a-0.05);
                return color;
            }
            ENDHLSL
        }
    }
}


