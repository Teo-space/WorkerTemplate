# Этот этап используется при запуске из VS в быстром режиме (по умолчанию для конфигурации отладки)
# FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app
ENV TZ="Europe/Moscow"

# Этот этап используется для сборки проекта службы
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["WorkerTemplate.Worker/WorkerTemplate.Worker.csproj", "WorkerTemplate.Worker/"]
COPY ["Core/WorkerTemplate.Core.BackgroundServices/WorkerTemplate.Core.BackgroundServices.csproj", "Core/WorkerTemplate.Core.BackgroundServices/"]
COPY ["Core/WorkerTemplate.Core.Interfaces/WorkerTemplate.Core.Interfaces.csproj", "Core/WorkerTemplate.Core.Interfaces/"]
COPY ["Core/WorkerTemplate.Core.Domain/WorkerTemplate.Core.Domain.csproj", "Core/WorkerTemplate.Core.Domain/"]
COPY ["Core/WorkerTemplate.Core.Services/WorkerTemplate.Core.Services.csproj", "Core/WorkerTemplate.Core.Services/"]
COPY ["Infrastructure/WorkerTemplate.Infrastructure.Persistence/WorkerTemplate.Infrastructure.Persistence.csproj", "Infrastructure/WorkerTemplate.Infrastructure.Persistence/"]
COPY ["Infrastructure/WorkerTemplate.Infrastructure.Services/WorkerTemplate.Infrastructure.Services.csproj", "Infrastructure/WorkerTemplate.Infrastructure.Services/"]
RUN dotnet restore "./WorkerTemplate.Worker/WorkerTemplate.Worker.csproj"
COPY . .
WORKDIR "/src/WorkerTemplate.Worker"
RUN dotnet build "./WorkerTemplate.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Этот этап используется для публикации проекта службы, который будет скопирован на последний этап
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WorkerTemplate.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Этот этап используется в рабочей среде или при запуске из VS в обычном режиме (по умолчанию, когда конфигурация отладки не используется)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WorkerTemplate.Worker.dll"]
