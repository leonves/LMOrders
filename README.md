# LM Orders - Sistema de Gerenciamento de Pedidos

Sistema back-end desenvolvido em .NET para gerenciar pedidos, seguindo princípios de DDD e SOLID.


O projeto segue **Clean Architecture** com separação em camadas:

- **LMOrders.Domain**: Entidades, interfaces de repositórios e eventos
- **LMOrders.Application**: Serviços de aplicação, DTOs e lógica de negócio
- **LMOrders.Infrastructure**: Implementações de repositórios, cache, mensageria
- **LMOrders.API**: Controllers e configuração da API REST
- **LMOrders.Tests**: Testes unitários

## Tecnologias Utilizadas

- **.NET 9.0**
- **SQL Server**
- **MongoDB** 
- **Redis**
- **RabbitMQ**
- **Entity Framework Core**
- **xUnit + Moq**

**Boas práticas**
- DDD, SOLID, injeção de dependência
- Separação de responsabilidades
- Repository Pattern
- Event-Driven Architecture

### Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)


## Endpoints da API

### Criar Pedido

**POST** `/api/pedidos`

```json
{
  "clienteId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "itens": [
    {
      "produto": "Teste1",
      "quantidade": 1,
      "precoUnitario": 3500.00
    },
    {
      "produto": "Teste2",
      "quantidade": 2,
      "precoUnitario": 50.00
    }
  ]
}
```

**Resposta 201 Created:**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "clienteId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "data": "2025-10-25T18:30:00Z",
  "status": "Criado",
  "valorTotal": 3600.00,
  "itens": [
    {
      "id": "...",
      "produto": "Teste1",
      "quantidade": 1,
      "precoUnitario": 3500.00,
      "subtotal": 3500.00
    },
    {
      "id": "...",
      "produto": "Teste2",
      "quantidade": 2,
      "precoUnitario": 50.00,
      "subtotal": 100.00
    }
  ]
}
```

### Obter Pedido

**GET** `/api/pedidos/{id}`

**Resposta 200 OK:**

**Resposta 404 Not Found:**

## Decisões Técnicas

### Por que Clean Architecture?
- Separação clara de responsabilidades
- Independência de frameworks
- Facilita testes
- Manutenibilidade

### Por que RabbitMQ?
- Comunicação assíncrona
- Facilidaide de implementação

### Para subir o projeto via docker:
- **Executar**: `docker-compose up -d`
- **API**: http://localhost:8080
- **Swagger**: http://localhost:8080/swagger