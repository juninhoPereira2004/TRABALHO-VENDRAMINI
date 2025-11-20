# API de Livros/Autores (EF Core)

Este projeto cria uma API ASP.NET Core para gerenciar autores e livros utilizando Entity Framework Core com SQLite.

## Requisitos

- .NET SDK 8 (ou superior) instalado
  - Download: https://dotnet.microsoft.com/pt-br/download

## Como executar

1. Abra um terminal na pasta do projeto `LibraryApi`.
2. Restaure os pacotes e build:
   ```powershell
   dotnet restore
   dotnet build
   ```
3. Execute a API:
   ```powershell
   dotnet run --project .\LibraryApi\LibraryApi.csproj
   ```
4. Acesse a documentação Swagger:
   - https://localhost:7044/swagger ou http://localhost:5147/swagger

Ao iniciar, o banco de dados `library.db` (SQLite) será criado automaticamente na mesma pasta do projeto.

## Endpoints

- Autores (`/api/authors`)
  - GET `/api/authors` — lista autores (com livros)
  - GET `/api/authors/{id}` — obtém um autor
  - POST `/api/authors` — cria autor
  - PUT `/api/authors/{id}` — atualiza autor
  - DELETE `/api/authors/{id}` — exclui autor (bloqueia se houver livros)

- Livros (`/api/books`)
  - GET `/api/books` — lista livros (com autor)
  - GET `/api/books/{id}` — obtém um livro
  - POST `/api/books` — cria livro (requer `AuthorId` válido)
  - PUT `/api/books/{id}` — atualiza livro (requer `AuthorId` válido)
  - DELETE `/api/books/{id}` — exclui livro

### Exemplos (PowerShell)

Criar autor:
```powershell
Invoke-RestMethod -Method Post -Uri "https://localhost:7044/api/authors" -ContentType 'application/json' -Body '{"name":"Machado de Assis","email":"machado@example.com"}'
```

Criar livro (substitua `1` pelo ID do autor):
```powershell
Invoke-RestMethod -Method Post -Uri "https://localhost:7044/api/books" -ContentType 'application/json' -Body '{"title":"Dom Casmurro","authorId":1}'
```

## Observações

- As exclusões de autores são bloqueadas se houver livros vinculados (retorna 409 Conflict).
- Para usar migrações do EF Core (opcional):
  ```powershell
  dotnet tool install --global dotnet-ef
  dotnet ef migrations add InitialCreate --project .\LibraryApi
  dotnet ef database update --project .\LibraryApi
  ```
