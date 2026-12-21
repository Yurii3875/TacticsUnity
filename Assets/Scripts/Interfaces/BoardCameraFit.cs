using UnityEngine;

public sealed class BoardCameraFit : MonoBehaviour
{
    public Camera Target;
    private void LateUpdate()
    {
        if (Target != null) Target.orthographicSize = Mathf.Max(4.25f, 4.25f / Mathf.Max(.1f, Target.aspect));
    }
}
