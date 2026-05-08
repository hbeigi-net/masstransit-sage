# Order Processing System
A hands-on project exploring event-driven microservices with **.NET 10**, **MassTransit**, and **RabbitMQ**. The idea is simple: a customer submits an order, and a chain of services takes care of reserving inventory, capturing payment, and finalizing the order — all through messages, without any service directly calling another.

---

## Architecture Overview

```
┌─────────────────┐        ┌──────────────────┐
│   Orders.API    │──────▶ │  RabbitMQ Broker │
│  (REST Entry)   │        └────────┬─────────┘
└─────────────────┘                 │
                        ┌───────────┼──────────────┐
                        ▼           ▼              ▼
              ┌──────────────┐  ┌──────────────┐  ┌──────────────┐
              │ OrderSaga    │  │  Inventory   │  │   Payment    │
              │   Worker     │  │   Worker     │  │   Worker     │
              │ (Saga/State  │  │ (Reserve /   │  │ (Capture /   │
              │  Machine)    │  │  Release)    │  │  Refund)     │
              └──────────────┘  └──────────────┘  └──────────────┘
                                                          │
                                                          ▼
                                                  ┌──────────────┐
                                                  │  Billing     │
                                                  │   Worker     │
                                                  │ (Completed   │
                                                  │  Orders)     │
                                                  └──────────────┘
```

### Saga State Flow

```
[OrderSubmitted]
      │
      ▼
  Submitted ──▶ ReserveInventory published
      │                │
      │         ┌──────┴──────────┐
      │         ▼                 ▼
      │   InventoryReserved  InventoryReservationFailed
      │         │                 │
      │         ▼                 ▼
      │  InventoryDone ──▶  Canceled (OrderCanceled published)
      │         │
      │  CapturePayment published
      │         │
      │    ┌────┴────────────┐
      │    ▼                 ▼
      │ PaymentCaptured  PaymentFailed / PaymentTimeout
      │    │                 │
      │    ▼                 ▼
      │ Completed        Canceled
      │ (OrderCompleted  (ReleaseInventory published
      │  published)       + OrderCanceled published)
      │
      └── PaymentTimeoutExpired (60s) → Cancel if no payment
```

---

## Projects

| Project | Responsibility |
|---|---|
| `Orders.API` | REST entry point — accepts order submissions and publishes `OrderSubmitted` |
| `OrderSaga.Worker` | The brain — orchestrates the full order flow using a state machine |
| `Inventory.Worker` | Handles inventory reservation and release |
| `Payment.Worker` | Handles payment capture and refund |
| `Billing.Worker` | Listens for completed orders (billing/invoicing) |
| `Contracts` | Shared message contracts used by all services |
| `Orders.Infrastructure` | EF Core DbContext, saga state, outbox, and migrations |
| `Orders.Application` | Service interfaces and implementations |
| `Orders.Domain` | Domain entities |

---

## What's used

