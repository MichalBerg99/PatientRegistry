# Pasientregister

Pasientregister med innlogging, pasienter og diagnoser.
ASP.NET Core 10 + PostgreSQLog Angular 22.

## Kjøre løsningen

Kjøring av koden krever docker

```bash
#Naviger til prosjektroten og kjør kommandoen under
docker compose up -d --build
```

- Frontend: http://localhost:4200
- API: http://localhost:5063/api

**Innlogging:** To demobrukere blir automatisk opprettet ved oppstart

`admin` / `Admin123!`
`user` / `User123!`

Forskjellen på disse er at `Admin`-rollen er påkrevd for sletting av en pasient. Slett-knappen blir derfor skjult for brukere som ikke har denne rollen. Man må derfor være innlogget som `admin`-brukeren for at knappen skal vises i pasient-overlayen. 

Databasen migreres og fylles med demodata automatisk. Ved behov for å nullstille: `docker compose down -v`.

## Evt. kjøre løsningen lokalt uten docker

Krever .NET 10, Node 22 og PostgreSQL. Databasen må matche connection string i `backend/src/PatientRegistry.Api/appsettings.Development.json` (database, bruker og passord `patientregistry`, port 5432). Alternativt: `docker compose up db`.

```bash
# API (http://localhost:5063)
cd backend/src/PatientRegistry.Api
dotnet run

# Frontend (http://localhost:4200)
cd frontend
npm ci
npx ng serve
```

API-URL er `http://localhost:5063/api` både lokalt og i Docker, så ingen konfigurasjon trengs. Ikke kjør Docker-API og lokalt API samtidig (samme port). Innlogging: `admin` / `Admin123!`.

## Tester

```bash
cd backend
dotnet test
```

Integrasjonstestene bruker Testcontainers, så Docker må kjøre.

Det har også blitt utført tester mot endepunkt via postman

## Designvalg

- Egen JWT-utstedelse (Vurderte keycloak, men ble valgt bort her pga. tid og kompleksitet)
- Db-connectionstring og JWT-key ligger i repoet kun fordi dette er en demo. Dette er egentlig fy-fy!
- Søk treffer navn på delvis match, mens ID må være eksakt. Søket trigges når man trykker enter.
- Administrasjon av en pasient skjer via en overlay som åpnes ved å trykke på en rad i tabellen. Sletting av pasient skjer også via denne.

## Bruk av AI

Jeg har brukt GitHub Copilot som sparringspartner og verktøy, ikke som erstatning for egne valg.

**AI hjalp med:**
- Kvalitetskontroll av egen kode, og eventuelle forslag til forbedringer
- Generering av demodata, og bistått i implementasjon av overlay-komponenten
- Generering av testscenarioer, som jeg videre tilpasset ved behov.
- Utkast til README og dokumentasjon
- Bistand til styling

All AI-generert kode er lest, testet og tilpasset av meg.
