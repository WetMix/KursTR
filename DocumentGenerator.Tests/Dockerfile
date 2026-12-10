# syntax=docker/dockerfile:1
# Часть 1: ядро предметной области и модульные тесты.
# Тесты используют Moq и EF Core InMemory — БД и сеть не требуются.
#   docker build -f DocumentGenerator.Tests/Dockerfile -t documentgenerator-tests:1.0 .
#   docker run --rm -v "$PWD/TestResults:/test-results" documentgenerator-tests:1.0

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
ENV DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1

COPY DocumentGenerator.sln ./
COPY DocumentGenerator.Web/DocumentGenerator.Web.csproj DocumentGenerator.Web/
COPY DocumentGenerator.Tests/DocumentGenerator.Tests.csproj DocumentGenerator.Tests/
RUN dotnet restore DocumentGenerator.Tests/DocumentGenerator.Tests.csproj

COPY DocumentGenerator.Web/ DocumentGenerator.Web/
COPY DocumentGenerator.Tests/ DocumentGenerator.Tests/
RUN dotnet build DocumentGenerator.Tests/DocumentGenerator.Tests.csproj -c Release --no-restore

FROM build AS test
RUN mkdir -p /test-results
VOLUME ["/test-results"]
ENTRYPOINT ["dotnet", "test", "DocumentGenerator.Tests/DocumentGenerator.Tests.csproj", \
            "-c", "Release", "--no-build", \
            "--logger", "trx;LogFileName=results.trx", \
            "--results-directory", "/test-results"]