- **MassTransit 8** with RabbitMQ — handles all messaging between services
- **Saga State Machine** — keeps track of where each order is in the process
- **Transactional Outbox** — makes sure messages are sent even if something crashes mid-way
- **Quartz.NET** — schedules the payment timeout (60 seconds)
- **Entity Framework Core** — persists orders, saga state, and the outbox to SQL Server

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [RabbitMQ](https://www.rabbitmq.com/download.html) (or Docker)
- SQL Server (or Docker)

### Quick start with Docker

```bash
# RabbitMQ
docker run -d --name rabbitmq \
  -p 5672:5672 -p 15672:15672 \
  rabbitmq:3-management

# SQL Server
docker run -d --name sqlserver \
  -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

---

## Configuration

Each service reads from `appsettings.Development.json`. Here's what it should look like:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=Orders;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
  },
  "RabbitMQ": {
    "Host": "localhost",
    "VirtualHost": "/",
    "Port": 5672,
    "Username": "guest",
    "Password": "guest"
  }
}
```

> Don't commit real credentials. Either add `appsettings.Development.json` to `.gitignore` or use [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets).

---

## Database Migrations

Migrations are in `order-service/Orders.Infrastructure/Migrations`. Run this from the repo root to apply them:

```bash
dotnet ef database update \
  --project order-service/Orders.Infrastructure \
  --startup-project order-service/Orders.API
```

---

## Running the Services

### Option 1 — VS Code (easiest)

The workspace already has launch configs set up. Just open the **Run and Debug** panel (`Ctrl+Shift+D`), pick **"All Services"** from the dropdown, and hit the green play button. It will build and launch all five services at once with debugger attached.

Each service also has its own individual launch config if you want to start them separately.

### Option 2 — Terminal

```bash
# REST API
dotnet run --project order-service/Orders.API

# Saga orchestrator
dotnet run --project OrderSaga.Worker

# Inventory worker
dotnet run --project Inventory.Worker

# Payment worker
dotnet run --project Payment.Worker

# Billing worker
dotnet run --project Billing.Worker
```

---

## Try it out

Once everything is running, submit an order:

```bash
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -d '{"totalAmount": 149.99}'
```

You'll get back an `orderId`:

```json
{
  "orderId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

You can then watch the saga state change in the database as the workers process the order.

---

## Message Contracts

All contracts live in the `Contracts` project so every service shares the same message types.

**Commands** (one service tells another to do something)
- `ReserveInventory` / `ReleaseInventory`
- `CapturePayment` / `RefundPayment`

**Events** (something happened, anyone interested can react)
- `OrderSubmitted`
- `InventoryReserved` / `InventoryReservationFailed`
- `PaymentCaptured` / `PaymentFailed` / `PaymentTimeoutExpired`
- `OrderCompleted` / `OrderCanceled`

---

## Database Tables

All services share the same SQL Server database (`Orders`). Here's what gets created:

### `Orders`
The main orders table. Written by `Orders.API` when an order is submitted.

| Column | Description |
|---|---|
| `Id` | Auto-increment primary key |
| `OrderId` | The public-facing GUID for the order (unique) |
| `TotalAmount` | Order amount |
| `CreatedAtUtc` | When the order was created |
| `Status` | Current status (`Submitted`, etc.) |

### `OrderStates`
This is the saga state table — one row per order, managed entirely by MassTransit. It tracks where the saga is in its workflow.

| Column | Description |
|---|---|
| `CorrelationId` | Primary key, used by MassTransit to find the right saga instance |
| `CurrentState` | The current state name: `Submitted`, `InventoryDone`, `Completed`, or `Canceled` |
| `OrderId` | Links back to the `Orders` table |
| `Amount` | Copied from the order when the saga starts |
| `InventoryReserved` | Whether inventory was successfully reserved |
| `PaymentCaptured` | Whether payment was successfully captured |
| `StartedAtUtc` | When the saga started |
| `CompletedAtUtc` | When the order completed |
| `CanceledAtUtc` | When the order was canceled (if it was) |
| `PaymentTimeoutTokenId` | Holds the Quartz job token so the timeout can be canceled if payment arrives in time |
| `ValidFrom` / `ValidTo` | Temporal columns — managed automatically by SQL Server |

### `OrderStatesHistory` (temporal history table)
Every time a row in `OrderStates` changes, SQL Server automatically copies the old version here with the time range it was valid (`ValidFrom` → `ValidTo`). This gives you a full audit trail of every state transition an order went through — no extra code needed.

For example, to see all state transitions for a specific order:
```sql
SELECT * FROM OrderStatesHistory
FOR SYSTEM_TIME ALL
WHERE OrderId = 'your-order-id'
ORDER BY ValidFrom;
```

### Outbox & Inbox tables (MassTransit-managed)
These are created automatically by MassTransit and you generally don't interact with them directly.

| Table | Purpose |
|---|---|
| `OutboxMessage` | Messages waiting to be published to RabbitMQ |
| `OutboxState` | Tracks outbox processing per consumer |
| `InboxState` | Tracks received messages to prevent duplicate processing |

---