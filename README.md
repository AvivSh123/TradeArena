# TradeArena

TradeArena is a stock market practice simulator for a software engineering final project.

## Part 1

The solution uses four .NET 10 projects.

| Project | Responsibility |
| --- | --- |
| Model | Shared C# data classes |
| DAL | Data access |
| API | ASP.NET Core Web API and OpenAPI |
| View | Blazor Server user interface |

The View references Model and uses HTTP to communicate with the API. The API references DAL and Model. DAL references Model.

The first testing endpoint exposes sample stocks, simulated prices and price history. Registration and login are frontend previews.

## Run locally

Install the .NET 10 SDK. Open the solution folder in VS Code with the C# extension, select **TradeArena** in Run and Debug, and start debugging to build and launch both projects.

To run the two projects from separate terminals:

```sh
dotnet run --project API/API.csproj --launch-profile http
```

```sh
dotnet run --project View/View.csproj --launch-profile http
```

- View: http://localhost:5153
- Sample stocks: http://localhost:5154/api/stocks
- OpenAPI document: http://localhost:5154/openapi/v1.json

Course reference: [EmetGuard](https://github.com/ciznerguy/EmetGuard).
