using UnityEngine;

public class IndoorFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 12, -8);
    public float smoothness = 8f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desired,
            1f - Mathf.Exp(-smoothness * Time.deltaTime));

        transform.LookAt(target.position + Vector3.up);
    }
}