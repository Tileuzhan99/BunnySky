using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;
    public float smooth;

    Vector3 smoothPosition;

    void Start()
    {
        smoothPosition = transform.position;
    }

    void LateUpdate()
    {
        Vector3 wanted = target.position + offset;
        smoothPosition = Vector3.Lerp(smoothPosition, wanted, smooth * Time.deltaTime);
        transform.position = smoothPosition + GameFeel.CameraShake();
        transform.LookAt(target.position + Vector3.up);
    }
}
