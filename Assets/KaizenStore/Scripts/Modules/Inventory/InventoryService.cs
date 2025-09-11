using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace KaizenStore
{
    public class InventoryService
    {
        private List<InventoryItem> _ownedItems = new();
        private readonly string _savePath;

        public IReadOnlyList<InventoryItem> OwnedItems => _ownedItems;

        public InventoryService()
        {
            _savePath = Path.Combine(Application.persistentDataPath, "store_inventory.json");
        }

        public void LoadInventory()
        {
            if (File.Exists(_savePath))
            {
                string json = File.ReadAllText(_savePath);
                var wrappedItems = JsonUtility.FromJson<JsonHelperWrapper<InventoryItem>>("{\"items\":" + json + "}");
                _ownedItems = wrappedItems.items ?? new List<InventoryItem>();
            }
        }

        public void AddItem(InventoryItem item)
        {
            _ownedItems.Add(item);
            SaveInventory();
        }

        private void SaveInventory()
        {
            string json = JsonUtility.ToJson(new JsonHelperWrapper<InventoryItem> { items = _ownedItems });
            json = json.Substring("{\"items\":".Length);
            json = json.Substring(0, json.Length - 1);
            File.WriteAllText(_savePath, json);
        }

        public void ResetInventory()
        {
            if (File.Exists(_savePath))
            {
                File.Delete(_savePath);
            }
            _ownedItems.Clear();
        }
    }
}
