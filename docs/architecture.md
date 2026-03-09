ParcelTrackingSystemPOC
│
├── src
│   ├── ParcelTracking.Domain
│   │     ├── Entities
│   │     │     Parcel.cs
│   │     │     ParcelEvent.cs
│   │     │
│   │     ├── Enums
│   │     │     ParcelStatus.cs
│   │     │     ParcelSize.cs
│   │     │
│   │     ├── ValueObjects
│   │     │     TrackingNumber.cs
│   │     │     Address.cs
│   │     │
│   │     ├── Interfaces
│   │     │     IParcelRepository.cs
│   │     │     IEventPublisher.cs
│   │     │
│   │     └── Rules
│   │           ParcelSizingRule.cs
│
│   ├── ParcelTracking.Infrastructure
│   │     ├── Messaging
│   │     │     QueuePublisher.cs
│   │     │
│   │     └── Repositories
│   │           InMemoryParcelRepository.cs
│
│   ├── ParcelTracking.Api
│   │     └── Controllers
│   │           ParcelController.cs
│
│   └── ParcelTracking.Ingestion.Function
│         └── Functions
│               ScanIngestionFunction.cs
│
└── tests
      ParcelTracking.UnitTests