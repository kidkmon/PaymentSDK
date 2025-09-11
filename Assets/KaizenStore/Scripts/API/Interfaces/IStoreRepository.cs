using System.Threading.Tasks;
using System.Collections.Generic;

namespace KaizenStore
{
    public interface IStoreRepository
    {
        Task<List<StoreItem>> GetStoreItems();
        Task<Wallet> GetWalletBalance();
        Task<Transaction> CreatePurchase(string itemId, string walletAddress);
        Task<TransactionStatusResponse> GetTransactionStatus(string txId);
    }
}
