# 🛒 BalangaStore — E-commerce Fullstack

Projeto Fullstack completo de uma loja virtual de eletrônicos e acessórios (BalangaStore), desenvolvido para consolidar conhecimentos em desenvolvimento Web (Front-end, Back-end e Banco de Dados).

##  Visão Geral do Projeto
O objetivo foi construir uma aplicação real de e-commerce, desde a modelagem do banco de dados até a interface do usuário, aplicando boas práticas de arquitetura em camadas, segurança de dados e integração de APIs.

##  Tecnologias Utilizadas
*   **Front-end:** HTML5, CSS3, JavaScript, Bootstrap, jQuery, SweetAlert2.
*   **Back-end:** C# / .NET, **Entity Framework Core** (para gestão do contexto e execução de comandos) e **ADO.NET** (SQL Puro para leitura de dados e Stored Procedures).
*   **Segurança:** Criptografia de senhas com BCrypt, Autenticação via Token JWT.
*   **Banco de Dados:** SQL Server (scripts de criação de tabelas e procedures inclusos no repositório).

##  Estrutura do Repositório
*   **`EcommerceAPI/`**: Código-fonte do Back-end. Estruturado com Controllers, Services, Repositories e Injeção de Dependência.
*   **`Ecommerce-Frontend/`**: Arquivos estáticos da interface do usuário (HTML, CSS, JS e imagens).
*   **`Banco de dados Sql/`**: Scripts SQL para a criação das tabelas e das Stored Procedures (ex: `sp_CadastroCliente`, `sp_ListarProdutosVitrine`).

## ⚙️ Destaques Técnicos do Back-end
*   **Arquitetura Híbrida de Dados:** Utilização do **Entity Framework Core** para operações facilitadas e execução de comandos SQL (como `ExecuteSqlRawAsync`), combinado com **ADO.NET puro** (`SqlDataReader`) para consultas que exigem alta performance e mapeamento dinâmico de dados.
*   **Stored Procedures:** A lógica de banco de dados (listagem e persistência) é executada diretamente no SQL Server via Stored Procedures, garantindo mais segurança e performance.
*   **Segurança:** As senhas dos usuários nunca são salvas em texto puro no banco; elas passam por um processo de Hash usando a biblioteca **BCrypt** antes da persistência.
*   **Separação de Responsabilidades:** Os Controllers não acessam o banco diretamente, delegando as regras de acesso a dados para a camada de Repositories.

##  Funcionalidades (MVP)
*   Vitrine de produtos dinâmica consumindo dados da API.
*   Carrinho de compras lateral (Offcanvas) com cálculo de total.
*   Cadastro de usuários e login seguro.
*   Filtro por categorias.
*   Layout responsivo e animações de interface.

## 💻 Como executar o projeto localmente
1. Clone o repositório.
2. Execute os scripts da pasta `Banco de dados Sql` no seu SQL Server local para criar as tabelas e procedures.
3. Abra a solução `EcommerceAPI.sln` no Visual Studio, ajuste a string de conexão no `appsettings.json` e rode a aplicação.
4. Abra o arquivo `index.html` da pasta `Ecommerce-Frontend` no navegador (ou use a extensão Live Server do VS Code).

---
Desenvolvido por [Bernardo Joaquim Domingos](https://github.com/bernardo-dev-maker)
