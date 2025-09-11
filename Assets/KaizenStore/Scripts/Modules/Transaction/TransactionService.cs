using System;
using System.Threading.Tasks;
using UnityEngine;

namespace KaizenStore
{
    public enum TransactionStatus
    {
        Pending,
        Confirmed,
        Failed
    }

    public class TransactionService
    {
        private readonly IStoreRepository _storeRepository;
        private readonly WalletService _walletService;
        private readonly InventoryService _inventoryService;
        private readonly StoreService _storeService;

        public event Action<string, TransactionStatus> OnTransactionStatusChanged;

        public TransactionService(IStoreRepository repo, WalletService wallet, InventoryService inventory, StoreService store)
        {
            _storeRepository = repo;
            _walletService = wallet;
            _inventoryService = inventory;
            _storeService = store;
        }

        public async Task ProcessPurchase(string itemId)
        {
            StoreItem itemToBuy = _storeService.GetItemById(itemId);
            if (itemToBuy == null || !_walletService.HasEnoughFunds(itemToBuy.price))
            {
                OnTransactionStatusChanged?.Invoke(null, TransactionStatus.Failed);
                return;
            }

            try
            {
                string walletAddress = _walletService.Wallet.address;
                Transaction transaction = await _storeRepository.CreatePurchase(itemId, walletAddress);

                string txId = transaction.txId;
                OnTransactionStatusChanged?.Invoke(txId, TransactionStatus.Pending);
                await ResolveTransaction(txId, itemToBuy);
            }
            catch (StoreException e)
            {
                Debug.LogError($"[TransactionService] Error creating purchase: {e.Message} (Status: {e.StatusCode})");
                OnTransactionStatusChanged?.Invoke(null, TransactionStatus.Failed);
            }
        }

        private async Task ResolveTransaction(string txId, StoreItem purchasedItem)
        {
            while (true)
            {
                try
                {
                    var currentStatus = await _storeRepository.GetTransactionStatus(txId);
                    if (currentStatus.status == "confirmed")
                    {
                        var inventoryItem = new InventoryItem
                        {
                            id = purchasedItem.id,
                            name = purchasedItem.name,
                            description = purchasedItem.description,
                            image = purchasedItem.image
                        };

                        _walletService.DeductBalance(purchasedItem.price);
                        _inventoryService.AddItem(inventoryItem);
                        OnTransactionStatusChanged?.Invoke(txId, TransactionStatus.Confirmed);
                        break;
                    }
                    if (currentStatus.status == "failed")
                    {
                        OnTransactionStatusChanged?.Invoke(txId, TransactionStatus.Failed);
                        break;
                    }

                    // If status is pending, loop next iteration
                }
                catch (StoreException e)
                {
                    Debug.LogError($"[TransactionService] Error polling status: {e.Message} (Status: {e.StatusCode})");
                    OnTransactionStatusChanged?.Invoke(txId, TransactionStatus.Failed);
                    break;
                }
            }
        }
    }
}
