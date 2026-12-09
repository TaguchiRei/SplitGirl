using UnityEngine;

/// <summary>
/// 二つの世界を分ける無限平面。見た目（シェーダー）と判定（インタラクトなど）で同じ式を使い、両者が食い違わないようにする。
/// </summary>
public readonly struct SplitPlane
{
    /// <summary>単位法線</summary>
    public readonly Vector3 Normal;

    /// <summary>面上の点 p で Dot(Normal, p) + D = 0 となる定数</summary>
    public readonly float D;

    public SplitPlane(Vector3 point, Vector3 normal)
    {
        Normal = normal.normalized;
        D = -Vector3.Dot(Normal, point);
    }

    /// <summary>
    /// 少女の中心を通り、画面上では指定した角度の直線に見える面を作る。
    /// 面がカメラ位置も通るので、画面上では必ず直線になる。
    /// </summary>
    /// <param name="screenAngleDeg">画面上の分割線に垂直な向き。0 で画面の右、90 で画面の上</param>
    public static SplitPlane FromCamera(Transform camera, Vector3 pivot, float screenAngleDeg)
    {
        float rad = screenAngleDeg * Mathf.Deg2Rad;
        Vector3 screenDir = camera.rotation * new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
        Vector3 viewDir = (pivot - camera.position).normalized;
        Vector3 normal = Vector3.ProjectOnPlane(screenDir, viewDir);
        return new SplitPlane(pivot, normal);
    }

    /// <summary>面までの符号付き距離。法線側が正</summary>
    public float Distance(Vector3 position)
    {
        return Vector3.Dot(Normal, position) + D;
    }

    /// <summary>
    /// その世界から見える（作用する）位置かどうか。面の上はどちらの世界からも見える。
    /// </summary>
    public bool IsVisible(Vector3 position, SplitWorld world)
    {
        return Distance(position) * world.Side() >= 0f;
    }

    /// <summary>シェーダーの _SplitPlane に渡す形</summary>
    public Vector4 ToVector4()
    {
        return new Vector4(Normal.x, Normal.y, Normal.z, D);
    }
}
