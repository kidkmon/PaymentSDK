# StoreSDK - Documentation
**Version:** 1.0  
**Engine:** Unity 6.0+

## 🚀 WebGL Build

> Access the hosted WebGL version:

- 🎮 [Itch.io](https://kidkmon.itch.io/storesdk)

---

## 📋 Overview

KaizenStore is an Unity Mock Payment SDK and have the following features:

* **Mock API:** Simulates a complete REST API backend using local JSON files and artificial delays, requiring no network connection.
* **Service-Oriented Architecture:** Logic is cleanly separated into services for Transactions, Wallet, Store, and Inventory.
* **Repository Pattern:** Decouples business logic from the data source, making the system highly modular and testable.
* **Reactive UI:** Exposes events for UI to subscribe to, allowing for efficient, decoupled UI updates.
* **Realistic Error Handling:** Simulates real-world API responses, including success and failure states (e.g., 404 Not Found, 503 Service Unavailable).
* **Configurable:** Uses a ScriptableObject to allow for easy configuration of simulated network delays.
* **Example Scene:** Includes a fully-wired example scene demonstrating the end-to-end user flow.

## Project Structure

The SDK is organized within the `Assets/KaizenStore` directory for easy portability.

* Assets/KaizenStore/
  * API/              # Public-facing Facade (KaizenStore.cs)
  * Data/             # Data Models (StoreItem) and DTOs (PurchaseRequest)
  * Example/          # A complete example scene, prefabs, and UI scripts
  * Infrastructure/   # API contracts, Repository, Mock API, and configuration
  * Resources/        # Mock JSON data files and SDKConfiguration asset
  * Services/         # Business logic (TransactionService, WalletService, etc.)



