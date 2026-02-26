# Planos de Saúde API

API RESTful para gerenciamento de beneficiários e contratações de planos de saúde, desenvolvida com ASP.NET Core, Clean Architecture, CQRS com MediatR, AutoMapper e EF Core.

## Pré-requisitos

- .NET 9 SDK

## Configuração Inicial

Clone o repositório:
```bash
git clone https://github.com/alberttdantas/PlanosSaudeAPI.git
```

Restaure os pacotes NuGet:
```bash
dotnet restore
```

Construa a aplicação:
```bash
dotnet build
```

## Executando a Aplicação
```bash
cd PlanosSaude.API
dotnet run
```

Acesse o Swagger em: `http://localhost:5224`

## Executando os Testes
```bash
dotnet test
```

## Documentação da API

Após iniciar a aplicação, acesse a documentação e teste os endpoints pelo Swagger em `http://localhost:5224/swagger/index.html`.

## Decisões Técnicas

**Clean Architecture** — separação em Domain, Application, Infrastructure e API para garantir independência entre camadas e facilitar manutenção e testes.

**CQRS com MediatR** — separação de responsabilidades entre leitura e escrita, com pipeline de validação automático via `ValidationBehavior`.

**FluentValidation** — validações centralizadas por command/query, sem poluir os handlers com regras de negócio de entrada.

**Unit of Work + Repository Pattern** — abstração do acesso a dados, permitindo que os handlers dependam apenas de interfaces do Domain.

**AutoMapper** — mapeamento entre entidades e DTOs sem repetição de código nos handlers.

**EF Core InMemory** — banco em memória para facilitar execução sem dependências externas. As configurações de entidade (`IEntityTypeConfiguration`) já estão preparadas para migração futura para PostgreSQL ou SQL Server.

## O que faria com mais tempo

- Migrar o banco para **PostgreSQL** com Docker e aplicar as migrations do EF Core
- Adicionar **Docker e docker-compose** para execução do ambiente completo com um único comando
- Implementar **paginação** nas listagens
- Adicionar **autenticação JWT** nos endpoints
- Corrigir o **timezone** das respostas para horário de Brasília (atualmente em UTC)
- Aumentar a **cobertura de testes** com testes de integração
- Implementar **logs estruturados** com Serilog
- Adicionar endpoint de **health check**

## Exemplos de Requisições

### Criar beneficiário
```http
POST /api/Beneficiarios
Content-Type: application/json

{
  "nome": "João Silva",
  "cpf": "056.512.855-80",
  "dataNascimento": "1990-01-01",
  "email": "joao@email.com",
  "telefone": "79999999999"
}
```

### Atualizar beneficiário
```http
PUT /api/Beneficiarios/{id}
Content-Type: application/json

{
  "nome": "João Silva Atualizado",
  "email": "joao.novo@email.com",
  "telefone": "79999999998"
}
```

### Remover beneficiário
```http
DELETE /api/Beneficiarios/{id}
```

### Criar plano
```http
POST /api/Planos
Content-Type: application/json

{
  "nome": "Plano Básico",
  "codigo": "BSC-001",
  "custoMensal": 350.00,
  "cobertura": 0
}
```

> Cobertura: `0` = Ambulatorial, `1` = Hospitalar, `2` = Referencia

### Criar contratação
```http
POST /api/Contratacoes
Content-Type: application/json

{
  "beneficiarioId": "guid-do-beneficiario",
  "planoId": "guid-do-plano",
  "dataInicio": "2026-03-01"
}
```

### Cancelar contratação
```http
PATCH /api/Contratacoes/{id}/cancelar
```

### Listar contratações por beneficiário
```http
GET /api/Contratacoes/beneficiario/{beneficiarioId}
```