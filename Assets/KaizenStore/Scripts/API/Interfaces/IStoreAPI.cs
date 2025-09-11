using System.Collections.Generic;
using System.Threading.Tasks;

namespace KaizenStore
{
    public interface IStoreAPI
    {
        Task<APIResponse<List<StoreItem>>> GetStoreItemsAsync();
        Task<APIResponse<Wallet>> GetWalletBalanceAsync();
        Task<APIResponse<Transaction>> CreatePurchaseAsync(PurchaseRequest request);
        Task<APIResponse<TransactionStatusResponse>> GetTransactionStatusAsync(string txId);
    }
}
