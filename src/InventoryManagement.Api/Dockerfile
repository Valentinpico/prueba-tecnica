FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY InventoryManagement.sln ./
COPY src/InventoryManagement.Api/InventoryManagement.Api.csproj src/InventoryManagement.Api/
COPY src/InventoryManagement.Client/InventoryManagement.Client.csproj src/InventoryManagement.Client/
COPY tests/InventoryManagement.Tests/InventoryManagement.Tests.csproj tests/InventoryManagement.Tests/
RUN dotnet restore src/InventoryManagement.Api/InventoryManagement.Api.csproj

COPY src/InventoryManagement.Api/ src/InventoryManagement.Api/
RUN dotnet publish src/InventoryManagement.Api/InventoryManagement.Api.csproj \
    -c Release \
    -o /out \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /out .
EXPOSE 8080
ENTRYPOINT ["dotnet", "InventoryManagement.Api.dll"]
