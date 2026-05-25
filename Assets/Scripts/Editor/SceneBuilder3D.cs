#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using DeliveryKing3D;
using DeliveryKing3D.UI;

namespace DeliveryKing3D.EditorTools
{
    /// <summary>
    /// Unity 메뉴: Tools → 배달왕 3D
    ///  · Setup Demo City — 데모 도시 자동 생성 + NavMesh 베이크
    ///  · Clear Scene     — 모든 GameObject 삭제
    ///  · Bake NavMesh    — 현재 씬 NavMesh 재베이크
    /// </summary>
    public static class SceneBuilder3D
    {
        private const string K = "Assets/ThirdParty/Kenney3D/";

        [MenuItem("Tools/배달왕 3D/Setup Demo City", priority = 10)]
        public static void BuildDemoCity()
        {
            var scene = SceneManager.GetActiveScene();
            ClearAll();

            SetupLight();
            SetupCamera();
            var ground = CreateGround();
            CreateBuildings();
            CreateRoads();
            var vehicle = CreateVehicle();
            CreateHUD(vehicle);

            // NavMesh 베이크 — 모든 객체 배치 후
            BakeNavMesh(ground);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("<color=#2A9D8F>✅ 데모 도시 세팅 완료. Play 누르고 화면 클릭 → 차량이 NavMesh로 자율 주행</color>");
        }

        [MenuItem("Tools/배달왕 3D/Bake NavMesh", priority = 20)]
        public static void RebakeNavMesh()
        {
            var surface = Object.FindFirstObjectByType<NavMeshSurface>();
            if (surface == null) { Debug.LogWarning("NavMeshSurface 없음 — 먼저 Setup Demo City 실행"); return; }
            surface.BuildNavMesh();
            Debug.Log("🔄 NavMesh 재베이크 완료");
        }

        [MenuItem("Tools/배달왕 3D/Clear Scene", priority = 30)]
        public static void ClearScene()
        {
            if (!EditorUtility.DisplayDialog("씬 정리", "모든 GameObject를 삭제할까요?", "삭제", "취소")) return;
            ClearAll();
            Debug.Log("🧹 씬 정리 완료");
        }

        // ============================================================
        // 빌더 헬퍼
        // ============================================================
        private static void ClearAll()
        {
            var scene = SceneManager.GetActiveScene();
            foreach (var go in scene.GetRootGameObjects()) Object.DestroyImmediate(go);
        }

        private static void SetupLight()
        {
            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.color = new Color(1f, 0.96f, 0.86f);
            light.shadows = LightShadows.Soft;
            lightGO.transform.eulerAngles = new Vector3(50f, -30f, 0f);
        }

        private static void SetupCamera()
        {
            var camGO = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGO.AddComponent<Camera>();
            cam.transform.position = new Vector3(0, 30, -22);
            cam.transform.eulerAngles = new Vector3(55, 0, 0);
            cam.backgroundColor = new Color(0.55f, 0.75f, 0.95f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.fieldOfView = 50;
            camGO.AddComponent<AudioListener>();
        }

        private static GameObject CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(5, 1, 5); // 50x50 units
            var renderer = ground.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = MakeMaterial(new Color(0.32f, 0.34f, 0.38f), "M_Asphalt");
            return ground;
        }

        private static void CreateBuildings()
        {
            // 8개 빌딩 — 도시 느낌 확장, 크기 키움
            string[] models = {
                "building-a", "building-b", "building-c", "building-d",
                "building-e", "building-f", "building-g", "building-h"
            };
            Vector3[] positions = {
                new(-15, 0, -15), new( 15, 0, -15), new(-18, 0,   0), new( 18, 0,   0),
                new(-15, 0,  15), new( 15, 0,  15), new(  0, 0, -18), new(  0, 0,  18),
            };
            for (int i = 0; i < positions.Length; i++)
            {
                var b = LoadFBX($"{K}CityCommercial/Models/FBX format/{models[i]}.fbx");
                if (b == null) continue;
                b.transform.position = positions[i];
                b.transform.localScale = Vector3.one * 5f; // 학생이 잘 보이게 크게
                b.name = $"Building_{models[i]}";
                EnsureCollider(b);
            }
        }

        private static void CreateRoads()
        {
            // 가로·세로 십자 도로 (시각용, NavMesh는 평면 전체 사용)
            for (int i = -3; i <= 3; i++)
            {
                PlaceRoad($"{K}CityRoads/Models/FBX format/road-straight.fbx",
                          new Vector3(i * 4f, 0.01f, 0), Quaternion.identity);
                PlaceRoad($"{K}CityRoads/Models/FBX format/road-straight.fbx",
                          new Vector3(0, 0.01f, i * 4f), Quaternion.Euler(0, 90, 0));
            }
            // 교차로
            PlaceRoad($"{K}CityRoads/Models/FBX format/road-crossroad.fbx",
                      new Vector3(0, 0.01f, 0), Quaternion.identity);
        }

        private static void PlaceRoad(string fbxPath, Vector3 pos, Quaternion rot)
        {
            var road = LoadFBX(fbxPath);
            if (road == null) return;
            road.transform.position = pos;
            road.transform.rotation = rot;
            road.transform.localScale = Vector3.one * 2f;
            road.name = "Road";
        }

        private static DeliveryVehicle CreateVehicle()
        {
            var car = LoadFBX($"{K}CarKit/Models/FBX format/delivery.fbx");
            if (car == null)
            {
                car = GameObject.CreatePrimitive(PrimitiveType.Cube);
                car.transform.localScale = new Vector3(1.5f, 1f, 2f);
            }
            car.name = "DeliveryVehicle";
            car.transform.position = new Vector3(0, 0.5f, -3);
            car.transform.localScale = Vector3.one * 3f; // 키워서 가시성 ↑

            var agent = car.AddComponent<NavMeshAgent>();
            agent.baseOffset = 0f;
            agent.height = 1.5f;
            agent.radius = 0.7f;

            var vehicle = car.AddComponent<DeliveryVehicle>();
            var click = car.AddComponent<ClickToMove>();
            WireRef(click, "vehicle", vehicle);
            return vehicle;
        }

        private static void CreateHUD(DeliveryVehicle vehicle)
        {
            var hud = new GameObject("HUD");
            var h = hud.AddComponent<SimpleHUD3D>();
            WireRef(h, "vehicle", vehicle);
        }

        private static void BakeNavMesh(GameObject ground)
        {
            var surface = ground.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
        }

        // ============================================================
        // 유틸
        // ============================================================
        private static GameObject LoadFBX(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) { Debug.LogWarning($"FBX 없음: {path}"); return null; }
            return (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        }

        private static void EnsureCollider(GameObject go)
        {
            if (go.GetComponentInChildren<Collider>() != null) return;
            // MeshCollider 자식 메쉬에 추가
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
            {
                var col = mf.gameObject.AddComponent<MeshCollider>();
                col.convex = false;
            }
        }

        private static Material MakeMaterial(Color color, string name)
        {
            // URP Lit 셰이더 사용
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = color;
            mat.name = name;
            return mat;
        }

        private static void WireRef(Object target, string propName, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(propName);
            if (prop != null) { prop.objectReferenceValue = value; so.ApplyModifiedProperties(); }
        }
    }
}
#endif
