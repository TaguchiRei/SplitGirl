using UnityEngine;

/// <summary>
/// AWorld / BWorld のルートに付け、配下の Renderer をすべてこの世界に所属させる。
/// 子を付け替えたときは直下の変化だけが通知されるので、深い階層へ移した物は SplitWorldExtensions.AssignTo で個別に所属させる。
/// </summary>
[ExecuteAlways]
public class SplitWorldRoot : MonoBehaviour
{
    [SerializeField] SplitWorld world;

    public SplitWorld World => world;

    void OnEnable()
    {
        AssignChildren();
    }

    void OnValidate()
    {
        AssignChildren();
    }

    void OnTransformChildrenChanged()
    {
        AssignChildren();
    }

    public void AssignChildren()
    {
        foreach (var renderer in GetComponentsInChildren<Renderer>(true))
        {
            renderer.AssignTo(world);
        }
    }
}
