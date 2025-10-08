using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // 카메라가 따라갈 대상 (플레이어)
    public float smoothSpeed = 0.125f; // 카메라가 따라오는 속도 (값이 작을수록 부드러움)
    public Vector3 offset; // 카메라와 플레이어 사이의 거리 (z축은 -10으로 유지)

    void LateUpdate()
    {
        // LateUpdate는 모든 Update가 끝난 후에 호출되므로,
        // 플레이어가 이동을 마친 뒤 카메라가 움직여서 떨림 현상이 없음
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            // Vector3.Lerp를 사용해 현재 위치에서 목표 위치로 부드럽게 이동
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }
}