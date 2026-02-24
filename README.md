# Metaflux - Metas e Organizacao Financeira

Base inicial do projeto com arquitetura limpa no backend e frontend React mobile-first inspirado em apps financeiros.

## Estrutura

- `Documentacao/`: ideias, organizacao mental e notas
- `Metaflux/`: aplicacao principal
- `Metaflux/backend/`: API .NET + Clean Architecture + testes
- `Metaflux/frontend/metaflux-web/`: frontend React + Vite

## Backend

Projetos:

- `Metaflux.Dominio`
- `Metaflux.Aplicacao`
- `Metaflux.Infraestrutura`
- `Metaflux.Api`
- `Metaflux.TestesUnidade`
- `Metaflux.TestesIntegracao`

Pontos principais ja preparados:

- Entidades, enums e value objects do dominio
- Casos de uso iniciais (Lancamentos, Resumo Mensal, Metas, Investimentos)
- Repositorios e `DbContext` com PostgreSQL (EF Core)
- JWT, middleware global de excecoes e `ProblemDetails`
- Autenticacao persistida com registro, login e refresh token
- Serilog e Swagger
- Migracao inicial EF Core criada em `Metaflux.Infraestrutura/Persistencia/Migracoes`

## Frontend

Estrutura alinhada ao escopo:

- `src/api`
- `src/componentes`
- `src/paginas`
- `src/rotas`
- `src/estilos`

Inclui navegacao inferior, home com cartoes de saldo/estimativa e lista de lancamentos recentes.

## Subir ambiente com Docker

Na pasta `Metaflux/`:

```bash
docker compose up
```

Servicos:

- PostgreSQL: `localhost:5433`
- API: `http://localhost:8080`

## Executar localmente (sem Docker para API/Frontend)

1. Subir somente o banco dedicado do Metaflux:

```bash
docker compose up -d postgres
```

2. Rodar a API:

```bash
cd backend/src/Metaflux.Api
dotnet run --urls http://localhost:8080
```

3. Rodar o frontend:

```bash
cd frontend/metaflux-web
npm run dev
```

4. Acessar:

- Frontend: `http://localhost:5173`
- Swagger API: `http://localhost:8080/swagger`

## Passo a passo de teste

1. Garanta que o banco do Metaflux esteja rodando:

```bash
docker compose up -d postgres
```

2. Em um terminal, inicie a API:

```bash
cd backend/src/Metaflux.Api
dotnet run --urls http://localhost:8080
```

3. Em outro terminal, inicie o frontend:

```bash
cd frontend/metaflux-web
npm run dev
```

4. Abra o app em `http://localhost:5173`.

5. Na aba `Perfil`:
- Faça `Registrar` com nome, email e senha.
- Faça `Entrar` com o mesmo email/senha.

6. Na aba `Lancamentos`:
- Crie um lancamento de teste (Receita ou Despesa).
- Verifique se ele aparece na lista do mes atual.

7. Na aba `Home`:
- Confirme se o cartao de saldo/estimativa reflete o lancamento criado.

8. Opcional: valide a API via arquivo HTTP:
- Abra `backend/src/Metaflux.Api/Metaflux.Api.http`
- Execute as chamadas de autenticação e lançamentos.

9. Opcional: rode testes automatizados:

```bash
cd backend
dotnet test Metaflux.slnx
```

## Banco de dados e migracoes

Gerar nova migracao:

```bash
dotnet ef migrations add NomeDaMigracao --project ./backend/src/Metaflux.Infraestrutura/Metaflux.Infraestrutura.csproj --startup-project ./backend/src/Metaflux.Api/Metaflux.Api.csproj --context MetafluxDbContext --output-dir Persistencia/Migracoes
```

Aplicar migracao:

```bash
dotnet ef database update --project ./backend/src/Metaflux.Infraestrutura/Metaflux.Infraestrutura.csproj --startup-project ./backend/src/Metaflux.Api/Metaflux.Api.csproj
```

## Proximos passos recomendados

1. Criar e aplicar migracoes EF Core em `Metaflux.Infraestrutura/Persistencia/Migracoes`.
2. Implementar autenticacao completa (registro/login/refresh) com persistencia de usuario.
3. Completar filtros e contratos dos endpoints de lancamentos e resumo mensal.
4. Conectar frontend com API real e formularios usando `react-hook-form + zod`.
5. Adicionar cenarios de testes de integracao com container PostgreSQL.

