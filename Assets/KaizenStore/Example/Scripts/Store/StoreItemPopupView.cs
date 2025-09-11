using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KaizenStore
{
    public class StoreItemPopupView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _name;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _buyButton;
        [SerializeField] private Button _closeButton;

        private StoreItem _storeItem;
        private bool _canPurchase;

        public Action<string> OnBuyButtonClicked;
        public event Action<int> OnPurchaseSuccess;
        public event Action OnPurchaseFailed;

        public void Setup(StoreItem item, bool canPurchase, Action<string> onBuyClickedCallback)
        {
            _storeItem = item;
            _canPurchase = canPurchase;

            _name.text = item.name;
            _description.text = item.description;
            _priceText.text = $"{item.price}";
            _iconImage.sprite = Resources.Load<Sprite>(item.image);
            _buyButton.gameObject.SetActive(_canPurchase);

            SetupButtonsHandlers(onBuyClickedCallback);
        }

        private void SetupButtonsHandlers(Action<string> onBuyClickedCallback)
        {
            if (_canPurchase) _buyButton.onClick.AddListener(() => onBuyClickedCallback?.Invoke(_storeItem.id));
            _closeButton.onClick.AddListener(OnCloseButton);
        }

        public void OnCloseButton()
        {
            AudioManager.Instance.PlayClickSound();
            gameObject.SetActive(false);
        }
    }
}
