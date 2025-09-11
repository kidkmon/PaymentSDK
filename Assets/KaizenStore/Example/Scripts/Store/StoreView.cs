using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KaizenStore
{
    public class StoreView : MonoBehaviour
    {
        [Header("Balance References")]
        [SerializeField] private TextMeshProUGUI _balanceText;
        [SerializeField] private Image _balanceImage;

        [Header("Status References")]
        [SerializeField] private TextMeshProUGUI _statusText;

        [Header("Store References")]
        [SerializeField] private Button _addCashButton;

        [Header("Inventory References")]
        [SerializeField] private Button _resetInventoryButton;

        [Header("Containers")]
        [SerializeField] private RectTransform _storeItemsContainer;
        [SerializeField] private RectTransform _inventoryItemsContainer;
        [SerializeField] private Button[] _buyButtonsToDisable;

        [Header("UI Prefabs")]
        [SerializeField] private StoreItemView _storeItemPrefab;
        [SerializeField] private InventoryItemView _inventoryItemPrefab;

        [Header("Popup")]
        [SerializeField] private StoreItemPopupView _itemPopupView;

        public Action OnAddBalanceButtonClicked;
        public Action OnResetInventoryButtonClicked;

        void Start()
        {
            _itemPopupView.gameObject.SetActive(false);
            _addCashButton.gameObject.SetActive(true);
            _resetInventoryButton.gameObject.SetActive(true);

            _addCashButton.onClick.AddListener(() => OnAddBalanceButtonClicked?.Invoke());
            _resetInventoryButton.onClick.AddListener(() => OnResetInventoryButtonClicked?.Invoke());
        }

        void OnEnable()
        {
            KaizenStore.Instance.OnBalanceUpdated += UpdateBalanceView;
            KaizenStore.Instance.OnInventoryUpdated += UpdateInventoryView;
            KaizenStore.Instance.OnTransactionUpdate += UpdateTransactionStatusView;
        }

        void OnDisable()
        {
            KaizenStore.Instance.OnBalanceUpdated -= UpdateBalanceView;
            KaizenStore.Instance.OnInventoryUpdated -= UpdateInventoryView;
            KaizenStore.Instance.OnTransactionUpdate -= UpdateTransactionStatusView;
        }

        public void PopulateInitialData()
        {
            RedrawStoreView();
            UpdateBalanceView(KaizenStore.Instance.GetWallet());
            UpdateInventoryView(KaizenStore.Instance.GetInventory());
            _statusText.text = "Kaizen Store!";
        }

        private void RedrawStoreView()
        {
            foreach (Transform child in _storeItemsContainer) Destroy(child.gameObject);

            var storeItems = KaizenStore.Instance.GetItems();
            var storeButtons = new List<Button>();

            foreach (var item in storeItems)
            {
                StoreItemView storeItem = Instantiate(_storeItemPrefab, _storeItemsContainer);
                storeItem.Setup(item, OpenStoreItemPopup);
                storeButtons.Add(storeItem.GetBuyButton());
            }
            _buyButtonsToDisable = storeButtons.ToArray();
        }

        private void UpdateBalanceView(Wallet wallet)
        {
            if (wallet != null)
            {
                _balanceText.text = $"Balance: {wallet.balance}";
                _balanceImage.sprite = Resources.Load<Sprite>(wallet.image);
            }
        }

        private void UpdateInventoryView(IReadOnlyList<InventoryItem> inventory)
        {
            foreach (Transform child in _inventoryItemsContainer) Destroy(child.gameObject);
            foreach (var item in inventory)
            {
                InventoryItemView inventoryItem = Instantiate(_inventoryItemPrefab, _inventoryItemsContainer);
                inventoryItem.Setup(item.name, item.image);
            }
        }

        private void UpdateTransactionStatusView(string txId, TransactionStatus status, string message)
        {
            _statusText.text = message;

            if (status == TransactionStatus.Pending)
            {
                SetBuyButtonsInteractable(false);
                _statusText.text = $"Processing transaction...";
            }
            else // Confirmed or Failed
            {
                SetBuyButtonsInteractable(true);
                StartCoroutine(ResetTransactionStatus());
            }
        }

        private void OpenStoreItemPopup(StoreItem item)
        {
            AudioManager.Instance.PlayClickSound();
            _itemPopupView.gameObject.SetActive(true);
            _itemPopupView.Setup(item, HandleBuyRequest);
        }

        private async void HandleBuyRequest(string itemId)
        {
            await KaizenStore.Instance.Purchase(itemId);
            _itemPopupView.gameObject.SetActive(false);
        }

        private void SetBuyButtonsInteractable(bool isInteractable)
        {
            foreach (var button in _buyButtonsToDisable)
            {
                if (button != null) button.interactable = isInteractable;
            }
        }

        private IEnumerator ResetTransactionStatus()
        {
            yield return new WaitForSeconds(2f);
            _statusText.text = "Kaizen Store!";
        }

    }
}
