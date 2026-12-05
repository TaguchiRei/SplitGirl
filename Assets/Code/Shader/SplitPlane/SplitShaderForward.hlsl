#ifndef SPLITSHADER_FORWARD_INCLUDED
#define SPLITSHADER_FORWARD_INCLUDED

// SplitShader の表面パスと断面パスで共通のライティング処理。
// SPLITPLANE_CAP_PASS を定義すると断面（裏面）用になる。

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float2 uv         : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float4 positionHCS : SV_POSITION;
    float3 positionWS  : TEXCOORD0;
    float3 normalWS    : TEXCOORD1;
    float2 uv          : TEXCOORD2;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

Varyings Vert(Attributes v)
{
    Varyings o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    o.positionWS  = TransformObjectToWorld(v.positionOS.xyz);
    o.positionHCS = TransformWorldToHClip(o.positionWS);
    o.normalWS    = TransformObjectToWorldNormal(v.normalOS);
    o.uv          = TRANSFORM_TEX(v.uv, _BaseMap);
    return o;
}

half4 Frag(Varyings i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    float side = SplitPlane_Side();
    SplitPlane_Clip(i.positionWS, side);

#if defined(SPLITPLANE_CAP_PASS)
    // 世界に属さない物は切られないので、裏面は通常の片面描画と同じく見せない
    if (side == 0.0) discard;
    // 断面は面上の点として照らす
    float3 positionWS = SplitPlane_CapPositionWS(i.positionWS);
    half3 normalWS = SplitPlane_CapNormalWS(side);
    half3 albedo = _CapColor.rgb;
#else
    float3 positionWS = i.positionWS;
    half3 normalWS = normalize(i.normalWS);
    half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
#endif

    InputData inputData = (InputData)0;
    inputData.positionWS = positionWS;
    inputData.positionCS = i.positionHCS;
    inputData.normalWS = normalWS;
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(positionWS);
    inputData.shadowCoord = TransformWorldToShadowCoord(positionWS);
    inputData.fogCoord = ComputeFogFactor(TransformWorldToHClip(positionWS).z);
    inputData.bakedGI = SampleSH(normalWS);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionHCS);
    inputData.shadowMask = half4(1, 1, 1, 1);

    SurfaceData surfaceData = (SurfaceData)0;
    surfaceData.albedo = albedo;
    surfaceData.alpha = 1;
    surfaceData.smoothness = _Smoothness;
    surfaceData.metallic = _Metallic;
    surfaceData.occlusion = 1;
    surfaceData.normalTS = half3(0, 0, 1);

    half4 color = UniversalFragmentPBR(inputData, surfaceData);
    color.rgb = MixFog(color.rgb, inputData.fogCoord);
    return color;
}

#endif // SPLITSHADER_FORWARD_INCLUDED
