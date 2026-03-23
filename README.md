# 📦 Parcel Tracking System – POC

A **Proof of Concept** for a cloud-ready parcel tracking system built with **Clean Architecture** principles using **.NET**, **Azure Functions**, and **event-driven messaging**. This solution demonstrates domain-driven design (DDD), CQRS-readiness, and separation of concerns across bounded layers.

---

## 🏗️ Architecture Overview

The solution is structured into four primary layers following **Clean Architecture**:

```
ParcelTrackingSystemPOC
│
├── src
│   ├── ParcelTracking.Domain              # Core business logic (no external dependencies)
│   ├── ParcelTracking.Infrastructure      # External integrations (DB, messaging)
│   ├── ParcelTracking.Api                 # REST API entry point
│   └── ParcelTracking.Ingestion.Function  # Azure Function for scan ingestion
│
└── tests
    └── ParcelTracking.UnitTests
```

---

## 🧱 Project Structure & Responsibilities

### 1. `ParcelTracking.Domain`
> The **heart of the system**. Contains all business rules, entities, and interfaces. Has **zero external dependencies** — it is framework-agnostic and fully testable in isolation.

| Folder | File | Purpose |
|--------|------|---------|
| `Entities` | `Parcel.cs` | Core aggregate root representing a parcel's lifecycle |
| `Entities` | `ParcelEvent.cs` | Domain event raised on parcel status changes |
| `Enums` | `ParcelStatus.cs` | Defines states: `Created`, `InTransit`, `Delivered`, `Failed`, etc. |
| `Enums` | `ParcelSize.cs` | Classifies parcels: `Small`, `Medium`, `Large`, `Oversized` |
| `ValueObjects` | `TrackingNumber.cs` | Immutable, validated tracking number (e.g., format rules) |
| `ValueObjects` | `Address.cs` | Represents sender/receiver address with validation |
| `Interfaces` | `IParcelRepository.cs` | Abstracts data persistence — infrastructure implements this |
| `Interfaces` | `IEventPublisher.cs` | Abstracts event publishing — infrastructure implements this |
| `Rules` | `ParcelSizingRule.cs` | Business rule encapsulating size validation/classification logic |

---

### 2. `ParcelTracking.Infrastructure`
> Implements the **interfaces defined in Domain**. Handles all I/O: messaging queues and data storage.

| Folder | File | Purpose |
|--------|------|---------|
| `Messaging` | `QueuePublisher.cs` | Implements `IEventPublisher` — publishes events to Azure Service Bus / Queue Storage |
| `Repositories` | `InMemoryParcelRepository.cs` | Implements `IParcelRepository` — in-memory store for POC / testing purposes |

> 💡 In production, `InMemoryParcelRepository` would be replaced with a `PostgreSQLParcelRepository` backed by EF Core or Dapper.

---

### 3. `ParcelTracking.Api`
> The **REST API layer** — thin and focused only on HTTP concerns. Delegates all logic to the domain layer.

| Folder | File | Purpose |
|--------|------|---------|
| `Controllers` | `ParcelController.cs` | Exposes endpoints for creating parcels, querying status, and managing tracking events |

**Key Endpoints (expected):**

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/parcels` | Register a new parcel |
| `GET` | `/api/parcels/{trackingNumber}` | Get parcel details by tracking number |
| `PUT` | `/api/parcels/{trackingNumber}/status` | Update parcel status |

---

### 4. `ParcelTracking.Ingestion.Function`
> An **Azure Function** that acts as the event ingestion entry point — e.g., triggered by a barcode scan at a logistics hub.

| Folder | File | Purpose |
|--------|------|---------|
| `Functions` | `ScanIngestionFunction.cs` | Queue-triggered function that processes scan events and updates parcel status via domain logic |

> This function decouples physical scan events from the API layer, enabling **asynchronous, event-driven processing** at scale.

---

## 🔄 Request Flow

```
[Scanner / External System]
        │
        ▼
[ScanIngestionFunction]  ◄── Azure Queue / Service Bus Trigger
        │
        ▼
[ParcelTracking.Domain]  ◄── Apply business rules (ParcelSizingRule, etc.)
        │
        ├──► [IParcelRepository] → InMemoryParcelRepository (or DB)
        │
        └──► [IEventPublisher]   → QueuePublisher → downstream consumers
```

---

## 🧩 Design Patterns Used

| Pattern | Where Applied |
|---------|---------------|
| **Domain-Driven Design (DDD)** | Entities, Value Objects, Domain Events, Rules |
| **Repository Pattern** | `IParcelRepository` / `InMemoryParcelRepository` |
| **Dependency Inversion** | Domain defines interfaces; Infrastructure implements them |
| **Value Objects** | `TrackingNumber`, `Address` — immutable with built-in validation |
| **Event-Driven Architecture** | `IEventPublisher` / `QueuePublisher` for async messaging |
| **Clean Architecture** | Strict layer separation; Domain has no outward dependencies |

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Language | C# / .NET 8 |
| API Framework | ASP.NET Core |
| Serverless | Azure Functions (v4) |
| Messaging | Azure Queue Storage / Service Bus |
| Database (POC) | In-Memory |
| Database (Prod-ready) | PostgreSQL |
| Infrastructure as Code | Terraform *(optional)* |
| Testing | xUnit / NUnit |

---

## 🧪 Testing

Unit tests are located in:

```
tests/
└── ParcelTracking.UnitTests
```

**Coverage targets:**
- Domain entity behavior and state transitions
- Business rule validation (`ParcelSizingRule`)
- Value object immutability and validation (`TrackingNumber`, `Address`)
- Repository mock behavior

Run tests with:

```bash
dotnet test
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Azure Functions Core Tools](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local)
- Azure Storage Emulator (or [Azurite](https://github.com/Azure/Azurite))

### Run the API

```bash
cd src/ParcelTracking.Api
dotnet run
```

### Run the Azure Function locally

```bash
cd src/ParcelTracking.Ingestion.Function
func start
```

---

## 📌 POC Scope & Limitations

- `InMemoryParcelRepository` does **not persist** data across restarts — replace with a real DB for production.
- No authentication/authorization has been implemented in this POC.
- The messaging layer is abstracted but may require Azure credentials for full end-to-end testing.

---

## 📄 License

Copyright (c) 2026 Ankur Tyagi
