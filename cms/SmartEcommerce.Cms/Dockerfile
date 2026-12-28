FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY cms/SmartEcommerce.Cms/SmartEcommerce.Cms.csproj cms/SmartEcommerce.Cms/

RUN dotnet restore cms/SmartEcommerce.Cms/SmartEcommerce.Cms.csproj

COPY cms/SmartEcommerce.Cms/ cms/SmartEcommerce.Cms/
WORKDIR /src/cms/SmartEcommerce.Cms
RUN dotnet publish SmartEcommerce.Cms.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SmartEcommerce.Cms.dll"]
