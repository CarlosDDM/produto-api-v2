# Gestão de Produto

API REST para cadastro de produtos, em .NET 10 com PostgreSQL.

## Pré-requisitos

Para subir com Docker — o caminho recomendado — basta:

- [Docker](https://docs.docker.com/get-docker/) com Docker Compose

Não é preciso ter o .NET instalado: a compilação acontece dentro do container.

Só para rodar a API direto na máquina (ver [Subindo localmente](#subindo-localmente)):

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- Ferramenta de migrations do EF Core:

  ```bash
  dotnet tool install --global dotnet-ef
  ```

## Subindo com Docker

**É o caminho recomendado, e resume-se a um comando.** Banco, migrations e API sobem juntos — não há passo manual nenhum além de criar o `.env` na primeira vez.

**1. Crie o arquivo `.env` na raiz do repositório.** Ele não é versionado, então precisa ser criado na primeira vez:

```env
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_DB=produto

BASIC_AUTH_USER=admin
BASIC_AUTH_PASS=password
```

**2. Suba os containers:**

```bash
docker compose up -d
```

O `docker-compose.yml` sobe três serviços, nesta ordem:

| Serviço | Container | Porta no host | Papel |
|---|---|---|---|
| PostgreSQL | `postgres` | `5432` | banco |
| Migrator | `gestao-migrator` | — | aplica as migrations e encerra |
| API | `gestao-api` | `5000` (interna 8080) | aplicação |

O encadeamento é garantido pelo `depends_on`: o migrator só roda depois que o healthcheck do Postgres passa, e a API só sobe depois que o migrator termina com sucesso (`service_completed_successfully`). Se uma migration falhar, a API não sobe.

**Não é preciso aplicar migrations à mão neste modo** — o `docker compose up` já faz tudo.

A API fica em `http://localhost:5000` e o Swagger em `http://localhost:5000/swagger`.

Para conferir que subiu:

```bash
docker compose ps -a
```

O esperado é `postgres` e `gestao-api` como `Up`, e `gestao-migrator` como `Exited (0)` — ele encerra depois de aplicar as migrations, e isso é o comportamento correto.

> Nos logs do migrator aparece `Cannot load library libgssapi_krb5.so.2`. É inofensivo: a biblioteca só seria usada para autenticação Kerberos no Postgres, que não é o caso aqui. As migrations são aplicadas normalmente.

## Subindo localmente

Roda a API na máquina e usa só o Postgres em container. Útil para depurar no editor.

**1. Suba apenas o banco:**

```bash
docker compose up -d postgres
```

**2. Rode a API:**

```bash
dotnet run --project src/Gestao.API
```

A API sobe em `http://localhost:5039` e o navegador abre o Swagger automaticamente.

As migrations são aplicadas na inicialização: o `Program.cs` chama `MigrateAsync()` quando o ambiente é `Development`, e o `launchSettings.json` define esse ambiente no `dotnet run`. Não é preciso rodar nada à mão.

Nesse modo a configuração vem do `src/Gestao.API/appsettings.json`, não do `.env`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=produto;Username=postgres;Password=postgres"
}
```

Se o `.env` usar credenciais diferentes dessas, ajuste a connection string — ou sobrescreva na linha de comando:

```bash
dotnet run --project src/Gestao.API -- --ConnectionStrings:DefaultConnection="Host=localhost;Port=5432;Database=produto;Username=usuario;Password=senha"
```

O `--` separa os argumentos do `dotnet run` dos que vão para a aplicação.

## Banco de dados

### No Docker: automático

O serviço `migrator` cuida disso. Ele é um estágio à parte do `Dockerfile` que contém apenas um **migration bundle** — um executável gerado pelo EF Core que aplica as migrations pendentes e encerra. A imagem da API não carrega esse executável nem recebe permissão de alterar schema.

O bundle é gerado durante o build, no estágio `migrations`:

```dockerfile
RUN dotnet ef migrations bundle --project "src/Gestao.Infra.Data" --startup-project "src/Gestao.API" --output /app/efbundle
```

A connection string chega pelo `command` do serviço, montada a partir do `.env`.

Se você adicionar uma migration nova, é preciso reconstruir a imagem para o bundle incluí-la:

```bash
docker compose up -d --build
```

### Fora do Docker: na inicialização da API

O `dotnet run` aplica as migrations sozinho, por conta deste trecho do `Program.cs`:

```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
```

Como é restrito a `Development`, fora desse ambiente a aplicação sobe sem tocar no schema.

Se precisar aplicar as migrations sem subir a API — por exemplo para conferir o estado do banco — o comando avulso é:

```bash
dotnet ef database update --project src/Gestao.Infra.Data --startup-project src/Gestao.API
```

Ele usa a connection string do `appsettings.json` (`localhost:5432`).

### Criando uma migration nova

```bash
dotnet ef migrations add NomeDaMigration --project src/Gestao.Infra.Data --startup-project src/Gestao.API
```

## Autenticação

Todos os endpoints exigem **Basic Auth**. Tanto a porta quanto as credenciais mudam conforme o modo em que a aplicação subiu:

| Modo | Porta | Origem das credenciais | Padrão |
|---|---|---|---|
| Docker | `5000` | `.env` (`BASIC_AUTH_USER` / `BASIC_AUTH_PASS`) | o que você definir |
| Fora do Docker | `5039` | `appsettings.json` (`BasicAuth:User` / `BasicAuth:Pass`) | `admin` / `password` |

Exemplo com a aplicação em Docker, usando as credenciais do `.env`:

```bash
curl -u usuario:senha http://localhost:5000/api/produto
```

Exemplo fora do Docker, com os valores padrão do `appsettings.json`:

```bash
curl -u admin:password http://localhost:5039/api/produto
```

No Swagger, use o botão **Authorize** e informe usuário e senha.

## Endpoints

Todos sob `/api/produto`:

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/produto` | Lista paginada (`pageNumber`, `pageSize`) |
| `GET` | `/api/produto/{id}` | Busca por id |
| `POST` | `/api/produto` | Cadastra |
| `PATCH` | `/api/produto/{id}` | Atualiza parcialmente |
| `DELETE` | `/api/produto/{id}` | Remove |

O Swagger só é exposto no ambiente `Development`.

## Parando os containers

```bash
docker compose down
```

Para apagar também os dados do Postgres:

```bash
docker compose down -v
```
