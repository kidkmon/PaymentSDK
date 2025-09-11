using System.Threading.Tasks;

namespace KaizenStore
{
    public class WalletService
    {
        private readonly IStoreRepository _storeRepository;
        private Wallet _wallet;

        public Wallet Wallet => _wallet;

        public WalletService(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task LoadBalanceAsync()
        {
            _wallet = await _storeRepository.GetWalletBalance();
        }

        public bool HasEnoughFunds(int price)
        {
            return _wallet.balance >= price;
        }

        public void DeductBalance(int amount)
        {
            if (HasEnoughFunds(amount))
            {
                _wallet.balance -= amount;
            }
        }

        public void AddBalance(int amount)
        {
            _wallet.balance += amount;
        }
    }
}
