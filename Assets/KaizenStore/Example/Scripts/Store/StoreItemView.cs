using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KaizenStore
{
    public class StoreItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _buyButton;

        public void Setup(StoreItem item, Action<string> onBuyClickedCallback)
        {
            _nameText.text = item.name;
            _priceText.text = $"{item.price}";
            _iconImage.sprite = LoadSpriteHelper.Load("CardsSpriteSheet", item.image);

            _buyButton.onClick.RemoveAllListeners();
            _buyButton.onClick.AddListener(() => onBuyClickedCallback?.Invoke(item.id));
        }

        public Button GetBuyButton() => _buyButton;
    }
}
