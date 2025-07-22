# --- 1. Build stage ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копіюємо рішення і проєкти
COPY BookingApp.sln ./
COPY BookingApp/BookingApp.csproj ./BookingApp/
RUN dotnet restore BookingApp/BookingApp.csproj

# Копіюємо весь проєкт і збираємо
COPY BookingApp/. ./BookingApp/
WORKDIR /src/BookingApp
RUN dotnet publish -c Release -o /app/publish --no-restore

# --- 2. Runtime stage ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Вказуємо порт, як у launchSettings
EXPOSE 8080

# Запуск
ENTRYPOINT ["dotnet", "BookingApp.dll"]