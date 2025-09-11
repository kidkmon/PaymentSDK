using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KaizenStore
{
    public class StoreView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _balanceText;
        [SerializeField] private TextMeshProUGUI _statusText;
        [SerializeField] private RectTransform _storeItemsContainer;
        [SerializeField] private RectTransform _inventoryItemsContainer;
        [SerializeField] private Button[] _buyButtonsToDisable;

        [Header("UI Prefabs")]
        [SerializeField] private StoreItemView _storeItemPrefab;
        [SerializeField] private InventoryItemView _inventoryItemPrefab;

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
            _statusText.text = "Welcome to the Kaizen Store!";
        }

        private void RedrawStoreView()
        {
            foreach (Transform child in _storeItemsContainer) Destroy(child.gameObject);

            var storeItems = KaizenStore.Instance.GetItems();
            var currency = KaizenStore.Instance.GetWallet()?.currency;
            var storeButtons = new List<Button>();

            foreach (var item in storeItems)
            {
                StoreItemView storeItem = Instantiate(_storeItemPrefab, _storeItemsContainer);
                storeItem.Setup(item, HandleBuyRequest);
                storeButtons.Add(storeItem.GetBuyButton());
            }
            _buyButtonsToDisable = storeButtons.ToArray();
        }

        private void UpdateBalanceView(Wallet wallet)
        {
            if (wallet != null)
                _balanceText.text = $"Balance: {wallet.balance} {wallet.currency}";
        }

        private void UpdateInventoryView(IReadOnlyList<StoreItem> inventory)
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
            }
        }

        private async void HandleBuyRequest(string itemId)
        {
            await KaizenStore.Instance.Purchase(itemId);
        }

        private void SetBuyButtonsInteractable(bool isInteractable)
        {
            foreach (var button in _buyButtonsToDisable)
            {
                if (button != null) button.interactable = isInteractable;
            }
        }
    }
}
