using UnityEngine;

/// <summary>
/// このオブジェクトの位置と上方向（Transform.up）を分割面として、毎フレームシェーダーへ渡す。
/// 面の向きはこの Transform を動かして変える。エディタ上でも見た目を確認できるよう、再生していなくても動く。
/// </summary>
[ExecuteAlways]
public class SplitPlaneSource : MonoBehaviour
{
    static readonly int SplitPlaneId = Shader.PropertyToID("_SplitPlane");

    public SplitPlane Plane => new SplitPlane(transform.position, transform.up);

    void LateUpdate()
    {
        Shader.SetGlobalVector(SplitPlaneId, Plane.ToVector4());
    }

    // 距離が常に 0 になり、どちらの世界も消えない状態に戻す
    void OnDisable()
    {
        Shader.SetGlobalVector(SplitPlaneId, Vector4.zero);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(4f, 0f, 4f));
        Gizmos.DrawLine(Vector3.zero, Vector3.up);
    }
}
