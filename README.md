# CustomerLeadManagerAPI

An ASP.NET Core API that stores images for customers and leads.

| Method | Address                             | What it does            |
| ------ | ----------------------------------- | ----------------------- |
| GET    | `/api/customers/{id}/images`        | Lists a customer's images |
| POST   | `/api/customers/{id}/images`        | Adds images             |
| DELETE | `/api/customers/{id}/images/{imageId}` | Deletes one image    |

Leads have the same three addresses under `/api/leads`.

To add images, send `{ "base64Images": ["..."] }`. A customer or lead can have 10 images at most.

Data is kept in memory with a few sample records, so it starts fresh every time the app restarts.

## Run it

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project CustomerLeadManagerAPI
```

Then open http://localhost:5180/swagger.

## Test it

```
dotnet test
```

## Layout

- `CustomerLeadManagerAPI`: controllers, error handling and startup
- `CustomerLeadManagerBusinessService`: the upload rules
- `CustomerLeadManagerDataService`: database access and sample data
- `CustomerLeadManagerModels`: shared models
- `CustomerLeadManagerAPI.Tests`: tests
