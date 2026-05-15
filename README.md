# Atek Seat Hold API

Small .NET 8 Web API that lets a user place a temporary hold on a seat and retrieve it later.

## Features

* Create a temporary seat hold
* Retrieve an existing hold by ID
* Prevent multiple active holds on the same seat
* Expiration checks use UTC
* In-memory storage for simplicity

## Requirements

* .NET 8 SDK

## Running the API

From the project folder:

```bash
dotnet run
```

The API will start on the URL shown in the terminal, for example:

```text
http://localhost:5144
```

Swagger is available in Development mode at:

```text
http://localhost:5144/swagger
```

## Endpoints

### Create hold

```http
POST /holds
```

Request body:

```json
{
  "seatId": "A12",
  "heldBy": "Olivier",
  "durationMinutes": 10
}
```

Success response:

```http
201 Created
```

Example response body:

```json
{
  "id": "9f9c0f8e-9f4c-4c8f-91a2-35f9f1a24d9e",
  "seatId": "A12",
  "heldBy": "Olivier",
  "createdAtUtc": "2026-05-15T20:00:00Z",
  "expiresAtUtc": "2026-05-15T20:10:00Z",
  "isActive": true
}
```

Possible responses:

```text
201 Created      Hold created successfully
400 Bad Request  Invalid input
409 Conflict     Seat is already actively held
```

### Get hold

```http
GET /holds/{id}
```

Success response:

```http
200 OK
```

Example response body:

```json
{
  "id": "9f9c0f8e-9f4c-4c8f-91a2-35f9f1a24d9e",
  "seatId": "A12",
  "heldBy": "Olivier",
  "createdAtUtc": "2026-05-15T20:00:00Z",
  "expiresAtUtc": "2026-05-15T20:10:00Z",
  "isActive": true
}
```

Possible responses:

```text
200 OK         Hold found
404 Not Found  Hold not found
```

## Testing with Swagger

1. Run the API.
2. Open:

```text
http://localhost:5144/swagger
```

3. Use `POST /holds` to create a hold.
4. Copy the returned `id`.
5. Use `GET /holds/{id}` to retrieve the hold.
6. Try creating another hold with the same `seatId` before expiration. It should return `409 Conflict`.

## Testing with curl

Create a hold:

```bash
curl -X POST http://localhost:5144/holds \
  -H "Content-Type: application/json" \
  -d "{\"seatId\":\"A12\",\"heldBy\":\"Olivier\",\"durationMinutes\":10}"
```

Get a hold:

```bash
curl http://localhost:5144/holds/{id}
```

Replace `{id}` with the ID returned by the create request.

Test conflict:

```bash
curl -X POST http://localhost:5144/holds \
  -H "Content-Type: application/json" \
  -d "{\"seatId\":\"A12\",\"heldBy\":\"Another User\",\"durationMinutes\":10}"
```

Test invalid duration:

```bash
curl -X POST http://localhost:5144/holds \
  -H "Content-Type: application/json" \
  -d "{\"seatId\":\"B4\",\"heldBy\":\"Olivier\",\"durationMinutes\":0}"
```

## Storage

This API uses in-memory storage for simplicity.

Data is lost when the application stops or restarts.

Storage is accessed through the `IHoldStore` interface. This keeps the service independent from the current storage implementation and allows `InMemoryHoldStore` to be replaced later with persistent storage such as SQL Server, PostgreSQL, or Redis while keeping the controller and service structure mostly unchanged.

## Project Structure

```text
Controllers/
  HoldsController.cs

Data/
  IHoldStore.cs
  InMemoryHoldStore.cs

DTOs/
  CreateHoldRequest.cs
  HoldResponse.cs

Models/
  Hold.cs

Services/
  HoldService.cs
```

## Notes

* Expiration checks use UTC.
* A hold is active when its expiration time is greater than the current UTC time.
* The in-memory store protects the check-and-add operation so two concurrent requests cannot actively hold the same seat at the same time.
