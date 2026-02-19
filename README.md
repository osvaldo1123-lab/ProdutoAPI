# API .NET 8 – CRUD de Produtos

## Descrição

API REST desenvolvida com ASP.NET Core 8 para gerenciamento de produtos.

O projeto implementa operações CRUD completas utilizando Entity Framework Core com SQLite como banco de dados.

---

## Tecnologias Utilizadas

- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core 8
- SQLite
- Swagger (OpenAPI)
- C#

---

## Estrutura do Projeto

O projeto está organizado da seguinte forma:

```
api_dotnet
    Data
        AppDbContext.cs
    Models
        Produto.cs
    Migrations
    Program.cs
    appsettings.json
    api_dotnet.csproj
```

- **Models**: Contém as entidades da aplicação.
- **Data**: Responsável pelo contexto do Entity Framework.
- **Migrations**: Arquivos de versionamento do banco de dados.
- **Program.cs**: Configuração da aplicação e pipeline HTTP.

---

## Modelo de Dados

```csharp
public class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Desc { get; set; }

    public decimal Preco { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

---

## Como Executar o Projeto

### 1. Clonar o repositório

```bash
git clone <url-do-repositorio>
cd api_dotnet
```

### 2. Restaurar as dependências

```bash
dotnet restore
```

### 3. Aplicar as migrations

```bash
dotnet ef database update
```

Esse comando irá gerar o arquivo `app.db` com as tabelas necessárias.

### 4. Executar a aplicação

```bash
dotnet run
```

A porta utilizada será exibida no terminal.

---

## Documentação da API

Após iniciar a aplicação, a documentação interativa estará disponível em:

```
http://localhost:<porta>/swagger
```

---

## Endpoints Disponíveis

### GET /produtos

Lista todos os produtos cadastrados.

### GET /produtos/{id}

Retorna um produto específico com base no ID informado.

### POST /produtos

Cria um novo produto.

Exemplo de requisição:

```json
{
  "nome": "Notebook",
  "desc": "Notebook para desenvolvimento",
  "preco": 3500.00
}
```

### PUT /produtos/{id}

Atualiza os dados de um produto existente.

### DELETE /produtos/{id}

Remove um produto do banco de dados.

---

## Banco de Dados

- Banco utilizado: SQLite  
- Arquivo gerado automaticamente: `app.db`  
- ORM: Entity Framework Core  
- Versionamento de schema através de Migrations  

---

## Conceitos Aplicados

- Arquitetura Web API
- Implementação de CRUD
- Migrations com Entity Framework Core
- Injeção de Dependência
- Configuração via `appsettings.json`
- Documentação automática com Swagger

---


Projeto desenvolvido para fins de estudo e prática em desenvolvimento backend com .NET 8.
