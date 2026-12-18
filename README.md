# Distributed Modular Monolith Order & Payment Engine

An asynchronous, event-driven ordering and billing engine built with **ASP.NET Core**, demonstrating **Modular Monolith** architecture with transactional messaging via **MassTransit** and **RabbitMQ**.

## 🚀 Key Architectural Features
- **Decoupled Feature Modules:** Distinct boundaries between `OrderModule` and `FinancialModule`, communicating exclusively via integration events.
- **Multi-DbContext Persistence:** Strict data isolation using independent database contexts (`OrderDbContext` and `FinancialDbContext`).
- **Transactional Outbox Pattern:** Outbox pattern configured via MassTransit & EF Core to prevent 2PC (Two-Phase Commit) issues and guarantee eventual consistency without distributed transaction overhead.
- **Event-Driven Workflows:**
  - `OrderConfirmedIntegrationEvent` ➔ Triggers asynchronous payment processing.
  - `PaymentCompletedIntegrationEvent` ➔ Triggers order finalization.
- **Distributed Caching:** Redis implementation with cache decoration (`CachedOrderRepository`) and explicit invalidation.
- **Centralized Resilience & Context:** Custom global exception handler and UserContext propagation middleware.

## 🛠 Tech Stack
- **Framework:** .NET 10 / C#
- **Messaging:** MassTransit with RabbitMQ transport
- **Database & Cache:** SQL Server, Entity Framework Core, Redis (`StackExchange.Redis`)
- **Patterns:** CQRS (MediatR), Repository & Unit of Work, Transactional Outbox
