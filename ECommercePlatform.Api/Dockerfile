FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["ECommercePlatform.Api/ECommercePlatform.Api.csproj", "ECommercePlatform.Api/"]
COPY ["ECommercePlatform.Core/ECommercePlatform.Core.csproj", "ECommercePlatform.Core/"]
COPY ["ECommercePlatform.Logic/ECommercePlatform.Logic.csproj", "ECommercePlatform.Logic/"]
COPY ["ECommercePlatform.DbAccess/ECommercePlatform.DbAccess.csproj", "ECommercePlatform.DbAccess/"]
COPY ["ECommercePlatform.Infrastructure/ECommercePlatform.Infrastructure.csproj", "ECommercePlatform.Infrastructure/"]

RUN dotnet restore "ECommercePlatform.Api/ECommercePlatform.Api.csproj"

COPY . .

WORKDIR "/src/ECommercePlatform.Api"

RUN dotnet publish "ECommercePlatform.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    /p:UseAppHost=false


FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /app/wwwroot/images/products \
    && chown -R $APP_UID:$APP_UID /app

USER $APP_UID

ENTRYPOINT ["dotnet", "ECommercePlatform.Api.dll"]