using TMPro;
using UnityEngine;

namespace KaizenStore
{
    public class InventoryItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _itemNameText;

        public void Setup(string itemName)
        {
            _itemNameText.text = $"- {itemName}";
        }
    }
}
