FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY backend/AppHost/SmartEcommerce.ServiceDefaults/SmartEcommerce.ServiceDefaults.csproj backend/AppHost/SmartEcommerce.ServiceDefaults/
COPY backend/Common/SmartEcommerce.Common.Domain/SmartEcommerce.Common.Domain.csproj backend/Common/SmartEcommerce.Common.Domain/
COPY backend/Common/SmartEcommerce.Common.Application/SmartEcommerce.Common.Application.csproj backend/Common/SmartEcommerce.Common.Application/
COPY backend/Common/SmartEcommerce.Common.Infrastructure/SmartEcommerce.Common.Infrastructure.csproj backend/Common/SmartEcommerce.Common.Infrastructure/
COPY backend/Common/SmartEcommerce.Common.Presentation/SmartEcommerce.Common.Presentation.csproj backend/Common/SmartEcommerce.Common.Presentation/
COPY backend/Modules/Products/SmartEcommerce.Modules.Products.Contracts/SmartEcommerce.Modules.Products.Contracts.csproj backend/Modules/Products/SmartEcommerce.Modules.Products.Contracts/
COPY backend/Modules/Products/SmartEcommerce.Modules.Products.Domain/SmartEcommerce.Modules.Products.Domain.csproj backend/Modules/Products/SmartEcommerce.Modules.Products.Domain/
COPY backend/Modules/Products/SmartEcommerce.Modules.Products.Application/SmartEcommerce.Modules.Products.Application.csproj backend/Modules/Products/SmartEcommerce.Modules.Products.Application/
COPY backend/Modules/Products/SmartEcommerce.Modules.Products.Presentation/SmartEcommerce.Modules.Products.Presentation.csproj backend/Modules/Products/SmartEcommerce.Modules.Products.Presentation/
COPY backend/Modules/Products/SmartEcommerce.Modules.Products.Infrastructure/SmartEcommerce.Modules.Products.Infrastructure.csproj backend/Modules/Products/SmartEcommerce.Modules.Products.Infrastructure/
COPY backend/Modules/Users/SmartEcommerce.Modules.Users.Contracts/SmartEcommerce.Modules.Users.Contracts.csproj backend/Modules/Users/SmartEcommerce.Modules.Users.Contracts/
COPY backend/Modules/Users/SmartEcommerce.Modules.Users.Domain/SmartEcommerce.Modules.Users.Domain.csproj backend/Modules/Users/SmartEcommerce.Modules.Users.Domain/
COPY backend/Modules/Users/SmartEcommerce.Modules.Users.Application/SmartEcommerce.Modules.Users.Application.csproj backend/Modules/Users/SmartEcommerce.Modules.Users.Application/
COPY backend/Modules/Users/SmartEcommerce.Modules.Users.Presentation/SmartEcommerce.Modules.Users.Presentation.csproj backend/Modules/Users/SmartEcommerce.Modules.Users.Presentation/
COPY backend/Modules/Users/SmartEcommerce.Modules.Users.Infrastructure/SmartEcommerce.Modules.Users.Infrastructure.csproj backend/Modules/Users/SmartEcommerce.Modules.Users.Infrastructure/
COPY backend/Api/SmartEcommerce.Api/SmartEcommerce.Api.csproj backend/Api/SmartEcommerce.Api/

RUN dotnet restore backend/Api/SmartEcommerce.Api/SmartEcommerce.Api.csproj

COPY backend/ backend/
WORKDIR /src/backend/Api/SmartEcommerce.Api
RUN dotnet publish SmartEcommerce.Api.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SmartEcommerce.Api.dll"]
