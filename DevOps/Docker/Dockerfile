# --- 1. Build stage ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the solution and project files.
COPY BookingApp.sln ./
COPY BookingApp/BookingApp.csproj ./BookingApp/
RUN dotnet restore BookingApp/BookingApp.csproj

# Copy the remaining source files and build the application.
COPY BookingApp/. ./BookingApp/
WORKDIR /src/BookingApp
RUN dotnet publish -c Release -o /app/publish --no-restore

# --- 2. Runtime stage ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Expose the port configured in launchSettings.
EXPOSE 8080

# Start the application.
ENTRYPOINT ["dotnet", "BookingApp.dll"]
