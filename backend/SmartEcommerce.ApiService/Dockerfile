FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY backend/SmartEcommerce.ServiceDefaults/SmartEcommerce.ServiceDefaults.csproj backend/SmartEcommerce.ServiceDefaults/
COPY backend/SmartEcommerce.Domain/SmartEcommerce.Domain.csproj backend/SmartEcommerce.Domain/
COPY backend/SmartEcommerce.Application/SmartEcommerce.Application.csproj backend/SmartEcommerce.Application/
COPY backend/SmartEcommerce.Infrastructure/SmartEcommerce.Infrastructure.csproj backend/SmartEcommerce.Infrastructure/
COPY backend/SmartEcommerce.ApiService/SmartEcommerce.ApiService.csproj backend/SmartEcommerce.ApiService/

RUN dotnet restore backend/SmartEcommerce.ApiService/SmartEcommerce.ApiService.csproj

COPY backend/ backend/
WORKDIR /src/backend/SmartEcommerce.ApiService
RUN dotnet publish SmartEcommerce.ApiService.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SmartEcommerce.ApiService.dll"]
