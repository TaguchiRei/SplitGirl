using UnityEngine;

/// <summary>
/// 少女がまたがる二つの世界。分割面のどちら側を残すかと、シェーダーに渡す Rendering Layer のビットを決める。
/// </summary>
public enum SplitWorld
{
    A,
    B,
}

/// <summary>
/// SplitWorld とシェーダー側（SplitPlane.hlsl）の約束をまとめたもの。値は hlsl の定義と揃える。
/// </summary>
public static class SplitWorldExtensions
{
    /// <summary>世界 A を残す側の符号。hlsl の SPLITPLANE_SIDE_A と同じ値</summary>
    // TODO: A を法線側に置くかどうかを確定する
    const float SideA = 1f;

    /// <summary>hlsl の SPLITPLANE_LAYER_A と同じビット</summary>
    const uint LayerBitA = 1u << 1;

    /// <summary>hlsl の SPLITPLANE_LAYER_B と同じビット</summary>
    const uint LayerBitB = 1u << 2;

    /// <summary>
    /// この世界を残す側の符号。分割面までの符号付き距離に掛けて 0 以上なら見える側。
    /// </summary>
    public static float Side(this SplitWorld world)
    {
        return world == SplitWorld.A ? SideA : -SideA;
    }

    public static uint RenderingLayerBit(this SplitWorld world)
    {
        return world == SplitWorld.A ? LayerBitA : LayerBitB;
    }

    /// <summary>
    /// Renderer をこの世界に所属させる。もう片方の世界のビットを外し、それ以外のビット（ライトのレイヤーなど）は残す。
    /// </summary>
    public static void AssignTo(this Renderer renderer, SplitWorld world)
    {
        uint mask = renderer.renderingLayerMask;
        mask &= ~(LayerBitA | LayerBitB);
        mask |= world.RenderingLayerBit();
        renderer.renderingLayerMask = mask;
    }
}
