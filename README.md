API .NET 8 – CRUD de Produtos

Descrição
API REST desenvolvida com ASP.NET Core 8 para gerenciamento de produtos.
O projeto implementa operações CRUD completas utilizando Entity Framework Core e SQLite como banco de dados.


Tecnologias Utilizadas
.NET 8 (ASP.NET Core Web API)
Entity Framework Core 8
SQLite
Swagger (OpenAPI)
C#


Estrutura do Projeto
api_dotnet/
│
├── Models/
│   └── Produto.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Migrations/
│
├── Program.cs
├── appsettings.json
└── api_dotnet.csproj


Modelo de Dados
public class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Desc { get; set; }

    public decimal Preco { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


Como Executar o Projeto
1. Clonar o repositório

2. Restaurar dependências
dotnet restore

3. Aplicar migrations
dotnet ef database update

Esse comando irá gerar o arquivo app.db com as tabelas necessárias.

4. Executar a aplicação
dotnet run

A porta utilizada será exibida no terminal.

Swagger:
http://localhost:<porta>/swagger


Endpoints Disponíveis
GET /produtos
Lista todos os produtos.

GET /produtos/{id}
Retorna um produto específico por ID.

POST /produtos
Cria um novo produto.

Exemplo de JSON:
{
  "nome": "Notebook",
  "desc": "Notebook para desenvolvimento",
  "preco": 3500.00
}

PUT /produtos/{id}
Atualiza um produto existente.

DELETE /produtos/{id}
Remove um produto do banco de dados.


Banco de Dados
Banco utilizado: SQLite
Arquivo gerado automaticamente: app.db
ORM: Entity Framework Core
Migrations utilizadas para versionamento do schema


Conceitos Aplicados
Arquitetura Web API
CRUD completo
Migrations com Entity Framework Core
Injeção de Dependência
Configuração via appsettings.json
Documentação automática com Swagger


Projeto desenvolvido para fins de estudo e prática em desenvolvimento backend com .NET 8.