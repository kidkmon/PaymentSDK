using UnityEngine;

namespace KaizenStore
{
    [CreateAssetMenu(fileName = "APIConfig", menuName = "KaizenStore/API Configuration")]
    public class MockAPIConfiguration : ScriptableObject
    {
        [Header("Mock API Settings")]
        [Tooltip("Minimum delay in milliseconds to simulate transaction processing.")]
        [Range(500, 3000)]
        public int MinProcessingDelayMs = 800;

        [Tooltip("Maximum delay in milliseconds to simulate transaction processing.")]
        [Range(500, 3000)]
        public int MaxProcessingDelayMs = 1500;

        [Tooltip("Probability of simulating a network or server failure (0.0 to 1.0).")]
        [Range(0f, 1f)]
        public float FailureRate = 0.15f;
    }
}
