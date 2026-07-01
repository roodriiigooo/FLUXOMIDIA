# Estágio 1: Restore & Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia TODOS os arquivos de projeto e o .sln
COPY FluxoMidia.sln .
COPY src/ src/

# Restaura todos os projetos da solução
RUN dotnet restore "FluxoMidia.sln"

# Publica APENAS o projeto de interesse (a API)
RUN dotnet publish "src/presentation/src/FluxoMidia.WebApp/FluxoMidia.WebApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Estágio 2: Servir os arquivos estáticos com Nginx
FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html
# Remove o conteúdo padrão do Nginx
RUN rm -rf ./*
# Copia os arquivos publicados do Blazor para a pasta do Nginx
COPY --from=build /app/publish/wwwroot .
# Copia a configuração do Nginx para lidar com rotas de SPA
COPY src/presentation/src/FluxoMidia.WebApp/nginx.conf /etc/nginx/conf.d/default.conf
ENTRYPOINT ["nginx", "-g", "daemon off;"]