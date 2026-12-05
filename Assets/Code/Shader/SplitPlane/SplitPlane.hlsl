#ifndef SPLITPLANE_INCLUDED
#define SPLITPLANE_INCLUDED

// Core.hlsl を先に include しておくこと（GetMeshRenderingLayer / TransformWorldToHClip を使う）

// 分割面。xyz = 単位法線、w = d（面上の点 p で dot(n, p) + d = 0）。C# から SetGlobalVector で渡す
float4 _SplitPlane;

// 世界の割り当てに使う Rendering Layer のビット。bit0（Default）はライトのレイヤー判定用に残す
#define SPLITPLANE_LAYER_A (1u << 1)
#define SPLITPLANE_LAYER_B (1u << 2)

// 世界 A を残す側の符号。B はその反対側。C# の SplitWorld と揃える
// TODO: A を法線側に置くかどうかを確定する
#define SPLITPLANE_SIDE_A 1.0

// 面までの符号付き距離。法線側が正
float SplitPlane_Distance(float3 positionWS)
{
    return dot(_SplitPlane.xyz, positionWS) + _SplitPlane.w;
}

// 残す側の符号。両方または未所属（少女など）は 0 で切らない
float SplitPlane_Side()
{
    uint layer = GetMeshRenderingLayer();
    bool inA = (layer & SPLITPLANE_LAYER_A) != 0;
    bool inB = (layer & SPLITPLANE_LAYER_B) != 0;
    if (inA == inB) return 0.0;
    return inA ? SPLITPLANE_SIDE_A : -SPLITPLANE_SIDE_A;
}

// 自分の世界ではない側を消す。side が 0 なら clip(0) となり消えない
void SplitPlane_Clip(float3 positionWS, float side)
{
    clip(SplitPlane_Distance(positionWS) * side);
}

// 裏面のフラグメントから見た、視線と面の交点。断面を面上の点として照らすときの位置
float3 SplitPlane_CapPositionWS(float3 positionWS)
{
    // カメラから点へ向かう向き。平行投影でも正しい向きになる
    float3 rayDir = -normalize(GetWorldSpaceViewDir(positionWS));
    float denom = dot(_SplitPlane.xyz, rayDir);
    // 視線が面とほぼ平行なら、断面は線に潰れるので元の位置のままにする
    if (abs(denom) < 1e-5) return positionWS;
    return positionWS - rayDir * (SplitPlane_Distance(positionWS) / denom);
}

// 断面の法線。カメラは消えた側にいるので、消えた側を向ける
float3 SplitPlane_CapNormalWS(float side)
{
    return _SplitPlane.xyz * -side;
}

// 無限遠でどちら側か（法線側 +1）。カメラの位置に関係なく向きだけで決まるのでスカイボックスに使う
float SplitPlane_SideAtInfinity(float3 directionWS)
{
    return dot(_SplitPlane.xyz, directionWS) >= 0.0 ? 1.0 : -1.0;
}

// Shader Graph の Custom Function 用。Alpha Clip Threshold を 0 にして Alpha へつなぐ
void SplitPlaneClip_float(float3 PositionWS, out float Alpha)
{
    Alpha = SplitPlane_Distance(PositionWS) * SplitPlane_Side();
}

#endif // SPLITPLANE_INCLUDED
