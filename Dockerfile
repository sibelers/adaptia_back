# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia solution e csprojs primeiro para aproveitar cache de layers no restore
COPY AdaptIA.sln ./
COPY src/AdaptIA.Domain/AdaptIA.Domain.csproj src/AdaptIA.Domain/
COPY src/AdaptIA.Application/AdaptIA.Application.csproj src/AdaptIA.Application/
COPY src/AdaptIA.Infrastructure/AdaptIA.Infrastructure.csproj src/AdaptIA.Infrastructure/
COPY src/AdaptIA.API/AdaptIA.API.csproj src/AdaptIA.API/
RUN dotnet restore AdaptIA.sln

# Copia o código-fonte e publica em Release
COPY src/ src/
RUN dotnet publish src/AdaptIA.API/AdaptIA.API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Stage 2: Runtime leve
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_EnableDiagnostics=0

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080

# Railway injeta a variável PORT; fallback para 8080 fora do Railway
ENTRYPOINT ["sh", "-c", "exec dotnet AdaptIA.API.dll --urls \"http://0.0.0.0:${PORT:-8080}\""]
