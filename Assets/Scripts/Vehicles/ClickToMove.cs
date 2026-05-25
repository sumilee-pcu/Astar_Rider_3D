using UnityEngine;
using UnityEngine.InputSystem;

namespace DeliveryKing3D
{
    /// <summary>
    /// 마우스 좌클릭 → 카메라에서 레이캐스트 → 클릭한 지점으로 차량 이동.
    /// Unity 6 New Input System 사용.
    /// </summary>
    public class ClickToMove : MonoBehaviour
    {
        [SerializeField] private DeliveryVehicle vehicle;
        [SerializeField] private Camera cam;
        [SerializeField] private LayerMask groundMask = ~0; // 기본: 모든 레이어

        private void Awake()
        {
            if (cam == null) cam = Camera.main;
        }

        private void Update()
        {
            if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
            if (vehicle == null || cam == null) return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out var hit, 200f, groundMask))
            {
                vehicle.MoveTo(hit.point);
            }
        }
    }
}
