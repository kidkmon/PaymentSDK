using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace KaizenStore
{
    public sealed class KaizenStore
    {
        #region Singleton
        private static readonly Lazy<KaizenStore> lazyInstance = new Lazy<KaizenStore>(() => new KaizenStore());
        public static KaizenStore Instance => lazyInstance.Value;
        private KaizenStore() { }
        #endregion

        private StoreService _storeService;
        private WalletService _walletService;
        private InventoryService _inventoryService;
        private TransactionService _transactionService;
        private bool _isInitialized = false;

        public event Action<Wallet> OnBalanceUpdated;
        public event Action<IReadOnlyList<StoreItem>> OnInventoryUpdated;
        public event Action<string, TransactionStatus, string> OnTransactionUpdate;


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
        public Wallet GetBalance() => _walletService.Wallet;
        public IReadOnlyList<StoreItem> GetInventory() => _inventoryService.OwnedItems;

        public async Task Purchase(string itemId)
        {
            if (!_isInitialized)
            {
                Debug.LogError("[KaizenStore] Store must be initialized before making a purchase.");
                return;
            }
            await _transactionService.ProcessPurchase(itemId);
        }

        private void HandleTransactionStatusChange(string txId, TransactionStatus status)
        {
            string message = "";
            if (status == TransactionStatus.Confirmed)
            {
                message = "Purchase Successful!";
                OnBalanceUpdated?.Invoke(GetBalance());
                OnInventoryUpdated?.Invoke(GetInventory());
            }
            else if (status == TransactionStatus.Failed)
            {
                message = "Purchase Failed. Please try again.";
            }

            OnTransactionUpdate?.Invoke(txId, status, message);
        }
    }
}
