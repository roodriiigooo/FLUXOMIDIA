# Estágio 1: Restore & Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia TODOS os arquivos de projeto e o .sln
COPY FluxoMidia.sln .
COPY src/ src/

# Restaura todos os projetos da solução
RUN dotnet restore "FluxoMidia.sln"

# Publica APENAS o projeto de interesse (a API)
RUN dotnet publish "src/modules/Ingestion/src/Ingestion.Upload.Api/Ingestion.Upload.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio 2: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Ingestion.Upload.Api.dll"]