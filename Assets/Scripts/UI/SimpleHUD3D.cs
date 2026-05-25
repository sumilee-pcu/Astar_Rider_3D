using UnityEngine;
using DeliveryKing3D;

namespace DeliveryKing3D.UI
{
    /// <summary>
    /// 3D 데모용 간단 HUD — IMGUI 기반, 클릭 안내 + 차량 상태 표시.
    /// </summary>
    public class SimpleHUD3D : MonoBehaviour
    {
        [SerializeField] private DeliveryVehicle vehicle;

        private GUIStyle bigStyle, smallStyle;
        private Texture2D bgDark;

        private void Awake()
        {
            bgDark = new Texture2D(1, 1);
            bgDark.SetPixel(0, 0, new Color(0, 0, 0, 0.7f));
            bgDark.Apply();
        }

        private void OnGUI()
        {
            if (bigStyle == null)
            {
                bigStyle = new GUIStyle(GUI.skin.label) {
                    fontSize = 22, fontStyle = FontStyle.Bold,
                    normal = { textColor = Color.white } };
                smallStyle = new GUIStyle(GUI.skin.label) {
                    fontSize = 14, normal = { textColor = new Color(0.85f, 0.85f, 0.95f) } };
            }

            GUI.DrawTexture(new Rect(10, 10, 320, 110), bgDark);
            GUI.Label(new Rect(24, 14, 300, 30), "🛵 배달왕 3D — NavMesh 데모", bigStyle);
            GUI.Label(new Rect(24, 46, 300, 22), "좌클릭 → 클릭한 지점으로 차량 자율 주행", smallStyle);
            string state = vehicle != null && vehicle.IsMoving ? "이동 중" : "대기 중";
            GUI.Label(new Rect(24, 72, 300, 22), $"상태: {state}", smallStyle);
            GUI.Label(new Rect(24, 92, 300, 22), "(NavMesh 가 빌딩을 자동 회피)", smallStyle);
        }
    }
}
