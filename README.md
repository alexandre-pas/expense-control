# 🏠 Residential Expenses Control

Sistema de controle de despesas e receitas residenciais, desenvolvido com **.NET 8 (Backend)** e **React + TypeScript (Frontend)**.

O projeto aplica regras de negócio reais, arquitetura em camadas e consumo de API via frontend.

---

## 📌 Funcionalidades

### 👤 Cadastro de Pessoas
- Criar pessoas
- Listar pessoas
- Deletar pessoas
- Ao deletar uma pessoa, **todas as transações associadas são removidas**
- Campos:
  - Id (gerado automaticamente)
  - Nome
  - Idade (inteiro positivo)

---

### 🗂️ Cadastro de Categorias
- Criar categorias
- Listar categorias
- Finalidade:
  - `Despesa`
  - `Receita`
  - `Ambas`

---

### 💰 Cadastro de Transações
- Criar transações
- Listar transações
- Regras de negócio:
  - Menores de 18 anos **não podem registrar receitas**
  - Categoria deve ser compatível com o tipo da transação  
    Ex: transação do tipo `Despesa` não pode usar categoria `Receita`

Campos:
- Id
- Descrição
- Valor (decimal positivo)
- Tipo (`Despesa` / `Receita`)
- Categoria
- Pessoa

---

### 📊 Consultas
- Totais por pessoa:
  - Total de receitas
  - Total de despesas
  - Saldo (receita - despesa)
- Total geral consolidado no final da listagem
- Totais por categoria (opcional)

---

## 🛠️ Tecnologias Utilizadas

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- Swagger
- Arquitetura em camadas
- Testes:
  - xUnit
  - FluentAssertions

### Frontend
- React
- TypeScript
- Vite
- Axios
- CSS simples

---

## 🧱 Arquitetura do Backend


### Responsabilidades
- **Domain**: entidades, enums e regras de negócio
- **Application**: casos de uso e DTOs
- **Infrastructure**: EF Core e repositórios
- **API**: controllers, middlewares e configuração
- **Tests**: testes unitários e de integração

---

## 🌐 Endpoints Principais

- `POST /api/persons`
- `GET /api/persons`
- `DELETE /api/persons/{id}`

- `POST /api/categories`
- `GET /api/categories`

- `POST /api/transactions`
- `GET /api/transactions/totals-by-person`

---

## 📸 Swagger (Backend)

![Captura de tela_26-12-2025_17290_localhost](https://github.com/user-attachments/assets/493a0806-51a9-4c06-9160-b5d05c2a071b)

<img width="1189" height="853" alt="Captura de tela 2025-12-25 173414" src="https://github.com/user-attachments/assets/cd8ce730-b358-4ce5-a396-de2c756821c3" />

<img width="1085" height="911" alt="Captura de tela 2025-12-25 164428" src="https://github.com/user-attachments/assets/8e676c62-c4c8-48bd-b7a5-4ef16c154ded" />

<img width="1222" height="853" alt="Captura de tela 2025-12-25 154411" src="https://github.com/user-attachments/assets/27247801-2aba-4ba6-8745-1079a64d0a2d" />

### Frontend em Execução
src/
├── api
├── components
├── pages
├── types
├── App.tsx
└── main.tsx

![Captura de tela_26-12-2025_172819_localhost](https://github.com/user-attachments/assets/e9c8cb5f-e638-4b3d-b4a1-7050e0f1ca5b)



