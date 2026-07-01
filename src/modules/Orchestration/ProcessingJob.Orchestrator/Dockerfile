# Estágio 1: Restore & Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia TODOS os arquivos de projeto e o .sln
COPY FluxoMidia.sln .
COPY src/ src/

# Restaura todos os projetos da solução
RUN dotnet restore "FluxoMidia.sln"

# Publica APENAS o projeto de interesse (o Worker)
RUN dotnet publish "src/modules/Orchestration/ProcessingJob.Orchestrator/ProcessingJob.Orchestrator.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio 2: Final
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProcessingJob.Orchestrator.dll"]