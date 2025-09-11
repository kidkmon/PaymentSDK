using UnityEngine;

namespace KaizenStore
{
    public class AudioManager : MonoBehaviour
    {
        private static AudioManager _instance;
        public static AudioManager Instance => _instance ??= FindFirstObjectByType<AudioManager>();

        [SerializeField] AudioClip _insertCoinSound;
        [SerializeField] AudioClip _buyItemSound;
        [SerializeField] AudioClip _clickSound;

        public void PlayInsertCoinSound() => AudioSource.PlayClipAtPoint(_insertCoinSound, Camera.main.transform.position, 0.5f);
        public void PlayBuyItemSound() => AudioSource.PlayClipAtPoint(_buyItemSound, Camera.main.transform.position, 0.5f);
        public void PlayClickSound() => AudioSource.PlayClipAtPoint(_clickSound, Camera.main.transform.position, 0.5f);
    }
}
