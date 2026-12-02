Shader "RmRf/Pixel Bomb"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Heat ("Heat", Range(0,1)) = 0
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
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_TexelSize;
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Heat;
            CBUFFER_END
            struct Attributes { float3 positionOS:POSITION; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0; half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                SetUpSpriteInstanceProperties();
                Varyings output;
                UNITY_TRANSFER_INSTANCE_ID(input,output);
                output.positionCS=TransformObjectToHClip(input.positionOS);
                output.positionWS=TransformObjectToWorld(input.positionOS);
                output.color=input.color*_Color*unity_SpriteColor;
                return output;
            }
            half4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 world=input.positionWS;
                world.xy=(floor(world.xy*50)+0.5)/50;
                float2 uv=TransformWorldToObject(world).xy*50*_MainTex_TexelSize.xy+0.5;
                clip(min(min(uv.x,uv.y),min(1-uv.x,1-uv.y)));
                half4 color=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
                half3 outline=half3(62,70,78)/255;
                #ifndef UNITY_COLORSPACE_GAMMA
                    outline=SRGBToLinear(outline);
                #endif
                float shade=dot(color.rgb,half3(0.333,0.333,0.333));
                half3 hot=lerp(half3(0.32,0.008,0.003),half3(1,0.55,0.12),saturate(shade*1.6));
                color.rgb=lerp(color.rgb,hot,_Heat*step(0.025,distance(color.rgb,outline)));
                color*=input.color;
                clip(color.a-0.03);
                return color;
            }
            ENDHLSL
        }
    }
}
