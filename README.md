# eSchoolBook

Web-based electronic school book application.

## UI showcase

| Login | Teacher dashboard |
| --- | --- |
| <img src="docs/screenshots/login.png" width="480" alt="eSchoolBook login page"> | <img src="docs/screenshots/teacher-dashboard.png" width="480" alt="Teacher dashboard showing subject and students"> |

| Principal teachers view | School admin subjects view |
| --- | --- |
| <img src="docs/screenshots/principal-teachers.png" width="480" alt="Principal view listing teachers"> | <img src="docs/screenshots/school-admin-subjects.png" width="480" alt="School admin view for managing subjects and teachers"> |

## Run locally

The app has an Angular 8 frontend, an ASP.NET Core 3.0 API, and a PostgreSQL
database. These are end-of-life framework versions. Choose one of the setup
options below.

### Option 1: Run on macOS

Install the .NET Core 3.0 SDK, PostgreSQL with the PostGIS extension, Node.js
10.x, and npm 6. Start PostgreSQL, then create a database named `eSchoolBook`.
In pgAdmin, connect to your local server, right-click **Databases**, choose
**Create > Database...**, enter `eSchoolBook` as the database name, and save.
If `psql` is installed, you can create it from a terminal instead:

```sh
psql -U postgres -c 'CREATE DATABASE "eSchoolBook";'
```

Set the connection string and JWT key in the terminal where you will run the
API. Replace the PostgreSQL username and password with your local credentials.
The JWT key must match `JwtSettings:Secret` in `server/appsettings.json`.

```sh
export ESCHOOLBOOK_ENV_CONNECTION_STRING='Host=localhost;Port=5432;Database=eSchoolBook;Username=postgres;Password=your-password'
export ESCHOOLBOOK_ENV_JWT='use-the-same-value-as-JwtSettings-Secret'
```

Start the API:

```sh
cd server
dotnet tool restore
dotnet ef database update
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile -- --urls=http://localhost:5001
```

Keep this terminal open. The API listens on `http://localhost:5001`, which is
the URL configured in the Angular development environment. On startup, the API
seeds the initial roles, admin user, and sample school data.

In a second terminal, start the frontend:

```sh
cd client
npm ci
npm start
```

### Option 2: Run the whole app with Docker

Install Docker Desktop, then from the repository root set the JWT key used by
the API. It must match `JwtSettings:Secret` in `server/appsettings.json`.

```sh
export ESCHOOLBOOK_ENV_JWT='paste-the-value-of-JwtSettings-Secret-here'
docker compose up --build
```

Compose starts PostgreSQL, applies migrations, seeds the sample data, and
starts the API and frontend. Open <http://localhost:4200/auth/login>. The API is
available at <http://localhost:5001/>; port 5001 on your Mac maps to port 5000
inside the API container.

To connect pgAdmin to the Docker database, register a server with host
`localhost`, port `5434`, database `eSchoolBook`, username `postgres`, and
password `postgres`. Compose maps host port 5434 to PostgreSQL's container
port 5432. The database data is kept in a Docker volume; stop the app with
`docker compose down` (use `docker compose down -v` only if you also want to
delete that database data).

### Sign in

The seeded admin account is `admin@eschoolbook.bg`; its password is configured
as `UserSettings:Password` in `server/appsettings.json`.

### Troubleshooting

- If the API cannot connect to PostgreSQL, check that PostgreSQL is running,
  the database exists, and `ESCHOOLBOOK_ENV_CONNECTION_STRING` has the right
  host, database, username, and password.
- If login fails or token validation errors occur, make sure
  `ESCHOOLBOOK_ENV_JWT` exactly matches `JwtSettings:Secret` in
  `server/appsettings.json`.
- If the frontend cannot reach the API, verify the API is listening on port
  `5001`; the frontend's development API URL is set in
  `client/src/environments/environment.ts`.
- On macOS, check that the API port is free with
  `lsof -nP -iTCP:5001 -sTCP:LISTEN`. Check which PostgreSQL port is listening with
  `pg_isready -h 127.0.0.1 -p 5432`. For the Docker setup, pgAdmin connects to
  host port `5434`; the API connects to the database container on port `5432`.
