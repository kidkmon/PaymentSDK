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
        [SerializeField] private GameObject _itemPopupContainer;

        private StoreItem _storeItem;
        private bool _canPurchase;

        public void Setup(StoreItem item, Action<string> onBuyClickedCallback)
        {
            _storeItem = item;
            _canPurchase = KaizenStore.Instance.CanBuyItem(item.price);

            _itemPopupContainer.SetActive(true);
            _name.text = item.name;
            _description.text = item.description;
            _priceText.text = $"{item.price}";
            _iconImage.sprite = LoadSpriteHelper.Load("CardsSpriteSheet", item.image);

            RemoveButtonsHandlers();
            SetupButtonsHandlers(onBuyClickedCallback);
        }

        private void SetupButtonsHandlers(Action<string> onBuyClickedCallback)
        {
            _buyButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance.PlayClickSound();
                    if (_canPurchase)
                    {
                        onBuyClickedCallback?.Invoke(_storeItem.id);
                        _itemPopupContainer.SetActive(false);
                    }
                    else
                    {
                        ToastMessage.Instance.Show("Not enough coins!");
                    }
                });

            _closeButton.onClick.AddListener(OnCloseButton);
        }

        private void RemoveButtonsHandlers()
        {
            _buyButton.onClick.RemoveAllListeners();
            _closeButton.onClick.RemoveAllListeners();
        }

        private void OnCloseButton()
        {
            AudioManager.Instance.PlayClickSound();
            gameObject.SetActive(false);
        }
    }
}
