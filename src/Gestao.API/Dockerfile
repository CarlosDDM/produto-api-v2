# Fase usada no modo rápido do VS (padrão na configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# Fase de compilação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Gestao.API/Gestao.API.csproj", "src/Gestao.API/"]
COPY ["src/Gestao.Infra.Ioc/Gestao.Infra.Ioc.csproj", "src/Gestao.Infra.Ioc/"]
COPY ["src/Gestao.Application/Gestao.Application.csproj", "src/Gestao.Application/"]
COPY ["src/Gestao.Infra.Data/Gestao.Infra.Data.csproj", "src/Gestao.Infra.Data/"]
COPY ["src/Gestao.Domain/Gestao.Domain.csproj", "src/Gestao.Domain/"]
RUN dotnet restore "src/Gestao.API/Gestao.API.csproj"
COPY . .
RUN dotnet build "src/Gestao.API/Gestao.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Fase de publicação
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "src/Gestao.API/Gestao.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Fase de geração do bundle de migrations
FROM build AS migrations
ARG BUILD_CONFIGURATION=Release
RUN dotnet tool install --global dotnet-ef --version 10.0.10
ENV PATH="$PATH:/root/.dotnet/tools"
RUN dotnet ef migrations bundle \
    --project "src/Gestao.Infra.Data" \
    --startup-project "src/Gestao.API" \
    --configuration $BUILD_CONFIGURATION \
    --output /app/efbundle \
    --force

# Fase do migrator: aplica as migrations pendentes e encerra
FROM base AS migrator
WORKDIR /app
COPY --from=migrations /app/efbundle .
ENTRYPOINT ["./efbundle"]

# Fase final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Gestao.API.dll"]
