# 🍰 Loja de Bolo (Cake Shop)

Um ecossistema completo (Full-Stack) moderno para uma confeitaria artesanal.

Este repositório contém dois projetos principais:
1. **LojaBoloAPI**: Um back-end robusto construído em `C# .NET 9` utilizando Arquitetura Orientada a Domínio (DDD).
2. **LojaBoloWeb**: Uma interface front-end responsiva e bonita utilizando `React + TypeScript` via `Vite`.

---

## 🏗️ 1. Back-End (API)

A API foi projetada para ser escalável e segura, aderindo aos princípios SOLID e Domain-Driven Design.

### Tecnologias
- **Plataforma:** .NET 9 (C#)
- **Banco de Dados:** MySQL com Entity Framework Core
- **Segurança:** ASP.NET Core Identity com autenticação via Tokens JWT (JSON Web Tokens)
- **Design Patterns:** Repository, Unit of Work, Data Transfer Objects (DTOs)
- **Mapeamento:** AutoMapper
- **Documentação:** Swagger OpenAPI

### Estrutura de Projetos (DDD)
- `LojaBolo.Domain`: Camada mais interna. Entidades core (Product, Order, Customer), Value Objects (Address, Money) e Interfaces de Repositório.
- `LojaBolo.Application`: Casos de uso da aplicação, conversão de Entidades para DTOs (Data Transfer Objects) via AutoMapper, e regras de negócio orquestradas.
- `LojaBolo.Infrastructure`: Comunicação externa, contexto do Banco de Dados (`LojaBoloDbContext`), implementações de Repositórios e geração/validação de `JWT`.
- `LojaBolo.API`: Ponto de entrada (Controllers), Middlewares (Tratamento global de execeções) e endpoints expostos via REST.

### Executando a API
```bash
cd LojaBoloAPI/src/LojaBolo.API
dotnet ef database update --project ../LojaBolo.Infrastructure
dotnet run
```
A documentação interativa ficará disponível em `http://localhost:5000/swagger`.

---

## 🎨 2. Front-End (Web App)

A interface de usuário foi focada em proporcionar uma experiência de design *Premium*, utilizando "Glassmorphism" no CSS e responsividade avançada.

### Tecnologias
- **Framework:** React 18 + TypeScript
- **Bundler:** Vite
- **Navegação:** React Router v6
- **Estilos:** Vanilla CSS Centralizado + CSS Variables (sem dependência de UI frameworks pesados)
- **Ícones:** Lucide React

### Funcionalidades
- **Autenticação:** Login e Cadastro totalmente integrados à API com JWT salvo em Contexto global e LocalStorage.
- **Cardápio (Home):** Listagem de todos os bolos com grid dinâmico filtrado por categorias.
- **Carrinho de Compras:** Retenção de itens adicionados ao carrinho, com atualização em tempo real do preço total. Permite checkout validando acesso.
- **Histórico de Pedidos:** Tela onde clientes logados acompanham compras anteriores com tradução de status (Ex: `Shipped` -> `A Caminho`).

### Executando o Front-End
```bash
cd LojaBoloWeb
npm install
npm run dev
```
O aplicativo iniciará com reload rápido em `http://localhost:5173/`.

---

## 👨‍💻 Autor
Desenvolvido por **Caíque**.
