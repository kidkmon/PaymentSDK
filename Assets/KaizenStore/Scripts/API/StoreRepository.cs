using System.Collections.Generic;
using System.Threading.Tasks;

namespace KaizenStore
{
    public class StoreRepository : IStoreRepository
    {
        private readonly IStoreAPI _storeApi;
        private List<StoreItem> _itemsCache;

        public StoreRepository(IStoreAPI storeApi)
        {
            _storeApi = storeApi;
        }

        public async Task<List<StoreItem>> GetStoreItems()
        {
            if (_itemsCache != null) return _itemsCache;

            var response = await _storeApi.GetStoreItemsAsync();
            if (!response.IsSuccess)
            {
                throw new StoreException(response.ErrorMessage, response.StatusCode);
            }
            _itemsCache = response.Data;
            return _itemsCache;
        }

        public async Task<Wallet> GetWalletBalance()
        {
            var response = await _storeApi.GetWalletBalanceAsync();
            if (!response.IsSuccess)
            {
                throw new StoreException(response.ErrorMessage, response.StatusCode);
            }
            return response.Data;
        }

        public async Task<Transaction> CreatePurchase(string itemId, string walletAddress)
        {
            var requestDto = new PurchaseRequest { itemId = itemId, wallet = walletAddress };
            var response = await _storeApi.CreatePurchaseAsync(requestDto);
            if (!response.IsSuccess)
            {
                throw new StoreException(response.ErrorMessage, response.StatusCode);
            }
            return response.Data;
        }

        public async Task<TransactionStatusResponse> GetTransactionStatus(string txId)
        {
            var response = await _storeApi.GetTransactionStatusAsync(txId);
            if (!response.IsSuccess)
            {
                throw new StoreException(response.ErrorMessage, response.StatusCode);
            }
            return response.Data;
        }
    }
}
