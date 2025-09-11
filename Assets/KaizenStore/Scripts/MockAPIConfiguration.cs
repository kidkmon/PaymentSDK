using UnityEngine;

namespace KaizenStore
{
    [CreateAssetMenu(fileName = "APIConfig", menuName = "KaizenStore/API Configuration")]
    public class MockAPIConfiguration : ScriptableObject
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
