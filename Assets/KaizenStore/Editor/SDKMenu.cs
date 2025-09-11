using UnityEditor;
using UnityEngine;

namespace KaizenStore
{
    public class SDKMenu
    {
        [MenuItem("KaizenStore/Create/SDK Configuration")]
        public static void CreateSDKConfiguration()
        {
            MockAPIConfiguration asset = ScriptableObject.CreateInstance<MockAPIConfiguration>();

            if (!AssetDatabase.IsValidFolder("Assets/KaizenStore/Resources"))
            {
                AssetDatabase.CreateFolder("Assets/KaizenStore", "Resources");
            }

            AssetDatabase.CreateAsset(asset, "Assets/KaizenStore/Resources/MockAPIConfiguration.asset");
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
        }
    }
}
