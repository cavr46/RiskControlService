# RiskControlService

A microservices-based payment risk evaluation platform built with .NET 8, featuring asynchronous message processing through Kafka and SQL Server persistence.

## Overview

RiskControlService is a distributed system that validates payment transfers against predefined risk criteria. The architecture consists of an API that receives payment requests, a Worker Service that evaluates risk using business rules, and Kafka as the messaging backbone for communication between services.

## Architecture

The system is organized into five main projects:

- **RiskControlService.Api**: RESTful API for payment operations and status queries
- **RiskControlService.Worker**: Background service that consumes payment requests, applies risk rules, and publishes evaluation results
- **RiskControlService.Application**: Business logic and service contracts
- **RiskControlService.Domain**: Core domain models and business rules
- **RiskControlService.Infrastructure**: Data access, Kafka integration, and external dependencies

## Key Features

### Payment Operations
- Create payment requests with automatic GUID generation
- Initial status set to 'evaluating' pending risk assessment
- Query payment status at any time

### Risk Evaluation Rules
Payments are evaluated against the following criteria:

- Any single payment exceeding 2,000 currency units is denied
- Daily accumulated payments per customer exceeding 5,000 currency units result in denial of subsequent requests
- Payments meeting all criteria are accepted

### Workflow

1. Client submits payment via POST /api/payments with JWT authentication
2. Payment record created in database with 'evaluating' status
3. Request published to Kafka topic: risk-evaluation-request
4. Worker Service consumes request and evaluates against business rules
5. Result published to Kafka topic: risk-evaluation-response
6. Worker updates payment record status to 'accepted' or 'denied'
7. Client retrieves updated status via GET /api/payments/{externalOperationId}

## Technology Stack

- .NET 8
- Entity Framework Core with SQL Server
- Kafka for event streaming
- JWT Bearer authentication
- Docker for containerization

## Prerequisites

- .NET 8 SDK
- SQL Server (configured at 127.0.0.1:1435)
- Kafka broker (configured at localhost:9092)
- Docker (optional, for containerized deployment)

## Configuration

### Database
Connection strings are configured in appsettings.json for both API and Worker projects:
```
Data Source=127.0.0.1,1435;User ID=sa;Password=Ac12345678#;Encrypt=false
```

### Kafka
Bootstrap servers and topic names are configured in appsettings.json:
```
BootstrapServers: localhost:9092
RiskEvaluationRequestTopic: risk-evaluation-request
RiskEvaluationResponseTopic: risk-evaluation-response
```

### JWT
JWT configuration is in RiskControlService.Api/appsettings.json with issuer, audience, and secret key settings.

## Running the Application

### Prerequisites Setup

1. Ensure SQL Server is running on 127.0.0.1:1435
2. Ensure Kafka is running on localhost:9092
3. Apply database migrations:
```bash
cd RiskControlService.Infrastructure
dotnet ef database update
```

### Start Services

Terminal 1 - Worker Service:
```bash
cd RiskControlService.Worker
dotnet run
```

Terminal 2 - API Service:
```bash
cd RiskControlService.Api
dotnet run
```

The API will start on https://localhost:5001 and http://localhost:5000

## API Endpoints

### Authentication
**POST /api/auth/token**
Generates JWT token for API access.

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Payment Operations
**POST /api/payments**
Creates a new payment request.

Request (requires Bearer token):
```json
{
  "customerId": "cfe8b150-2f84-4a1a-bdf4-923b20e34973",
  "serviceProviderId": "5fa3ab5c-645f-4cd5-b29e-5c5c116d7ea4",
  "paymentMethodId": 2,
  "amount": 150.00
}
```

Response:
```json
{
  "externalOperationId": "986ac4e8-515d-4648-96aa-5eecfaf52882",
  "status": "evaluating",
  "createdAt": "2025-01-20T10:30:45Z"
}
```

**GET /api/payments/{externalOperationId}**
Retrieves payment operation status.

Response:
```json
{
  "externalOperationId": "986ac4e8-515d-4648-96aa-5eecfaf52882",
  "status": "accepted",
  "createdAt": "2025-01-20T10:30:45Z",
  "updatedAt": "2025-01-20T10:30:50Z"
}
```

## Database Schema

### PaymentOperations
- ExternalOperationId (GUID, Primary Key)
- CustomerId (GUID)
- ServiceProviderId (GUID)
- PaymentMethodId (int)
- Amount (decimal)
- Status (int) - 0: Evaluating, 1: Accepted, 2: Denied
- CreatedAt (datetime)
- UpdatedAt (datetime)

### IdempotencyRecords
- IdempotencyKey (string, Primary Key)
- ExternalOperationId (GUID)
- ResponseData (string)
- CreatedAt (datetime)

## Kafka Topics

### risk-evaluation-request
Published by: API
Consumed by: Worker
Schema:
```json
{
  "externalOperationId": "GUID",
  "customerId": "GUID",
  "amount": 0.00
}
```

### risk-evaluation-response
Published by: Worker
Consumed by: Worker (for status updates)
Schema:
```json
{
  "externalOperationId": "GUID",
  "status": "accepted" or "denied"
}
```

## Project Structure

```
RiskControlService/
??? RiskControlService.Api/
?   ??? Controllers/
?   ?   ??? AuthController.cs
?   ?   ??? PaymentsController.cs
?   ??? Config/
?   ?   ??? JwtSettings.cs
?   ??? Program.cs
?   ??? appsettings.json
??? RiskControlService.Worker/
?   ??? Workers/
?   ?   ??? RiskEvaluationRequestWorker.cs
?   ??? Program.cs
?   ??? appsettings.json
??? RiskControlService.Application/
?   ??? DTOs/
?   ??? Interfaces/
?   ??? Payments/
?   ?   ??? PaymentService.cs
?   ??? DependencyInjection.cs
??? RiskControlService.Domain/
?   ??? Payments/
?       ??? PaymentOperation.cs
?       ??? PaymentStatus.cs
?       ??? RiskEvaluationService.cs
?       ??? IRiskEvaluationService.cs
??? RiskControlService.Infrastructure/
?   ??? Kafka/
?   ??? Persistence/
?   ??? Repositories/
?   ??? Idempotency/
?   ??? DependencyInjection.cs
??? README.md
```

## Error Handling

- Invalid JWT tokens return 401 Unauthorized
- Missing payment records return 404 Not Found
- Database connection errors are logged and handled gracefully
- Kafka consumption errors are logged but do not interrupt the worker
- Idempotency is implemented to prevent duplicate payment creation with the same key

## Logging

Logging is configured per project in appsettings.json. The Worker Service and API both log important operations:

- Worker: Request reception, evaluation results, database updates
- API: Authentication attempts, payment creation, status queries

## Development Notes

- Migrations are stored in RiskControlService.Infrastructure/Persistence/Migrations/
- All database operations use Entity Framework Core with async/await patterns
- Consumer groups in Kafka are separated to avoid conflicts
- Payment status updates use EF Core change tracking for reliability

## Postman Testing

<img width="1379" height="967" alt="image" src="https://github.com/user-attachments/assets/e8e02be7-11e4-4274-b5e9-fd2d06a7ad5d" />

<img width="1379" height="969" alt="image" src="https://github.com/user-attachments/assets/7ec49633-2a6c-45e3-b98e-290e76bdec0a" />

<img width="1383" height="967" alt="image" src="https://github.com/user-attachments/assets/b9408de4-d0b9-4708-81f5-44e4d1eded7b" />

