# 🎬 FluxoMidia

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-FF6600?style=for-the-badge&logo=rabbitmq&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2CA5E0?style=for-the-badge&logo=docker&logoColor=white)

O **FluxoMidia** é uma plataforma distribuída e escalável projetada para orquestrar o processamento, a transcrição e a distribuição de arquivos de mídia (vídeo e áudio). O sistema permite o upload de arquivos brutos, processamento assíncrono em background (transcoding, extração de áudio, geração de legendas) e publicação automática em canais externos, tudo suportado por um sistema interno de monetização baseado em créditos e vouchers.

> [!IMPORTANT]
> `> **Por motivos (não tão) óbvios eu subi para o github apenas o core da aplicação, omitindo integrações com API externas, regras de negócio específicas, processamento e armazenamento de dados e demais regras de negócio. O propósito é demonstrar a capacidade de desenvolvimento de uma tecnologia escalavel de alto desempenho com arquitetura moderna.**`

---

## 🎯 Principais Funcionalidades

- **Ingestão de Mídia**: Upload seguro e escalável de arquivos de vídeo e áudio.
- **Processamento Assíncrono**: Orquestração de tarefas pesadas (transcoding, extração) usando filas de mensagens.
- **Distribuição Multi-Canal**: Integração preparada para plataformas de terceiros (Ex: YouTube, Spotify).
- **Sistema de Faturamento (Billing)**: Gestão de créditos de usuários e sistema de vouchers/cupons gerados por administradores.
- **Dashboard Web (Blazor)**: Interface interativa para usuários comuns acompanharem seus "Jobs" e para administradores gerenciarem usuários, ativos e vouchers.

---

## 🏗️ Arquitetura

O FluxoMidia foi desenhado utilizando princípios de **Sistemas Distribuídos** e **Arquitetura Hexagonal (Ports and Adapters)**. Isso garante alto desacoplamento entre a lógica de negócios e as tecnologias de infraestrutura.

### Decisões Arquiteturais:
1. **Event-Driven (Orientado a Eventos)**: A comunicação entre o orquestrador e os workers de processamento (Transcoding, Analysis, Distribution) ocorre de forma totalmente assíncrona através do **RabbitMQ**.
2. **Backend for Frontend (BFF)**: Uma API central (`FluxoMidia.Bff.Api`) atua como proxy e agregadora para a interface Blazor, garantindo segurança e formatando os dados para a UI.
3. **Persistência Compartilhada (Pragmática)**: Para simplificar transações e migrações do banco principal, optamos por um módulo de persistência compartilhado (`Shared.Infrastructure.Persistence.Postgres`) centralizando o `DbContext`, enquanto preservamos o isolamento dos domínios lógicos (`Auth`, `Billing`, `ProcessingJob`, `MediaAsset`).
4. **Separação de Leitura e Escrita (CQRS Básico)**: Utilizamos **Entity Framework Core** para operações complexas de escrita/domínio e **Dapper** (micro-ORM) para consultas rápidas e de alta performance nas APIs de leitura.

---

## 🚀 Tecnologias Empregadas

- **Backend:** C# / .NET 8, ASP.NET Core Web API
- **Frontend:** Blazor WebAssembly, HTML5, CSS3, Bootstrap
- **Banco de Dados:** PostgreSQL
- **ORMs:** Entity Framework Core (Escrita), Dapper (Leitura)
- **Mensageria:** RabbitMQ
- **Segurança:** Autenticação via JWT (JSON Web Tokens) e Hashing de senhas com BCrypt
- **Infraestrutura/DevOps:** Docker, Docker Compose

---

## 📂 Estrutura do Projeto

A solução está dividida nas seguintes macro-áreas:

```text
src/
├── channels/                 # Integrações com plataformas externas (YouTube, Spotify)
├── identity/                 # Gestão de Usuários, Roles e Autenticação (AuthService)
├── modules/                  # Núcleo de processamento do negócio
│   ├── Analysis/             # Geração de legendas e análises de IA
│   ├── Billing/              # Sistema de Créditos e Vouchers
│   ├── Ingestion/            # Ponto de entrada de arquivos (Upload API)
│   ├── ProcessingJob/        # Orquestrador de tarefas (Saga Manager)
│   └── Transcoding/          # Conversão de Vídeo e Áudio
├── presentation/             # Camada de apresentação visual e APIs agregadoras
│   ├── FluxoMidia.Bff.Api/   # Backend For Frontend (Proxy e Auth bridge)
│   └── FluxoMidia.WebApp/    # Interface do usuário (Blazor WebAssembly)
└── shared/                   # Código comum, Contratos (DTOs) e Adaptadores de Infra
    ├── Contracts/            # DTOs e Interfaces compartilhadas
    └── Infrastructure/       # EF Core, Dapper e Migrations do PostgreSQL
```


## 🛠️ Como Executar o Projeto Localmente

O projeto é 100% conteinerizado, o que torna a execução local extremamente simples, sem a necessidade de instalar bancos de dados ou message brokers na sua máquina hospedeira.

### Pré-requisitos
- Docker Desktop instalado e rodando.

- Git para clonar o repositório.

- (Opcional) .NET 8 SDK e Visual Studio 2022 / VS Code para desenvolvimento.

### Passos para Execução

1. Clone o repositório:

```bash

git clone [https://github.com/roodriiigooo/FluxoMidia.git](https://github.com/roodriiigooo/FluxoMidia.git)
cd FluxoMidia

```

2. Inicie os serviços via Docker Compose:

Este comando fará o build de todas as imagens (APIs, Frontend e Workers) e levantará a infraestrutura (PostgreSQL e RabbitMQ).


```bash

docker-compose up -d --build

```

3. Verifique os logs (Opcional):

Para acompanhar a inicialização e o processamento de mensagens.

```bash 

docker-compose logs -f

```


4. Acesse as aplicações:


- Dashboard Web (Blazor): http://localhost:8083
- BFF API (Swagger): http://localhost:8081/swagger
- Auth API (Swagger): http://localhost:8082/swagger
- RabbitMQ Management: http://localhost:15672 (User: guest / Pass: guest)


### Acesso Inicial

- Crie uma nova conta pela própria tela de registro do WebApp.

- Como o sistema confere 50 créditos automáticos para novos usuários, você já poderá testar a plataforma.

- Para gerar um Administrador, registre um usuário acessando diretamente a rota POST /api/auth/register-admin na Auth API (porta 8082).


## 🤝 Como Contribuir

Ficamos felizes com contribuições! Para manter a organização e o padrão arquitetural do projeto:

1. Faça um Fork do projeto.

2. Crie uma Branch para sua Feature (git checkout -b feature/MinhaNovaFeature).

3. Respeite as regras da Arquitetura Hexagonal: Não adicione dependências de Banco de Dados ou APIs externas diretamente nos projetos de Domain. Todo acesso externo deve ser feito através das Ports (Interfaces) implementadas na Infrastructure.

4. Mantenha os contratos (DTOs) padronizados no projeto Shared.Contracts.

5. Faça o commit de suas alterações (git commit -m 'feat: Adicionando MinhaNovaFeature').

6. Faça um Push para a Branch (git push origin feature/MinhaNovaFeature).

7. Abra um Pull Request.

