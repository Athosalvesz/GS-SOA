# EcoAlerta Ipiranga — Backend Web API (.NET 8 / C#)

**Curso:** Engenharia de Software — FIAP (3º Ano)  
**Desafio:** Global Solution 2026.2 — CitizenTech  
**Disciplinas:** C# Software Development & Arquitetura Orientada a Serviços (SOA) e Web Services  


## Ficha da CitizenTech

* **Nome da CitizenTech:** EcoAlerta Ipiranga
* **Cidade e bairro:** São Paulo / SP — Região do Ipiranga (Av. Ricardo Jafet, Rua Silva Bueno e entorno)
* **Cidadão beneficiado:** Moradores, trabalhadores e estudantes que transitam pela região do Ipiranga e sofrem com alagamentos repentinos e falta de informação preventiva.
* **Problema, em uma frase:** Falta de monitoramento comunitário e alertas preventivos em tempo real sobre pontos de alagamento e obstrução de bueiros no bairro do Ipiranga durante chuvas fortes.
* **Como funciona:** A solução conecta dados ambientais e relatos sanitizados da comunidade em uma API RESTful em C# (.NET 8), permitindo registrar, consultar e priorizar alertas climáticos por nível de severidade e bairro.
* **O que cada parte faz do repositório:**
  * `Models/` — Entidades de domínio (`AlertaClimatico`).
  * `Data/` — Contexto do Entity Framework Core (`AppDbContext`) e carga inicial (*seed*) de dados simulados.
  * `Services/` — Contratos (`IAlertaService`) e regras de negócio assíncronas com consultas LINQ (`AlertaService`).
  * `Controllers/` — Exposição dos endpoints REST (`AlertasController`).
  * `Program.cs` — Configuração de Injeção de Dependência, banco de dados e documentação Swagger.
* **Indicador de impacto:** Redução no tempo de resposta e exposição de moradores a vias alagadas, medido pelo número de alertas críticos mapeados e consultados preventivamente em dias de chuva.
* **ODS conectados:**
  * **ODS 11 (Cidades e Comunidades Sustentáveis):** Contribui para tornar o bairro mais resiliente e seguro frente a desastres urbanos (alagamentos), apoiando a prevenção e o planejamento comunitário.
  * **ODS 13 (Ação Contra a Mudança Global do Clima):** Reforça a capacidade de adaptação e alerta precoce diante de eventos climáticos extremos locais.

---

## Integrantes da Equipe
* Athos  Rodrigues Alves-RM555515

*(Nota: Todos os dados utilizados neste protótipo são simulados/públicos e sanitizados, sem exposição de dados pessoais reais.)*

---

## Arquitetura e Requisitos Técnicos Implementados

* **Programação Orientada a Objetos (POO), Interfaces e DI:** Modelagem de domínio (`AlertaClimatico`), abstração via `IAlertaService` e injeção de dependência com ciclo `Scoped` (`AddScoped<IAlertaService, AlertaService>()`).
* **Entity Framework Core & LINQ:** Persistência configurada via `AppDbContext` com consultas utilizando operadores LINQ (`Where`, `OrderByDescending`, `ToListAsync`).
* **Programação Assíncrona (`async`/`await`):** Métodos assíncronos em toda a camada de serviço e controladores (`Task<T>`).
* **Documentação Automática (Swagger):** Interface interativa disponível em `/swagger` para inspeção e teste dos endpoints.

---

## Como Executar o Projeto

### Pré-requisitos
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

### Passos
1. Acesse a pasta do projeto:
   ```bash
   cd EcoAlerta.Api
   dotnet restore
   dotnet ef database update
   dotnet run








