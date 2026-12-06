FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/PatientRegistry.Api/PatientRegistry.Api.csproj src/PatientRegistry.Api/
RUN dotnet restore src/PatientRegistry.Api/PatientRegistry.Api.csproj
COPY src/PatientRegistry.Api/ src/PatientRegistry.Api/
RUN dotnet publish src/PatientRegistry.Api/PatientRegistry.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "PatientRegistry.Api.dll"]
