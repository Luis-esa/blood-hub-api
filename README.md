# BloodHub API

API REST em **ASP.NET Core (.NET 10)** para gestão de doadores e doações de sangue, usando **EF Core + MySQL** e **Onion Architecture**. Preserva as regras de negócio e o CRUD do projeto original.

## O que o sistema faz

- **Doadores:** cadastrar, listar (filtros por `ativo`/`cpf`/`nome`), buscar por ID, atualizar, inativar e excluir.
- **Doações:** registrar, avaliar elegibilidade, listar (filtros por doador/período), buscar por ID, atualizar e excluir.
- **Relatórios:** total por tipo sanguíneo e total por mês (`GROUP BY`).

## Regras de negócio (resumo)

- Doador: CPF válido/único, dados obrigatórios válidos (nome, nascimento, tipo/Rh, sexo, peso).
- Elegibilidade: doador ativo, idade 16–69, peso mínimo 50 kg.
- Intervalo mínimo (última doação **realizada**): **60 dias (H)** / **90 dias (M)**.
- Limite anual (365 dias, realizadas): **4 (H)** / **3 (M)**.
- Doação `Recusada` não conta para intervalo/limite (exige motivo). Doação `Realizada` exige volume > 0.
- Doador com histórico de doações não pode ser excluído (`ON DELETE RESTRICT`); deve ser inativado.

## Arquitetura

- **Domain**: entidades e regras de domínio (sem dependências).
- **Application**: casos de uso, DTOs e interfaces (depende de Domain).
- **Infrastructure**: EF Core/MySQL, `DbContext`, mapeamentos Fluent API e repositórios (depende de Application/Domain).
- **Presentation**: API REST (controllers), DI no `Program.cs` e tratamento de erros. Controllers dependem apenas da Application.

## Como executar o projeto

### Pré-requisitos
- .NET SDK 10.0
- Docker Desktop

### Passo a passo
1. Na raiz do projeto, suba o MySQL:
   ```powershell
   docker compose up -d db
   ```
2. Execute a API:
   ```powershell
   dotnet run --project .\src\BloodHub.Presentation\BloodHub.Presentation.csproj
   ```
3. Acesse:
   - Swagger: `http://localhost:5002/swagger`
   - API: `http://localhost:5002/api/doadores`
   - Documentação completa (Etapa 1.4): [docs/API.md](docs/API.md)

### Configuração do banco
Padrão (compatível com o `docker-compose`): `localhost:3306`, banco `bloodhub`, usuário `bloodhub`, senha `bloodhub`.

Pode ser alterado por `ConnectionStrings:Default` em `src/BloodHub.Presentation/appsettings*.json` ou pelas variáveis `MYSQL_HOST`, `MYSQL_PORT`, `MYSQL_DATABASE`, `MYSQL_USER`, `MYSQL_PASSWORD`.

### Parar/recriar banco
```powershell
docker compose down      # para e mantém dados
docker compose down -v   # recria do zero (reaplica migrations/seed)
```
