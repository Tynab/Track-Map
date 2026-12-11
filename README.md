# TRACKMAP
An experimental real-time tracking that integrates the robust Google Maps API along with various libraries like Places, Directions, Routes, and Distance Matrix. This project is designed to provide a comprehensive tracking solution for various needs.

## IMAGE DEMO
<p align='center'>
<img src='pic/0.jpg'></img>
</p>

## VIDEO DEMO
https://github.com/Tynab/TrackMap/assets/99815308/31365237-70c4-4d85-a4f4-027cdb6cbb5e

## CODE DEMO
```c#
public async Task GetCurrentPosition() => Position = (await Geolocation!.GetCurrentPosition(new PositionOptions()
{
    EnableHighAccuracy = true,
    MaximumAgeTimeSpan = FromHours(1),
    TimeoutTimeSpan = FromMinutes(1)
})).Location;
```

## CONFIGURATION
The API keeps no secrets in `appsettings.json`. Set the database connection string and the JWT signing key (at least 32 characters) before running `TrackMap.Api`:

```bash
cd TrackMap.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Database=TrackMap;User ID=<user>;Password=<password>;TrustServerCertificate=true"
dotnet user-secrets set "JwtSecurityKey" "<random secret, at least 32 characters>"
```

In Docker or production, use the environment variables `ConnectionStrings__Default` and `JwtSecurityKey` instead.

The API only accepts browser requests from the origins listed in `Cors:AllowedOrigins` (by default the local Blazor client). Add your deployed client URL there.

The `Migrations/` folder is ignored by git, so on a fresh clone create the first migration before running the API (it applies migrations and seeds data at startup):

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project TrackMap.Api
```

Demo users and devices are seeded only when the API runs in the `Development` environment. Other environments get the `Admin` and `User` roles only.
