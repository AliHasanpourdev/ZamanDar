# ZamanDar

The project was generated using the [Clean.Architecture.Solution.Template](https://github.com/jasontaylordev/CleanArchitecture) version 10.8.0.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) running locally (no container or Docker required)
- [Node.js](https://nodejs.org/) (only needed to run the React client locally)

## Database

The application talks to PostgreSQL through EF Core. Configure the connection string in
`src/Web/appsettings.json`, or override it with the `ConnectionStrings__ZamanDarDb`
environment variable:

```json
"ConnectionStrings": {
  "ZamanDarDb": "Host=localhost;Port=5432;Database=ZamanDarDb;Username=postgres;Password=postgres;"
}
```

> **Note:** in the `Development` environment the API recreates the schema on startup
> (`EnsureDeleted` + `EnsureCreated`), so everything in that database is dropped each time
> the app starts. Point `ZamanDarDb` at a development database, not at data you care about.

## Run

Start the API:

```bash
dotnet run --project .\src\Web
```

The API listens on <http://localhost:5192> and the Scalar API reference is available at
<http://localhost:5192/scalar>.

Optionally, start the React dev server (hot module replacement):

```bash
cd .\src\Web\ClientApp
npm install
npm start
```

The dev server listens on <http://localhost:5173> and proxies `/api` to the API at
<http://localhost:5192>. Override the proxy target with `VITE_API_URL` if the API runs elsewhere.

## Build

Run `dotnet build` to build the solution.

## Test

The solution contains unit and functional tests:

```bash
dotnet test
```

The functional tests run the API in memory and need a PostgreSQL server. Their connection
string lives in `tests/Application.FunctionalTests/appsettings.json` and defaults to the
`ZamanDarDb_Tests` database, so the tests never touch your development database. You can
override it with the `ConnectionStrings__ZamanDarDb` environment variable.

## Code Styles & Formatting

The template includes [EditorConfig](https://editorconfig.org/) support to help maintain consistent coding styles for multiple developers working on the same project across various editors and IDEs. The **.editorconfig** file defines the coding styles applicable to this solution.

## Code Scaffolding

The template includes support to scaffold new commands and queries.

Start in the `.\src\Application\` folder.

Create a new command:

```
dotnet new ca-usecase --name CreateTodoList --feature-name TodoLists --usecase-type command --return-type int
```

Create a new query:

```
dotnet new ca-usecase -n GetTodos -fn TodoLists -ut query -rt TodosVm
```

If you encounter the error *"No templates or subcommands found matching: 'ca-usecase'."*, install the template and try again:

```bash
dotnet new install Clean.Architecture.Solution.Template::10.8.0
```

## Help
To learn more about the template go to the [project website](https://cleanarchitecture.jasontaylor.dev). Here you can find additional guidance, request new features, report a bug, and discuss the template with other users.
