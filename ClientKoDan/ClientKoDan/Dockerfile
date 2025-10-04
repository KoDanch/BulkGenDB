FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base

RUN apt-get update && \
    apt-get install -y libssl-dev ca-certificates && \
    update-ca-certificates && \
    rm -rf /var/lib/apt/lists/*

USER $APP_UID

WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["ClientKoDan/ClientKoDan.csproj", "./ClientKoDan/"]
RUN dotnet restore "./ClientKoDan/ClientKoDan.csproj"
COPY . .
WORKDIR "/src/ClientKoDan"
RUN dotnet build "./ClientKoDan.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "./ClientKoDan.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClientKoDan.dll"]