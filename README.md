# API de Estoque

Sistema de gerenciamento de produtos com operações CRUD.

## Execução
baixar arquivos

```bash
dotnet restore
dotnet run
```

Acesse: http://localhost:5099
Swagger: http://localhost:5099/swagger

## Rotas da API

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | /api/products | Lista todos os produtos |
| GET | /api/products/{id} | Busca produto por ID |
| POST | /api/products | Cria novo produto |
| PUT | /api/products/{id} | Atualiza produto |
| DELETE | /api/products/{id} | Remove produto |

## Exemplo de Produto

```json
{
  "id": 1,
  "nome": "Notebook",
  "categoria": "Eletrônicos",
  "quantidade": 10,
  "criadoEm": "2025-10-31T10:00:00Z"
}
```

## Validações

- Nome: obrigatório, único, máximo 120 caracteres
- Categoria: obrigatória, máximo 100 caracteres
- Quantidade: obrigatória, maior ou igual a 0