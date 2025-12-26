# Sistema de Microserviços - .NET

Projeto de microserviços desenvolvido com .NET 8, demonstrando comunicação assíncrona via RabbitMQ e roteamento através de API Gateway.

## Estrutura

O sistema é composto por 4 microserviços independentes:

- **UserService** - Gerenciamento de usuários
- **ProductService** - Gerenciamento de produtos e estoque
- **OrderService** - Gerenciamento de pedidos
- **NotificationService** - Processamento de notificações via eventos

E um **API Gateway** utilizando Ocelot para roteamento centralizado.

## Tecnologias Utilizadas

- .NET 8.0
- ASP.NET Core
- Entity Framework Core (SQLite)
- RabbitMQ (Message Queue)
- Ocelot (API Gateway)
- Docker & Docker Compose

## Como Executar

### Pré-requisitos

- .NET 8.0 SDK
- Docker Desktop

### Executar com Docker

```bash
docker-compose up -d
```

Ou use o script batch:

```batch
iniciar-projeto.bat
```

### Executar Localmente

1. Inicie o RabbitMQ:
```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

2. Execute cada serviço:
```bash
cd src/Services/UserService && dotnet run
cd src/Services/ProductService && dotnet run
cd src/Services/OrderService && dotnet run
cd src/Services/NotificationService && dotnet run
cd src/ApiGateway && dotnet run
```

## Endpoints

- **API Gateway**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

### Principais Rotas

- `GET /api/users` - Listar usuários
- `POST /api/users` - Criar usuário
- `GET /api/products` - Listar produtos
- `POST /api/products` - Criar produto
- `GET /api/orders` - Listar pedidos
- `POST /api/orders` - Criar pedido
- `GET /health` - Health check

## Comunicação Assíncrona

Os serviços se comunicam através de eventos publicados no RabbitMQ:

- `user.created`, `user.updated`, `user.deleted`
- `product.created`, `product.updated`, `product.stock.updated`
- `order.created`, `order.status.updated`

O NotificationService consome todos os eventos e processa notificações automaticamente.

## Estrutura do Projeto

```
src/
├── Services/
│   ├── UserService/
│   ├── ProductService/
│   ├── OrderService/
│   └── NotificationService/
└── ApiGateway/
```

## Scripts Úteis

- `iniciar-projeto.bat` - Inicia todos os serviços
- `popular-dados.bat` - Popula dados de exemplo
- `parar-projeto.bat` - Para todos os serviços
- `ver-logs.bat` - Visualiza logs dos serviços

## Observações

- Cada serviço possui seu próprio banco SQLite
- As mensagens do RabbitMQ são consumidas automaticamente
- O API Gateway roteia todas as requisições para os serviços apropriados
