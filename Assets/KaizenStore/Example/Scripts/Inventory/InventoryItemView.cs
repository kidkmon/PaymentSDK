using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KaizenStore
{
    public class InventoryItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _itemNameText;
        [SerializeField] private Image _iconImage;

        public void Setup(string itemName, string iconImage)
        {
            _itemNameText.text = itemName;
            _iconImage.sprite = LoadSpriteHelper.Load("CardsSpriteSheet", iconImage);
        }
    }
}
