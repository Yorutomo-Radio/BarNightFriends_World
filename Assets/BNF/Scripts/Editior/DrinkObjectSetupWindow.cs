using BNF.Scripts.Bottle;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Components;

namespace BNF.Scripts.Editior
{
    public class DrinkObjectSetupWindow : EditorWindow
    {
        private enum SetupType { Glass, Bottle }
        private SetupType _setupType = SetupType.Glass;

        private const string LiquidSystemPrefabPath = "Assets/BNF/Prefabs/LiquidSystem.prefab";
        private const string WaterFallParticlePrefabPath = "Assets/BNF/Prefabs/WaterFallParticle.prefab";

        [MenuItem("Tools/Drink Object Setup")]
        public static void ShowWindow()
        {
            GetWindow<DrinkObjectSetupWindow>("Drink Object Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Drink Object Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            _setupType = (SetupType)EditorGUILayout.EnumPopup("Type", _setupType);
            EditorGUILayout.Space();

            if (Selection.activeGameObject == null)
            {
                EditorGUILayout.HelpBox("GameObjectを選択してください", MessageType.Warning);
                return;
            }

            EditorGUILayout.LabelField("対象", Selection.activeGameObject.name);
            EditorGUILayout.Space();

            if (GUILayout.Button("Setup"))
            {
                Setup(Selection.activeGameObject, _setupType);
            }
        }

        private void Setup(GameObject target, SetupType type)
        {
            Undo.RegisterFullObjectHierarchyUndo(target, "Drink Object Setup");

            if (type == SetupType.Glass)
                SetupGlass(target);
            else
                SetupBottle(target);

            Debug.Log($"[DrinkObjectSetup] {target.name} を {type} としてセットアップしました");
        }

        private void SetupGlass(GameObject target)
        {
            // VRCPickup追加
            AddComponentIfNotExists<VRCPickup>(target);

            // LiquidSystem Prefabを子に追加
            AddPrefabChildIfNotExists(target, LiquidSystemPrefabPath, "LiquidSystem");
        }

        private void SetupBottle(GameObject target)
        {
            // VRCPickup追加
            AddComponentIfNotExists<VRCPickup>(target);

            // IsPourBottle追加
            AddComponentIfNotExists<IsPourBottle>(target);

            // BottleMain追加
            AddComponentIfNotExists<BottleMain>(target);

            // WaterFallParticle Prefabを子に追加
            AddPrefabChildIfNotExists(target, WaterFallParticlePrefabPath, "WaterFallParticle");
        }

        private void AddComponentIfNotExists<T>(GameObject target) where T : Component
        {
            if (target.GetComponent<T>() == null)
                Undo.AddComponent<T>(target);
        }

        private void AddPrefabChildIfNotExists(GameObject parent, string prefabPath, string childName)
        {
            // 既に同名の子があればスキップ
            if (parent.transform.Find(childName) != null)
            {
                Debug.LogWarning($"[DrinkObjectSetup] {childName} は既に存在します。スキップしました。");
                return;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError($"[DrinkObjectSetup] Prefabが見つかりません: {prefabPath}");
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.transform);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            Undo.RegisterCreatedObjectUndo(instance, $"Add {childName}");
        }
    }
}