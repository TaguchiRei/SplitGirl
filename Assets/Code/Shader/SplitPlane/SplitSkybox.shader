Shader "Custom/SplitSkybox"
{
    // 世界ごとのキューブマップを分割面で切り替えるスカイボックス。
    // 空は無限遠にあるので、どちらの世界の空かは視線の向きだけで決まる。
    Properties
    {
        [NoScaleOffset] _SkyA("Sky A", Cube) = "grey" {}
        [NoScaleOffset] _SkyB("Sky B", Cube) = "grey" {}
        _TintA("Tint A", Color) = (1, 1, 1, 1)
        _TintB("Tint B", Color) = (1, 1, 1, 1)
        _Exposure("Exposure", Range(0, 8)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "SplitPlane.hlsl"

            TEXTURECUBE(_SkyA); SAMPLER(sampler_SkyA);
            TEXTURECUBE(_SkyB); SAMPLER(sampler_SkyB);

            CBUFFER_START(UnityPerMaterial)
                half4 _TintA;
                half4 _TintB;
                half _Exposure;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 directionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                // スカイボックスのメッシュは原点中心なので、頂点位置がそのまま視線の向きになる
                o.directionWS = TransformObjectToWorldDir(v.positionOS.xyz, false);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 dir = normalize(i.directionWS);
                bool isA = SplitPlane_SideAtInfinity(dir) == SPLITPLANE_SIDE_A;
                half3 color = isA
                    ? SAMPLE_TEXTURECUBE(_SkyA, sampler_SkyA, dir).rgb * _TintA.rgb
                    : SAMPLE_TEXTURECUBE(_SkyB, sampler_SkyB, dir).rgb * _TintB.rgb;
                return half4(color * _Exposure, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
