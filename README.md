# Checkpoint 2 – ASP.NET Core MVC  
### Sistema de Gerenciamento de Veículos  

---

## Integrantes
Nome: Gustavo Dantas RM: 560685 
Nome: Paulo Neto  RM: 560262  
Nome: Jennyfer   RM: 561020  
Nome: Ivanildo   RM: 560049  
Nome: Leticia   RM: 559258  
Nome: Davi    RM: 559906  
---

## Tema do Projeto

**Sistema de Gerenciamento de Veículos**

O projeto tem como objetivo criar uma aplicação ASP.NET Core MVC para **controle de veículos**, permitindo **cadastrar, visualizar, editar, excluir e pesquisar** veículos de forma simples e intuitiva.  

O foco é aplicar os principais conceitos do framework, como o uso do padrão MVC, Tag Helpers, validações com Data Annotations, e enums.  

---

## Funcionalidades Implementadas

- **Cadastrar veículos (Create):** formulário para adicionar novo veículo com campos de marca, modelo, ano, tipo, data de compra, preço e status de venda.  
- **Listar veículos (Read):** exibe os veículos cadastrados em uma tabela organizada.  
- **Editar veículos (Update):** permite alterar informações de um veículo existente.  
- **Excluir veículos (Delete):** possui tela de confirmação antes da exclusão definitiva.  
- **Pesquisar veículos:** campo de busca que filtra a lista por marca ou modelo.  
- **Validações:** feitas com *Data Annotations* (`[Required]`, `[Range]`, etc.).  
- **Enum para tipo de veículo:** seleção feita via *dropdown list* populada com Tag Helpers.  

---

## Tecnologias Utilizadas

- **Linguagem:** C#  
- **Framework:** ASP.NET Core MVC (.NET 7.0)  
- **IDE:** Visual Studio 2022  
- **Layout:** Bootstrap 5 (via CDN)  
- **Banco de Dados:** Armazenamento em memória (sem uso de banco de dados)  

---

## Estrutura do Projeto

```
Checkpoint2_Veiculos/
│
├── Controllers/
│ └── VehiclesController.cs
│
├── Models/
│ ├── Vehicle.cs
│ └── VehicleType.cs
│
├── TagHelpers/
│ └── BadgeTagHelper.cs
│
├── Views/
│ ├── Vehicles/
│ │ ├── Index.cshtml
│ │ ├── Create.cshtml
│ │ ├── Edit.cshtml
│ │ ├── Details.cshtml
│ │ └── Delete.cshtml
│ └── Shared/
│ └── _Layout.cshtml
│
├── Properties/
│ └── launchSettings.json
│
├── Program.cs
├── Checkpoint2.Veiculos.csproj
├── Checkpoint2.Veiculos.sln
└── README.txt
```

---

## Estrutura e Funcionamento

O projeto segue o padrão **Model-View-Controller (MVC)**:

- **Model:** define os dados e validações (classe `Vehicle`).  
- **Controller:** controla as ações do usuário e o fluxo de dados (classe `VehiclesController`).  
- **View:** exibe as páginas Razor com o uso de *Tag Helpers* e integração direta com o C#.  

Os dados são mantidos em uma lista estática em memória, simulando um repositório. As operações de CRUD e pesquisa atuam diretamente nessa lista.  

---

## Dependências e Pacotes Utilizados

Criado a partir do template padrão “ASP.NET Core Web App (Model-View-Controller)” do Visual Studio.  
Pacotes principais:  

- Microsoft.AspNetCore.Mvc  
- Microsoft.AspNetCore.Razor.Runtime  
- Microsoft.VisualStudio.Web.CodeGeneration.Design  

---

## Prints das Telas

(Adicionar aqui as imagens das telas reais do sistema)

- **Tela Inicial (Index):** lista de veículos e campo de pesquisa.  
- **Cadastro (Create):** formulário de novo veículo.  
- **Edição (Edit):** alteração de informações.  
- **Detalhes (Details):** exibição de informações completas.  
- **Exclusão (Delete):** confirmação antes de remover o registro.  

---

## Como Executar o Projeto

1. Abra o **Visual Studio 2022**.  
2. Vá em **Arquivo → Abrir → Projeto/Solução** e selecione `Checkpoint2_Veiculos.sln`.  
3. Defina o projeto como **Startup Project**.  
4. Vá em **Compilar → Recompilar Solução**.  
5. Execute com **Ctrl + F5**.  
6. O sistema abrirá no navegador padrão.  

---

## Repositório GitHub
  
`https://github.com/gDantazz/Checkpoint2_Veiculos?tab=readme-ov-file`  

---

## Prints do projeto

![Principal](image.png)
![Cadastro de veículo](image-1.png)
![Exclusão de veículo](image-2.png)
