using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace KaizenStore
{
    public sealed class KaizenStore
    {
        private static readonly Lazy<KaizenStore> lazyInstance = new(() => new KaizenStore());
        public static KaizenStore Instance => lazyInstance.Value;

        private StoreService _storeService;
        private WalletService _walletService;
        private InventoryService _inventoryService;
        private TransactionService _transactionService;
        private bool _isInitialized = false;

        public event Action<Wallet> OnBalanceUpdated;
        public event Action<IReadOnlyList<InventoryItem>> OnInventoryUpdated;
        public event Action<string, TransactionStatus, string> OnTransactionUpdate;

        private KaizenStore() { }

        public async Task InitializeAsync(MockAPIConfiguration config)
        {
            if (_isInitialized) return;

            IStoreAPI storeApi = new MockStoreAPI(config);
            IStoreRepository storeRepository = new StoreRepository(storeApi);

            _inventoryService = new InventoryService();
            _walletService = new WalletService(storeRepository);
            _storeService = new StoreService(storeRepository);
            _transactionService = new TransactionService(storeRepository, _walletService, _inventoryService, _storeService);

            try
            {
                _inventoryService.LoadInventory();
                await Task.WhenAll(_storeService.LoadStoreItemsAsync(), _walletService.LoadBalanceAsync());
            }
            catch (StoreException e)
            {
                Debug.LogError($"[KaizenStore] Failed to initialize: {e.Message}");
                return;
            }

            _transactionService.OnTransactionStatusChanged += HandleTransactionStatusChange;

            _isInitialized = true;
            Debug.Log("[KaizenStore] KaizenStore Initialized.");
        }

        public IReadOnlyList<StoreItem> GetItems() => _storeService.GetAvailableItems();
        public Wallet GetWallet() => _walletService.Wallet;
        public bool CanBuyItem(int price) => _walletService.HasEnoughFunds(price);
        public IReadOnlyList<InventoryItem> GetInventory() => _inventoryService.OwnedItems;

        public async Task Purchase(string itemId)
        {
            if (!_isInitialized)
            {
                Debug.LogError("[KaizenStore] Store must be initialized before making a purchase.");
                return;
            }
            await _transactionService.ProcessPurchase(itemId);
        }

        public void AddBalance(int amount)
        {
            if (!_isInitialized)
            {
                Debug.LogError("[KaizenStore] Store must be initialized before adding cash.");
                return;
            }
            _walletService.AddBalance(amount);
            OnBalanceUpdated?.Invoke(GetWallet());
        }

        public void ResetInventory()
        {
            if (!_isInitialized)
            {
                Debug.LogError("[KaizenStore] Store must be initialized before resetting inventory.");
                return;
            }
            _inventoryService.ResetInventory();
            OnInventoryUpdated?.Invoke(GetInventory());
        }

        private void HandleTransactionStatusChange(string txId, TransactionStatus status)
        {
            string message = "";
            if (status == TransactionStatus.Confirmed)
            {
                message = "Purchase Successful!";
                AudioManager.Instance.PlayBuyItemSound();
                OnBalanceUpdated?.Invoke(GetWallet());
                OnInventoryUpdated?.Invoke(GetInventory());
            }
            else if (status == TransactionStatus.Failed)
            {
                message = "Purchase Failed.\nPlease try again.";
            }

            OnTransactionUpdate?.Invoke(txId, status, message);
        }
    }
}
