using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KaizenStore
{
    public class StoreItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Button _buyButton;

        public void Setup(StoreItem item, Action<string> onBuyClickedCallback)
        {
            _nameText.text = item.name;
            _descriptionText.text = item.description;
            _priceText.text = $"{item.price} Gold";

            _buyButton.onClick.RemoveAllListeners();
            _buyButton.onClick.AddListener(() => onBuyClickedCallback?.Invoke(item.id));
        }

        public Button GetBuyButton() => _buyButton;
    }
}
