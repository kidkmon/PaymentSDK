using UnityEngine;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace KaizenStore
{
    public class MockStoreAPI : IStoreAPI
{
    private readonly MockAPIConfiguration _config;
    private readonly Dictionary<string, (string finalStatus, int pollCount)> _mockTransactionStates = new();
    private List<StoreItem> _storeItemsCache;

    public MockStoreAPI(MockAPIConfiguration config)
    {
        _config = config;
    }

    public async Task<APIResponse<List<StoreItem>>> GetStoreItemsAsync()
    {
        if (Random.value < 0.05f)
        {
            return APIResponse<List<StoreItem>>.Failure("Failed to connect to store server.", 503);
        }

        if (_storeItemsCache == null)
        {
            TextAsset jsonFile = Resources.Load<TextAsset>("MockAPI/store_items");
            var wrappedItems = JsonUtility.FromJson<JsonHelperWrapper<StoreItem>>("{\"items\":" + jsonFile.text + "}");
            _storeItemsCache = wrappedItems.items;
        }
        
        await Task.Delay(Random.Range(100, 250));
        return APIResponse<List<StoreItem>>.Success(_storeItemsCache);
    }
    
    public async Task<APIResponse<Wallet>> GetWalletBalanceAsync()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("MockAPI/wallet_balance");
        var wallet = JsonUtility.FromJson<Wallet>(jsonFile.text);
        await Task.Delay(Random.Range(80, 200));
        return APIResponse<Wallet>.Success(wallet);
    }

    public async Task<APIResponse<Transaction>> CreatePurchaseAsync(PurchaseRequest request)
    {
        if (_storeItemsCache == null) await GetStoreItemsAsync();
        
        bool itemFound = _storeItemsCache?.Any(item => item.id == request.itemId) ?? false;
        if (!itemFound)
        {
            return APIResponse<Transaction>.Failure($"Item with ID '{request.itemId}' not found.", 404);
        }

        int itemPrice = _storeItemsCache.First(i => i.id == request.itemId).price;
        
        await Task.Delay(Random.Range(150, 300));
        string txId = $"tx-{System.Guid.NewGuid().ToString()[..4]}";
        string finalStatus = Random.Range(0f, 1f) > _config.FailureRate ? "confirmed" : "failed";
        _mockTransactionStates[txId] = (finalStatus, 0);

        var transaction = new Transaction { txId = txId, status = "pending", itemId = request.itemId, amount = itemPrice };
        return APIResponse<Transaction>.Success(transaction, 201);
    }

    public async Task<APIResponse<TransactionStatusResponse>> GetTransactionStatusAsync(string txId)
    {
        await Task.Delay(Random.Range(_config.MinProcessingDelayMs, _config.MaxProcessingDelayMs));

        if (_mockTransactionStates.TryGetValue(txId, out var state))
        {
            if (state.pollCount < 2)
            {
                _mockTransactionStates[txId] = (state.finalStatus, state.pollCount + 1);
                return APIResponse<TransactionStatusResponse>.Success(new TransactionStatusResponse { txId = txId, status = "pending" });
            }
            return APIResponse<TransactionStatusResponse>.Success(new TransactionStatusResponse { txId = txId, status = state.finalStatus });
        }
        
        return APIResponse<TransactionStatusResponse>.Failure($"Transaction '{txId}' not found.", 404);
    }
}
}
