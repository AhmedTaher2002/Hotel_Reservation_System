# Hotel Reservation System

An ASP.NET Core API and an Angular dashboard for running a hotel: rooms, facilities, offers, reservations and guest reviews, with the front desk and the guest signing in to different views of the same data.

Clean architecture, four layers, one database.

## Layout

```
backend/
  Hotel.Domin/                  entities, enums, repository contracts
  Hotel.Persistence/            EF Core context, configurations, migrations, repositories
  Hotel.Services/               use cases, DTOs, mapping profiles, result pattern
  Hotel.Presentation/           controllers, view models, validators
  Hotel_Reservation_System.Web/ the host: dependency injection, JWT, seeding, middlewares
  tests/Hotel.Tests/            xUnit tests over a real SQLite database
frontend/                       Angular 22 dashboard, standalone components and signals
docs/screenshots/               the screens in this README
```

## Run it

Backend (SQLite, Development):

```bash
cd backend/Hotel_Reservation_System.Web
dotnet run
```

The Development configuration uses SQLite (`hotel-dev.db`), creates the schema on first start and seeds the demo rows. Production uses SQL Server through `Database:Provider` and `ConnectionStrings:DefaultConnection`, and runs the migrations instead.

Frontend:

```bash
cd frontend
npm install
npm start          # http://localhost:4200, proxying /api to the API
npm run build      # writes dist/, copy it into backend/Hotel_Reservation_System.Web/wwwroot to serve both from one origin
```

The API serves the built frontend from `wwwroot`, so a publish carries both.

## Demo accounts

Development only. They are created by the seeder when `ASPNETCORE_ENVIRONMENT=Development`; Production seeds the roles and nothing else, and there is no default password anywhere in configuration.

| Account | Email | Password | Role | What it can do |
| --- | --- | --- | --- | --- |
| Admin | `admin@hotel.local` | `Passw0rd!` | Admin | Everything, including deleting rooms, facilities and offers |
| Staff | `staff@hotel.local` | `Passw0rd!` | Staff | Rooms, facilities and offers, cancels any reservation, answers reviews |
| Guest | `guest@hotel.local` | `Passw0rd!` | Guest | Books a stay and sees only their own reservations and reviews |

Anyone can register from the API and becomes a Guest.

## The API

Every endpoint is under `/api/v1`. A success returns the payload itself with the status that fits (`200`, `201`, `204`), a failure returns RFC 7807 ProblemDetails with a `traceId`, and lists return one page:

```json
{ "items": [], "pageNumber": 1, "pageSize": 20, "hasMore": false }
```

| Method | Route | Who | Purpose |
| --- | --- | --- | --- |
| POST | `/api/v1/auth/login` | anyone | Sign in, returns the token, the email and the role |
| POST | `/api/v1/auth/register` | anyone | Create a guest account |
| GET | `/api/v1/auth/me` | signed in | The current user from the token |
| GET | `/api/v1/rooms` | anyone | Rooms with their type, facilities and image |
| GET | `/api/v1/rooms/{id}` | anyone | One room |
| POST / PUT / DELETE | `/api/v1/rooms` | Staff, Admin | Add, change, remove a room |
| GET | `/api/v1/rooms/{id}/availability` | anyone | Is the room free for those dates |
| GET | `/api/v1/facilities` | anyone | Facilities |
| POST / PUT | `/api/v1/facilities` | Staff, Admin | Add or change a facility |
| DELETE | `/api/v1/facilities/{id}` | Admin | Remove a facility |
| GET | `/api/v1/offers` | anyone | Offers with the rooms they apply to |
| POST / PUT | `/api/v1/offers` | Staff, Admin | Create, pause, change an offer |
| DELETE | `/api/v1/offers/{id}` | Admin | Remove an offer |
| POST | `/api/v1/offers/{id}/rooms/{roomId}` | Staff, Admin | Put a room on an offer |
| GET | `/api/v1/reservations` | signed in | A guest sees their own; staff see all |
| GET | `/api/v1/reservations/{id}` | owner or staff | One reservation |
| POST | `/api/v1/reservations` | signed in | Book a stay |
| POST | `/api/v1/reservations/{id}/cancel` | owner or staff | Cancel |
| GET | `/api/v1/feedbacks` | Staff, Admin | The review queue |
| GET | `/api/v1/feedbacks/{id}` | owner or staff | One review |
| POST | `/api/v1/feedbacks` | signed in | Leave a review |
| DELETE | `/api/v1/feedbacks/{id}` | owner | Remove a review |
| POST | `/api/v1/feedbacks/{id}/response` | Staff, Admin | Answer a review |

Swagger is on `/swagger` in Development.

## Tests

```bash
dotnet test backend/tests/Hotel.Tests
```

The tests run the room rules against a real SQLite database, so the soft delete filter and the relationships are exercised the way they are in the app.

## Screenshots

| | |
| --- | --- |
| ![Sign in](docs/screenshots/01-sign-in.png) | ![Dashboard](docs/screenshots/02-dashboard.png) |
| ![Rooms](docs/screenshots/03-rooms.png) | ![Reservations](docs/screenshots/04-reservations.png) |
| ![Offers](docs/screenshots/05-offers.png) | ![Facilities](docs/screenshots/06-facilities.png) |
| ![Reviews](docs/screenshots/07-reviews.png) | ![Phone dashboard](docs/screenshots/08-phone-dashboard.png) |
| ![Tablet rooms](docs/screenshots/09-tablet-rooms.png) | ![Guest reservations](docs/screenshots/10-guest-reservations.png) |
