# StoreSDK - Documentation
**Version:** 1.0  
**Engine:** Unity 6.0+

## 📹 Demonstration

> Check the demonstration video:

- 🎥  [Drive](https://drive.google.com/file/d/1B4a4O-8hXhBLqKboMYpo1saudzqscDBL/view?usp=sharing)

---

## 📋 Overview

KaizenStore is an Unity Mock Payment SDK and has the following features:

* **Mock API:** Simulates a complete REST API backend using local JSON files and artificial delays, requiring no network connection.
* **Service-Oriented Architecture:** Logic is cleanly separated into services for Transactions, Wallet, Store, and Inventory.
* **Repository Pattern:** Decouples business logic from the data source, making the system highly modular and testable.
* **Reactive UI:** Exposes events for UI to subscribe to, allowing for efficient, decoupled UI updates.
* **Realistic Error Handling:** Simulates real-world API responses, including success and failure states (e.g., 404 Not Found, 503 Service Unavailable).
* **Configurable:** Uses a ScriptableObject to allow for easy configuration of simulated network delays or route failures.
* **Example Scene:** Includes a fully-wired example scene demonstrating the end-to-end user flow.

## 📁 Project Structure

The SDK is organized within the `Assets/KaizenStore` directory for easy portability.

* Assets/KaizenStore/
  * `Editor/`: Custom Editor to easily set API configuration.
  * `Example/`: A complete example scene, prefabs, and UI scripts.     
  * `Resources/`: Mock JSON data files and APIConfiguration asset.
  * `Scripts/`: API, Modules, Utils files.
    * `API/`: API contracts, repository    
    * `Modules/`: Business logic
      *  `Inventory/`
      *  `Store/`
      *  `Transaction/`
      *  `Wallet/`
    * `Utils`: Helper classes

## 💻 Setup Guide

1.  **Import:** the `KaizenStore` folder into your Unity project's `Assets` directory.
2.  **Configuration:**
    * Navigate to `Assets/KaizenStore/Resources`.
    * If a `MockAPIConfiguration.asset` does not exist, create one via `Assets > KaizenStore > Create > SDK Configuration`.
    * Select this asset to adjust the mock API's configuration in the Inspector.
3.  **Data Files:** The mock data is sourced from JSON files located in `Assets/KaizenStore/Resources/MockAPI`. You can edit `store_items.json` and `wallet_balance.json` to change the store's initial state.
4.  **Run the Example:**
    * Open the example scene located at `Assets/KaizenStore/Example/Scenes/StoreExample.unity`.
    * Ensure the `StoreController` GameObject in the scene has its `Api Config` field linked to the `MockAPIConfiguration.asset`.
    * Press Play to run the end-to-end demonstration.

## 📑 API Usage

All interaction with the SDK is done through the `KaizenStore.Instance` singleton. The API is designed to be simple and direct, focusing on the following core members:

* **`InitializeAsync(config)`** \
    Asynchronous method to prepare the SDK by loading all necessary data. It must be called once before any other interaction.

* **`GetItems()`, `GetBalance()`, `GetInventory()`** \
    Get the current state of the store, such as the list of items for sale, and the player's balance and inventory, to display in your UI.

* **`Purchase(itemId)`** \
    Asynchronous method to start the purchase flow for a specific item. The result of the transaction is communicated via events.

* **`OnTransactionUpdate`, `OnBalanceUpdated`, `OnInventoryUpdated`** \
   Subscribe to these events to be notified of state changes, such as a confirmed or failed transaction, allowing your UI to respond automatically without needing to manually check the state.

## 🛠️ Architectural Decisions

The SDK was built with the following design principles to ensure modularity and robustness:

* **Repository Pattern (`StoreRepository`)** \
    The Repository layer was used to completely separate the business logic (the "why" of the operations) from the data access logic (the "how" to get the data), making the code modular and easy to test.

* **Realistic API Responses (`APIResponse<T>`)** \
    The simulated API calls return an `APIResponse<T>` object instead of direct data. This allows for a realistic simulation of the success and failure of a real API (e.g., 404 or 503 errors), resulting in a more robust system with explicit error handling.

* **Facade Singleton (`KaizenStore.Instance`)**
    A Singleton was chosen as the main entry point for the SDK due to its simplicity and ease of use, a common pattern in Unity. The internal dependencies are configured manually at initialization to maintain control without adding complexity.

* **Specialized UI Views (`StoreItemView`)**
    The user interface logic was divided into specialized components to prevent a single class (`StoreView`) from being overloaded with multiple responsibilities, following the Single Responsibility Principle.



