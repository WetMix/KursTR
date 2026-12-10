# syntax=docker/dockerfile:1
# Серверная часть: MVC-интерфейс и REST API.
# Контекст сборки — КОРЕНЬ решения:
#   docker build -f DocumentGenerator.Web/Dockerfile -t documentgenerator-web:1.0 .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ENV DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
COPY DocumentGenerator.Web/DocumentGenerator.Web.csproj DocumentGenerator.Web/
RUN dotnet restore DocumentGenerator.Web/DocumentGenerator.Web.csproj
COPY DocumentGenerator.Web/ DocumentGenerator.Web/
RUN dotnet publish DocumentGenerator.Web/DocumentGenerator.Web.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
RUN apt-get update \
 && apt-get install -y --no-install-recommends curl \
 && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
RUN mkdir -p /data && chown -R app:app /data

ENV ASPNETCORE_URLS=http://+:8080 \
    ConnectionStrings__DefaultConnection="Data Source=/data/documents.db"

VOLUME ["/data"]
EXPOSE 8080
USER app
HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
  CMD curl -fsS http://localhost:8080/ || exit 1
ENTRYPOINT ["dotnet", "DocumentGenerator.Web.dll"]
