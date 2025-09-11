using UnityEngine;

namespace KaizenStore
{
    public class StoreViewController : MonoBehaviour
    {
        [SerializeField] private MockAPIConfiguration _apiConfig;

        [SerializeField] private StoreView _storeView;

        async void Awake()
        {
            if (_apiConfig == null || _storeView == null)
            {
                Debug.LogError("API Configuration and StoreView must be assigned in the Inspector!");
                return;
            }

            await KaizenStore.Instance.InitializeAsync(_apiConfig);

            _storeView.PopulateInitialData();
            _storeView.OnAddBalanceButtonClicked += AddBalance;
            _storeView.OnResetInventoryButtonClicked += ResetInventory;
        }

        private void AddBalance()
        {
            AudioManager.Instance.PlayInsertCoinSound();
            KaizenStore.Instance.AddBalance(300);
        }
        
        private void ResetInventory()
        {
            AudioManager.Instance.PlayClickSound();
            KaizenStore.Instance.ResetInventory();
        }
    }
}
