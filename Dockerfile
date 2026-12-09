
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY KaijuCatalogWeb/KaijuCatalogWeb.csproj KaijuCatalogWeb/
RUN dotnet restore KaijuCatalogWeb/KaijuCatalogWeb.csproj

COPY . .
RUN dotnet publish KaijuCatalogWeb/KaijuCatalogWeb.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

RUN mkdir -p /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ConnectionStrings__KaijuDatabase="Data Source=/app/data/kaijuarchive.db"

EXPOSE 8080

ENTRYPOINT ["dotnet", "KaijuCatalogWeb.dll"]
