# Etapa base: runtime de ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Etapa build: SDK para compilar el proyecto
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["BankSystem.Api/BankSystem.Api.csproj", "BankSystem.Api/"]
COPY ["BankSystem.Application/BankSystem.Application.csproj", "BankSystem.Application/"]
COPY ["BankSystem.Domain/BankSystem.Domain.csproj", "BankSystem.Domain/"]
COPY ["BankSystem.Infrastructure/BankSystem.Infrastructure.csproj", "BankSystem.Infrastructure/"]

RUN dotnet restore "BankSystem.Api/BankSystem.Api.csproj"

# Copiar todo el código
COPY . .

WORKDIR "/src/BankSystem.Api"
RUN dotnet build "BankSystem.Api.csproj" -c Release -o /app/build

# Publicar la aplicación
FROM build AS publish
RUN dotnet publish "BankSystem.Api.csproj" -c Release -o /app/publish

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BankSystem.Api.dll"]
