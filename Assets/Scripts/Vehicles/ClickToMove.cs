using UnityEngine;
using UnityEngine.InputSystem;

namespace DeliveryKing3D
{
    /// <summary>
    /// 마우스 좌클릭 → 카메라에서 레이캐스트 → 클릭한 지점으로 차량 이동.
    /// 클릭한 곳에 노란색 도착지 마커가 펄스로 표시되어 시각적 피드백 제공.
    /// </summary>
    public class ClickToMove : MonoBehaviour
    {
        [SerializeField] private DeliveryVehicle vehicle;
        [SerializeField] private Camera cam;
        [SerializeField] private LayerMask groundMask = ~0;

        private GameObject marker;

        private void Awake()
        {
            if (cam == null) cam = Camera.main;
            CreateMarker();
        }

        private void Update()
        {
            if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
            if (vehicle == null || cam == null) return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(mousePos);
            if (Physics.Raycast(ray, out var hit, 200f, groundMask))
            {
                if (vehicle.MoveTo(hit.point))
                {
                    marker.transform.position = hit.point + Vector3.up * 0.1f;
                    marker.SetActive(true);
                }
            }

            // 도착지 도달 시 마커 사라짐
            if (marker.activeSelf && !vehicle.IsMoving)
                marker.SetActive(false);
        }

        private void CreateMarker()
        {
            marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = "DestinationMarker";
            marker.transform.localScale = new Vector3(2f, 0.05f, 2f);
            // 충돌체 제거 — 자기 자신 클릭 막기 위함
            var col = marker.GetComponent<Collider>(); if (col) Destroy(col);
            var sr = marker.GetComponent<MeshRenderer>();
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(1f, 0.85f, 0.15f, 0.8f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(1f, 0.7f, 0.1f) * 1.5f);
            sr.sharedMaterial = mat;
            marker.SetActive(false);
            // 마커 회전 펄스
            marker.AddComponent<MarkerPulse>();
        }
    }

    /// <summary>도착지 마커 회전·펄스 애니메이션.</summary>
    public class MarkerPulse : MonoBehaviour
    {
        private void Update()
        {
            transform.Rotate(0, 120f * Time.deltaTime, 0);
            float s = 2f + Mathf.Sin(Time.time * 4f) * 0.3f;
            transform.localScale = new Vector3(s, 0.05f, s);
        }
    }
}
