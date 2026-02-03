FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Freyr.Api/Freyr.Api.csproj", "src/Freyr.Api/"]
COPY ["src/Modules/Identity/Freyr.Identity.Domain/Freyr.Identity.Domain.csproj", "src/Modules/Identity/Freyr.Identity.Domain/"]
COPY ["src/Modules/Identity/Freyr.Identity.Feature/Freyr.Identity.Feature.csproj", "src/Modules/Identity/Freyr.Identity.Feature/"]
COPY ["src/Modules/Identity/Freyr.Identity.Infrastructure/Freyr.Identity.Infrastructure.csproj", "src/Modules/Identity/Freyr.Identity.Infrastructure/"]
COPY ["src/Modules/Stock/Freyr.Stock.Domain/Freyr.Stock.Domain.csproj", "src/Modules/Stock/Freyr.Stock.Domain/"]
COPY ["src/Modules/Stock/Freyr.Stock.Feature/Freyr.Stock.Feature.csproj", "src/Modules/Stock/Freyr.Stock.Feature/"]
COPY ["src/Modules/Stock/Freyr.Stock.Infrastructure/Freyr.Stock.Infrastructure.csproj", "src/Modules/Stock/Freyr.Stock.Infrastructure/"]
COPY ["src/Shared/Freyr.Shared.Infrastructure/Freyr.Shared.Infrastructure.csproj", "src/Shared/Freyr.Shared.Infrastructure/"]
COPY ["src/Shared/Freyr.Shared.Kernel/Freyr.Shared.Kernel.csproj", "src/Shared/Freyr.Shared.Kernel/"]
RUN dotnet restore "src/Freyr.Api/Freyr.Api.csproj"
COPY . .
WORKDIR "/src/src/Freyr.Api"
RUN dotnet build "Freyr.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Freyr.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Freyr.Api.dll"]
