using System.Collections.Generic;
using System.Threading.Tasks;

namespace KaizenStore
{
    public class StoreService
    {
        private readonly IStoreRepository _storeRepository;
        private List<StoreItem> _cachedItems;

        public StoreService(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task LoadStoreItemsAsync()
        {
            _cachedItems = await _storeRepository.GetStoreItems();
        }

        public IReadOnlyList<StoreItem> GetAvailableItems() => _cachedItems;
        public StoreItem GetItemById(string id) => _cachedItems?.Find(item => item.id == id);
    }
}
