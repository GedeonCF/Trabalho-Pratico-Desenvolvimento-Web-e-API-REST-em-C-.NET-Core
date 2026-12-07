# Sistema de Controle de Estoque

Trabalho prático de Desenvolvimento em C# e .NET Core — UNIPAM.

## Identificação
- Aluno(a): Gedeon Custódio FAgundes 
- Domínio: Controle de estoque (Categoria 1:N Produto)

## Tecnologias
- C# / .NET 10
- ASP.NET Core MVC (Razor)
- Entity Framework Core
- PostgreSQL
- Arquitetura em camadas: Domain, Infrastructure, Application e Web

## Requisitos
- .NET 10 SDK
- PostgreSQL 17 ou compatível
- Git (opcional para execução local)

## Configuração do banco
Crie no PostgreSQL um banco chamado `trabalho_dotnet`.
A conexão está em `src/Estoque.Web/appsettings.json`:
`Host=localhost;Port=5432;Database=trabalho_dotnet;Username=postgres;Password=postgres`

Se sua senha local for diferente, altere o valor de `Password` nesse arquivo.

## Preparar e atualizar o banco (Code-First / Migrations)
Na raiz da solução, execute:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet restore
dotnet ef migrations add InitialCreate --project src/Estoque.Infrastructure --startup-project src/Estoque.Web --output-dir Migrations
dotnet ef database update --project src/Estoque.Infrastructure --startup-project src/Estoque.Web
```

A pasta `src/Estoque.Infrastructure/Migrations` gerada deve ser mantida e enviada ao repositório Git.

Se o comando `dotnet tool install` informar que a ferramenta já existe, execute:
`dotnet tool update --global dotnet-ef --version 10.0.0`

## Executar a aplicação
Na raiz da solução:

```bash
dotnet run --project src/Estoque.Web
```

Abra no navegador o endereço HTTP/HTTPS informado no terminal.

## Funcionalidades MVC
- Produtos: listar, cadastrar, editar e excluir.
- Categorias: listar, cadastrar, editar e excluir.
- A listagem de produtos apresenta o nome da categoria.
- Formulários de produto usam uma lista suspensa de categorias.

## Regras de negócio
1. Não permite preço ou quantidade negativos.
2. Não permite excluir categoria que possua produtos vinculados.
3. Exige nome para categoria e produto e valida a categoria informada.

## API REST
Base: `/api/Products`

- `GET /api/Products` — lista produtos.
- `GET /api/Products/{id}` — busca por ID (404 se não existir).
- `POST /api/Products` — cria (201 Created).
- `PUT /api/Products/{id}` — atualiza (204 No Content).
- `DELETE /api/Products/{id}` — exclui (204 No Content).

### Exemplo de POST
```json
{
  "name": "Mouse",
  "price": 59.90,
  "quantity": 10,
  "categoryId": 1
}
```

### Exemplo de PUT
```json
{
  "id": 1,
  "name": "Mouse sem fio",
  "price": 79.90,
  "quantity": 8,
  "categoryId": 1
}
```

Para testar, use o arquivo `src/Estoque.Web/Estoque.Web.http` no VS Code ou Postman. Crie primeiro uma categoria pela interface MVC e use seu ID no JSON.
