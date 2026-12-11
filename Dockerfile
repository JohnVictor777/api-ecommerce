# Estágio de construção (Build)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar arquivos de projeto e restaurar dependências com cache de camada
COPY src/ApiEcommerce/ApiEcommerce.csproj src/ApiEcommerce/
RUN dotnet restore src/ApiEcommerce/ApiEcommerce.csproj

# Copiar código-fonte e publicar em Release
COPY src/ApiEcommerce/ src/ApiEcommerce/
RUN dotnet publish src/ApiEcommerce/ApiEcommerce.csproj -c Release -o /app/publish --no-restore

# Estágio final (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Instalar curl para healthcheck nativo do container e limpar cache do apt
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# Copiar artefatos publicados e preparar diretório de logs para usuário não-root
COPY --from=build /app/publish .
RUN mkdir -p /app/logs && chown -R $APP_UID:$APP_UID /app

ENV DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

USER $APP_UID

HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD sh -c 'curl --fail http://localhost:${PORT:-8080}/health || exit 1'

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=${ASPNETCORE_URLS:-http://+:${PORT:-8080}} exec dotnet ApiEcommerce.dll"]
