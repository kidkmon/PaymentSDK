using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace KaizenStore
{
    public class MockApiService
    {
        private readonly SDKConfiguration _config;
        private readonly Dictionary<string, (string finalStatus, int pollCount)> _mockTransactionStates = new();

        public MockApiService(SDKConfiguration config)
        {
            _config = config;
        }

        public async Task<List<StoreItem>> GetStoreItemsAsync()
        {
            TextAsset jsonFile = Resources.Load<TextAsset>("MockAPI/store_items");
            var wrappedItems = JsonUtility.FromJson<JsonHelperWrapper<StoreItem>>("{\"items\":" + jsonFile.text + "}");
            await Task.Delay(Random.Range(100, 250));
            return wrappedItems.items;
        }

        public async Task<Wallet> GetWalletBalanceAsync()
        {
            TextAsset jsonFile = Resources.Load<TextAsset>("MockAPI/wallet_balance");
            var wallet = JsonUtility.FromJson<Wallet>(jsonFile.text);
            await Task.Delay(Random.Range(80, 200));
            return wallet;
        }

        public async Task<Transaction> CreatePurchaseAsync(string itemId, int price)
        {
            await Task.Delay(Random.Range(150, 300));
            string txId = $"tx-{System.Guid.NewGuid().ToString()[..4]}";

            // Simulte the final status with 85% chance of success
            string finalStatus = Random.value > 0.15f ? "confirmed" : "failed";
            _mockTransactionStates[txId] = (finalStatus, 0);

            return new Transaction { txId = txId, status = "pending", itemId = itemId, amount = price };
        }

        public async Task<Transaction> GetTransactionStatusAsync(string txId)
        {
            await Task.Delay(Random.Range(_config.minProcessingDelayMs, _config.maxProcessingDelayMs));

            if (_mockTransactionStates.TryGetValue(txId, out var state))
            {
                // Return "pending" status for the first two polls
                if (state.pollCount < 2)
                {
                    _mockTransactionStates[txId] = (state.finalStatus, state.pollCount + 1);
                    return new Transaction { txId = txId, status = "pending" };
                }

                // After two polls, return the final status
                return new Transaction { txId = txId, status = state.finalStatus };
            }

            // Transaction ID not found, return failed status
            return new Transaction { txId = txId, status = "failed" };
        }
    }
}
