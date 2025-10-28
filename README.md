# GameScoreApi

A simple REST API for performing CRUD operations on a simple video game database using SQLite and ASP.NET Core Web API. The database itself consist of record number ID, player name, score and creation date. 

Created for the Computer Network Programming Practicum course assignment, Game Technology, Electronic Engineering Polytechnic Institue of Surabaya (PENS).  

## Installation & Setup

### Visual Studio Community 2022

1. **Install Visual Studio Community 2022**
	- Make sure the "ASP.NET and web development" workload is installed.
2. **Clone the repository**
	- Open a terminal or Git Bash, then run:
	  ```sh
	  git clone <repo-url>
	  ```
3. **Open the Solution**
	- Open the `computer_network_programming.sln` file in Visual Studio.
4. **Restore NuGet Packages**
	- Visual Studio will automatically restore packages when the solution is opened.
5. **Set Startup Project**
	- Right-click the `GameScoreApi` project, then select "Set as Startup Project".
6. **Update Database (EF Core Migration)**
	- Go to "Tools > NuGet Package Manager > Package Manager Console".
	- Run:
	  ```powershell
	  Update-Database
	  ```
7. **Run the API**
	- Press F5 or click "Start" to run the API.
	- The API will run at `http://localhost:<port>`.
8. **Swagger UI**
	- Open your browser at `http://localhost:<port>/swagger` for documentation and endpoint testing.

### Visual Studio Code

1. **Install Visual Studio Code**
2. **Install .NET SDK 8.0 or newer**
3. **Install the C# Dev Kit Extension**
	- Search and install "C# Dev Kit" from the marketplace.
4. **Clone the repository**
	- Open a terminal, then run:
	  ```sh
	  git clone <repo-url>
	  ```
5. **Open the project folder**
	- Open the `computer_network_programming` folder in VS Code.
6. **Restore & Build**
	- Open the terminal in VS Code, then run:
	  ```powershell
	  dotnet restore
	  dotnet build
	  ```
7. **Update Database (EF Core Migration)**
	- Run:
	  ```powershell
	  dotnet ef database update --project RestApi/GameScoreApi/GameScoreApi.csproj
	  ```
8. **Run the API**
	- Run:
	  ```powershell
	  dotnet run --project RestApi/GameScoreApi/GameScoreApi.csproj
	  ```
	- The API will run at `http://localhost:<port>`.
9. **Swagger UI**
	- Open your browser at `http://localhost:<port>/swagger` for documentation and endpoint testing.

## Database Configuration

- The connection string can be set in `appsettings.json` or `appsettings.Development.json`.
- Default: SQLite, the database file `GameScore.db` will be created in the project folder.

## Database Migration

- To create a new migration:
	```powershell
	dotnet ef migrations add <MigrationName> --project RestApi/GameScoreApi/GameScoreApi.csproj
	```
- To remove the last migration:
	```powershell
	dotnet ef migrations remove --project RestApi/GameScoreApi/GameScoreApi.csproj
	```


## Testing the API

- Use Swagger UI or the `GameScoreApi.http` file to test API endpoints.
- Main endpoints: `/api/scores`, `/api/scores/top/{n}`, `/api/scores/rank/{playerName}`


## Team 10

- [Muhammad Hasbi Ashshidiq - 5223600042](https://www.github.com/Hazzq229)
- [Nabil Yusrizal - 5223600033](https://www.github.com/Na-bilz)
