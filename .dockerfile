FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS publish
WORKDIR /app
ARG configuration=Release
COPY . .
RUN dotnet restore "app/Api/Api.csproj" \
    && dotnet build "app/Api/Api.csproj" -c $configuration -o build \
    && dotnet publish "app/Api/Api.csproj" -c $configuration -o publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

COPY --from=publish /app/publish .

COPY docs/swagger.json ./docs/swagger.json

EXPOSE 80
ENV ASPNETCORE_HTTP_PORTS=80
ENV DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE=false
ENTRYPOINT ["dotnet", "Api.dll"]
