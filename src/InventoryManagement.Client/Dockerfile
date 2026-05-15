FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY InventoryManagement.sln ./
COPY src/InventoryManagement.Api/InventoryManagement.Api.csproj src/InventoryManagement.Api/
COPY src/InventoryManagement.Client/InventoryManagement.Client.csproj src/InventoryManagement.Client/
COPY tests/InventoryManagement.Tests/InventoryManagement.Tests.csproj tests/InventoryManagement.Tests/
RUN dotnet restore src/InventoryManagement.Client/InventoryManagement.Client.csproj

COPY src/InventoryManagement.Client/ src/InventoryManagement.Client/
RUN dotnet publish src/InventoryManagement.Client/InventoryManagement.Client.csproj \
    -c Release \
    -o /out \
    --no-restore

FROM nginx:alpine
COPY --from=build /out/wwwroot /usr/share/nginx/html
COPY src/InventoryManagement.Client/nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
