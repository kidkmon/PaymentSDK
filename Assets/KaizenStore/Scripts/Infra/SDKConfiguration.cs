using UnityEngine;

namespace KaizenStore
{
    [CreateAssetMenu(fileName = "KaizenSDKConfig", menuName = "KaizenStore/SDK Configuration")]
    public class SDKConfiguration : ScriptableObject
    {
        [Header("Mock API Settings")]
        [Tooltip("Minimum delay in milliseconds to simulate transaction processing.")]
        [Range(500, 3000)]
        public int minProcessingDelayMs = 800;

        [Tooltip("Maximum delay in milliseconds to simulate transaction processing.")]
        [Range(500, 3000)]
        public int maxProcessingDelayMs = 1500;
    }
}
