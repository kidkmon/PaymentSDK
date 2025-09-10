using UnityEditor;
using UnityEngine;

namespace KaizenStore
{
    public class SDKMenu
    {
        [MenuItem("KaizenStore/Create/SDK Configuration")]
        public static void CreateSDKConfiguration()
        {
            SDKConfiguration asset = ScriptableObject.CreateInstance<SDKConfiguration>();

            if (!AssetDatabase.IsValidFolder("Assets/KaizenStore/Resources"))
            {
                AssetDatabase.CreateFolder("Assets/KaizenStore", "Resources");
            }

            AssetDatabase.CreateAsset(asset, "Assets/KaizenStore/Resources/KaizenSDKConfig.asset");
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
        }
    }
}
