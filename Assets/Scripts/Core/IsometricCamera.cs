using UnityEngine;

/// <summary>
/// Câmera isométrica que acompanha o jogador
/// </summary>
public class IsometricCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float followSpeed = Constants.CAMERA_FOLLOW_SPEED;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 15f;
    [SerializeField] private float zoomSpeed = 2f;

    private Camera mainCamera;
    private float targetZoom;

    private void Start()
    {
        mainCamera = GetComponent<Camera>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        targetZoom = mainCamera.orthographicSize;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Seguir alvo
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

        // Zoom com scroll do mouse
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            targetZoom -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }

        // Aplicar zoom suave
        mainCamera.orthographicSize = Mathf.Lerp(mainCamera.orthographicSize, targetZoom, Time.deltaTime * zoomSpeed);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}