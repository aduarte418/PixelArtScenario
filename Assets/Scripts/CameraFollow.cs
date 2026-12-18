

using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;

    // Desplazamiento vertical de la cámara
    public float verticalOffset = 2f;

    // Referencia al fondo del mapa
    public SpriteRenderer background;

    void LateUpdate()
    {
        if (target == null || background == null)
            return;

        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y + verticalOffset,
            transform.position.z
        );

        // Seguimiento suavizado
        Vector3 smoothPosition = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        // Límites del fondo
        Bounds bounds = background.bounds;

        // Mitad del tamaño visible de la cámara
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;

        // Limitar la posición de la cámara
        smoothPosition.x = Mathf.Clamp(
            smoothPosition.x,
            bounds.min.x + cameraWidth,
            bounds.max.x - cameraWidth
        );

        smoothPosition.y = Mathf.Clamp(
            smoothPosition.y,
            bounds.min.y + cameraHeight,
            bounds.max.y - cameraHeight
        );

        transform.position = smoothPosition;
    }
}



