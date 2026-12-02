Shader "RmRf/Pixel Burst"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Sheet ("Explosion Sheet", 2D) = "white" {}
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
            TEXTURE2D(_Sheet);
            SAMPLER(sampler_Sheet);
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
                float2 uv=TransformWorldToObject(world).xy*50/float2(128,80)+0.5;
                clip(min(min(uv.x,uv.y),min(1-uv.x,1-uv.y)));
                uv.x=(uv.x+min(floor(_Progress*10),9))/10;
                return SAMPLE_TEXTURE2D(_Sheet,sampler_Sheet,uv)*input.color;
            }
            ENDHLSL
        }
    }
}
