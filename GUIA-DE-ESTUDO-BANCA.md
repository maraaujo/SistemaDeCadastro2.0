# Guia de estudo para a banca — Sistema de Gestão Assistencial

> Material de estudo para a defesa do TCC. Explica **o que** o sistema faz, **como** faz e **por que** cada decisão foi tomada, com base exclusivamente no código-fonte real: backend em ASP.NET Core 8 (C#), front-end em Vue 3 + Vuetify e banco MySQL. Cobre arquitetura em camadas, Clean Architecture, padrão Repository, SOLID, injeção de dependência, modelagem de dados, o fluxo completo de um CRUD, comunicação HTTP/REST, segurança, regras de negócio de cada módulo, testes, implantação, limitações e um simulado da banca com perguntas fáceis, intermediárias, difíceis e críticas.
>
> Gerado a partir do código em 25/11/2026. Cada trecho de código indica o arquivo de origem; se o código mudar depois desta data, confira o arquivo original.

## Sumário

- [1. Visão geral do sistema](#1-visão-geral-do-sistema)
  - [1.1 Qual problema o sistema resolve](#11-qual-problema-o-sistema-resolve)
  - [1.2 Modelo de negócio: SaaS multi-instituição](#12-modelo-de-negócio-saas-multi-instituição)
  - [1.3 Quem usa o sistema (perfis)](#13-quem-usa-o-sistema-perfis)
  - [1.4 Visão de arquitetura em uma página](#14-visão-de-arquitetura-em-uma-página)
  - [1.5 Números do projeto (para citar na apresentação)](#15-números-do-projeto-para-citar-na-apresentação)
  - [1.6 Como ler este guia](#16-como-ler-este-guia)
- [2. Arquitetura do backend](#2-arquitetura-do-backend)
  - [2.1 Visão geral em uma frase](#21-visão-geral-em-uma-frase)
  - [2.2 Projetos da solução e direção das dependências](#22-projetos-da-solução-e-direção-das-dependências)
  - [2.3 Ciclo de vida de uma requisição](#23-ciclo-de-vida-de-uma-requisição)
  - [2.4 Injeção de dependência (DI)](#24-injeção-de-dependência-di)
  - [2.5 Padrão Repository](#25-padrão-repository)
  - [2.6 Camada de aplicação (classes `*App`)](#26-camada-de-aplicação-classes-app)
  - [2.7 Controllers](#27-controllers)
  - [2.8 Princípios SOLID e outros padrões presentes](#28-princípios-solid-e-outros-padrões-presentes)
  - [2.9 Perguntas prováveis da banca (com respostas-modelo)](#29-perguntas-prováveis-da-banca-com-respostas-modelo)
  - [2.10 Pontos fracos para ter na ponta da língua](#210-pontos-fracos-para-ter-na-ponta-da-língua)
- [3. Banco de dados e modelagem de dados](#3-banco-de-dados-e-modelagem-de-dados)
  - [3.1 SGBD, provedor e hospedagem](#31-sgbd-provedor-e-hospedagem)
  - [3.2 Entidades, tabelas e diagrama ER](#32-entidades-tabelas-e-diagrama-er)
  - [3.3 Relacionamentos e comportamento de exclusão](#33-relacionamentos-e-comportamento-de-exclusão)
  - [3.4 Decisões de modelagem](#34-decisões-de-modelagem)
  - [3.5 Multi-tenancy: isolamento entre instituições](#35-multi-tenancy-isolamento-entre-instituições)
  - [3.6 Auditoria automática (`log_acesso`)](#36-auditoria-automática-log_acesso)
  - [3.7 Migrations e scripts SQL](#37-migrations-e-scripts-sql)
  - [3.8 Índices e desempenho](#38-índices-e-desempenho)
  - [3.9 Integridade dos dados](#39-integridade-dos-dados)
  - [3.10 Consultas reais explicadas](#310-consultas-reais-explicadas)
  - [3.11 Pontos fracos conhecidos (resumo para revisar antes da banca)](#311-pontos-fracos-conhecidos-resumo-para-revisar-antes-da-banca)
  - [3.12 Perguntas prováveis da banca (com respostas-modelo)](#312-perguntas-prováveis-da-banca-com-respostas-modelo)
- [4. Segurança, autenticação e autorização](#4-segurança-autenticação-e-autorização)
  - [4.1 Fluxo de login de ponta a ponta](#41-fluxo-de-login-de-ponta-a-ponta)
  - [4.2 Autorização: papéis, policies e permissões](#42-autorização-papéis-policies-e-permissões)
  - [4.3 Proteção contra força bruta](#43-proteção-contra-força-bruta)
  - [4.4 Redefinição de senha por e-mail](#44-redefinição-de-senha-por-e-mail)
  - [4.5 Isolamento multi-instituição e prevenção de IDOR](#45-isolamento-multi-instituição-e-prevenção-de-idor)
  - [4.6 Auditoria (log de acesso)](#46-auditoria-log-de-acesso)
  - [4.7 Segurança de transporte e do navegador](#47-segurança-de-transporte-e-do-navegador)
  - [4.8 Segredos e configuração](#48-segredos-e-configuração)
  - [4.9 LGPD e dados de saúde de pessoas idosas](#49-lgpd-e-dados-de-saúde-de-pessoas-idosas)
  - [4.10 Fragilidades conhecidas (verificadas no código)](#410-fragilidades-conhecidas-verificadas-no-código)
  - [4.11 Perguntas prováveis da banca (com respostas-modelo)](#411-perguntas-prováveis-da-banca-com-respostas-modelo)
- [5. Funcionalidades do sistema](#5-funcionalidades-do-sistema)
  - [5.1 Conceitos que valem para todos os módulos](#51-conceitos-que-valem-para-todos-os-módulos)
  - [5.2 Acolhidos (Patient)](#52-acolhidos-patient)
  - [5.3 Responsáveis (Responsible)](#53-responsáveis-responsible)
  - [5.4 Tipos sanguíneos (BloodType)](#54-tipos-sanguíneos-bloodtype)
  - [5.5 Condições clínicas (catálogo global) e condições do acolhido](#55-condições-clínicas-catálogo-global-e-condições-do-acolhido)
  - [5.6 Medicamentos — catálogo da instituição (Medicine)](#56-medicamentos--catálogo-da-instituição-medicine)
  - [5.7 Medicamentos programados / prescrição (MedicinePatientClinicalCondition)](#57-medicamentos-programados--prescrição-medicinepatientclinicalcondition)
  - [5.8 Fluxo completo da medicação](#58-fluxo-completo-da-medicação)
  - [5.9 Lembretes de medicação (GetMedicineReminders)](#59-lembretes-de-medicação-getmedicinereminders)
  - [5.10 Administração de medicamento (registro da dose)](#510-administração-de-medicamento-registro-da-dose)
  - [5.11 Histórico de administração](#511-histórico-de-administração)
  - [5.12 Relatório diário (e versão para impressão/PDF)](#512-relatório-diário-e-versão-para-impressãopdf)
  - [5.13 Agendamentos/atendimentos (Appointment) e Pagamentos (Payment)](#513-agendamentosatendimentos-appointment-e-pagamentos-payment)
  - [5.14 Funcionários, Departamentos e Vínculo acolhido-funcionário](#514-funcionários-departamentos-e-vínculo-acolhido-funcionário)
  - [5.15 Dashboard e Home](#515-dashboard-e-home)
  - [5.16 Painel administrativo SaaS (AdminOverview)](#516-painel-administrativo-saas-adminoverview)
  - [5.17 Instituições, Planos, Assinaturas e Pagamentos de assinatura](#517-instituições-planos-assinaturas-e-pagamentos-de-assinatura)
  - [5.18 Contas de acesso (LoginAccount) e Permissões](#518-contas-de-acesso-loginaccount-e-permissões)
  - [5.19 Assistente interno (InternalAssistant)](#519-assistente-interno-internalassistant)
  - [5.20 Manutenção (limpezas globais e contagens)](#520-manutenção-limpezas-globais-e-contagens)
  - [5.21 Logs de acesso (auditoria)](#521-logs-de-acesso-auditoria)
  - [5.22 Tratamento de fuso horário (America/Sao_Paulo)](#522-tratamento-de-fuso-horário-americasao_paulo)
  - [5.23 Resumo das limitações encontradas (para você não ser pega de surpresa)](#523-resumo-das-limitações-encontradas-para-você-não-ser-pega-de-surpresa)
  - [5.24 Perguntas prováveis da banca](#524-perguntas-prováveis-da-banca)
- [6. Front-end e o CRUD de ponta a ponta](#6-front-end-e-o-crud-de-ponta-a-ponta)
  - [6.1 A pilha tecnológica (e o porquê de cada escolha)](#61-a-pilha-tecnológica-e-o-porquê-de-cada-escolha)
  - [6.2 Estrutura do projeto, layouts e rotas](#62-estrutura-do-projeto-layouts-e-rotas)
  - [6.3 Comunicação com a API](#63-comunicação-com-a-api)
  - [6.4 CRUD de ponta a ponta: o cadastro de Departamentos](#64-crud-de-ponta-a-ponta-o-cadastro-de-departamentos)
  - [6.5 Reatividade: como a tela "se atualiza sozinha"](#65-reatividade-como-a-tela-se-atualiza-sozinha)
  - [6.6 Outros padrões de tela que vale conhecer](#66-outros-padrões-de-tela-que-vale-conhecer)
  - [6.7 Build e deploy do front](#67-build-e-deploy-do-front)
  - [6.8 Perguntas prováveis da banca (com respostas-modelo)](#68-perguntas-prováveis-da-banca-com-respostas-modelo)
- [7. Comunicação entre front-end e back-end: HTTP, REST, status e erros](#7-comunicação-entre-front-end-e-back-end-http-rest-status-e-erros)
  - [7.1 Fundamentos, do mais simples ao mais preciso](#71-fundamentos-do-mais-simples-ao-mais-preciso)
  - [7.2 Convenções de endpoints: como cada verbo é usado](#72-convenções-de-endpoints-como-cada-verbo-é-usado)
  - [7.3 Códigos de status que o sistema REALMENTE produz](#73-códigos-de-status-que-o-sistema-realmente-produz)
  - [7.4 O contrato `ApiResponse`](#74-o-contrato-apiresponse)
  - [7.5 Tratamento de erros de ponta a ponta](#75-tratamento-de-erros-de-ponta-a-ponta)
  - [7.6 Validação em camadas](#76-validação-em-camadas)
  - [7.7 CORS, preflight, serialização, datas e paginação](#77-cors-preflight-serialização-datas-e-paginação)
  - [7.8 Diagramas de sequência](#78-diagramas-de-sequência)
  - [7.9 Limitações e dívida técnica deste tema, e como melhorar](#79-limitações-e-dívida-técnica-deste-tema-e-como-melhorar)
  - [7.10 Perguntas da banca (com respostas fundamentadas no código)](#710-perguntas-da-banca-com-respostas-fundamentadas-no-código)
- [8. Testes, infraestrutura e implantação](#8-testes-infraestrutura-e-implantação)
  - [8.1 Estratégia de testes](#81-estratégia-de-testes)
  - [8.2 Como rodar os testes e o que a campanha de CRUD encontrou](#82-como-rodar-os-testes-e-o-que-a-campanha-de-crud-encontrou)
  - [8.3 Containerização (Docker)](#83-containerização-docker)
  - [8.4 Implantação (deploy)](#84-implantação-deploy)
  - [8.5 Configuração e segredos](#85-configuração-e-segredos)
  - [8.6 Controle de versão (Git)](#86-controle-de-versão-git)
  - [8.7 Qualidade de código](#87-qualidade-de-código)
  - [8.8 Limitações e trabalhos futuros](#88-limitações-e-trabalhos-futuros)
  - [8.9 Perguntas prováveis da banca](#89-perguntas-prováveis-da-banca)
- [9. Simulado da banca: perguntas por nível e perguntas críticas](#9-simulado-da-banca-perguntas-por-nível-e-perguntas-críticas)
  - [9.1 Como usar este simulado](#91-como-usar-este-simulado)
  - [9.2 Perguntas fáceis](#92-perguntas-fáceis)
  - [9.3 Perguntas intermediárias](#93-perguntas-intermediárias)
  - [9.4 Perguntas difíceis](#94-perguntas-difíceis)
  - [9.5 Perguntas críticas: "por que X e não Y?"](#95-perguntas-críticas-por-que-x-e-não-y)
  - [9.6 Perguntas "pegadinha" e como lidar com calma](#96-perguntas-pegadinha-e-como-lidar-com-calma)
- [10. Revisão final: roteiro, perguntas gerais e glossário](#10-revisão-final-roteiro-perguntas-gerais-e-glossário)
  - [10.1 Roteiro sugerido para a apresentação (10–15 minutos)](#101-roteiro-sugerido-para-a-apresentação-1015-minutos)
  - [10.2 Perguntas gerais (que atravessam o sistema todo)](#102-perguntas-gerais-que-atravessam-o-sistema-todo)
  - [10.3 Limitações conhecidas e trabalhos futuros (diga antes que perguntem)](#103-limitações-conhecidas-e-trabalhos-futuros-diga-antes-que-perguntem)
  - [10.4 Correções feitas durante a revisão do sistema](#104-correções-feitas-durante-a-revisão-do-sistema)
  - [10.5 Glossário rápido](#105-glossário-rápido)
  - [10.6 Checklist antes da banca (coisas para conferir no sistema publicado)](#106-checklist-antes-da-banca-coisas-para-conferir-no-sistema-publicado)
- [Apêndice A — Mapa completo do código](#apêndice-a--mapa-completo-do-código)
  - [A.1 Como o código está organizado](#a1-como-o-código-está-organizado)
  - [A.2 Endpoints da API](#a2-endpoints-da-api)
  - [A.3 Camada de aplicação (SistemaDeCadastro.APP)](#a3-camada-de-aplicação-sistemadecadastroapp)
  - [A.4 Repositórios](#a4-repositórios)
  - [A.5 Domínio](#a5-domínio)
  - [A.6 `Program.cs` linha a linha (agrupado)](#a6-programcs-linha-a-linha-agrupado)
  - [A.7 Front-end](#a7-front-end)
  - [A.8 Código morto e sobras de template](#a8-código-morto-e-sobras-de-template)

---

# 1. Visão geral do sistema

## 1.1 Qual problema o sistema resolve

Instituições de Longa Permanência para Idosos (ILPIs) cuidam de muitas pessoas ao mesmo tempo. Cada idoso (no sistema, **acolhido**) tem condições clínicas, uma lista de medicamentos com horários próprios, responsáveis/familiares, atendimentos agendados e uma equipe de cuidadores. Quando isso fica em papel ou planilha, os riscos são concretos:

- **dose esquecida ou dada duas vezes** (ninguém sabe se o colega já deu o remédio das 8h);
- **falta de histórico confiável** para o médico ou para a família ("ele tomou o remédio ontem à noite?");
- **informação espalhada** (prescrição num caderno, contatos dos responsáveis em outro, escala da equipe numa planilha).

O **Sistema de Gestão Assistencial** centraliza tudo isso: cadastra o acolhido com responsáveis, condições clínicas e medicamentos programados; mostra os **lembretes das próximas doses**; registra **quem administrou cada dose e quando**; gera o **histórico** e o **relatório diário de medicação** (com versão para imprimir/salvar em PDF); organiza **agendamentos**, **funcionários** e **departamentos**.

## 1.2 Modelo de negócio: SaaS multi-instituição

O sistema foi construído como **SaaS** (*Software as a Service*): **uma única instalação atende várias instituições**. Cada instituição só enxerga os próprios dados, e existe um **administrador da plataforma** (o "dono" do SaaS) que:

- cadastra instituições, planos e assinaturas;
- cria contas de acesso;
- mantém catálogos globais (ex.: condições clínicas);
- acompanha o **Painel Administrativo** (faturamento, assinaturas ativas, novas × canceladas, idosos gerenciados, doses administradas, adesão) e exporta esse painel em PDF.

> **Frase para a banca:** "É um sistema multi-inquilino (*multi-tenant*): um banco compartilhado, em que cada registro pertence a uma instituição, e um filtro global do Entity Framework garante que cada usuário só veja os dados da sua instituição."

## 1.3 Quem usa o sistema (perfis)

| Perfil | Quem é | O que faz |
|---|---|---|
| **Administrador da plataforma** | Usuário `Administrador` **sem** instituição vinculada | Painel administrativo, instituições, planos, contas de acesso, catálogos globais, manutenção, logs |
| **Administrador da instituição** | `Administrador` **com** instituição | Gerencia a própria ILPI: acolhidos, equipe, medicamentos, relatórios |
| **Colaborador / cuidador** | Usuário da instituição | Consulta lembretes, registra administração de medicamentos, consulta acolhidos e agendamentos |

Os detalhes de como esses perfis são verificados (JWT, *policies*, filtro por instituição) estão no **Capítulo 4**.

## 1.4 Visão de arquitetura em uma página

```mermaid
flowchart LR
    U[Usuário no navegador] -->|HTTPS| F[Front-end SPA<br/>Vue 3 + Vuetify<br/>hospedado na Vercel]
    F -->|HTTPS + JSON<br/>Authorization: Bearer JWT| A[API REST<br/>ASP.NET Core 8<br/>container no Google Cloud Run]
    A -->|Entity Framework Core<br/>Pomelo MySQL| D[(MySQL gerenciado)]
```

- **Front-end**: aplicação de página única (*SPA*) em **Vue 3** com **Vuetify** (componentes Material Design), **vue-router** (rotas e proteção de telas), **axios** (chamadas HTTP), **ApexCharts/Chart.js** (gráficos) e **vue3-toastify** (mensagens). Build com **Vite** e deploy na **Vercel**.
- **Back-end**: **API REST** em **ASP.NET Core 8 (C#)**, organizada em camadas (API → Aplicação → Infraestrutura → Domínio), com **Entity Framework Core 8** e o provedor **Pomelo** para MySQL, autenticação **JWT** (`Microsoft.AspNetCore.Authentication.JwtBearer`), senhas com **BCrypt** e documentação **Swagger** (Swashbuckle). Empacotado com **Docker** e publicado no **Google Cloud Run**.
- **Banco de dados**: **MySQL 8.4** relacional, gerenciado na **Aiven**. O esquema nasceu de uma *migration* inicial do EF Core e depois evoluiu por **scripts SQL manuais** (Capítulo 3 explica isso e por que é uma limitação).
- **Testes**: **xUnit** com **EF Core InMemory**, mais de 220 testes automatizados (Capítulo 8).

## 1.5 Números do projeto (para citar na apresentação)

| Item | Quantidade |
|---|---|
| Controllers da API (pasta `Controller/V1`) | 24 |
| Classes de modelo de domínio (`Domain/Models/Stage`) | 26 arquivos (entidades + `ApiResponse`/`ApiErrors`) |
| Grupos de telas no front (`src/views`) | Acolhidos, Medicamentos, Medicamentos programados, Lembretes, Administração/Histórico/Relatório diário, Agendamentos, Funcionários, Departamentos, Condições clínicas, Dashboard, Perfil, Assistente interno, Painel administrativo, Contas, Logs, Manutenção, Login/Recuperação de senha |
| Testes automatizados | 226 (todos passando na última execução) |

## 1.6 Como ler este guia

O guia segue uma **ordem progressiva**: primeiro a estrutura (como o sistema é montado), depois os dados, a segurança e as regras de negócio, então o caminho completo de uma operação do clique até o banco, e por fim qualidade, simulado da banca e revisão.

| Capítulo | Assunto | Quando a banca pergunta… |
|---|---|---|
| 2 | Arquitetura do backend: camadas, Clean Architecture, padrão Repository, injeção de dependência, SOLID | "Como o código está organizado?", "Por que camadas?", "O que é o Repository?" |
| 3 | Banco de dados e modelagem: ER, chaves, cardinalidades, normalização, isolamento por instituição | "Mostre o modelo ER", "Está normalizado?", "Como separa as instituições?" |
| 4 | Segurança, autenticação e autorização | "Como funciona o login?", "Como a senha é guardada?", "E a LGPD?" |
| 5 | Funcionalidades e regras de negócio, módulo a módulo | "Como o sistema calcula a próxima dose?", "O que impede dose duplicada?" |
| 6 | Front-end e um CRUD completo do clique até o banco | "Explique um CRUD de ponta a ponta", "O que é SPA?" |
| 7 | Comunicação front–back: HTTP, REST, códigos de status, validações e tratamento de erros | "Sua API é REST?", "Que status a API devolve?", "Onde você valida os dados?" |
| 8 | Testes, Docker e implantação | "Como você testou?", "Como é o deploy?" |
| 9 | Simulado da banca: perguntas fáceis, intermediárias, difíceis e "por que X e não Y?" | Treino final de respostas |
| 10 | Roteiro de apresentação, limitações, correções, glossário e checklist | Revisão na véspera |
| Apêndice A | Mapa completo do código: cada endpoint, classe, método, rota e tela | Consulta rápida ("o que faz esse método?") |

Cada capítulo traz **trechos do código real** (com o caminho do arquivo), a explicação do **porquê** de cada escolha e, no final, **perguntas prováveis da banca com respostas modelo**.

> **Trilha de estudo sugerida:** (1) leia os capítulos 1 a 3 para entender a estrutura e os dados; (2) leia o Capítulo 6, que amarra front, API, camadas e banco num exemplo só; (3) leia 4, 5 e 7; (4) treine com o Capítulo 9 respondendo em voz alta antes de ler a resposta; (5) na véspera, revise o Capítulo 10.

---

# 2. Arquitetura do backend

> **Objetivo deste capítulo:** saber explicar, com segurança e sem exagero, *como* o backend está organizado, *por que* foi organizado assim e *onde* ele se afasta da teoria. Tudo aqui foi conferido no código real da pasta `D:\TCC\TCC\Backend\SistemaDeCadastro2.0`. Quando algo não existe, o texto diz isso claramente — é melhor você admitir um desvio com consciência do que ser pega de surpresa pela banca.

---

## 2.1 Visão geral em uma frase

O backend é uma **API REST em .NET 8** organizada em **camadas separadas em projetos** (Apresentação → Aplicação → Infraestrutura → Domínio), que usa **injeção de dependência**, o **padrão Repository** sobre o **Entity Framework Core** e banco **MySQL** (provedor Pomelo). A arquitetura é **inspirada na Clean Architecture**, mas, rigorosamente falando, ela é uma **arquitetura em camadas (N-camadas) clássica**, com alguns desvios que serão discutidos na seção 2.2.4.

Frase para dizer em voz alta:

> "Eu separei o sistema em quatro projetos, cada um com uma responsabilidade: a API recebe o HTTP, a camada APP aplica as regras de negócio, a Infra conversa com o banco e o Domain guarda as entidades e os DTOs. As dependências seguem um único sentido, sem ciclos, e as classes conversam por interfaces, o que permite trocar implementações e testar."

---

## 2.2 Projetos da solução e direção das dependências

### 2.2.1 O que existe de fato na solução

O arquivo `SistemaDeCadastro.sln` registra **cinco projetos**:

| Projeto | Papel | Camada equivalente |
|---|---|---|
| `SistemaDeCadastro` | API Web: `Program.cs`, controllers em `Controller/V1`, `Services/CurrentUserServiceContext.cs` | Apresentação |
| `SistemaDeCadastro.APP` | Classes `*App` (regras de negócio) e suas interfaces `I*App` | Aplicação |
| `SistemaDeCadastro.Infra` | Repositórios (`Repository/`), interfaces dos repositórios (`Interface/`), serviços externos (`Services/`: SMTP, ViaCEP) | Infraestrutura |
| `SistemaDeCadastro.Domain` | Entidades (`Models/Stage`), DTOs, `Filters`, `Pageds`, `Validators`, `Utils`, **o DbContext** e as **Migrations** | Domínio (+ persistência, ver desvios) |
| `SistemadeCadastro.Test` | Testes xUnit com EF Core InMemory | Testes |

Atenção a três pastas que aparecem no disco mas **não fazem parte da solução**:

- `SistemaDeCadastro.Shared` — só tem `Utils/DateTimeUtils.cs`, **sem arquivo `.csproj`**. Existe uma cópia equivalente em `SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`, que é a usada.
- `SistemaDeCadastro.Data` — contém apenas `bin`, `obj` e `Properties`; é um resto de projeto antigo, sem código.
- `SistemaDeCadastroTeste` — também só `bin`/`obj`; não está no `.sln`.

Se a banca perguntar: *"são resquícios de uma organização anterior; o projeto ativo de testes é o `SistemadeCadastro.Test`"*.

### 2.2.2 Referências entre projetos (lidas dos `.csproj`)

`SistemaDeCadastro/SistemaDeCadastro.csproj`
```xml
<ProjectReference Include="..\SistemaDeCadastro.APP\SistemaDeCadastro.APP.csproj" />
<ProjectReference Include="..\SistemaDeCadastro.Domain\SistemaDeCadastro.Domain.csproj" />
```

`SistemaDeCadastro.APP/SistemaDeCadastro.APP.csproj`
```xml
<ProjectReference Include="..\SistemaDeCadastro.Domain\SistemaDeCadastro.Domain.csproj" />
<ProjectReference Include="..\SistemaDeCadastro.Infra\SistemaDeCadastro.Infra.csproj" />
```

`SistemaDeCadastro.Infra/SistemaDeCadastro.Infra.csproj`
```xml
<ProjectReference Include="..\SistemaDeCadastro.Domain\SistemaDeCadastro.Domain.csproj" />
```

`SistemaDeCadastro.Domain/SistemaDeCadastro.Domain.csproj` — **nenhuma** `ProjectReference` (só pacotes NuGet, entre eles `Pomelo.EntityFrameworkCore.MySql` e `Microsoft.EntityFrameworkCore.Relational`).

`SistemadeCadastro.Test/SistemadeCadastro.Test.csproj` — referencia APP, Domain e Infra, e usa o pacote `Microsoft.EntityFrameworkCore.InMemory`.

A API não referencia a Infra diretamente, mas enxerga a Infra **por transitividade** (API → APP → Infra). É por isso que o `Program.cs` consegue fazer `using SistemaDeCadastro.Infra.Repository;` para registrar os repositórios.

### 2.2.3 Diagrama de dependências

```mermaid
flowchart TD
    API["SistemaDeCadastro (API)<br/>Program.cs, Controllers V1"]
    APP["SistemaDeCadastro.APP<br/>Regras de negócio (*App)"]
    INFRA["SistemaDeCadastro.Infra<br/>Repositórios, SMTP, ViaCEP"]
    DOMAIN["SistemaDeCadastro.Domain<br/>Entidades, DTOs, Filters, Pageds,<br/>DbContext, Migrations"]
    TEST["SistemadeCadastro.Test<br/>xUnit + EF InMemory"]
    DB[("MySQL 8.4")]

    API --> APP
    API --> DOMAIN
    APP --> INFRA
    APP --> DOMAIN
    INFRA --> DOMAIN
    TEST --> APP
    TEST --> INFRA
    TEST --> DOMAIN
    INFRA -. "EF Core (DbContext do Domain)" .-> DB
```

O ponto mais importante: **não há ciclos**. O Domain não conhece ninguém; a Infra só conhece o Domain; a APP conhece Infra e Domain; a API conhece APP e Domain. Isso impede, por exemplo, que um repositório chame um controller.

### 2.2.4 Como isso se compara à Clean Architecture (e onde se afasta)

Na **Clean Architecture** (Robert C. Martin), a regra central é a **Regra da Dependência**: *as dependências do código apontam sempre para dentro*, em direção ao núcleo de negócio. O núcleo (Domínio + Casos de Uso/Aplicação) **define interfaces**, e a Infraestrutura **implementa** essas interfaces. Assim, o núcleo não depende do banco, do framework nem da web.

Na **arquitetura em camadas clássica**, cada camada depende da camada logo abaixo: Apresentação → Negócio → Acesso a Dados.

O projeto está **mais próximo da segunda**, com práticas da primeira. Os desvios, ditos com honestidade:

1. **A APP referencia a Infra (e não o contrário).** As interfaces dos repositórios (`IMedicineRepository`, `IPatientRepository` etc.) ficam em `SistemaDeCadastro.Infra/Interface`. Na Clean Architecture, essas interfaces ficariam no núcleo (Domain ou APP) e a Infra é que referenciaria o núcleo. Aqui, no nível de *classes*, a APP depende de **abstrações** (interfaces) — o princípio da inversão de dependência está aplicado —, mas no nível de *projetos* (assemblies) a seta aponta de APP para Infra.
2. **O Domain contém o EF Core.** O `SistemaDeCadastroContext` (o DbContext), as `Migrations`, a configuração Fluent API e os pacotes Pomelo/EF estão no projeto Domain. Na teoria, o Domínio deveria ser "ignorante de persistência". Atenuante: as **entidades em si são classes simples (POCOs)** — por exemplo, `Medicine` não tem atributos do EF; todo o mapeamento para tabelas está no `OnModelCreating`.
3. **O Domain também guarda coisas de "borda"**: `ApiResponse` e `ApiErrors` (formato de resposta HTTP) estão em `Domain/Models/Stage`; DTOs, Filters e classes de paginação também estão no Domain. Isso foi feito para que todas as camadas compartilhem os mesmos tipos sem criar dependência circular.
4. **Namespaces não batem com os projetos em um caso:** a interface `ICurrentUserServiceContext` está fisicamente em `SistemaDeCadastro.Domain/Interface`, mas declara `namespace SistemaDeCadastro.APP.Interface`; a implementação `CurrentUserServiceContext` está no projeto da API (`SistemaDeCadastro/Services`), mas declara `namespace SistemaDeCadastro.APP.APP`. Funciona (o C# não exige que namespace e projeto coincidam), mas confunde a leitura. O motivo técnico é real: o DbContext (no Domain) precisa da interface do usuário logado, e o Domain não pode referenciar a APP — então a interface teve de "morar" no Domain.

**Como responder à banca:** *"Eu chamo de arquitetura em camadas inspirada na Clean Architecture. Segui a separação em projetos, a dependência em um único sentido e a programação para interfaces, mas não levei a Regra da Dependência ao pé da letra: as interfaces dos repositórios estão na Infra e o DbContext está no Domain. Num próximo passo eu moveria as interfaces de repositório para o núcleo e o DbContext para a Infra — o restante do código quase não mudaria, justamente porque a APP já depende só das interfaces."*

---

## 2.3 Ciclo de vida de uma requisição

### 2.3.1 O pipeline de middlewares do `Program.cs`

Um **middleware** é um componente por onde a requisição passa, em ordem, antes de chegar ao controller (e por onde a resposta volta, na ordem inversa). **A ordem importa**: por exemplo, não dá para autorizar quem ainda não foi autenticado.

`SistemaDeCadastro/Program.cs`
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.Run();
```

| # | Middleware | O que faz | Por que está nesta posição |
|---|---|---|---|
| 1 | `UseSwagger` / `UseSwaggerUI` | Gera e exibe a documentação interativa da API | Só em desenvolvimento, para não expor o "mapa" da API em produção |
| 2 | `UseHttpsRedirection` | Redireciona HTTP para HTTPS | Logo no início, antes de qualquer processamento |
| 3 | `UseRouting` | Descobre qual endpoint (controller/ação) atende a URL | Precisa vir antes de CORS, autorização e rate limit, que dependem de saber *qual* endpoint é |
| 4 | `UseCors("Frontend")` | Só aceita chamadas do navegador vindas das origens em `Cors:AllowedOrigins` | Antes da autenticação, para que o *preflight* (`OPTIONS`) do navegador seja respondido |
| 5 | `UseAuthentication` | Lê o token JWT do cabeçalho `Authorization` e monta o usuário (`HttpContext.User`) | Antes da autorização: primeiro "quem é você", depois "o que você pode" |
| 6 | `UseAuthorization` | Aplica `[Authorize]`, `[AllowAnonymous]` e a policy `SaasAdmin` | Depende do usuário já autenticado e do endpoint já roteado |
| 7 | `UseRateLimiter` | Aplica a policy `"login"` (10 req/min por IP) nos endpoints marcados com `[EnableRateLimiting("login")]` | Depois do roteamento (precisa saber qual endpoint tem a policy) |
| 8 | `MapControllers` | Executa a ação do controller | É o "fim da linha" |

Dois detalhes que valem pontos:

- **Validação extra do token** — no `AddJwtBearer`, o evento `OnTokenValidated` chama `IAuthApp.IsSessionValid`, que consulta o banco e rejeita o token se a conta foi apagada, desativada ou teve papel/instituição alterados. Ou seja: além de validar assinatura, emissor, audiência e validade (com `ClockSkew = TimeSpan.Zero`), o sistema confere se a sessão ainda é legítima. *Custo:* uma consulta ao banco a cada requisição autenticada.
- **Não há middleware global de exceção** (`UseExceptionHandler` não é usado). O tratamento de erros é feito **dentro de cada App**, com `try/catch` e `ApiErrors.From(ex)` (seção 2.6.2).

### 2.3.2 Do controller ao banco e de volta

Exemplo real: cadastrar um medicamento (`POST api/Medicine/CreateMedicine`).

```mermaid
sequenceDiagram
    autonumber
    participant F as Front (Vue + Axios)
    participant MW as Pipeline (CORS, JWT, Authorization)
    participant C as MedicineController
    participant A as MedicineApp
    participant R as MedicineRepository / BaseRepository
    participant EF as SistemaDeCadastroContext (EF Core)
    participant DB as MySQL

    F->>MW: POST /api/Medicine/CreateMedicine + Bearer token
    MW->>MW: valida JWT + IsSessionValid (consulta conta)
    MW->>C: usuário autenticado, [Authorize] ok
    C->>A: CreateMedicine(CreateMedicineDTO)
    A->>A: monta entidade Medicine a partir do DTO<br/>pega InstitutionId do usuário logado
    A->>R: CreateMedicine(newMedicine)
    R->>EF: Set<Medicine>().AddAsync + SaveChangesAsync
    EF->>EF: coleta auditoria (log_acesso)
    EF->>DB: INSERT medicamento (+ INSERT log_acesso)
    DB-->>EF: id gerado
    EF-->>R: ok
    R-->>A: ok
    A-->>C: ApiResponse { Success = true }
    C-->>F: HTTP 200 + JSON { success, message, errorMessage, isBusinessExcpetion, data }
```

Em caso de erro inesperado (ex.: banco fora do ar), o `catch` da App transforma a exceção em `ApiResponse { Success = false, ErrorMessage = "Não foi possível concluir a operação... (código AB12CD34)" }` e o detalhe técnico vai só para o log do servidor.

---

## 2.4 Injeção de dependência (DI)

### 2.4.1 O que é e por que usar

**Injeção de dependência** é quando uma classe **não cria** os objetos de que precisa (`new`), mas os **recebe prontos**, normalmente pelo construtor. Quem cria e entrega é o **contêiner de DI** do ASP.NET Core, configurado no `Program.cs`.

Por quê?
- **Baixo acoplamento:** o controller conhece `IMedicineApp` (um contrato), não `MedicineApp` (uma implementação).
- **Testabilidade:** nos testes, posso entregar um "usuário falso" ou um banco em memória no lugar dos reais.
- **Controle de ciclo de vida:** o contêiner decide quando criar e destruir cada objeto (ex.: um DbContext por requisição).

### 2.4.2 Registros reais

`SistemaDeCadastro/Program.cs`
```csharp
builder.Services.AddDbContext<SistemaDeCadastroContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.Parse("8.4.8-mysql"));
    if (builder.Environment.IsDevelopment())
        options.LogTo(Console.WriteLine, LogLevel.Information);
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ILoginAttemptGuard, LoginAttemptGuard>();
...
builder.Services.AddSingleton(emailSettings);
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
...
builder.Services.AddScoped<IMedicineApp, MedicineApp>();
builder.Services.AddScoped<ICurrentUserServiceContext, CurrentUserServiceContext>();
...
builder.Services.AddScoped<IMedicineRepository, MedicineRepository>();
...
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));

builder.Services.AddHttpClient<IViaCepClient, ViaCepClient>(client =>
{
    client.BaseAddress = new Uri("https://viacep.com.br/");
    client.Timeout = TimeSpan.FromSeconds(5);
});
```

### 2.4.3 Os três tempos de vida (lifetimes) e as escolhas do projeto

| Lifetime | Significado | Onde é usado no projeto |
|---|---|---|
| **Scoped** | Uma instância **por requisição HTTP**; todos que pedirem o mesmo tipo dentro da mesma requisição recebem a mesma | DbContext (padrão do `AddDbContext`), todas as Apps, todos os repositórios, `CurrentUserServiceContext`, `SmtpEmailSender` |
| **Singleton** | Uma instância **para a aplicação inteira** | `LoginAttemptGuard` (guarda as tentativas de login entre requisições, usando `IMemoryCache`), `EmailSettings` (configuração imutável) |
| **Transient** | Uma instância nova **a cada vez** que é pedida | `ViaCepClient` (o `AddHttpClient` registra o cliente tipado como transient e reaproveita as conexões por baixo via `IHttpClientFactory`) |

**Por que o DbContext é Scoped (e não Singleton)?**
1. O DbContext **não é thread-safe**: duas requisições simultâneas usando o mesmo contexto podem corromper o estado.
2. Ele mantém um **Change Tracker** (a lista de entidades carregadas/alteradas). Se vivesse para sempre, cresceria sem limite e devolveria dados velhos.
3. **Neste projeto há um motivo extra e forte:** o DbContext recebe o `ICurrentUserServiceContext` e usa a **instituição do usuário logado** nos filtros globais (`HasQueryFilter`). Esse usuário muda a cada requisição — um DbContext Singleton aplicaria o filtro da instituição errada, quebrando o isolamento entre clientes do SaaS.

**Por que repositórios e Apps também são Scoped?** Porque dependem do DbContext. Se um repositório fosse Singleton, ele "capturaria" o primeiro DbContext e o usaria para sempre (problema conhecido como *captive dependency*). Além disso, sendo todos Scoped, **todos os repositórios de uma mesma requisição compartilham o mesmo DbContext** — e é isso que permite a transação que abrange vários repositórios (seção 2.5.4).

**Por que o `LoginAttemptGuard` é Singleton?** Porque ele precisa *lembrar* das tentativas de login de um e-mail entre requisições diferentes. Ele depende só de `IMemoryCache` (que também é Singleton), então não há captive dependency.

### 2.4.4 Injeção pelo construtor — exemplos reais

`SistemaDeCadastro/Controller/V1/MedicineController.cs`
```csharp
public MedicineController(IConfiguration configuration, IMedicineApp app)
{
    this._configuration = configuration;
    this._app = app;
}
```

`SistemaDeCadastro.APP/APP/MedicineApp.cs`
```csharp
public MedicineApp(IMedicineRepository medicineRepository, ICurrentUserServiceContext currentUserService)
{
    this._medicineRepository = medicineRepository;
    this._currentUserService = currentUserService;
}
```

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
public SistemaDeCadastroContext( DbContextOptions<SistemaDeCadastroContext> options,
     ICurrentUserServiceContext currentUserService)
     : base(options)
{
    _currentUserService = currentUserService;
}
```

O contêiner monta a "árvore" sozinho: para criar o `MedicineController` ele precisa de um `IMedicineApp` → para isso, de um `IMedicineRepository` e de um `ICurrentUserServiceContext` → o repositório precisa do `SistemaDeCadastroContext` → que precisa das opções e do usuário logado.

### 2.4.5 Pontos de atenção (honestidade)

- **AutoMapper registrado, mas não usado.** `builder.Services.AddAutoMapper(...)` existe, porém não há nenhuma classe `Profile` nem uso de `IMapper` no código. A conversão DTO ↔ entidade é **manual** (atribuição campo a campo). Resposta: *"Preferi o mapeamento manual por ser explícito e fácil de depurar; o registro do AutoMapper ficou de uma versão anterior e poderia ser removido."*
- **Registro genérico sem uso.** `AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))` registra o repositório genérico, mas nenhuma classe injeta `IBaseRepository<T>` diretamente — todas usam os repositórios específicos. Além disso, o construtor de `BaseRepository<T>` pede um `DbContext` (tipo base), e o `AddDbContext<SistemaDeCadastroContext>` registra apenas o tipo concreto; então uma injeção direta de `IBaseRepository<T>` provavelmente falharia em tempo de execução. Como ninguém usa, não causa erro hoje.
- **Código morto:** `ICurrentUserService` / `CurrentUserServiceApp` (na APP) **não estão registrados** no DI e não são usados. O próprio comentário da classe aponta um bug de recursão no getter `UserId`. O serviço ativo é `ICurrentUserServiceContext` / `CurrentUserServiceContext`.

---

## 2.5 Padrão Repository

### 2.5.1 O que é

O **Repository** é uma camada que **funciona como uma coleção de objetos do domínio**: a regra de negócio pede "me dê o medicamento 10" ou "salve este acolhido", sem saber *como* isso vira SQL. O repositório **encapsula o acesso a dados**.

### 2.5.2 O repositório genérico (`IBaseRepository<T>` / `BaseRepository<T>`)

`SistemaDeCadastro.Infra/Interface/IBaseRepository.cs`
```csharp
public interface IBaseRepository<T> where T : class
{
    Task Create(T entity);
    Task<List<T>> FindBy(Expression<Func<T, bool>> expression);
    Task<List<T>> GetAll();
    Task<List<T>> GetAllReadOnly();
    Task<bool> Any(Expression<Func<T, bool>> predicate);
    Task Delete(T entity);
    Task DeleteRange(IEnumerable<T> entity);
    Task Update(T entity);
}
```

`SistemaDeCadastro.Infra/Repository/BaseRepository.cs`
```csharp
public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly DbContext _context;

    public BaseRepository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task Create(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<T>> FindBy(Expression<Func<T, bool>> expression)
    {
        if (expression == null) throw new ArgumentNullException(nameof(expression));
        return await _context.Set<T>().Where(expression).ToListAsync();
    }

    public async Task<List<T>> GetAllReadOnly()
    {
        return await _context.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task Update(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
    // Delete, DeleteRange, GetAll e Any seguem o mesmo padrão
}
```

O que explicar:
- **Generics (`<T> where T : class`)**: um único código serve para todas as entidades. Escreve-se o CRUD uma vez só (princípio **DRY** — *Don't Repeat Yourself*).
- **`Expression<Func<T,bool>>`**: o filtro passado em `FindBy(c => c.Id == id)` não é executado em memória; o EF o **traduz para um `WHERE` em SQL**.
- **`AsNoTracking()`** em `GetAllReadOnly`: para listas só de leitura (telas e combos), o EF não guarda cópia das linhas no Change Tracker — gasta menos memória e CPU.
- **`Update` marca a entidade inteira como `Modified`**: grava todas as colunas, não só as alteradas. Simples e previsível, mas gera um `UPDATE` maior.
- **Cada método chama `SaveChangesAsync()` na hora.** Isso é importante para a discussão de transações (2.5.4).
- **Os filtros por instituição são automáticos**: como `Set<T>()` passa pelos `HasQueryFilter` do DbContext, um `FindBy` feito por um usuário da instituição 3 nunca enxerga dados da instituição 5 — sem que o repositório precise escrever esse `WHERE`.

### 2.5.3 Um repositório específico

`SistemaDeCadastro.Infra/Interface/IMedicineRepository.cs`
```csharp
public interface IMedicineRepository : IBaseRepository<Medicine>
{
    Task<List<Medicine>> GetMedicineById(long ind);
    Task CreateMedicine(Medicine medicine);
    Task UpdateMedicine(Medicine medicine);
    Task DeleteMedicine(Medicine medicine);
    Task<PagedMedicineDTO> GetMedicineByFilter(MedicineFilterDTO filter);
    Task<bool> IsInUse(long medicineId);
    // (há também GetMedicineByAnyValorString, ver observação abaixo)
}
```

`SistemaDeCadastro.Infra/Repository/MedicineRepository.cs`
```csharp
public class MedicineRepository : BaseRepository<Medicine>, IMedicineRepository
{
    private readonly SistemaDeCadastroContext _context;

    public MedicineRepository(SistemaDeCadastroContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Medicine>> GetMedicineById(long ind)
    {
        return await this.FindBy(c => c.Id == ind);
    }

    public async Task<bool> IsInUse(long medicineId) =>
        await _context.MedicinePatientClinicalConditions.AnyAsync(m => m.MedicineId == medicineId);
}
```

O repositório específico **herda** todo o CRUD genérico e **acrescenta** consultas próprias da entidade (paginação com filtros, "está em uso?"). A interface específica também herda a genérica (`IMedicineRepository : IBaseRepository<Medicine>`), então a App pode chamar tanto `CreateMedicine` quanto `FindBy`.

Observações honestas sobre esse arquivo:
- `CreateMedicine`, `UpdateMedicine` e `DeleteMedicine` são apenas "atalhos" que chamam `Create`, `Update` e `Delete` da base — redundantes, mas inofensivos.
- `GetMedicineByAnyValorString` executa um `Any` e **descarta o resultado** (retorna `Task` sem valor). O próprio comentário do código reconhece isso. É um método sem efeito útil.

### 2.5.4 Transações: `ExecuteInTransaction`

Como cada método da base dá `SaveChanges` imediatamente, uma operação com **várias etapas** (ex.: atualizar o acolhido, seus responsáveis, condições clínicas e medicamentos) poderia ficar **pela metade** se a terceira etapa falhasse. A solução adotada é envolver as etapas numa **transação de banco**.

`SistemaDeCadastro.Infra/Repository/PatientRepository.cs`
```csharp
public async Task ExecuteInTransaction(Func<Task> action)
{
    // O provedor em memoria (testes) nao tem transacao; e se ja houver uma
    // aberta, as gravacoes simplesmente participam dela.
    if (!_context.Database.IsRelational() || _context.Database.CurrentTransaction != null)
    {
        await action();
        return;
    }

    await using var transaction = await _context.Database.BeginTransactionAsync();
    await action();
    await transaction.CommitAsync();
    // Em caso de excecao o "await using" desfaz (rollback) tudo o que foi gravado.
}
```

Uso na camada de aplicação — `SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs`:
```csharp
// As administracoes referenciam o medicamento programado (FK Restrict): apaga
// as administracoes e depois a prescricao, na mesma transacao.
await _patientRepository.ExecuteInTransaction(async () =>
{
    var administrations = await _medicationAdministrationRepository
        .FindBy(a => a.MedicinePatientClinicalConditionId == id);
    if (administrations.Any())
        await _medicationAdministrationRepository.DeleteRange(administrations);

    await _repo.Delete(e);
});
```

Como funciona, passo a passo:
1. `BeginTransactionAsync()` abre uma transação no MySQL.
2. A `action` executa vários `SaveChanges` — de **repositórios diferentes**. Isso funciona porque, sendo todos Scoped, **compartilham o mesmo DbContext e, portanto, a mesma conexão e a mesma transação**.
3. Se tudo der certo, `CommitAsync()` confirma.
4. Se qualquer etapa lançar exceção, o `CommitAsync()` não é executado; ao sair do bloco, o `await using` descarta a transação, o que provoca o **rollback** — nada fica gravado.
5. A exceção sobe até o `catch` da App, que devolve `ApiResponse { Success = false }` com mensagem genérica.

Onde é usado: atualização do acolhido (`PatientApp`), exclusão do acolhido com dependentes (`DeletePatientWithDependencies`), exclusão de medicamento programado, limpeza global de medicamentos programados e as rotinas de manutenção (`MaintenanceRepository`).

Pontos de atenção:
- O método está declarado em `IPatientRepository`, mas é usado para operações que **não são de acolhido** (ex.: excluir medicamento programado). Funciona porque o DbContext é o mesmo, mas o lugar ideal seria um serviço próprio de *Unit of Work*.
- O `MaintenanceRepository` tem uma **cópia privada** do mesmo método — duplicação de código.
- O primeiro `if` faz o método funcionar nos testes com EF InMemory (que não suporta transações) e permite **transações aninhadas** sem erro (a interna apenas participa da externa).

### 2.5.5 Por que usar Repository se o EF Core já é um repositório?

Essa é a crítica clássica: o `DbSet<T>` já se comporta como um repositório e o `DbContext` já é uma *Unit of Work* (acumula mudanças e grava tudo no `SaveChanges`). Resposta equilibrada:

**Ganhos no projeto:**
1. **Consultas complexas ficam num lugar só.** A paginação com filtros, as projeções para DTO e as exclusões em cascata manual (as FKs usam `DeleteBehavior.Restrict`) ficam no repositório, não espalhadas pelas Apps.
2. **A App fica mais limpa e focada em regra de negócio**: ela diz *o que* quer (`IsInUse`, `GetMedicineByFilter`), não *como* buscar.
3. **Reuso:** o CRUD genérico é escrito uma vez para todas as entidades.
4. **Ponto único de troca:** se uma consulta precisar virar SQL puro ou procedure por desempenho, muda-se só o repositório.
5. **Testabilidade:** como a App depende de interfaces, é possível injetar implementações falsas.

**Custos (admita):**
1. Uma camada a mais de código.
2. Como o `BaseRepository` chama `SaveChanges` em cada operação, **perdeu-se a semântica de Unit of Work** do EF — por isso foi preciso criar o `ExecuteInTransaction`.
3. O `FindBy(Expression<...>)` deixa a App montar filtros com expressões LINQ, o que "vaza" um pouco do jeito de consultar.
4. **Na prática, os testes não usam "mocks" de repositório**: os testes do projeto usam **EF Core InMemory com os repositórios reais** e um `FakeUser` que implementa `ICurrentUserServiceContext` (ver `SistemadeCadastro.Test/CodeReviewFixesTests.cs`). Ou seja, a testabilidade foi obtida principalmente pela troca do *provedor de banco* e do *usuário logado*, não pela troca dos repositórios.
5. **Há uma exceção ao padrão**: `InternalAssistantApp` recebe o `SistemaDeCadastroContext` diretamente e consulta o EF sem repositório (existe um `IInternalAssistantRepository` registrado, mas essa App não o usa).

Frase-resumo: *"O EF já resolve o acesso a dados; o repositório que eu criei não substitui o EF, ele organiza o uso do EF: concentra consultas, reaproveita o CRUD e deixa as regras de negócio dependentes só de interfaces. O preço foi perder a unidade de trabalho automática, que eu recuperei com transações explícitas nas operações com várias etapas."*

---

## 2.6 Camada de aplicação (classes `*App`)

### 2.6.1 Responsabilidades

As classes em `SistemaDeCadastro.APP/APP` são os **casos de uso** do sistema. Cada uma:
1. **Valida** a entrada (CPF, telefone, senha, campos obrigatórios) usando os validadores estáticos de `Domain/Validators` (`CpfValidator`, `PhoneValidator`, `PasswordValidator`, `CepValidator`).
2. **Aplica regras de negócio** (ex.: não excluir medicamento em uso; não registrar duas administrações do mesmo medicamento no mesmo minuto; só admin da plataforma pode fazer a limpeza global).
3. **Orquestra** repositórios e serviços (vários repositórios, transação, e-mail, ViaCEP).
4. **Converte** DTO → entidade e monta a resposta padronizada `ApiResponse`.
5. **Captura exceções** e transforma em mensagem segura.

Exemplo — `SistemaDeCadastro.APP/APP/MedicineApp.cs`:
```csharp
public async Task<ApiResponse> DeleteMedicine(MedicineDTO medicine)
{
    ApiResponse ret = new();
    try
    {
        Medicine idToDelete = (await this._medicineRepository.GetMedicineById(medicine.Id)).FirstOrDefault();

        if (idToDelete == null)
        {
            ret.Success = false;
            ret.ErrorMessage = "Medicamento não encontrado.";
            return ret;
        }

        // Medicamento usado em prescricao de acolhido (FK Restrict): o MySQL bloquearia a
        // exclusao com um erro generico, entao avisa com uma mensagem clara.
        if (await this._medicineRepository.IsInUse(idToDelete.Id))
        {
            ret.Success = false;
            ret.ErrorMessage = "Não é possível excluir o medicamento: ele está programado para um ou mais acolhidos.";
            return ret;
        }

        await this._medicineRepository.DeleteMedicine(idToDelete);
        ret.Success = true;
    }
    catch (Exception err)
    {
        ret.ErrorMessage = ApiErrors.From(err);
        ret.Success = false;
    }
    return ret;
}
```

Repare no padrão que se repete em praticamente todas as Apps: **validar → buscar → checar regra → gravar → responder**, tudo dentro de `try/catch`.

Outra regra importante: na criação, **a instituição vem do token, não do front**:
```csharp
var institutionId = _currentUserService.InstitutionId;
if (!institutionId.HasValue)
{
    ret.Success = false;
    ret.ErrorMessage = "Não foi possível identificar a instituição do usuário logado.";
    return ret;
}
newMedicine.InstitutionId = institutionId.Value;
```
Isso impede que um usuário mal-intencionado mande no JSON o `InstitutionId` de outra instituição.

### 2.6.2 O envelope de resposta: `ApiResponse` e `ApiErrors.From`

`SistemaDeCadastro.Domain/Models/Stage/ApiResponse.cs`
```csharp
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string ErrorMessage { get; set; }
    public bool IsBusinessExcpetion { get; set; }
    public object Data { get; set; }
}
```

| Campo | Para que serve |
|---|---|
| `Success` | Se a operação deu certo |
| `Message` | Mensagem informativa (ex.: "Exclusão concluída: 3 medicamento(s)...") |
| `ErrorMessage` | Mensagem de erro para mostrar ao usuário |
| `IsBusinessExcpetion` | Marca que a falha foi uma **regra de negócio** (erro "esperado"), não uma pane. Usado em poucos pontos, ex.: administração duplicada no mesmo horário (`MedicationAdministrationApp`) |
| `Data` | O conteúdo devolvido (lista, objeto, token de login...) |

Observações: o nome tem um erro de digitação (`Excpetion`), mantido para não quebrar o front; e, como o ASP.NET serializa em *camelCase*, o front recebe `success`, `message`, `errorMessage`, `isBusinessExcpetion`, `data` — o helper `src/utils/apiResponse.js` do front verifica `body?.success === false` para lançar o erro.

`SistemaDeCadastro.Domain/Models/Stage/ApiErrors.cs`
```csharp
public static string From(Exception ex)
{
    var code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    if (Logger != null)
        Logger.LogError(ex, "Erro inesperado (código {ErrorCode})", code);
    else
        Console.Error.WriteLine($"[ERRO {code}] {DateTime.UtcNow:O} {ex}");

    return $"{GenericMessage} (código {code})";
}
```

**Por quê?** A mensagem de uma exceção do banco pode revelar nomes de tabelas, colunas e constraints — informação útil para um atacante. Então: o **usuário** recebe só "Não foi possível concluir a operação. Tente novamente mais tarde. (código AB12CD34)"; o **servidor** grava a exceção completa no log com o mesmo código. O suporte encontra o erro procurando o código. O `Logger` é configurado uma vez no `Program.cs` (`ApiErrors.Logger = ...CreateLogger("SistemaDeCadastro.Erros")`).

### 2.6.3 DTOs vs. entidades

- **Entidade** (`Domain/Models/Stage`): representa a tabela do banco, com chaves, relacionamentos e campos internos. Ex.: `LoginAccount` tem `PasswordHash` e `PasswordResetTokenHash`.
- **DTO** (*Data Transfer Object*, `Domain/DataTransferObject`): objeto "achatado" só com o que precisa trafegar numa operação. Ex.: `LoginAccountListDTO` tem `Id`, `UserId`, `Email`, `UserType`, `LastLogin`, `Active` — **sem o hash da senha**.

Por que usar DTOs:
1. **Segurança:** não expor campos sensíveis (hash de senha) nem aceitar campos que o usuário não deveria controlar (ex.: `CreateMedicineDTO` não tem `InstitutionId` — ele vem do token). Isso evita o ataque de *over-posting / mass assignment*.
2. **Contrato estável:** posso mudar a tabela sem quebrar o front, e vice-versa.
3. **Evitar ciclos de serialização:** entidades com navegação (`Medicine.Institution`, `Institution.Medicines`...) podem gerar referências circulares no JSON.
4. **Desempenho:** a projeção `select new MedicineListDTO { ... }` faz o EF buscar **só as colunas necessárias**.

O projeto separa DTOs por intenção: `Create*DTO`, `Update*DTO`, `*ListDTO`, `Details*DTO`.

**Ponto fraco a admitir:** alguns endpoints ainda devolvem **entidades** diretamente. Exemplo: `MedicineController.GetAllMedicines` e `GetMedicineById` retornam `List<Medicine>`. Funciona porque `Medicine` não tem dado sensível, mas o ideal seria padronizar com DTOs.

### 2.6.4 Filtros e paginação

`SistemaDeCadastro.Domain/Filters/MedicineFilterDTO.cs`
```csharp
public class MedicineFilterDTO
{
    public long? Id { get; set; }
    public string? Name { get; set; }
    public string? Dosage { get; set; }
    public int? Frequency { get; set; }
    public string? Description { get; set; }
    public string? AdministrationRoute { get; set; }
    public int Page { get; set; } = 1;
}
```

`SistemaDeCadastro.Domain/Pageds/PagedMedicineDTO.cs`
```csharp
public class PagedMedicineDTO
{
    public int Count { get; set; }
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int ItensPerPage { get => 15; }
    public List<MedicineListDTO> Medicines { get; set; } = new();
}
```

Trecho de `MedicineRepository.GetMedicineByFilter`:
```csharp
if (!string.IsNullOrEmpty(filter.Name))
{
    query = query.Where(m => m.Name.ToLower().Contains(filter.Name.ToLower()));
}
...
ret.Count = await query.CountAsync();
ret.TotalPages = ret.Count % ret.ItensPerPage > 0
    ? (ret.Count / ret.ItensPerPage) + 1
    : ret.Count / ret.ItensPerPage;

ret.Medicines = await query
    .OrderByDescending(c => c.Id)
    .Skip((page - 1) * ret.ItensPerPage)
    .Take(ret.ItensPerPage)
    .ToListAsync();
```

Como explicar: o filtro é montado **de forma incremental** (só entra no `WHERE` o campo que o usuário preencheu). Como `IQueryable` é avaliado só no `CountAsync`/`ToListAsync`, o EF gera **um único SQL** com `WHERE`, `ORDER BY`, `LIMIT` e `OFFSET` — o banco devolve só as 15 linhas da página, e não a tabela inteira. A conta de `TotalPages` é um "arredondamento para cima" (equivale a `ceil(Count / 15)`).

Observação: o filtro chega por **`POST`** com corpo JSON (`[HttpPost("GetMedicineByFilter")]`), e não por `GET` com query string. É menos "REST purista", mas facilita enviar filtros com vários campos.

---

## 2.7 Controllers

### 2.7.1 Estrutura e roteamento

`SistemaDeCadastro/Controller/V1/MedicineController.cs`
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicineController : ControllerBase
{
    ...
    [HttpPost("CreateMedicine")]
    public async Task<IActionResult> CreateMedicine(CreateMedicineDTO entity)
    {
        var ret = await _app.CreateMedicine(entity);
        return Ok(ret);
    }

    [HttpPut("Update/{id}")]
    public async Task<IActionResult> UpdateMedicine(long id, UpdateMedicineDTO entity)
    {
        if (entity.Id == 0)
            entity.Id = id;
        var ret = await _app.UpdateMedicine(entity);
        return Ok(ret);
    }
}
```

- **`[ApiController]`**: ativa comportamentos de API (lê o corpo JSON automaticamente para o DTO e devolve 400 se o JSON for inválido para o modelo).
- **Roteamento por atributo**: `[Route("api/[controller]")]` + `[HttpPost("CreateMedicine")]` resulta em `POST /api/Medicine/CreateMedicine`. `[controller]` é substituído pelo nome da classe sem o sufixo "Controller".
- **Controllers "magros"**: só recebem, chamam a App e devolvem. Nenhuma regra de negócio fica neles (há pequenas exceções de "cola", como completar o `Id` a partir da rota no `UpdateMedicine`).

### 2.7.2 Autorização

Três níveis aparecem no código:
1. **`[Authorize]` na classe** — exige token JWT válido (a maioria dos controllers).
2. **`[Authorize(Policy = "SaasAdmin")]`** — na classe (`AdminOverviewController`, `MaintenanceController`, `SubscriptionPaymentController`, `UserPermissionController`) ou em ações específicas (criar/editar plano, instituição, condição clínica global, etc.). A policy, definida no `Program.cs`, exige: usuário autenticado **+** papel administrativo (padrão "Administrador", configurável em `AdminBackoffice:Roles`) **+ sem `institutionId` no token** — ou seja, só o administrador da plataforma, nunca o admin de uma ILPI.
3. **`[AllowAnonymous]` + `[EnableRateLimiting("login")]`** — em `Login`, `ForgotPassword` e `ResetPassword` do `LoginAccountController`.

Há também **defesa em profundidade**: algumas Apps conferem de novo a permissão (ex.: `DeleteAllScheduledMedicinesGlobal` verifica `_currentUserService.IsPlatformAdmin` mesmo com a policy no controller), e os filtros globais do DbContext garantem o isolamento entre instituições mesmo que um controller esqueça alguma verificação.

Exceção a conhecer: o `BloodTypeController` **não tem `[Authorize]`** (tipos sanguíneos são dados de referência públicos) e usa a rota `api/v1/[controller]`.

### 2.7.3 Como respondem (códigos HTTP)

Quase todas as ações retornam **`Ok(ret)`, ou seja, HTTP 200**, e o sucesso ou falha vem no campo `Success` do `ApiResponse`. Códigos diferentes de 200 vêm principalmente do pipeline: **401** (sem token/token inválido), **403** (policy negada, ou `Forbid()` explícito em `InstitutionController` e `SubscriptionController`), **429** (rate limit do login), **400** (JSON inválido, pelo `[ApiController]`).

Como defender: *"Optei por um envelope único para o front tratar todas as respostas do mesmo jeito; a desvantagem é que um erro de negócio volta como 200, o que não segue à risca a semântica REST. Uma evolução seria devolver 400/404/409 conforme o tipo de erro, mantendo o mesmo envelope."*

### 2.7.4 Versionamento (pasta V1)

Os controllers estão na pasta `Controller/V1` e no namespace `SistemaDeCadastro.Controller.V1`, **mas a versão não aparece na URL** (`api/Medicine/...`), com exceção do `BloodTypeController` (`api/v1/BloodType`). Não há pacote de versionamento de API (como `Asp.Versioning`). Então seja precisa: *"a pasta V1 é uma organização preparatória; o versionamento formal por URL ou cabeçalho ainda não foi implementado."*

### 2.7.5 Swagger

Existe, via **Swashbuckle** (`Swashbuckle.AspNetCore 6.6.2`). Está configurado com um documento "v1" e o esquema de segurança **Bearer/JWT**, permitindo colar o token no botão "Authorize" e testar endpoints protegidos. Só é habilitado em **desenvolvimento** (`if (app.Environment.IsDevelopment())`).

---

## 2.8 Princípios SOLID e outros padrões presentes

### 2.8.1 SOLID — com exemplos reais

**S — Responsabilidade Única (SRP).** Cada camada e cada classe tem um motivo para mudar: `MedicineController` só trata HTTP; `MedicineApp` só regra de negócio de medicamento; `MedicineRepository` só acesso a dados; `CpfValidator` só valida CPF; `ApiErrors` só trata a mensagem de erro; `SmtpEmailSender` só envia e-mail. O DbContext foi dividido em dois arquivos `partial` (`SistemaCadastroContext.cs` para o mapeamento e `SistemaCadastroContext.Audit.cs` para a auditoria).
*Ponto fraco:* `PatientApp` recebe **dez dependências** no construtor (nove repositórios e o usuário logado) — sinal de que ela acumula muita responsabilidade (cadastro, edição com responsáveis/condições/medicamentos, exclusão em cascata).

**O — Aberto/Fechado (OCP).** O `BaseRepository<T>` está "fechado" para modificação e "aberto" para extensão: os repositórios específicos herdam dele e **acrescentam** métodos sem alterar a base. Outro exemplo: o `SaveChangesAsync` do DbContext é **sobrescrito** (`override`) para adicionar auditoria, sem mexer no EF.

**L — Substituição de Liskov (LSP).** Qualquer `MedicineRepository` pode ser usado onde se espera um `IBaseRepository<Medicine>`. Nos testes, um `FakeUser` substitui o `CurrentUserServiceContext` real sem que o DbContext perceba diferença.

**I — Segregação de Interfaces (ISP).** Cada App e cada repositório tem **sua própria interface** (`IMedicineApp`, `IMedicineRepository`...), em vez de uma interface gigante. O `IEmailSender` tem um único método (`SendAsync`). O `ICurrentUserServiceContext` usa *default interface members* (`UserId => null`, `Role => null`) para que as implementações falsas dos testes só precisem implementar o que usam.
*Ponto fraco:* `IPatientRepository` acumula o `ExecuteInTransaction`, que não tem relação específica com acolhidos.

**D — Inversão de Dependência (DIP).** Classes de alto nível dependem de abstrações: o controller depende de `IMedicineApp`; a App depende de `IMedicineRepository` e `ICurrentUserServiceContext`; o DbContext depende de `ICurrentUserServiceContext` (e não do `HttpContext`). O contêiner de DI injeta as implementações concretas. *Ressalva (já vista em 2.2.4):* a interface do repositório mora na Infra, então a inversão é completa no nível de classes, mas não no nível de projetos.

### 2.8.2 Outros padrões que realmente existem no código

| Padrão | Onde | Para quê |
|---|---|---|
| **Repository** (genérico + específico) | `Infra/Repository` | Encapsular acesso a dados |
| **Injeção de Dependência** | `Program.cs`, construtores | Desacoplar e controlar ciclo de vida |
| **DTO** | `Domain/DataTransferObject`, `Filters`, `Pageds` | Contratos de entrada/saída seguros |
| **Envelope de resposta** (*Response Wrapper*) | `ApiResponse` | Formato único de retorno ao front |
| **Template/Herança com genéricos** | `BaseRepository<T>` | Reuso do CRUD |
| **Transação explícita** (papel de *Unit of Work* manual) | `ExecuteInTransaction` | Atomicidade em operações de várias etapas |
| **Filtro global / multi-tenancy** | `HasQueryFilter` no DbContext | Isolamento automático por instituição |
| **Interceptação do SaveChanges** (auditoria) | `SistemaCadastroContext.Audit.cs` | Gravar `log_acesso` automaticamente |
| **Typed HttpClient** | `AddHttpClient<IViaCepClient, ViaCepClient>` | Integração externa com timeout e reuso de conexões |
| **Policy-based Authorization** | policy `SaasAdmin` | Regra de acesso reutilizável |

**O que NÃO existe** (não diga que tem): CQRS/MediatR, Strategy, Factory própria, Specification, Unit of Work como classe dedicada, AutoMapper em uso efetivo, versionamento formal de API, middleware global de exceções.

---

## 2.9 Perguntas prováveis da banca (com respostas-modelo)

**1. Por que você escolheu uma arquitetura em camadas / Clean Architecture?**
Para separar responsabilidades e facilitar manutenção e testes. Cada projeto tem um papel: a API cuida do HTTP, a APP das regras de negócio, a Infra do acesso a dados e o Domain das entidades e contratos. Assim, uma mudança na tela ou no banco não obriga a reescrever a regra de negócio. Eu me inspirei na Clean Architecture, mas sou transparente: a implementação é uma arquitetura em camadas, porque as interfaces dos repositórios estão na Infra e o DbContext está no Domain. As dependências seguem um único sentido e não há ciclos.

**2. Qual a direção das dependências entre os projetos?**
API → APP e Domain; APP → Infra e Domain; Infra → Domain; Domain não depende de ninguém. A API enxerga a Infra só de forma transitiva, através da APP, e só para registrar as implementações no contêiner de DI.

**3. Se a Clean Architecture diz que o domínio não deve conhecer o banco, por que o DbContext está no Domain?**
Foi uma decisão de simplicidade: entidades, mapeamento e migrations ficaram juntos, e todos os projetos já referenciam o Domain. As entidades continuam sendo classes simples, sem atributos do EF — todo o mapeamento está no `OnModelCreating`. Reconheço que o ideal seria mover o DbContext e as migrations para a Infra; como a APP já depende apenas de interfaces, essa mudança seria localizada.

**4. O que é o padrão Repository e por que usá-lo com o EF Core, que já é um repositório?**
O Repository é uma camada que abstrai o acesso a dados como se fosse uma coleção de objetos. O EF já oferece `DbSet` e `DbContext`, e eu não substituí o EF — eu organizei o uso dele. O repositório concentra as consultas complexas (paginação, projeções em DTO, exclusões em cascata manual), reaproveita o CRUD genérico com `BaseRepository<T>` e faz a regra de negócio depender de interfaces. O custo é uma camada a mais e, como cada método salva imediatamente, eu perdi a unidade de trabalho automática do EF, que recuperei com transações explícitas.

**5. Qual a diferença entre DTO e entidade? Por que não devolver a entidade direto?**
A entidade espelha a tabela, com relacionamentos e campos internos, como o hash de senha. O DTO carrega só o que aquela operação precisa. Usar DTO evita expor dados sensíveis, evita que o usuário envie campos que não deveria controlar — por exemplo, o `InstitutionId` vem do token, não do JSON —, evita referências circulares na serialização e permite projetar só as colunas necessárias. Admito que alguns endpoints simples, como a listagem de medicamentos, ainda devolvem a entidade; o ideal é padronizar.

**6. Por que injeção de dependência?**
Para que as classes não criem suas dependências com `new`. O controller recebe um `IMedicineApp`, a App recebe um `IMedicineRepository`. Isso diminui o acoplamento, permite trocar implementações (nos testes eu troco o usuário logado e uso banco em memória) e deixa o contêiner controlar o ciclo de vida dos objetos.

**7. Por que o DbContext e os repositórios são Scoped?**
Scoped significa uma instância por requisição. O DbContext não é thread-safe e guarda um rastreador de mudanças que não pode crescer para sempre. No meu sistema há um motivo extra: o DbContext usa a instituição do usuário logado nos filtros globais, e esse usuário muda a cada requisição — um DbContext Singleton misturaria dados de instituições. Os repositórios são Scoped porque dependem do DbContext; e, por compartilharem o mesmo contexto dentro da requisição, posso envolver vários repositórios na mesma transação.

**8. Algum serviço é Singleton? Por quê?**
Sim, o `LoginAttemptGuard`, que conta tentativas de login por e-mail e precisa lembrar delas entre requisições; ele depende só do `IMemoryCache`, que também é Singleton, então não há dependência "capturada". As configurações de e-mail também são Singleton, por serem imutáveis.

**9. O que acontece se der erro no meio de uma gravação?**
Depende da operação. Em operações de uma etapa, o `SaveChanges` do EF já é atômico: ou grava, ou não grava. Em operações de várias etapas — como editar o acolhido com responsáveis, condições e medicamentos, ou excluir um medicamento programado com seu histórico — eu uso o `ExecuteInTransaction`: abro uma transação, executo as etapas e só faço o commit no final. Se uma etapa lançar exceção, o commit não acontece e o `await using` desfaz tudo (rollback). A exceção é capturada na App, o detalhe vai para o log com um código, e o usuário recebe uma mensagem genérica com esse código.

**10. Como o sistema garante que uma ILPI não veja os dados de outra?**
Por filtros globais do EF (`HasQueryFilter`) no DbContext. Toda consulta a acolhidos, funcionários, medicamentos, agendamentos e às entidades filhas recebe automaticamente um `WHERE` pela instituição do usuário logado, lida do token JWT. Se o token não tiver instituição e o usuário não for admin da plataforma, o filtro usa o id -1, que não existe — o sistema "falha fechado". Além disso, na criação, a instituição é sempre tirada do token, nunca do corpo da requisição.

**11. Qual a ordem dos middlewares e por que ela importa?**
Swagger (só em desenvolvimento), redirecionamento HTTPS, roteamento, CORS, autenticação, autorização, rate limiting e, por fim, os controllers. A ordem importa porque cada etapa depende da anterior: a autorização precisa do usuário já autenticado, e CORS, autorização e rate limit precisam saber qual endpoint foi roteado. Na autenticação, além de validar o token, eu consulto o banco para garantir que a conta ainda está ativa e não mudou de papel ou instituição.

**12. Por que todas as respostas voltam com HTTP 200 e um `ApiResponse`?**
Para o front tratar todas as respostas do mesmo jeito: ele verifica `success` e mostra `errorMessage`. Os códigos 401, 403, 429 e 400 continuam vindo do pipeline. Reconheço que, pela semântica REST, erros de negócio deveriam retornar 400, 404 ou 409; é uma melhoria possível, mantendo o mesmo envelope.

**13. Para que serve o `ApiErrors.From`?**
Para não vazar detalhes técnicos. Uma exceção do banco pode conter nome de tabela e de constraint. O `ApiErrors.From` gera um código curto, grava a exceção completa no log do servidor com esse código e devolve ao usuário só uma mensagem genérica com o código. O suporte localiza o erro pelo código.

**14. Como funciona a paginação?**
O front envia um objeto de filtro com os campos e o número da página. O repositório monta a consulta incrementalmente, só com os filtros preenchidos, conta o total, calcula o total de páginas e aplica `OrderBy`, `Skip` e `Take`. Como é um `IQueryable`, o EF gera um único SQL com `LIMIT`/`OFFSET`, e o banco devolve só as 15 linhas da página, dentro de um objeto como `PagedMedicineDTO`, com `Count`, `Page`, `TotalPages` e a lista.

**15. Onde estão os princípios SOLID no seu código?**
Responsabilidade única: controller, App, repositório e validadores têm papéis separados. Aberto/fechado: o `BaseRepository<T>` é estendido pelos repositórios específicos sem ser alterado, e o `SaveChanges` é sobrescrito para auditoria. Liskov: o repositório específico pode ser usado onde se espera o genérico, e o usuário falso dos testes substitui o real. Segregação de interfaces: cada App e repositório tem a sua interface. Inversão de dependência: tudo depende de interfaces injetadas. Como ponto a melhorar, a `PatientApp` tem muitas dependências, o que indica que poderia ser dividida.

**16. Como você testou essa arquitetura?**
Com xUnit no projeto `SistemadeCadastro.Test`. Os testes criam o DbContext com o provedor EF Core InMemory e um usuário falso que implementa `ICurrentUserServiceContext`; com isso, testo repositórios e Apps reais, inclusive o isolamento entre instituições e a auditoria. O `ExecuteInTransaction` foi escrito para funcionar também no InMemory, que não suporta transações. Uma limitação é que o InMemory não reproduz exatamente o comportamento do MySQL, como transações e restrições de chave estrangeira.

**17. A pasta V1 significa que a API é versionada?**
É uma organização preparatória. Os controllers estão na pasta e no namespace V1, mas a URL não carrega a versão, exceto no `BloodTypeController`. Não usei pacote de versionamento; se precisasse de uma V2, criaria a pasta V2 e passaria a usar rotas `api/v1/...` e `api/v2/...`.

**18. Por que existem projetos `Shared` e `Data` que parecem vazios?**
São resíduos de uma organização anterior: não fazem parte da solução (`.sln`), não têm `.csproj` ativo e não são compilados. O utilitário de datas usado de fato está em `Domain/Utils`. Poderiam ser removidos.

---

## 2.10 Pontos fracos para ter na ponta da língua

1. **APP → Infra** (interfaces de repositório na Infra) e **DbContext/Migrations no Domain**: arquitetura em camadas, não Clean Architecture "pura".
2. **`BaseRepository` salva a cada operação** → sem Unit of Work automático; transações explícitas só onde há várias etapas; `ExecuteInTransaction` está em `IPatientRepository` e duplicado em `MaintenanceRepository`.
3. **Registros sem uso no DI:** AutoMapper e `IBaseRepository<>` genérico; `ICurrentUserService`/`CurrentUserServiceApp` são código morto (com bug de recursão documentado no próprio comentário).
4. **`InternalAssistantApp` usa o DbContext direto**, fugindo do padrão Repository.
5. **Alguns endpoints devolvem entidades** em vez de DTOs; **quase tudo retorna HTTP 200** com o sucesso no corpo.
6. **Versionamento só "de pasta"**; **sem middleware global de exceção** (cada App tem seu `try/catch`).
7. **Inconsistência de namespace** em `ICurrentUserServiceContext` (Domain com namespace APP) e `CurrentUserServiceContext` (API com namespace APP).
8. **Pequenos resíduos:** `GetMedicineByAnyValorString` sem efeito, `MedicinePatientClinicalConditionConfiguration` (classe `IEntityTypeConfiguration`) que não é aplicada no `OnModelCreating`, typo `IsBusinessExcpetion`.

A forma de lidar com todos eles na banca é a mesma: **reconhecer, explicar por que não compromete o funcionamento hoje e dizer qual seria a correção**. Isso mostra domínio do assunto — que é exatamente o que a banca quer ver.

---

# 3. Banco de dados e modelagem de dados

Este capítulo explica **onde** os dados ficam, **como** estão organizados (tabelas, chaves e relacionamentos), **por que** a modelagem foi feita assim e **como** o sistema garante que uma instituição nunca veja os dados de outra. Tudo aqui foi conferido no código real do backend (`SistemaDeCadastro2.0`). Onde algo não existe ou está incompleto, isso é dito explicitamente: é melhor você saber antes da banca.

> **Frase-resumo para abrir a explicação:** "O sistema usa um banco **relacional MySQL 8.4**, hospedado no **Aiven**, acessado pelo **Entity Framework Core 8** com o provedor **Pomelo**. São 21 tabelas mapeadas com nomes em português pela Fluent API, todas as chaves estrangeiras usam **Restrict**, e o isolamento entre instituições é feito por **filtros globais (`HasQueryFilter`)** num banco compartilhado."

---

## 3.1 SGBD, provedor e hospedagem

### 3.1.1 O que é usado

| Item | Valor real no projeto | Onde está |
|---|---|---|
| SGBD | **MySQL 8.4** (`ServerVersion.Parse("8.4.8-mysql")`) | `SistemaDeCadastro/Program.cs` |
| ORM | **Entity Framework Core 8.0.7** | arquivos `.csproj` |
| Provedor MySQL | **Pomelo.EntityFrameworkCore.MySql 8.0.2** (usa o driver MySqlConnector) | arquivos `.csproj` |
| Hospedagem do banco | **Aiven** (MySQL gerenciado na nuvem, host `*.aivencloud.com`, porta 25124, banco `sistema_cadastro_tcc`) | `appsettings.sanitized.json`, `.env.example` |
| Conexão segura | `SslMode=Required` na connection string de exemplo | `.env.example` |
| Hospedagem da API | Container Docker no Google Cloud Run (citado nos comentários do código) | `Dockerfile`, `docker-compose.yml` |
| Testes | EF Core **InMemory** (banco em memória, sem MySQL) | `SistemadeCadastro.Test` |

O `docker-compose.yml` sobe **apenas a API**. Não existe container de MySQL: o banco é externo (Aiven) e a connection string vem do arquivo `.env`.

### 3.1.2 Como a conexão é montada (e por que a senha fica fora do código)

`SistemaDeCadastro/Program.cs`
```csharp
var baseConnection = builder.Configuration.GetConnectionString("DefaultConnection");
...
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
// Se a senha não estiver na connection string, exige variável de ambiente
if (!baseConnection.Contains("password=", StringComparison.OrdinalIgnoreCase) &&
    !baseConnection.Contains("pwd=", StringComparison.OrdinalIgnoreCase))
{
    if (string.IsNullOrWhiteSpace(dbPassword))
        throw new InvalidOperationException(
            "Senha do banco não encontrada. Defina a variável de ambiente 'DB_PASSWORD'.");
    if (!baseConnection.EndsWith(";")) baseConnection += ";";
    baseConnection += $"password={dbPassword};";
}

builder.Services.AddDbContext<SistemaDeCadastroContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.Parse("8.4.8-mysql"));
    if (builder.Environment.IsDevelopment())
        options.LogTo(Console.WriteLine, LogLevel.Information); // SQL no console só em dev
});
```

**Por que assim:**
- **Senha fora do repositório:** o `appsettings.json` versionado tem `DefaultConnection` vazio; o host vem do `.env` e a senha da variável `DB_PASSWORD`. Se a senha faltar, a API **nem sobe** (falha rápida e explícita).
- **Versão fixa do servidor (`ServerVersion.Parse`)** em vez de `ServerVersion.AutoDetect`: o AutoDetect abre uma conexão só para descobrir a versão, ao iniciar a API. Com a versão fixa, o EF já sabe qual dialeto de SQL gerar sem ir ao banco.
- **Log de SQL só em desenvolvimento:** em produção cada comando geraria uma linha de log (custo e ruído no Cloud Run).
- `AddDbContext` registra o contexto com **tempo de vida *scoped***: um `DbContext` por requisição HTTP. Isso é importante para o multi-tenant (seção 3.5), porque cada requisição tem o seu usuário logado.

### 3.1.3 Por que um banco relacional, e por que MySQL

**Por que relacional (e não NoSQL):**
1. **O domínio é feito de relacionamentos:** acolhido → condições clínicas → medicamentos programados → administrações (doses). Um banco relacional representa isso com chaves estrangeiras e consulta com `JOIN`.
2. **Integridade é crítica na área de saúde:** não pode existir dose registrada para um medicamento programado que não existe. A **chave estrangeira** garante isso no próprio banco, mesmo se a aplicação errar.
3. **Transações ACID:** excluir um acolhido e todos os dependentes acontece "tudo ou nada" (seção 3.3.3).
4. **Relatórios:** contagens, somas e agrupamentos (painel administrativo, relatório do dia) são o ponto forte do SQL.

**Por que MySQL:**
- é gratuito, maduro e muito usado no mercado;
- tem provedor EF Core estável e de código aberto (Pomelo);
- há oferta gerenciada (Aiven) com backup, SSL e sem precisar administrar servidor, o que é adequado ao porte de um TCC;
- a equipe (você) já conhecia SQL relacional.

> **Se perguntarem "por que não SQL Server?":** "Funcionaria também, mas o MySQL tem hospedagem gerenciada gratuita/barata e o provedor Pomelo é maduro. A camada de acesso é o EF Core, então trocar de SGBD seria principalmente trocar o provedor e revisar os tipos de coluna."
> (Observação honesta: os `.csproj` ainda referenciam o pacote `Microsoft.EntityFrameworkCore.SqlServer`, que **não é usado**: é resto de uma fase anterior do projeto.)

---

## 3.2 Entidades, tabelas e diagrama ER

### 3.2.1 Onde o modelo é definido

- **Classes de entidade:** `SistemaDeCadastro.Domain/Models/Stage/*.cs` (nomes em inglês: `Patient`, `Medicine`...).
- **Mapeamento:** `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`, no método `OnModelCreating`, usando a **Fluent API** (`ToTable`, `HasColumnName`, `HasKey`, `HasOne/WithMany`, `OnDelete`...).

Por isso as **classes ficam em inglês** e as **tabelas/colunas em português**. Exemplo:

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
modelBuilder.Entity<Patient>(entity =>
{
    entity.ToTable("acolhidos");
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Id).HasColumnName("id_acolhido").ValueGeneratedOnAdd();
    entity.Property(e => e.Name).HasColumnName("nome").HasMaxLength(150).IsRequired();
    entity.Property(e => e.BirthDate).HasColumnName("data_nascimento").HasColumnType("date");
    entity.Property(e => e.Cpf).HasColumnName("cpf").HasMaxLength(14);
    entity.HasIndex(e => e.Cpf).IsUnique();
    entity.Property(e => e.CreatedAt).HasColumnName("data_cadastro").HasColumnType("datetime");
    entity.Property(e => e.InstitutionId).HasColumnName("id_instituicao");

    entity.HasOne(e => e.BloodType).WithMany(e => e.Patients)
          .HasForeignKey(e => e.BloodTypeId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Institution).WithMany()
          .HasForeignKey(e => e.InstitutionId).OnDelete(DeleteBehavior.Restrict);
});
```

**Por que Fluent API e não *Data Annotations* (`[Table]`, `[Column]`)?** Porque deixa as classes de domínio "limpas" (sem detalhes de banco) e concentra num lugar só tudo o que é regra de banco: nomes, tamanhos, índices únicos, relacionamentos e filtros. (Há três `[Column]` soltos em `MedicinePatientClinicalCondition.cs`, redundantes com a Fluent API; o efeito é o mesmo.)

### 3.2.2 Tabela de entidades

Todas as chaves primárias são **`bigint` autoincremento** (`ValueGeneratedOnAdd`), chamadas `id_<nome>`.

| # | Classe | Tabela | PK | Principais FKs (todas `Restrict`) | Escopo |
|---|---|---|---|---|---|
| 1 | `Institution` | `instituicoes` | `id_instituicao` | — (CNPJ único) | Plataforma |
| 2 | `Plan` | `planos` | `id_plano` | — | Plataforma (catálogo) |
| 3 | `Subscription` | `assinaturas` | `id_assinatura` | `id_instituicao`, `id_plano` | Plataforma |
| 4 | `SubscriptionPayment` | `pagamentos_assinatura` | `id_pagamento_assinatura` | `id_assinatura` | Plataforma |
| 5 | `Patient` | `acolhidos` | `id_acolhido` | `id_instituicao` (obrigatória), `id_blood_type` (opcional) | Instituição |
| 6 | `Responsible` | `responsaveis` | `id_responsavel` | `id_acolhido` | Instituição (via acolhido) |
| 7 | `BloodType` | `blood_types` | `id_blood_type` | — | Catálogo compartilhado |
| 8 | `ClinicalCondition` | `condicoesclinicas` | `id_condicao` | — | Catálogo compartilhado |
| 9 | `PatientClinicalCondition` | `acolhido_condicaoclinica` | `id_acolhido_condicao` | `id_acolhido`, `id_condicao` | Instituição (via acolhido) |
| 10 | `Medicine` | `medicamentos` | `id_medicamento` | `id_instituicao` (opcional) | Instituição |
| 11 | `MedicinePatientClinicalCondition` | `medicamento_acolhido_condicaoclinica` | `id_medicamento_acond` | `id_medicamento`, `id_acolhido_condicao`, `id_funcionario_responsavel` (opc.) | Instituição (via acolhido) |
| 12 | `MedicationAdministration` | `administracoes_medicamento` | `id_administracao` | `id_medicamento_acond`, `id_acolhido`, `id_funcionario` (opc.) | Instituição (via acolhido) |
| 13 | `Department` | `departamentos` | `id_departamento` | `id_instituicao` (opc.) | Instituição |
| 14 | `Employee` | `funcionarios` | `id_funcionario` | `id_departamento` (opc.), `id_instituicao` (opc.) — CPF único | Instituição |
| 15 | `PatientEmployee` | `acolhido_funcionario` | `id_acolhido_funcionario` | `id_acolhido`, `id_funcionario` | Instituição (via acolhido) |
| 16 | `Appointment` | `agendamentos` | `id_agendamento` | `id_acolhido`, `id_usuario` → `contas_login.id_usuario`, `id_instituicao` (opc.) | Instituição |
| 17 | `Payment` | `pagamentos` | `id_pagamento` | `id_agendamento`, `id_usuario` → `contas_login.id_usuario` — `id_transacao_externa` único | Instituição (via agendamento) |
| 18 | `LoginAccount` | `contas_login` | `id_conta_login` | `id_instituicao` (opc.) — **chave alternativa `id_usuario`**, e-mail único | Filtrada na aplicação |
| 19 | `AvailablePermission` | `permissoes_disponiveis` | `id_permissao` | — | Catálogo compartilhado |
| 20 | `UserPermission` | `usuarios_permissoes` | `id_usuario_permissao` | `id_usuario` → `contas_login.id_usuario`, `id_permissao` | Sem filtro global |
| 21 | `AccessLog` | `log_acesso` | `id_log` | `id_usuario` → `contas_login.id_usuario` | Instituição (via usuário) |

> Esta tabela foi conferida também no **modelo compilado** do EF (listando as entidades, chaves, índices e `DeleteBehavior` a partir da DLL do projeto), não só lendo o código-fonte.

### 3.2.3 Diagrama entidade-relacionamento

Legenda das cardinalidades (notação "pé de galinha"): `||` = exatamente um, `|o` = zero ou um, `o{` = zero ou muitos. Quando a FK é **opcional** (coluna aceita `NULL`), o lado "pai" aparece como `|o`.

```mermaid
erDiagram
    instituicoes ||--o{ assinaturas : "contrata"
    planos ||--o{ assinaturas : "define"
    assinaturas ||--o{ pagamentos_assinatura : "gera"

    instituicoes ||--o{ acolhidos : "abriga"
    instituicoes |o--o{ funcionarios : "emprega"
    instituicoes |o--o{ departamentos : "organiza"
    instituicoes |o--o{ medicamentos : "cadastra"
    instituicoes |o--o{ agendamentos : "agenda"
    instituicoes |o--o{ contas_login : "possui"

    blood_types |o--o{ acolhidos : "classifica"
    acolhidos ||--o{ responsaveis : "tem"
    acolhidos ||--o{ acolhido_condicaoclinica : "apresenta"
    condicoesclinicas ||--o{ acolhido_condicaoclinica : "diagnosticada em"
    acolhido_condicaoclinica ||--o{ medicamento_acolhido_condicaoclinica : "tratada com"
    medicamentos ||--o{ medicamento_acolhido_condicaoclinica : "prescrito em"
    funcionarios |o--o{ medicamento_acolhido_condicaoclinica : "responsavel por"
    medicamento_acolhido_condicaoclinica ||--o{ administracoes_medicamento : "dose de"
    acolhidos ||--o{ administracoes_medicamento : "recebe"
    funcionarios |o--o{ administracoes_medicamento : "administra"

    departamentos |o--o{ funcionarios : "lota"
    acolhidos ||--o{ acolhido_funcionario : "cuidado por"
    funcionarios ||--o{ acolhido_funcionario : "cuida de"

    acolhidos ||--o{ agendamentos : "tem"
    contas_login ||--o{ agendamentos : "registra"
    agendamentos ||--o{ pagamentos : "cobrado em"
    contas_login ||--o{ pagamentos : "registra"

    contas_login ||--o{ usuarios_permissoes : "recebe"
    permissoes_disponiveis ||--o{ usuarios_permissoes : "concedida em"
    contas_login ||--o{ log_acesso : "gera"

    instituicoes {
        bigint id_instituicao PK
        varchar nome
        varchar cnpj UK
        varchar email
        varchar telefone
        bool ativa
        datetime data_cadastro
    }
    planos {
        bigint id_plano PK
        varchar nome
        text descricao
        decimal valor_mensal
        int limite_acolhidos
        int limite_usuarios
        bool ativo
    }
    assinaturas {
        bigint id_assinatura PK
        bigint id_instituicao FK
        bigint id_plano FK
        datetime data_inicio
        datetime data_fim
        varchar status
        varchar id_assinatura_externa
    }
    pagamentos_assinatura {
        bigint id_pagamento_assinatura PK
        bigint id_assinatura FK
        decimal valor
        varchar metodo_pagamento
        varchar status
        datetime data_pagamento
        varchar id_pagamento_externo
        text observacoes
    }
    acolhidos {
        bigint id_acolhido PK
        varchar nome
        date data_nascimento
        varchar sexo
        varchar cpf UK
        text observacoes
        datetime data_cadastro
        bigint id_blood_type FK
        bigint id_instituicao FK
    }
    responsaveis {
        bigint id_responsavel PK
        bigint id_acolhido FK
        varchar nome
        varchar telefone
        varchar parentesco
        text endereco
    }
    blood_types {
        bigint id_blood_type PK
        varchar name
    }
    condicoesclinicas {
        bigint id_condicao PK
        varchar nome_condicao
        text descricao
        varchar tipo
    }
    acolhido_condicaoclinica {
        bigint id_acolhido_condicao PK
        bigint id_acolhido FK
        bigint id_condicao FK
        date data_diagnostico
        text observacoes
    }
    medicamentos {
        bigint id_medicamento PK
        varchar nome
        varchar dosagem
        text descricao
        varchar via_administracao
        bigint id_instituicao FK
    }
    medicamento_acolhido_condicaoclinica {
        bigint id_medicamento_acond PK
        bigint id_medicamento FK
        bigint id_acolhido_condicao FK
        varchar dosagem_prescrita
        varchar frequencia
        time horario_administracao
        date data_inicio
        date data_fim
        text observacoes
        bigint id_funcionario_responsavel FK
    }
    administracoes_medicamento {
        bigint id_administracao PK
        bigint id_medicamento_acond FK
        bigint id_acolhido FK
        bigint id_funcionario FK
        datetime data_hora_prevista
        datetime data_hora_administrada
        varchar status
        text observacoes
        datetime data_cadastro
    }
    departamentos {
        bigint id_departamento PK
        varchar nome_departamento
        text descricao
        bigint id_instituicao FK
    }
    funcionarios {
        bigint id_funcionario PK
        varchar nome
        varchar cpf UK
        varchar cargo
        varchar telefone
        varchar email
        date data_admissao
        bigint id_departamento FK
        bigint id_instituicao FK
    }
    acolhido_funcionario {
        bigint id_acolhido_funcionario PK
        bigint id_acolhido FK
        bigint id_funcionario FK
        varchar funcao_responsavel
        date data_inicio
        date data_fim
    }
    agendamentos {
        bigint id_agendamento PK
        bigint id_acolhido FK
        bigint id_usuario FK
        bigint id_instituicao FK
        varchar tipo_atendimento
        datetime data_hora
        varchar responsavel
        varchar status
        text observacoes
    }
    pagamentos {
        bigint id_pagamento PK
        bigint id_agendamento FK
        bigint id_usuario FK
        decimal valor_total
        varchar metodo_pagamento
        datetime data_pagamento
        varchar status
        varchar id_transacao_externa UK
    }
    contas_login {
        bigint id_conta_login PK
        bigint id_usuario UK "chave alternativa"
        bigint id_instituicao FK
        varchar nome
        varchar email UK
        varchar senha_hash
        varchar tipo_usuario
        datetime ultimo_login
        varchar token_reset_hash
        datetime token_reset_expira
        bool ativo
    }
    permissoes_disponiveis {
        bigint id_permissao PK
        varchar nome_permissao
        text descricao
        varchar modulo
        bool ativo
    }
    usuarios_permissoes {
        bigint id_usuario_permissao PK
        bigint id_usuario FK
        bigint id_permissao FK
        datetime data_concessao
    }
    log_acesso {
        bigint id_log PK
        bigint id_usuario FK
        varchar acao
        datetime data_hora
        varchar ip_acesso
        text observacao
    }
```

Como ler o "coração" clínico do diagrama, em voz alta: **um acolhido apresenta várias condições clínicas; cada condição do acolhido é tratada com vários medicamentos programados; cada medicamento programado gera várias administrações (doses)**.

### 3.2.4 Para que serve cada entidade

**Bloco SaaS (plataforma):**
- **`instituicoes`**: cada ILPI cliente do SaaS (o *tenant*). Tem CNPJ único e um indicador `ativa`.
- **`planos`**: planos de assinatura (preço mensal, limite de acolhidos e de usuários). Catálogo da plataforma.
- **`assinaturas`**: liga uma instituição a um plano, com início, fim e status (ativa, trial, cancelada...). É a base do painel administrativo.
- **`pagamentos_assinatura`**: cada cobrança de uma assinatura (valor, método, status, id externo do gateway). Usada no faturamento do painel.

**Bloco assistencial (instituição):**
- **`acolhidos`**: o idoso residente. Dados pessoais, CPF, tipo sanguíneo e a instituição dona do registro.
- **`responsaveis`**: familiares/contatos de um acolhido (1 acolhido → N responsáveis).
- **`blood_types`**: catálogo dos tipos sanguíneos (A+, O−...), compartilhado por todas as instituições.
- **`condicoesclinicas`**: catálogo único de condições clínicas (ex.: hipertensão, diabetes). Só o admin da plataforma cria/edita pela tela própria.
- **`acolhido_condicaoclinica`**: "este acolhido tem esta condição", com data do diagnóstico e observações.
- **`medicamentos`**: medicamentos cadastrados **por instituição** (nome, dosagem de referência, via de administração).
- **`medicamento_acolhido_condicaoclinica`**: a **prescrição/programação**: qual medicamento, para qual condição de qual acolhido, com dosagem prescrita, frequência, **horário** (coluna `time`), vigência (início/fim) e funcionário responsável. É daqui que saem os lembretes "Próximos medicamentos".
- **`administracoes_medicamento`**: o **registro de cada dose**: horário previsto, horário em que foi dada, status (Administrado, Não administrado, Cancelado...), quem deu e observações. É o histórico e a base do relatório do dia.

**Bloco equipe e agenda:**
- **`departamentos`**: setores da instituição (enfermagem, cozinha...).
- **`funcionarios`**: equipe, com CPF único, cargo e setor.
- **`acolhido_funcionario`**: qual funcionário cuida de qual acolhido, com função e período.
- **`agendamentos`**: consultas/atendimentos marcados para um acolhido, com o usuário que registrou.
- **`pagamentos`**: pagamentos ligados a um agendamento (com id de transação externa único).

**Bloco acesso e segurança:**
- **`contas_login`**: contas de acesso (e-mail único, hash BCrypt da senha, tipo de usuário, instituição; `id_instituicao` nulo = admin da plataforma). Guarda também o hash do token de redefinição de senha.
- **`permissoes_disponiveis`**: catálogo de permissões por módulo.
- **`usuarios_permissoes`**: permissões concedidas a cada conta, com data da concessão.
- **`log_acesso`**: trilha de auditoria (quem fez o quê, quando, de qual IP e o que mudou), preenchida automaticamente (seção 3.6).

### 3.2.5 Classes legadas que você deve conhecer

Na pasta `Models/Stage` existem classes que **não fazem parte do modelo ativo**: `MedicinePatientIllness` e `MedicinePatientIllnessHistoric` (de uma versão antiga que usava "doenças" em vez de "condições clínicas"). Elas não estão no `DbContext`.

A classe **`CareService` ("atendimentos")** é um caso especial: não tem `DbSet`, nem mapeamento Fluent, nem repositório, nem tela; mas como `Patient`, `Appointment` e `LoginAccount` ainda têm a coleção de navegação `CareServices`, o EF a **descobre por convenção** e a inclui no modelo (com tabela `CareService`, colunas em inglês e `Cascade` por padrão). Na prática nada do sistema a consulta. Se perguntarem: "É resíduo da primeira versão; a funcionalidade de atendimentos foi substituída por agendamentos e não é usada. A limpeza seria remover as navegações e a classe."

---

## 3.3 Relacionamentos e comportamento de exclusão

### 3.3.1 Cardinalidades

- **1:N** (um para muitos) é o padrão do modelo: instituição → acolhidos; acolhido → responsáveis; assinatura → pagamentos; etc. No EF: `HasOne(...).WithMany(...).HasForeignKey(...)`.
- **N:N** (muitos para muitos) aparece quatro vezes e é sempre resolvido com **tabela associativa** (seção 3.4.2).
- **Não há relacionamento 1:1** no modelo.
- **FK obrigatória × opcional:** quando a propriedade é `long` (ex.: `Patient.InstitutionId`), a FK é obrigatória (`NOT NULL`); quando é `long?` (ex.: `Employee.DepartmentId`, `MedicationAdministration.EmployeeId`), é opcional. Exemplo: uma dose registrada como "Não administrado" pode não ter funcionário.

### 3.3.2 Todas as FKs usam `Restrict`

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
entity.HasOne(e => e.Medicine)
    .WithMany(e => e.PatientClinicalConditionMedicines)
    .HasForeignKey(e => e.MedicineId)
    .OnDelete(DeleteBehavior.Restrict);
```

O comentário do próprio `OnModelCreating` resume a decisão: *"Todas as FKs usam DeleteBehavior.Restrict: o banco não apaga filhos em cascata, então as Apps precisam excluir os dependentes antes."*

**O que significa:** se você tentar apagar um registro "pai" que ainda tem "filhos", o MySQL **recusa** a exclusão (erro de restrição de chave estrangeira).

**Por que Restrict e não Cascade (resposta para a banca):**
1. **Segurança de dados clínicos:** com `Cascade`, apagar um medicamento por engano apagaria silenciosamente todas as prescrições e **todo o histórico de doses** de todos os acolhidos. Em saúde, perder histórico é grave.
2. **Exclusão consciente:** a aplicação decide, em código, o que pode ser apagado e mostra uma mensagem clara quando não pode.
3. **Evita "caminhos múltiplos de cascata":** `administracoes_medicamento` é filha de `acolhidos` **e** de `medicamento_acolhido_condicaoclinica` (que por sua vez descende de `acolhidos`). Cascatas cruzadas são difíceis de prever.

### 3.3.3 Como a exclusão é feita na prática

**Caso 1: excluir medicamento em uso → bloqueado com mensagem amigável.**

`SistemaDeCadastro.APP/APP/MedicineApp.cs`
```csharp
// Medicamento usado em prescricao de acolhido (FK Restrict): o MySQL bloquearia a
// exclusao com um erro generico, entao avisa com uma mensagem clara.
if (await this._medicineRepository.IsInUse(idToDelete.Id))
{
    ret.Success = false;
    ret.ErrorMessage = "Não é possível excluir o medicamento: ele está programado para um ou mais acolhidos.";
    return ret;
}
```
`IsInUse` faz um `SELECT EXISTS` em `medicamento_acolhido_condicaoclinica`. O mesmo padrão existe para funcionário ("está vinculado a acolhidos, medicamentos programados ou administrações").

**Caso 2: excluir acolhido → apaga os dependentes explicitamente, numa transação.**

`SistemaDeCadastro.Infra/Repository/PatientRepository.cs`
```csharp
await ExecuteInTransaction(async () =>
{
    // ... carrega condições, medicamentos programados, administrações,
    //     agendamentos, pagamentos, vínculos com funcionários e responsáveis
    _context.MedicationAdministrations.RemoveRange(administrations);
    _context.MedicinePatientClinicalConditions.RemoveRange(scheduledMedicines);
    _context.PatientClinicalConditions.RemoveRange(conditions);
    _context.Payments.RemoveRange(payments);
    _context.Appointments.RemoveRange(appointments);
    _context.PatientEmployees.RemoveRange(patientEmployees);
    _context.Responsibles.RemoveRange(responsibles);
    _context.Patients.Remove(patient);

    await _context.SaveChangesAsync(); // um único SaveChanges
});
```
O EF ordena os `DELETE`s respeitando as FKs (filhos antes do pai), e a transação garante "tudo ou nada": se algo falhar, nada é apagado (*rollback*). Bônus: como passa pelo `SaveChanges`, **cada exclusão fica registrada na auditoria**.

---

## 3.4 Decisões de modelagem

### 3.4.1 Normalização (1FN, 2FN, 3FN) com exemplos reais

Normalizar é organizar as tabelas para **evitar repetição de dados e anomalias** (de inserção, alteração e exclusão).

**1ª Forma Normal (1FN): valores atômicos, sem grupos repetidos.**
- Um acolhido pode ter vários responsáveis. Em vez de colunas `responsavel1`, `responsavel2`, `telefone1`... existe a tabela **`responsaveis`** com uma linha por responsável.
- Um acolhido tem várias condições: em vez de uma coluna "condicoes" com texto "diabetes, hipertensão", existe **`acolhido_condicaoclinica`**, uma linha por condição.
- CPF e telefone são guardados **só com dígitos** (normalizados pelos validadores), um valor por coluna.
- Ponto discutível: `responsaveis.endereco` é um campo `text` único (não separa rua, número, CEP). Para o uso atual (exibir o endereço) é aceitável, mas não permite, por exemplo, filtrar por cidade.

**2ª Forma Normal (2FN): 1FN + todo atributo depende da chave inteira.**
- Todas as tabelas têm **chave primária simples** (um único `id_...`). Sem chave composta, não existe "dependência parcial", então a 2FN é satisfeita automaticamente.
- Exemplo didático: em `acolhido_condicaoclinica`, `data_diagnostico` depende do **par** acolhido+condição (é o diagnóstico *daquele* acolhido), e não só da condição. Por isso ela fica na associativa, e não em `condicoesclinicas`. Já o nome da condição depende só da condição, por isso fica em `condicoesclinicas`.

**3ª Forma Normal (3FN): 2FN + nenhum atributo não-chave depende de outro atributo não-chave (sem dependência transitiva).**
- `medicamento_acolhido_condicaoclinica` guarda só `id_medicamento`; o **nome** do medicamento fica em `medicamentos`. Se o nome mudar, muda em um lugar só.
- `acolhidos` guarda `data_nascimento`, **não a idade** (a idade é derivada e ficaria desatualizada).
- O tipo sanguíneo é uma FK para `blood_types`, e não um texto livre repetido em cada acolhido.
- `funcionarios` aponta para `departamentos` pela FK; o nome do setor não é copiado.

**Onde o modelo foge (de propósito ou não) da 3FN — saiba explicar:**
1. **`administracoes_medicamento.id_acolhido` é redundante:** o acolhido já pode ser descoberto pela cadeia `id_medicamento_acond → acolhido_condicaoclinica → acolhidos`. É uma **desnormalização controlada**: simplifica as consultas do histórico e o filtro por instituição (`x.Patient.InstitutionId`). O risco (o acolhido gravado divergir da cadeia) é tratado na aplicação: `MedicationAdministrationApp.ValidateReferences` confere que o medicamento programado pertence àquele acolhido (`m.PatientClinicalCondition.PatientId == patientId`).
2. **`agendamentos.responsavel` é texto livre** (nome de quem acompanha), e não FK para `funcionarios` ou `responsaveis`. Simples, mas não garante consistência.
3. **`planos.valor_mensal` × `pagamentos_assinatura.valor`:** isso **não** é redundância. O valor pago é um **fato histórico**: se o preço do plano mudar, os pagamentos antigos devem continuar com o valor da época.
4. **`medicamentos.dosagem` × `dosagem_prescrita`:** também não é redundância: uma é a apresentação do medicamento (ex.: "500 mg") e a outra é o que o médico prescreveu para aquele acolhido (ex.: "1 comprimido").

> **Resposta curta:** "O modelo está na **3ª Forma Normal** nas tabelas principais, com uma desnormalização consciente (`id_acolhido` na administração) para simplificar consultas e o filtro de instituição, validada pela aplicação."

### 3.4.2 Relacionamentos N:N resolvidos por tabelas associativas

Um banco relacional não representa N:N diretamente; cria-se uma terceira tabela com as duas FKs. No projeto, todas as associativas são **entidades próprias** (com `Id` e atributos extras), e não tabelas "puras" de junção, porque **o vínculo tem dados próprios**:

| Associativa | Liga | Atributos do vínculo | Por que precisa existir |
|---|---|---|---|
| `acolhido_condicaoclinica` (`PatientClinicalCondition`) | acolhidos ↔ condicoesclinicas | data do diagnóstico, observações | Um acolhido tem várias condições; uma condição (ex.: diabetes) aparece em vários acolhidos |
| `medicamento_acolhido_condicaoclinica` (`MedicinePatientClinicalCondition`) | medicamentos ↔ acolhido_condicaoclinica | dosagem prescrita, frequência, horário, vigência, responsável | O medicamento é prescrito **para a condição de um acolhido específico**: rastreabilidade clínica ("por que ele toma isso?") |
| `acolhido_funcionario` (`PatientEmployee`) | acolhidos ↔ funcionarios | função, data de início e fim | Um cuidador atende vários acolhidos e vice-versa, por um período |
| `usuarios_permissoes` (`UserPermission`) | contas_login ↔ permissoes_disponiveis | data da concessão | Uma conta tem várias permissões; uma permissão é dada a várias contas |

Destaque para a **"associação de associação"**: `medicamento_acolhido_condicaoclinica` liga um medicamento a outra associativa (`acolhido_condicaoclinica`). Isso modela a regra clínica de que **todo remédio programado está justificado por uma condição do acolhido**.

**Decisão com consequência:** as associativas usam **PK substituta** (`id_...`) e **não têm índice único** no par de FKs (ex.: `id_acolhido + id_condicao`). Vantagem: o mesmo par pode, em tese, se repetir com períodos diferentes, e o EF fica mais simples. Desvantagem: o banco **não impede duplicatas**. Isso de fato aconteceu, e foi resolvido em duas frentes: a aplicação passou a **reaproveitar** o vínculo existente antes de criar outro (`MedicinePatientClinicalConditionApp.Create`) e foi criado o script `scripts/limpeza_duplicados.sql` (seção 3.7.3).

### 3.4.3 Tabelas de catálogo compartilhadas × tabelas da instituição

| Tipo | Tabelas | Filtro por instituição? | Por quê |
|---|---|---|---|
| **Catálogo global** | `blood_types`, `condicoesclinicas`, `permissoes_disponiveis`, `planos` | Não | São vocabulários padronizados; todas as ILPIs usam os mesmos tipos sanguíneos e o mesmo nome para "Hipertensão". Evita cada instituição criar sua própria grafia |
| **Plataforma (SaaS)** | `instituicoes`, `assinaturas`, `pagamentos_assinatura` | Não | Pertencem ao dono do SaaS; a proteção é por autorização (policy `SaasAdmin` nos controllers) |
| **Da instituição (coluna própria)** | `acolhidos`, `funcionarios`, `departamentos`, `medicamentos`, `agendamentos` | Sim, por `id_instituicao` | Dados operacionais de cada ILPI |
| **Da instituição (por herança)** | `responsaveis`, `acolhido_condicaoclinica`, `medicamento_acolhido_condicaoclinica`, `administracoes_medicamento`, `acolhido_funcionario`, `pagamentos`, `log_acesso` | Sim, navegando até o "dono" | Não precisam repetir `id_instituicao`: herdam do acolhido, do agendamento ou do usuário |

**Medicamentos são por instituição, condições clínicas são globais.** Motivo: cada ILPI tem seu próprio estoque/lista de remédios e apresentações, enquanto a condição clínica é um conceito médico universal. A criação/edição na tela de condições clínicas é restrita ao admin da plataforma (`[Authorize(Policy = "SaasAdmin")]` no `ClinicalConditionController`). Detalhe honesto: ao programar um medicamento com uma condição **nova**, o `MedicinePatientClinicalConditionApp` cria a condição no catálogo (após procurar uma com o mesmo nome), então usuários de instituição também podem acrescentar itens ao catálogo indiretamente.

### 3.4.4 `LoginAccount.UserId`: a chave alternativa

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
modelBuilder.Entity<LoginAccount>(entity =>
{
    entity.ToTable("contas_login");
    entity.HasKey(e => e.Id);              // id_conta_login
    entity.HasAlternateKey(e => e.UserId); // id_usuario
    ...
});

// e nas tabelas que apontam para a conta:
entity.HasOne(e => e.User)
    .WithMany(e => e.AccessLogs)
    .HasForeignKey(e => e.UserId)
    .HasPrincipalKey(e => e.UserId)   // a FK aponta para id_usuario, não para id_conta_login
    .OnDelete(DeleteBehavior.Restrict);
```

**O que é:** uma **chave alternativa** (*alternate key*) é uma segunda coluna **única** que pode ser alvo de FK. Aqui, `log_acesso`, `agendamentos`, `pagamentos` e `usuarios_permissoes` referenciam `contas_login.id_usuario`, e não a PK `id_conta_login`. O `UserId` também é a claim `"UserId"` do token JWT.

**Por que existe:** o código não registra o motivo original. Pela história do repositório, as tabelas filhas já usavam a coluna `id_usuario` (identificador do usuário, herdado de uma versão em que "usuário" e "conta de login" eram conceitos separados), e o mapeamento preservou essa coluna como alvo das FKs. Na prática, hoje o sistema grava **`Id` e `UserId` com o mesmo valor**.

**Consequência (e o bug que ela causou):** o EF Core **não permite alterar o valor de uma chave alternativa** depois que o registro foi salvo. Antes, a conta era gravada com `UserId = 0` e depois o código tentava copiar `Id → UserId`; o EF recusava, a tela mostrava erro e a conta ficava com `id_usuario = 0` (login sem perfil e auditoria gravada no "usuário 0"). A correção:

`SistemaDeCadastro.Infra/Repository/LoginAccountRepository.cs`
```csharp
// Id e UserId sao gravados com o mesmo valor ja no insert: o UserId e chave
// alternativa e o EF nao deixa altera-lo depois de gravado.
public async Task<long> GetNextAccountId()
{
    var maxId = await _context.LoginAccounts.MaxAsync(l => (long?)l.Id) ?? 0;
    var maxUserId = await _context.LoginAccounts.MaxAsync(l => (long?)l.UserId) ?? 0;
    return System.Math.Max(maxId, maxUserId) + 1;
}
```
E o script `scripts/corrige_id_usuario_contas.sql` conserta os registros antigos (seção 3.7.3).

**Fragilidade que você deve admitir:** "MAX + 1" pode dar o mesmo número para duas contas criadas **exatamente ao mesmo tempo**. Nesse caso a unicidade da PK/chave alternativa faz a segunda inserção falhar (não corrompe dados, mas gera erro). Para o volume de criação de contas do sistema (feita pelo administrador) o risco é baixo; a solução definitiva seria eliminar a chave alternativa e apontar as FKs para a PK.

### 3.4.5 Campos de data de criação ("auditoria leve")

Algumas tabelas guardam quando o registro nasceu: `acolhidos.data_cadastro`, `instituicoes.data_cadastro`, `administracoes_medicamento.data_cadastro`, `usuarios_permissoes.data_concessao` e `contas_login.ultimo_login`. **Não há** colunas `atualizado_em`/`atualizado_por` nas tabelas: o "quem alterou e quando" fica centralizado no **`log_acesso`** (seção 3.6), o que evita repetir esses campos em todas as tabelas.

### 3.4.6 Status como texto (`varchar`)

`administracoes_medicamento.status`, `assinaturas.status`, `pagamentos.status`, `pagamentos_assinatura.status` e `agendamentos.status` são **strings**, e não números ou tabela de domínio.

**Vantagens:** legível direto no banco ("Administrado" em vez de `1`), flexível para novos estados e fácil de exibir.
**Desvantagem:** o banco não impede grafias diferentes ("Administrado", "administrada", "Realizado"). O sistema compensa isso com **uma regra única de interpretação**:

`SistemaDeCadastro.Domain/Utils/MedicationStatus.cs`
```csharp
public static readonly string[] Administered =
    { "Administrado", "Administrada", "Realizado", "Realizada", "Ministrado", "Ministrada", "Administered" };
public static readonly string[] NotAdministered =
    { "Não administrado", "Nao administrado", ..., "Cancelado", "Cancelada", "Canceled", "Cancelled" };

// A dose conta como dada quando o status nao a marca como "nao administrada" e
// ha horario de administracao registrado (ou o status diz que foi administrada).
public static bool WasGiven(string? status, DateTime? administeredDateTime) =>
    !IsNotAdministered(status) && (administeredDateTime != null || IsAdministered(status));
```
Essa mesma função é usada no registro, nos lembretes, no relatório do dia e no painel administrativo, para que "a dose foi dada?" tenha **uma única resposta** em todo o sistema. O painel faz o mesmo com os status de assinatura (`ActiveStatuses`, `TrialStatuses`, `PaidStatuses`...). Melhoria possível: um `enum` no C# + restrição `CHECK` (ou tabela de domínio) no banco.

### 3.4.7 Escolha dos tipos de coluna

- `date` para datas sem hora (nascimento, admissão, diagnóstico, vigência da prescrição).
- `time` para o **horário** da prescrição (`horario_administracao`): a dose das 08:00 vale para todos os dias, então guarda-se só a hora, e o "dia + hora" é montado na consulta.
- `datetime` para eventos (dose prevista/administrada, log, agendamento).
- `decimal(10,2)` para dinheiro (`valor_mensal`, `valor`, `valor_total`): **nunca `float`**, que tem erro de arredondamento.
- `text` para observações e descrições longas; `varchar(n)` com `HasMaxLength` para os demais textos.
- Charset `utf8mb4` (definido na migration), que suporta todos os acentos e emojis.

---

## 3.5 Multi-tenancy: isolamento entre instituições

### 3.5.1 A ideia

Todas as instituições ficam **no mesmo banco e nas mesmas tabelas**. Cada registro operacional sabe a qual instituição pertence (diretamente por `id_instituicao` ou indiretamente pelo acolhido/agendamento/usuário). O EF Core acrescenta **automaticamente** um `WHERE` com a instituição do usuário logado em **toda consulta**, sem que cada repositório precise lembrar disso.

### 3.5.2 De onde vem a instituição do usuário

1. No login, o token JWT recebe a claim `institutionId` (`AuthApp.cs`: `new Claim("institutionId", user.InstitutionId.ToString())`). Para o admin da plataforma, `InstitutionId` é nulo e a claim fica vazia.
2. A cada requisição, `CurrentUserServiceContext` (implementação de `ICurrentUserServiceContext`) lê o token:

`SistemaDeCadastro/Services/CurrentUserServiceContext.cs`
```csharp
public long? InstitutionId
{
    get
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var value = user?.FindFirst("institutionId")?.Value ?? ...;
        if (long.TryParse(value, out var institutionId)) return institutionId;
        return null;
    }
}

// Autenticado, SEM instituição e com papel de administrador = admin da plataforma.
public bool IsPlatformAdmin
{
    get
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true || InstitutionId.HasValue) return false;
        return _adminRoles.Any(role => user.IsInRole(role));
    }
}
```

3. O `DbContext` recebe esse serviço por injeção e calcula a instituição corrente:

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
// Id que nenhuma instituicao tem: usado quando o token nao traz instituicao e o
// usuario nao e admin da plataforma, para o filtro nao devolver nada (fail-closed).
private const long NoInstitution = -1;

// null = sem filtro, somente para o admin da plataforma.
private long? CurrentInstitutionId =>
    _currentUserService == null ? NoInstitution
    : _currentUserService.IsPlatformAdmin ? null
    : _currentUserService.InstitutionId ?? NoInstitution;
```

São **três situações**:
| Usuário | `CurrentInstitutionId` | Resultado |
|---|---|---|
| Usuário de instituição (ex.: id 7) | `7` | vê só a instituição 7 |
| Admin da plataforma | `null` | filtro desligado: vê tudo |
| Token sem instituição e que **não** é admin (ou sem usuário, ex.: ferramentas do EF) | `-1` | não vê **nada** (*fail-closed*) |

O *fail-closed* é a decisão de segurança importante: **na dúvida, bloqueia**. Um token "estranho" nunca vira acesso total.

### 3.5.3 Os filtros globais (`HasQueryFilter`)

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
// Entidades com InstitutionId próprio
modelBuilder.Entity<Patient>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
modelBuilder.Entity<Employee>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
// ... Department, Appointment, Medicine: mesmo padrão

// Entidades filhas: o isolamento vem pela navegação até o "dono"
modelBuilder.Entity<MedicationAdministration>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.Patient.InstitutionId == CurrentInstitutionId);
modelBuilder.Entity<MedicinePatientClinicalCondition>()
    .HasQueryFilter(x => CurrentInstitutionId == null ||
                         x.PatientClinicalCondition.Patient.InstitutionId == CurrentInstitutionId);
modelBuilder.Entity<Payment>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.Appointment.InstitutionId == CurrentInstitutionId);
modelBuilder.Entity<AccessLog>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.User.InstitutionId == CurrentInstitutionId);
// ... Responsible, PatientClinicalCondition, PatientEmployee: via Patient
```

**Como funciona por baixo:** como o filtro referencia uma propriedade **do próprio DbContext** (`CurrentInstitutionId`), o EF transforma esse valor em **parâmetro SQL** e o reavalia para cada instância do contexto (ou seja, para cada requisição). Uma consulta simples `_context.Patients.ToListAsync()` vira, aproximadamente:

```sql
SELECT a.id_acolhido, a.nome, ...
FROM acolhidos AS a
WHERE (@__ef_filter__CurrentInstitutionId_0 IS NULL)
   OR (a.id_instituicao = @__ef_filter__CurrentInstitutionId_0);
```

Nas entidades filhas o EF gera os `JOIN`s necessários para chegar até `acolhidos.id_instituicao`.

**Tabelas sem filtro global e por quê:**
- `contas_login`: o **login** precisa encontrar a conta pelo e-mail **antes** de saber a instituição. A restrição por instituição é feita no `LoginAccountApp` (um admin de instituição só lista/edita contas da própria instituição; há testes para isso).
- Catálogos (`blood_types`, `condicoesclinicas`, `permissoes_disponiveis`, `planos`) e tabelas do SaaS (`instituicoes`, `assinaturas`, `pagamentos_assinatura`): globais por natureza, protegidas por autorização.
- `usuarios_permissoes`: não tem filtro global.

### 3.5.4 Defesa em profundidade: a aplicação também confere

O filtro esconde os dados na **leitura**. Na **escrita**, as Apps também validam. Exemplos reais:
- `PatientApp.CreatePatient` recusa cadastrar se `InstitutionId` do usuário for nulo e **carimba** a instituição do usuário no novo acolhido (nunca a que vem do front).
- `MedicationAdministrationApp.ValidateReferences` verifica (com consultas já filtradas) se o acolhido, o medicamento programado e o funcionário existem **na instituição do usuário**.
- `MedicinePatientClinicalConditionApp` grava `InstitutionId = _currentUserService.InstitutionId` no medicamento criado.

A suíte `SistemadeCadastro.Test/InstitutionIsolationTests.cs` cobre esses cenários (ex.: `ChildEntities_FromOtherInstitution_AreNotVisible`, `DeletePatient_OfOtherInstitution_DeletesNothing`, `TokenWithoutInstitution_NotPlatformAdmin_SeesNothingAndCannotCreate`, `PlatformAdmin_SeesAllInstitutions`).

### 3.5.5 Como o admin da plataforma enxerga tudo

Há dois mecanismos:
1. **Filtro desligado:** para o admin, `CurrentInstitutionId` é `null`, e a condição `CurrentInstitutionId == null || ...` é verdadeira para todas as linhas.
2. **`IgnoreQueryFilters()` explícito** em consultas globais do back-office (`AdminOverviewRepository`, `MaintenanceRepository`):

`SistemaDeCadastro.Infra/Repository/AdminOverviewRepository.cs`
```csharp
// Idosos gerenciados (visao global -- ignora o filtro de tenant).
var totalResidents = await _context.Patients.AsNoTracking()
    .IgnoreQueryFilters()
    .CountAsync();
```
Como `IgnoreQueryFilters` é poderoso, esses repositórios só são alcançados por endpoints com `[Authorize(Policy = "SaasAdmin")]`. A policy exige papel de administrador **e** ausência de `institutionId` no token (`Program.cs`), e o `MaintenanceApp` ainda confere `IsPlatformAdmin`.

### 3.5.6 Por que banco compartilhado com coluna de tenant (e não um banco por instituição)

| Critério | Banco compartilhado + `id_instituicao` (escolhido) | Banco por instituição |
|---|---|---|
| Custo | 1 banco (Aiven) | N bancos, custo cresce com cada cliente |
| Nova instituição | é só inserir uma linha em `instituicoes` | criar banco, aplicar esquema, configurar conexão |
| Evolução do esquema | uma alteração vale para todos | repetir em N bancos |
| Painel do SaaS (visão global) | um `COUNT`/`SUM` direto | consultar N bancos e somar |
| Isolamento | lógico (depende do código) | físico (mais forte) |
| Backup/restauração de um só cliente | mais difícil | trivial |

**Justificativa:** para um SaaS em estágio inicial, com poucas instituições e dados de porte pequeno/médio, o modelo compartilhado é o mais simples, barato e permite o painel administrativo global. O EF Core oferece `HasQueryFilter` exatamente para esse padrão.

**Riscos e como foram mitigados:**
1. **Esquecer o filtro numa consulta** → mitigado por ser **global e automático** (está no `DbContext`, não em cada repositório).
2. **Uso indevido de `IgnoreQueryFilters`** → usado só em dois repositórios do back-office, atrás da policy `SaasAdmin`.
3. **SQL manual ou `ExecuteDelete` não passam pelo filtro do jeito esperado** → as limpezas globais são exclusivas do admin da plataforma.
4. **Token sem instituição** → *fail-closed* (`-1`).
5. **Escrita com instituição forjada** → a instituição é carimbada no servidor a partir do token.
6. **"Vizinho barulhento"** (uma instituição com muito volume deixando o banco lento para todas) → aceitável no porte atual; índices ajudam (seção 3.8).

---

## 3.6 Auditoria automática (`log_acesso`)

### 3.6.1 Como funciona

O `DbContext` é uma classe `partial`; a parte de auditoria fica em `SistemaCadastroContext.Audit.cs` e **sobrescreve o `SaveChanges`**. Assim, **toda** criação, alteração ou exclusão feita pelo EF gera log, sem que cada tela precise lembrar.

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs`
```csharp
public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
{
    var pending = CollectPendingAudits(acceptAllChangesOnSuccess);   // 1. antes de salvar
    var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken); // 2. salva os dados

    if (pending.Count > 0)
    {
        var logs = AddAuditLogs(pending);                              // 3. monta os logs
        try
        {
            await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken); // 4. salva os logs
        }
        catch (Exception ex)
        {
            DiscardAuditLogs(logs, ex); // falha no log não desfaz a operação do usuário
        }
    }
    return result;
}
```

**Passo a passo:**
1. **Antes de salvar**, percorre o `ChangeTracker` e guarda o que mudou. Precisa ser antes porque, depois do save, os valores originais se perdem e as entidades excluídas saem do rastreador.
2. Salva os dados do usuário.
3. **Depois**, monta os registros. Para inserções, só agora o `Id` gerado existe ("Criou Acolhido #15").
4. Grava os logs num segundo `SaveChanges`.

**O que cada log contém:** `id_usuario` (claim do token), `acao` (ex.: "Alterou Medicamento #3"), `data_hora` (horário de São Paulo), `ip_acesso` (considerando `X-Forwarded-For`, pois a API fica atrás do proxy do Cloud Run) e `observacao` com os campos alterados no formato "Campo: antigo → novo".

```csharp
private static string DescribeChanges(EntityEntry entry)
{
    foreach (var prop in entry.Properties)
    {
        if (!prop.IsModified || Equals(prop.OriginalValue, prop.CurrentValue)) continue;
        var name = prop.Metadata.Name;
        parts.Add(IsSensitive(name)
            ? $"{name}: (alterado)"                                    // senha, hash, token...
            : $"{name}: {FormatValue(prop.OriginalValue)} → {FormatValue(prop.CurrentValue)}");
    }
    ...
}
```

**Cuidados de segurança:** campos cujo nome contém `password`, `senha`, `hash`, `token` ou `secret` aparecem só como "(alterado)": o **valor** nunca vai para o log. Os próprios registros de `AccessLog` não são auditados (evita recursão), e sem usuário logado (ex.: o próprio login) nada é registrado.

### 3.6.2 Decisões e limites (para responder com segurança)

- **Por que no `SaveChanges` e não em cada App?** Centralização: impossível esquecer, e vale para telas futuras.
- **Por que dois `SaveChanges` e não um só?** Para ter o `Id` dos registros recém-criados no texto do log.
- **Consequência:** dados e log **não são atômicos**. Se a gravação do log falhar, a alteração do usuário **permanece** (decisão explícita: um problema na auditoria não pode impedir o registro de uma dose). O erro é escrito no console.
- **`ExecuteDeleteAsync` não passa pelo `SaveChanges`:** por isso a limpeza global do `MaintenanceRepository` grava o log **manualmente** (`LogCleanup`) informando quantos registros de cada tabela foram removidos.
- **Isolamento do log:** cada instituição só vê os logs dos próprios usuários (filtro `x.User.InstitutionId`); criar, alterar ou apagar log pela API é exclusivo do admin da plataforma.

---

## 3.7 Migrations e scripts SQL

### 3.7.1 O que é uma migration

Uma *migration* do EF Core é uma classe C# gerada a partir do modelo que descreve **como levar o banco de uma versão do esquema para a próxima** (`Up`) e como voltar (`Down`). O EF também mantém um *snapshot* do modelo (`SistemaDeCadastroContextModelSnapshot.cs`) para comparar com o modelo atual e gerar a próxima migration. Comandos:

```bash
# gerar uma nova migration a partir das mudanças no modelo
dotnet ef migrations add NomeDaMudanca --project SistemaDeCadastro.Domain --startup-project SistemaDeCadastro

# aplicar no banco configurado
dotnet ef database update --project SistemaDeCadastro.Domain --startup-project SistemaDeCadastro

# gerar o SQL sem aplicar (para revisar ou rodar manualmente)
dotnet ef migrations script --project SistemaDeCadastro.Domain --startup-project SistemaDeCadastro
```

### 3.7.2 Como o esquema evoluiu de fato (seja honesta aqui)

- **2024:** migrations antigas (`20240711185400_Criando Usuario`, `20240723195755_InitialCreateV3`), da época em que o projeto usava ASP.NET Identity (`AspNetUsers`) e tabelas como `idoso`, `familia`, `doenca`. Foram removidas do repositório.
- **06/07/2026:** migration única atual, **`20260706224309_InitialCreateMySqlComBloodType`** (commit "banco de dados configurado"), que cria 19 tabelas no MySQL com `utf8mb4`: `blood_types`, `condicoesclinicas`, `contas_login`, `departamentos`, `doencas`, `medicamentos`, `permissoes_disponiveis`, `acolhidos`, `log_acesso`, `funcionarios`, `usuarios_permissoes`, `acolhido_condicaoclinica`, `acolhido_doenca`, `agendamentos`, `responsaveis`, `acolhido_funcionario`, `medicamento_acolhido_condicaoclinica`, `atendimentos`, `pagamentos`.
- **Depois disso (jul.–nov. 2026)** o modelo cresceu, **sem novas migrations**: entraram `instituicoes`, `planos`, `assinaturas`, `pagamentos_assinatura`, `administracoes_medicamento`, as colunas `id_instituicao`, o horário/responsável da prescrição e as colunas de reset de senha; saíram `doencas`/`acolhido_doenca`.

O próprio repositório registra a decisão, no cabeçalho de `scripts/adiciona_token_reset_senha.sql`:
> *"O banco deste projeto e gerido por SQL manual (NAO rodar dotnet ef database update)."*

**Ou seja:** a migration serviu para **criar a base inicial**; a evolução posterior foi feita com **SQL aplicado manualmente** no Aiven. A migration e o snapshot estão **desatualizados** em relação ao modelo atual, e apenas parte dos scripts dessa evolução está versionada na pasta `scripts/`.

> **Como responder se perguntarem:** "Comecei com migrations do EF para criar o esquema inicial. Como o banco de produção já tinha dados e eu queria controlar cada alteração (com backup e prévia), passei a evoluí-lo por scripts SQL revisados. Reconheço que o ideal seria voltar a sincronizar: gerar uma migration de linha de base a partir do banco atual e versionar todas as mudanças, para que um banco novo possa ser recriado só com o repositório."

### 3.7.3 Os scripts manuais em `scripts/`

Todos seguem um padrão profissional: **cabeçalho com "POR QUE / O QUE FAZ / ANTES DE RODAR"**, aviso para **fazer backup** e, nos que alteram dados, uma seção **PREVIEW** (só `SELECT`) e a execução **dentro de transação** (`START TRANSACTION` ... `COMMIT`/`ROLLBACK`).

| Script | O que faz | Por quê |
|---|---|---|
| `adiciona_token_reset_senha.sql` | `ALTER TABLE contas_login ADD COLUMN token_reset_hash VARCHAR(255) NULL, ADD COLUMN token_reset_expira DATETIME NULL` | Fluxo "esqueci minha senha": guarda só o **hash** do código e a validade, nunca o código em texto |
| `adiciona_indices_performance.sql` | Cria 4 índices em colunas de data (seção 3.8) | Lembretes, relatório do dia, auditoria e agenda filtram por data |
| `corrige_id_usuario_contas.sql` | Para contas com `id_usuario = 0`, faz `id_usuario = id_conta_login`; se houver uma única conta afetada, reaponta os filhos (`log_acesso`, `agendamentos`, `pagamentos`, `usuarios_permissoes`) | Corrige os registros do bug da chave alternativa (seção 3.4.4). Desliga `FOREIGN_KEY_CHECKS` só durante a troca, dentro da transação |
| `limpeza_duplicados.sql` | Em 5 etapas (medicamentos, condições, vínculos acolhido↔condição, medicamentos programados, administrações): mantém o **menor id** de cada grupo duplicado, **reaponta as FKs dos filhos** para ele e só então apaga as sobras. Compara nomes com `TRIM(LOWER(...))` | Duplicatas criadas antes das validações na aplicação; a ordem (reapontar → apagar) respeita as FKs `Restrict` |

Trecho que mostra a técnica (reapontar antes de apagar):

`scripts/limpeza_duplicados.sql`
```sql
-- 1a. Aponta os medicamentos programados para o medicamento mantido.
UPDATE medicamento_acolhido_condicaoclinica mac
JOIN medicamentos dup ON mac.id_medicamento = dup.id_medicamento
JOIN (
    SELECT MIN(id_medicamento) AS keep_id, TRIM(LOWER(nome)) AS norm, id_instituicao
    FROM medicamentos
    GROUP BY norm, id_instituicao
) k ON k.norm = TRIM(LOWER(dup.nome)) AND (k.id_instituicao <=> dup.id_instituicao)
SET mac.id_medicamento = k.keep_id
WHERE mac.id_medicamento <> k.keep_id;
```
O operador `<=>` é a **igualdade segura para NULL** do MySQL (`NULL <=> NULL` é verdadeiro), necessária porque `id_instituicao` pode ser nulo.

---

## 3.8 Índices e desempenho

### 3.8.1 Índices existentes

**Criados pelo modelo (EF):**
- uma **PK** em cada tabela (índice clusterizado no InnoDB);
- **índices únicos**: `acolhidos.cpf`, `funcionarios.cpf`, `contas_login.email`, `instituicoes.cnpj`, `pagamentos.id_transacao_externa`, além da chave alternativa `contas_login.id_usuario`;
- um **índice em cada coluna de FK** (o EF cria por convenção, e o InnoDB exige índice em colunas de FK).

**Criados manualmente** (`scripts/adiciona_indices_performance.sql`):
```sql
CREATE INDEX ix_adm_medicamento_data_prevista     ON administracoes_medicamento (data_hora_prevista);
CREATE INDEX ix_adm_medicamento_data_administrada ON administracoes_medicamento (data_hora_administrada);
CREATE INDEX ix_log_acesso_data_hora              ON log_acesso (data_hora);
CREATE INDEX ix_agendamentos_data_hora            ON agendamentos (data_hora);
```
**Por quê:** os lembretes, o relatório do dia, o histórico, a auditoria e o painel filtram por data. Sem índice, o MySQL faz *full table scan* (lê a tabela inteira) a cada consulta; com índice B-Tree, ele vai direto ao intervalo.

### 3.8.2 Consultas escritas para aproveitar o índice

`SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs`
```csharp
// O filtro usa intervalo (>= hoje e < amanhã) em vez de ".Date == hoje":
// assim o banco consegue usar índice nas colunas de data.
.Where(x =>
    (x.ScheduledDateTime >= today && x.ScheduledDateTime < tomorrow) ||
    (x.AdministeredDateTime != null && x.AdministeredDateTime >= today && x.AdministeredDateTime < tomorrow))
```
Escrever `x.ScheduledDateTime.Date == today` geraria `CONVERT(data_hora_prevista, date) = @today`: aplicar função na coluna impede o uso do índice (a consulta deixa de ser *sargable*). O intervalo `>= início AND < fim` usa o índice.

### 3.8.3 Outras técnicas de desempenho no código

1. **`AsNoTracking()` / `GetAllReadOnly()`** em listagens. Sem rastreamento, o EF não guarda uma cópia de cada linha para detectar alterações: menos memória e CPU.

`SistemaDeCadastro.Infra/Repository/BaseRepository.cs`
```csharp
// Listagem somente leitura (telas e combos): sem rastreamento o EF nao guarda
// uma copia de cada linha no contexto, gastando menos memoria e CPU.
public async Task<List<T>> GetAllReadOnly()
{
    return await _context.Set<T>().AsNoTracking().ToListAsync();
}
```

2. **Paginação no banco com `Skip/Take`** (15 itens por página, `ItensPerPage => 15` nas classes `Paged*`), que vira `LIMIT 15 OFFSET n`. Só a página pedida trafega do banco para a API.
3. **Projeção com `Select` para DTO:** busca só as colunas que a tela usa (ex.: a lista de acolhidos traz id, nome, nascimento, sexo e CPF, não as observações).
4. **Agregação no banco:** o painel faz `CountAsync`, `SumAsync` e `Distinct().CountAsync()` no SQL; o comentário do código destaca que *"nenhuma linha de administração é trazida para a memória"*.
5. **`ExecuteDeleteAsync`** nas limpezas globais: um único `DELETE` no banco, em vez de carregar milhares de linhas para apagar uma a uma.
6. **Exclusão em lote num só `SaveChanges`** (`DeleteRange`, exclusão do acolhido).

**Limitação honesta:** algumas regras (ex.: decidir se o lembrete já foi atendido) são calculadas **em memória** depois da consulta. Isso é adequado ao volume de uma ILPI (dezenas de acolhidos e centenas de doses por dia), mas não escalaria para milhões de linhas sem reescrever a lógica em SQL.

---

## 3.9 Integridade dos dados

A integridade é garantida em **duas camadas**: o banco (regras que nunca podem ser violadas) e a aplicação (regras de negócio com mensagens amigáveis).

### 3.9.1 No banco
- **Chaves primárias** e **chaves estrangeiras `Restrict`**: não existe filho órfão nem exclusão acidental em cascata.
- **`NOT NULL`** nos campos obrigatórios (`IsRequired()`): nome do acolhido, status da administração, e-mail e hash da senha da conta etc.
- **Índices únicos**: CPF de acolhido e de funcionário, e-mail da conta, CNPJ da instituição, id de transação externa.
- **Tamanho máximo** (`HasMaxLength`): CPF 14, telefone 20, nome 150, IP 45 (cabe IPv6).

### 3.9.2 Na aplicação

**Validação de CPF** (dígitos verificadores, não só formato):

`SistemaDeCadastro.Domain/Validators/CpfValidator.cs`
```csharp
public static bool IsValid(string? cpf)
{
    var digits = Normalize(cpf);                       // remove máscara
    if (digits.Length != 11) return false;
    if (digits.Distinct().Count() == 1) return false;  // rejeita 111.111.111-11
    var numbers = digits.Select(c => c - '0').ToArray();
    if (numbers[9]  != CalculateCheckDigit(numbers, 9, 10))  return false; // 1º DV (módulo 11)
    if (numbers[10] != CalculateCheckDigit(numbers, 10, 11)) return false; // 2º DV
    return true;
}
```

**Validação de telefone** (`PhoneValidator`): 10 dígitos (fixo, assinante começando de 2 a 5) ou 11 (celular, começando com 9), com **DDD válido** pela lista da Anatel. Também há `CepValidator` e `PasswordValidator`.

**Armazenar só dígitos:** CPF e telefone são gravados **normalizados** (`Normalize`); a máscara é responsabilidade do front. Isso evita que "123.456.789-09" e "12345678909" sejam considerados diferentes pelo índice único.

**Unicidade verificada antes de gravar:**
- **CPF de acolhido repetido** → `PatientApp.CreatePatient` consulta `FindPatientByCPF(cpf, institutionId)` e responde *"CPF já é atribuido a outro paciente"*.
- **E-mail de conta repetido** → *"Já existe uma conta com este email."*
- **Mesmo medicamento no mesmo horário**, em dois pontos:

`SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs` (ao programar)
```csharp
var jaProgramado = await _repo.FindBy(m =>
    m.PatientClinicalConditionId == patientClinicalConditionId &&
    m.MedicineId == medicineId &&
    m.AdministrationTime == entity.AdministrationTime);
if (jaProgramado.Any()) { ret.ErrorMessage = "Já existe esse medicamento cadastrado nesse horário."; ... }
```

`SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs` (ao registrar a dose: mesmo minuto)
```csharp
var minutoInicio = new DateTime(scheduled.Year, scheduled.Month, scheduled.Day, scheduled.Hour, scheduled.Minute, 0);
var minutoFim = minutoInicio.AddMinutes(1);
var jaExiste = await _medicationAdministrationRepository.FindBy(a =>
    a.MedicinePatientClinicalConditionId == medicationAdministration.MedicinePatientClinicalConditionId &&
    a.PatientId == medicationAdministration.PatientId &&
    a.ScheduledDateTime >= minutoInicio && a.ScheduledDateTime < minutoFim);
```
Isso evita a **dose dupla**, um dos riscos centrais que o sistema se propõe a resolver.

**Observação importante (CPF):** a verificação na aplicação é **por instituição**, mas o índice único no banco é **global**. Na prática, o mesmo CPF não pode existir em duas instituições: a segunda tentativa passaria pela checagem da App e seria barrada pelo banco (com erro genérico). Saiba explicar: "o banco é a última linha de defesa".

**Limitação:** as checagens "verifica e depois insere" não são atômicas; duas requisições simultâneas poderiam passar ambas. Para a regra do medicamento no mesmo horário, a solução definitiva seria um **índice único composto** no banco (ex.: `id_medicamento + id_acolhido_condicao + horario_administracao`).

### 3.9.3 Fuso horário: `DateTimeUtils.NowSaoPaulo`

**Problema real:** o Cloud Run roda em **UTC**. Com `DateTime.Now`, às 12:39 em Brasília o servidor acharia que são 15:39, e os lembretes mostrariam atrasos errados (o relatório de mudanças registra um bug em que uma dose das 14:41 aparecia como "falta 1 minuto").

**Solução:**

`SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`
```csharp
// Resolve o fuso tanto em Linux/containers (IANA) quanto no Windows.
foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" }) { ... }
// Último recurso: -03:00 fixo (o Brasil não usa horário de verão desde 2019).

public static DateTime NowSaoPaulo()
{
    return DateTime.SpecifyKind(ConvertUtcToWallClock(DateTime.UtcNow), DateTimeKind.Unspecified);
}

// Envia ao front com offset explícito: "2026-10-14T14:41:00-03:00"
public static DateTimeOffset ToSaoPauloOffset(DateTime wallClock) { ... }
```

**Decisões:**
- O banco guarda **horário de parede de São Paulo** (colunas `datetime` sem fuso), porque todas as ILPIs atendidas estão no fuso de Brasília e o horário da prescrição (`time`) é "08:00 local".
- Ao responder para o front, as datas de dose vão como `DateTimeOffset` com **-03:00 explícito**, para o navegador não reinterpretar.
- Há duas versões do fuso (IANA e Windows) porque o desenvolvimento é em Windows e a produção em Linux.

**Limitações honestas:**
- O padrão não é usado em todo o código: `CreatedAt` do acolhido e da instituição, `LastLogin`, início de assinatura e o painel administrativo ainda usam `DateTime.Now`. Em um servidor em UTC esses campos apareceriam com 3 horas de diferença. Não afeta medicação (que usa `NowSaoPaulo`), mas é uma inconsistência. (No container publicado esse risco é **mitigado**: o `Dockerfile` define `ENV TZ=America/Sao_Paulo`, então `DateTime.Now` já devolve o horário de São Paulo lá. O problema reaparece se a API rodar fora desse container, por exemplo localmente num servidor em UTC, por isso o ideal continua sendo usar `NowSaoPaulo()` em tudo.)
- Se o sistema atendesse instituições em outros fusos, o correto seria gravar em **UTC** e converter na exibição. Existe até uma classe `MedicinePatientClinicalConditionConfiguration` com conversores UTC, mas ela **não é aplicada** no `OnModelCreating` (não há `ApplyConfiguration`) e usa um tipo de coluna do PostgreSQL (`timestamp with time zone`), então hoje não tem efeito: é código morto.

### 3.9.4 Transações
- **Exclusão de acolhido:** transação explícita (`BeginTransactionAsync` + `CommitAsync`; se der exceção, o `await using` faz *rollback*).
- Cada `SaveChanges` do EF já é uma transação por si só.
- **Ponto fraco:** o **cadastro** do acolhido (acolhido + responsáveis + condições + medicamentos) e a programação de medicamento (que pode criar medicamento, condição e vínculo) fazem **vários `SaveChanges` sem transação envolvendo tudo**. O próprio comentário do `PatientApp.CreatePatient` admite: se der erro no meio, *"o acolhido já gravado não é desfeito, pois não há transação"*. Melhoria: envolver em `ExecuteInTransaction`, que já existe.

---

## 3.10 Consultas reais explicadas

### 3.10.1 Lembretes "Próximos medicamentos"

`SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs` (`GetMedicineReminders`)
```csharp
var query =
    from mpcc in _context.MedicinePatientClinicalConditions.AsNoTracking()
    join medicine in _context.Medicines.AsNoTracking() on mpcc.MedicineId equals medicine.Id
    join pcc in _context.PatientClinicalConditions.AsNoTracking() on mpcc.PatientClinicalConditionId equals pcc.Id
    join patient in _context.Patients.AsNoTracking() on pcc.PatientId equals patient.Id
    join employee in _context.Employees.AsNoTracking()
        on mpcc.ResponsibleEmployeeId equals (long?)employee.Id into employeeGroup
    from employee in employeeGroup.DefaultIfEmpty()            // LEFT JOIN
    where mpcc.AdministrationTime != null
          && (mpcc.StartDate == null || mpcc.StartDate < tomorrow) // já começou
          && (mpcc.EndDate == null || mpcc.EndDate >= today)       // ainda vigente (null = uso contínuo)
    select new { ... PatientName = patient.Name, MedicineName = medicine.Name,
                 ResponsibleEmployeeName = employee != null ? employee.Name : "Não informado" };
```

SQL gerado (aproximado):
```sql
SELECT m.id_medicamento_acond, a.id_acolhido, a.nome, med.nome, m.dosagem_prescrita,
       m.frequencia, m.horario_administracao, m.data_inicio, m.data_fim, f.nome
FROM medicamento_acolhido_condicaoclinica AS m
INNER JOIN medicamentos AS med            ON m.id_medicamento = med.id_medicamento
INNER JOIN acolhido_condicaoclinica AS ac ON m.id_acolhido_condicao = ac.id_acolhido_condicao
INNER JOIN acolhidos AS a                 ON ac.id_acolhido = a.id_acolhido
LEFT  JOIN funcionarios AS f              ON m.id_funcionario_responsavel = f.id_funcionario
WHERE m.horario_administracao IS NOT NULL
  AND (m.data_inicio IS NULL OR m.data_inicio < @amanha)
  AND (m.data_fim IS NULL OR m.data_fim >= @hoje)
  -- + condições do filtro de instituição em cada tabela filtrada, por exemplo:
  AND (@inst IS NULL OR a.id_instituicao = @inst)
  AND (@inst IS NULL OR med.id_instituicao = @inst);
```
**Explicação:** `INNER JOIN` porque toda prescrição precisa ter medicamento, condição e acolhido; **`LEFT JOIN` no funcionário** porque o responsável é opcional (sem ele o lembrete apareceria sumido). Uma segunda consulta (com o intervalo de datas indexado) traz as doses já registradas hoje; em memória, o sistema remove os lembretes já tratados, calcula "dia de hoje + horário" e os minutos restantes (arredondando para cima) e ordena com os atrasados primeiro. O filtro de instituição é aplicado **automaticamente** a cada tabela da consulta.

### 3.10.2 Relatório de medicamentos do dia

`GetDailyMedicationReport` usa a mesma junção, com um filtro opcional por acolhido (`patientId == null || patient.Id == patientId.Value`). Para cada prescrição vigente no dia, cruza com as administrações do dia e calcula o status com a regra única do `MedicationStatus`: **Administrado**, **Não administrado**, **Cancelado** ou, se não há registro, **Atrasado** (horário já passou) ou **Pendente**. A ordenação é por nome do acolhido e depois por horário.

Repare no padrão `(patientId == null || patient.Id == patientId)`: é um filtro **opcional** numa consulta só. O EF transforma em SQL com parâmetro (`@patientId IS NULL OR a.id_acolhido = @patientId`).

### 3.10.3 KPIs do painel administrativo (visão global)

`SistemaDeCadastro.Infra/Repository/AdminOverviewRepository.cs` (`GetKpis`)
```csharp
var revenue = await _context.SubscriptionPayments.AsNoTracking()
    .Where(p => PaidStatuses.Contains(p.Status.ToLower())
             && p.PaymentDate != null
             && p.PaymentDate >= curStart && p.PaymentDate < curEnd)
    .SumAsync(p => (decimal?)p.Amount) ?? 0m;

var activeCaregivers = await _context.MedicationAdministrations.AsNoTracking()
    .IgnoreQueryFilters()
    .Where(m => m.EmployeeId != null && m.AdministeredDateTime != null && m.AdministeredDateTime >= thirtyDaysAgo)
    .Select(m => m.EmployeeId)
    .Distinct()
    .CountAsync();
```

SQL gerado (aproximado):
```sql
-- faturamento no período
SELECT COALESCE(SUM(p.valor), 0)
FROM pagamentos_assinatura AS p
WHERE LOWER(p.status) IN ('paid', 'pago', 'aprovado', 'approved')
  AND p.data_pagamento IS NOT NULL
  AND p.data_pagamento >= @inicio AND p.data_pagamento < @fim;

-- cuidadores ativos nos últimos 30 dias (todas as instituições)
SELECT COUNT(*) FROM (
    SELECT DISTINCT m.id_funcionario
    FROM administracoes_medicamento AS m
    WHERE m.id_funcionario IS NOT NULL
      AND m.data_hora_administrada IS NOT NULL
      AND m.data_hora_administrada >= @trintaDiasAtras
) AS t;
```
**Explicação:** `Contains` numa lista em memória vira `IN (...)`; `SumAsync` com `decimal?` e `?? 0m` evita erro quando não há pagamentos (SUM de nada é `NULL`); `IgnoreQueryFilters` remove o filtro de instituição porque o painel é a visão global do dono do SaaS. Tudo é **agregado no banco**: só um número volta para a API.

### 3.10.4 Listagem paginada de acolhidos

`SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`FilterPatient`)
```csharp
var query = _context.Patients.AsNoTracking();
if (filter.ClinicalConditionIds != null && filter.ClinicalConditionIds.Any())
    query = query.Where(p => p.PatientClinicalConditions.Any(c => filter.ClinicalConditionIds.Contains(c.ClinicalConditionId)));
ret.Count = await query.CountAsync();
ret.Patients = await query
    .Select(c => new PatientListDTO { Id = c.Id, Name = c.Name, BirthDate = c.BirthDate, Gender = c.Gender, Cpf = c.Cpf })
    .OrderByDescending(c => c.Id)
    .Skip((page - 1) * ret.ItensPerPage)
    .Take(ret.ItensPerPage)
    .ToListAsync();
```
Vira um `SELECT COUNT(*)` (para o total de páginas) e um `SELECT id_acolhido, nome, data_nascimento, sexo, cpf FROM acolhidos WHERE <filtro de instituição> AND EXISTS (SELECT 1 FROM acolhido_condicaoclinica WHERE ... AND id_condicao IN (...)) ORDER BY id_acolhido DESC LIMIT 15 OFFSET @skip`. O `.Any(...)` na navegação vira `EXISTS`, sem precisar escrever o `JOIN` à mão.

---

## 3.11 Pontos fracos conhecidos (resumo para revisar antes da banca)

| Ponto | Por que aconteceu | O que dizer / como melhoraria |
|---|---|---|
| Migration desatualizada; evolução por SQL manual, nem todos os scripts versionados | Banco de produção com dados; preferência por controle manual | Gerar migration de linha de base a partir do banco atual e voltar a versionar tudo |
| Sem índice único nas associativas e na regra "mesmo medicamento/horário" | Regras implementadas só na aplicação | Índices únicos compostos; o script de limpeza existe porque houve duplicatas |
| CPF único global × verificação por instituição | Índice criado antes do multi-tenant | Índice único composto `(id_instituicao, cpf)` |
| `LoginAccount.UserId` como chave alternativa + "MAX+1" | Herança do modelo antigo | Apontar FKs para a PK e deixar o banco gerar o id |
| `DateTime.Now` em alguns campos (mitigado por `TZ=America/Sao_Paulo` no container; risco fora dele) | Padronização parcial com `NowSaoPaulo` | Usar `NowSaoPaulo` (ou UTC) em todos os campos |
| Cadastro do acolhido sem transação única | Vários `SaveChanges` sequenciais | Envolver em `ExecuteInTransaction` |
| Auditoria não atômica com os dados | Decisão para não bloquear a operação | Aceitável; alternativa seria gravar log na mesma transação |
| Status como texto livre | Flexibilidade | `enum` + `CHECK` ou tabela de domínio |
| Classes legadas (`CareService`, `MedicinePatientIllness*`, configuração não aplicada, pacote SqlServer) | Restos de versões anteriores | Remover |
| Testes em banco InMemory | Velocidade e simplicidade | O InMemory **não aplica FKs nem índices únicos**; testes de integração com MySQL (ex.: Testcontainers) cobririam isso |

---

## 3.12 Perguntas prováveis da banca (com respostas-modelo)

**1. Explique o modelo entidade-relacionamento do sistema.**
"O centro é o **acolhido**, que pertence a uma **instituição**. Ele tem **responsáveis** (1:N) e **condições clínicas** (N:N, pela tabela `acolhido_condicaoclinica`). Cada condição do acolhido pode ser tratada com vários **medicamentos programados** (`medicamento_acolhido_condicaoclinica`), que guardam dose, frequência, horário e vigência. Cada medicamento programado gera várias **administrações**, que são as doses registradas com horário previsto, horário real, status e funcionário. Em volta disso há a equipe (funcionários, departamentos e o vínculo acolhido-funcionário), a agenda (agendamentos e pagamentos), o acesso (contas, permissões e log de auditoria) e o bloco do SaaS (instituições, planos, assinaturas e pagamentos de assinatura)."

**2. Por que MySQL e um banco relacional?**
"Porque o domínio é fortemente relacional e a integridade é crítica: uma dose não pode apontar para uma prescrição inexistente. O relacional dá chaves estrangeiras, transações ACID e SQL para relatórios. Escolhi MySQL por ser gratuito, maduro, ter hospedagem gerenciada (Aiven, com SSL e backup) e provedor EF Core estável (Pomelo)."

**3. O que é o Entity Framework e o que é o Pomelo?**
"O EF Core é o ORM do .NET: mapeia classes C# para tabelas e traduz consultas LINQ para SQL. O Pomelo é o provedor que ensina o EF a falar o dialeto do MySQL. O mapeamento está na Fluent API, no `OnModelCreating`."

**4. Por que essa tabela associativa `acolhido_condicaoclinica`?**
"Porque a relação entre acolhido e condição clínica é muitos-para-muitos: um acolhido tem várias condições e a mesma condição aparece em vários acolhidos. O relacional resolve N:N com uma terceira tabela. Além disso, o vínculo tem atributos próprios, a data do diagnóstico e as observações, que dependem do par e não de um lado só."

**5. Por que o medicamento programado se liga à condição do acolhido e não direto ao acolhido?**
"Por rastreabilidade clínica: todo remédio fica justificado por uma condição ('toma losartana por causa da hipertensão'). Se a condição for removida, sabemos quais prescrições dependem dela. O acolhido continua acessível pela cadeia."

**6. O banco está normalizado? Até que forma normal?**
"Sim, até a **3ª Forma Normal** nas tabelas principais. 1FN: valores atômicos e sem grupos repetidos, por exemplo os responsáveis ficam numa tabela própria. 2FN: todas as PKs são simples, então não há dependência parcial. 3FN: não há dependência transitiva; o nome do medicamento fica em `medicamentos`, a idade não é guardada (deriva da data de nascimento). A exceção consciente é o `id_acolhido` em `administracoes_medicamento`, uma desnormalização para simplificar consultas e o filtro de instituição, validada na aplicação."

**7. Como você garante que uma instituição não veja os dados da outra?**
"Com **filtros globais do EF Core (`HasQueryFilter`)** no `DbContext`. A instituição vem da claim `institutionId` do JWT, lida pelo `CurrentUserServiceContext`. Toda consulta a acolhidos, funcionários, medicamentos etc. recebe automaticamente `WHERE id_instituicao = @instituicao`; as tabelas filhas são filtradas pela navegação até o acolhido. Se o token não tiver instituição e não for do admin da plataforma, o filtro usa -1 e não retorna nada (*fail-closed*). Na escrita, a aplicação carimba a instituição do token e valida as referências. Há testes automatizados de isolamento."

**8. E o administrador da plataforma, como ele vê tudo?**
"Para ele a instituição corrente é `null`, e o filtro `CurrentInstitutionId == null || ...` deixa passar tudo. Nas consultas do painel e da manutenção uso `IgnoreQueryFilters()`, mas só em endpoints com a policy `SaasAdmin`, que exige papel de Administrador e token sem instituição."

**9. Por que banco compartilhado e não um banco por instituição?**
"Custo e simplicidade: um banco só, nova instituição é uma linha na tabela, uma alteração de esquema vale para todos e o painel global é uma consulta só. O risco é o isolamento depender do código; por isso o filtro é global e automático, tem *fail-closed*, o `IgnoreQueryFilters` é restrito e há testes. Com clientes grandes ou exigências legais de separação física, migraria para banco por cliente."

**10. O que acontece se eu tentar excluir um medicamento que está em uso?**
"A aplicação verifica antes, com `IsInUse`, se há prescrição usando o medicamento e responde: 'Não é possível excluir o medicamento: ele está programado para um ou mais acolhidos.' Mesmo que essa verificação falhasse, a FK com `Restrict` faria o MySQL recusar a exclusão. O histórico de doses nunca é perdido."

**11. Por que Restrict e não Cascade?**
"Porque são dados de saúde. Com Cascade, apagar um medicamento ou acolhido por engano apagaria em cadeia prescrições e todo o histórico de doses, sem aviso. Com Restrict, a exclusão é sempre consciente: a aplicação decide o que apagar e, quando apaga o acolhido, remove os dependentes explicitamente numa transação, e tudo fica registrado na auditoria."

**12. O que é uma migration? Como o esquema evoluiu?**
"Migration é uma classe gerada pelo EF que descreve como alterar o esquema de uma versão para a próxima (`Up`/`Down`), aplicada com `dotnet ef database update`. Usei uma migration para criar o esquema inicial no MySQL. Depois, como o banco já tinha dados, passei a evoluí-lo com scripts SQL revisados, com backup, prévia e transação, como o de índices e o de colunas de redefinição de senha. Reconheço que a migration ficou desatualizada; o próximo passo seria gerar uma migration de linha de base do banco atual."

**13. Para que servem os índices que você criou?**
"Os índices nas colunas de data de `administracoes_medicamento`, `log_acesso` e `agendamentos` aceleram os lembretes, o relatório do dia, a auditoria e a agenda, que filtram por data. Sem índice o MySQL lê a tabela inteira. Escrevi as consultas com intervalo (`>= hoje AND < amanhã`) em vez de comparar `.Date`, porque aplicar uma função na coluna impede o uso do índice."

**14. Como funciona a auditoria?**
"Sobrescrevi o `SaveChanges` do `DbContext`. Antes de salvar, ele percorre o ChangeTracker e anota o que foi criado, alterado ou excluído, com valor antigo e novo de cada campo. Depois de salvar os dados, grava em `log_acesso` quem fez, o quê, quando e de qual IP. Campos sensíveis como senha e token aparecem só como '(alterado)'. Se o log falhar, a operação do usuário não é desfeita. Como `ExecuteDelete` não passa pelo SaveChanges, a limpeza em massa grava o log manualmente."

**15. Por que o `id_usuario` em `contas_login` é uma chave alternativa? Que problema isso causou?**
"As tabelas de log, agendamentos, pagamentos e permissões referenciam `id_usuario`, que também é a claim do token. Isso veio do modelo anterior. O efeito colateral é que o EF não permite mudar o valor de uma chave alternativa depois de gravada; a conta era criada com 0 e não podia ser corrigida. Resolvi gravando Id e UserId com o mesmo valor já na inserção e criei um script SQL para corrigir as contas antigas. O ideal seria apontar as FKs para a PK."

**16. Como você trata o fuso horário?**
"O Cloud Run roda em UTC, e isso fazia os lembretes mostrarem horários errados. Criei o `DateTimeUtils.NowSaoPaulo()`, que converte o UTC para o horário de Brasília funcionando tanto em Linux quanto em Windows, e envio as datas ao front com offset -03:00 explícito. Ainda há alguns campos de cadastro usando `DateTime.Now`, o que é um ponto a padronizar."

**17. Como você evita dose duplicada?**
"Em duas camadas da aplicação: ao programar, não deixo o mesmo medicamento no mesmo horário para a mesma condição do acolhido; ao registrar a dose, não deixo duas administrações do mesmo medicamento programado para o mesmo acolhido no mesmo minuto. A mensagem é 'Já existe esse medicamento cadastrado nesse horário.' Os lembretes também somem da tela assim que a dose do dia é registrada. Como melhoria, colocaria um índice único composto no banco para garantir isso mesmo com requisições simultâneas."

**18. Como você garante a validade do CPF e do telefone?**
"O `CpfValidator` remove a máscara, exige 11 dígitos, rejeita sequências repetidas e recalcula os dois dígitos verificadores (módulo 11). O `PhoneValidator` exige 10 ou 11 dígitos, DDD válido da lista da Anatel e o padrão de fixo ou celular. Os dois são gravados só com dígitos, e o CPF tem índice único no banco."

**19. Como as listagens não ficam lentas com muitos registros?**
"Paginação no banco com `Skip/Take` (15 por página, vira `LIMIT/OFFSET`), projeção com `Select` só das colunas da tela, `AsNoTracking` nas leituras e agregações (`COUNT`, `SUM`) feitas pelo próprio MySQL no painel."

**20. O que acontece com os dados se a exclusão de um acolhido falhar no meio?**
"Nada é apagado. A exclusão roda dentro de uma transação explícita: carrego todos os dependentes, marco tudo para remoção e faço um único `SaveChanges`; se houver exceção, a transação é desfeita (*rollback*)."

**21. Por que condições clínicas são globais e medicamentos são por instituição?**
"Condição clínica é um conceito médico universal; um catálogo único evita que cada instituição escreva 'Hipertensão' de um jeito e permite comparar dados. Já os medicamentos dependem da realidade de cada instituição (o que ela tem, em qual apresentação), então cada uma tem os seus, isolados pelo filtro."

**22. Por que guardar o valor pago se o plano já tem preço?**
"Porque o valor pago é um fato histórico. Se o preço do plano mudar, o faturamento antigo precisa continuar correto. Isso não é redundância: são informações diferentes."

---

# 4. Segurança, autenticação e autorização

> **Objetivo do capítulo:** explicar, com base no código real, como o sistema identifica quem está usando (autenticação), decide o que cada pessoa pode fazer (autorização), protege os dados de uma ILPI contra as outras (isolamento multi-instituição) e registra o que foi feito (auditoria). No final há uma lista honesta de fragilidades e as perguntas prováveis da banca, com respostas-modelo.

Três ideias resumem tudo o que vem a seguir:

1. **Quem garante a segurança é o back-end.** O front (Vue) só esconde botões e telas para melhorar a experiência; qualquer pessoa pode chamar a API diretamente, sem passar pela tela.
2. **O token JWT diz quem é o usuário, e o banco confirma a cada requisição.** O token traz o id, o papel e a instituição; o back-end confere essas informações com a conta no banco antes de atender.
3. **A instituição do usuário vem do token, nunca do cliente.** O filtro global do Entity Framework usa essa instituição em todas as consultas.

---

## 4.1 Fluxo de login de ponta a ponta

### 4.1.1 Visão geral (diagrama de sequência)

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuário
    participant V as Login.vue / auth.js
    participant AX as Interceptor axios (api-service.js)
    participant C as LoginAccountController
    participant RL as RateLimiter ("login")
    participant A as AuthApp
    participant G as LoginAttemptGuard
    participant DB as MySQL (contas_login)

    U->>V: digita e-mail e senha
    V->>AX: POST /api/LoginAccount/Login {email, password}
    AX->>C: requisição HTTPS (sem token, rota pública)
    C->>RL: máximo de 10 req/min por IP
    RL-->>C: liberado (ou HTTP 429)
    C->>A: Login(dto)
    A->>G: GetRemainingLockout(email)
    G-->>A: null (não bloqueado)
    A->>DB: GetByEmail(email)
    DB-->>A: conta (ou null)
    A->>A: BCrypt.Verify(senha, hash ou DummyHash)
    alt senha errada ou e-mail inexistente
        A->>G: RegisterFailure(email)
        A-->>V: 200 {success:false, "E-mail ou senha inválidos."}
    else senha correta
        A->>G: Reset(email)
        A->>DB: grava LastLogin
        A->>A: GenerateJwtToken (HMAC-SHA256, 60 min)
        A-->>V: 200 {success:true, data:{..., token}}
        V->>V: sessionStorage["tltkn"] = usuário + token
    end
    Note over V,AX: Nas próximas chamadas...
    V->>AX: GET /api/Patient/...
    AX->>C: Authorization: Bearer <token>
    C->>C: JwtBearer valida assinatura, emissor, audiência e validade
    C->>A: OnTokenValidated → IsSessionValid(principal)
    A->>DB: conta existe? ativa? papel e instituição iguais?
    A-->>C: true → segue para o controller / false → 401
```

### 4.1.2 Front: formulário e chamada

A tela `Login.vue` valida o formato do e-mail e chama `auth.logIn`. A chamada HTTP fica em `login-accounts-api.js`:

`frontSistemaDeCadastro/src/api/login-accounts-api.js`
```js
const login = async model => await apiService.post('/LoginAccount/Login', model)
```

Depois do login, o usuário volta para a rota que pediu (`?redirect=`) ou vai para `/patient-reminders`. Como `router.push` recebe só um caminho interno, esse parâmetro não leva o usuário para outro site.

### 4.1.3 Back-end: o endpoint é público, mas com limite de requisições

`SistemaDeCadastro/Controller/V1/LoginAccountController.cs`
```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]                          // o controller inteiro exige login...
public class LoginAccountController : ControllerBase
{
    [HttpPost("Login")]
    [AllowAnonymous]                 // ...menos o próprio login
    [EnableRateLimiting("login")]    // até 10 requisições/min por IP
    public async Task<IActionResult> Login(LoginRequestDTO login)
```

**Por quê:** o padrão do controller é "fechado" (`[Authorize]`), e só abrimos o que precisa ser público. Esquecer um atributo, assim, deixa o endpoint protegido, e não exposto.

### 4.1.4 Validação da senha: BCrypt

`SistemaDeCadastro.APP/APP/AuthApp.cs`
```csharp
private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("conta-inexistente-0");
...
LoginAccount? user = await _loginAccountRepository.GetByEmail(login.Email);

var passwordOk = BCrypt.Net.BCrypt.Verify(login.Password, user?.PasswordHash ?? DummyHash);
if (user == null || !passwordOk)
{
    _attemptGuard.RegisterFailure(login.Email);
    response.Message = InvalidCredentials;   // "E-mail ou senha inválidos."
    return response;
}
```

**Qual algoritmo:** BCrypt, pela biblioteca `BCrypt.Net-Next` 4.2.0 (`SistemaDeCadastro.APP.csproj`). O código não passa o *work factor*, então vale o padrão da biblioteca (custo 11, ou seja, 2¹¹ rodadas).

**Por que não guardar a senha em texto puro nem usar MD5/SHA simples?**
- **Texto puro:** quem tivesse acesso ao banco (um backup vazado, por exemplo) veria todas as senhas. E as pessoas repetem senhas em outros serviços.
- **MD5/SHA-1/SHA-256 "puros":** foram feitos para ser **rápidos**. Uma GPU testa bilhões de hashes por segundo, e existem tabelas prontas (*rainbow tables*) para senhas comuns.
- **BCrypt:** foi feito para ser **lento** e tem custo ajustável. Ele também gera um **salt aleatório** para cada senha e o guarda dentro do próprio hash (`$2a$11$<salt><hash>`). Por isso, duas pessoas com a mesma senha ficam com hashes diferentes.

**Dois detalhes de segurança neste trecho:**
- **`DummyHash`:** se o e-mail não existe, o código compara mesmo assim com um hash falso. A resposta demora o mesmo tempo de uma senha errada e não revela, pelo tempo de resposta, quais e-mails têm conta (proteção contra *timing attack* de enumeração).
- **Mensagem genérica:** o erro é sempre "E-mail ou senha inválidos.". A mensagem "Usuário inativo." só aparece para quem **acertou** a senha.

Além disso, as contas são criadas com `BCrypt.HashPassword(entity.Password)` em `LoginAccountApp.Create`, e o DTO de saída (`ToDTO`) **nunca devolve o `PasswordHash`**.

A política mínima de senha fica em `SistemaDeCadastro.Domain/Validators/PasswordValidator.cs`: pelo menos 8 caracteres, com ao menos uma letra e um número.

### 4.1.5 Geração do JWT

`SistemaDeCadastro.APP/APP/AuthApp.cs`
```csharp
var claims = new List<Claim>
{
    new Claim("UserId", user.UserId.ToString()),
    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
    new Claim(ClaimTypes.Role, user.UserType ?? string.Empty),
    new Claim("institutionId", user.InstitutionId.ToString()),
};
var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
var token = new JwtSecurityToken(issuer, audience, claims,
    expires: DateTime.UtcNow.AddMinutes(expiresIn),   // "Jwt:ExpiresInMinutes" = 60
    signingCredentials: creds);
```

- **Claims:** `UserId`, e-mail, papel (`Role` = `UserType`) e `institutionId`. Para o administrador da plataforma a instituição é nula, e a claim fica com valor vazio.
- **Assinatura:** HMAC-SHA256 com chave simétrica (`Jwt:Key`). A mesma chave assina e valida.
- **Validade:** 60 minutos (`Jwt:ExpiresInMinutes`).
- **Emissor/audiência:** `Jwt:Issuer` e `Jwt:Audience`, lidos da configuração.

**O que é o JWT, em uma frase:** um texto em três partes (`cabeçalho.conteúdo.assinatura`) codificadas em Base64URL. O conteúdo **não é criptografado**, qualquer pessoa consegue lê-lo. Mas ninguém consegue **alterá-lo** sem a chave, porque a assinatura deixaria de bater. Por isso nunca colocamos senha nem dado de saúde no token.

### 4.1.6 Onde o front guarda o token

`frontSistemaDeCadastro/src/auth.js`
```js
const keySession = "tltkn";
...
saveUserStorage(user) {
  sessionStorage.setItem(keySession, JSON.stringify(user));
},
```

O token fica no **`sessionStorage`**, na chave `tltkn`, junto com nome, e-mail, tipo de usuário e instituição.

Implicações:
- **Vantagem em relação ao `localStorage`:** o `sessionStorage` vale só para a aba e é apagado quando ela fecha. Em um computador compartilhado da ILPI, fechar a aba já encerra a sessão.
- **Desvantagem (comum aos dois):** qualquer JavaScript que rode na página consegue ler o token. Se houvesse uma falha de XSS, o token poderia ser roubado. A alternativa mais robusta seria um **cookie `HttpOnly; Secure; SameSite`**, que o JavaScript não lê, mas que exigiria proteção contra CSRF. A mitigação adotada no projeto é a **CSP** com `script-src 'self'` (seção 4.7) somada ao escape automático do Vue.
- **Vantagem colateral do header Bearer:** como o token não vai em cookie, o navegador não o envia sozinho para outros sites. Isso elimina, na prática, o risco de CSRF.

### 4.1.7 Interceptor do axios: anexando o `Bearer`

`frontSistemaDeCadastro/src/api/api-service.js`
```js
axios.interceptors.request.use(async (config) => {
  if (config.url?.includes('viacep')) return config;   // API externa não recebe o token
  const storedData = sessionStorage.getItem("tltkn");
  if (storedData) {
    const user = JSON.parse(storedData);
    if (user?.token) config.headers.Authorization = `Bearer ${user.token}`;
  }
  return config;
});
```

O interceptor de **resposta** cuida do 401: apaga a sessão, mostra "Sua sessão expirou..." e redireciona para o login, guardando a rota atual. Note que o token **não é enviado ao ViaCEP**, para não vazar a credencial a terceiros.

> Observação: `src/plugins/axios.js` é uma instância separada, herdada do template, **sem** esses interceptors. O próprio comentário do arquivo avisa que as chamadas do sistema usam o `apiService`.

### 4.1.8 Back-end validando o JWT

`SistemaDeCadastro/Program.cs`
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidateAudience = true,
            ValidateIssuerSigningKey = true, ValidateLifetime = true,
            ValidIssuer = jwtIssuer, ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var authApp = context.HttpContext.RequestServices.GetRequiredService<IAuthApp>();
                if (context.Principal == null || !await authApp.IsSessionValid(context.Principal))
                    context.Fail("Sessão inválida: a conta foi removida, desativada ou alterada.");
            },
            ...
```

- **Quatro validações:** emissor, audiência, assinatura e validade.
- **`ClockSkew = TimeSpan.Zero`:** o padrão do .NET aceita o token até 5 minutos depois de expirado. Aqui ele expira no minuto exato.
- **Sem chave, a API não sobe.** O `Program.cs` lança exceção se `Jwt:Key`, `Issuer` ou `Audience` estiverem vazios. É o comportamento *fail-fast*.
- **`RequireHttpsMetadata = false`:** essa opção só vale quando a API busca as chaves num servidor de identidade (`Authority`), o que não acontece aqui, porque a chave é local. Não desliga a validação do token.
- **Revalidação no banco (`IsSessionValid`):** a cada requisição autenticada, o back-end confere se a conta ainda existe, se está ativa e se o papel e a instituição do token são os mesmos do banco.

`SistemaDeCadastro.APP/APP/AuthApp.cs`
```csharp
var account = await _loginAccountRepository.GetByUserId(userId);
if (account == null || !account.Active) return false;
if (!string.Equals(account.UserType ?? string.Empty, role, StringComparison.Ordinal)) return false;
return account.InstitutionId == tokenInstitutionId;
```

**Por quê:** um JWT puro não pode ser "cancelado" antes de expirar. Com essa checagem, se o administrador desativa uma cuidadora ou rebaixa um papel, o token antigo para de funcionar **na hora**. O custo é uma consulta extra ao banco por requisição, uma troca consciente de desempenho por segurança. Os testes `Session_IsRevoked_WhenAccountDeactivatedDeletedOrChanged` e `Session_IsValid_WhileAccountUnchanged` (`LoginSecurityTests.cs`) cobrem esse comportamento.

A ordem dos middlewares também importa: `UseHttpsRedirection → UseRouting → UseCors → UseAuthentication → UseAuthorization → UseRateLimiter → MapControllers`.

---

## 4.2 Autorização: papéis, policies e permissões

### 4.2.1 Papéis (tipos de usuário)

O papel fica em `LoginAccount.UserType` e vai para a claim `Role`. Na tela de criação de contas (`AdminAccounts/Create.vue`) as opções são **`Administrador`** e **`Colaborador`**. Combinando o papel com a instituição, existem três perfis efetivos:

| Perfil | Papel | `InstitutionId` | O que pode |
|---|---|---|---|
| Admin da plataforma (SaaS) | Administrador | **nulo** | Visão global, cadastro de instituições, planos e assinaturas, logs, manutenção |
| Admin da instituição | Administrador | preenchido | Gerencia as contas **da própria** ILPI |
| Colaborador | Colaborador (ou outro texto) | preenchido | Usa o sistema dentro da própria ILPI; só edita a própria conta (sem mudar o papel) |

O código só trata `"Administrador"` como especial. A lista de papéis administrativos pode ser configurada em `AdminBackoffice:Roles`, e o padrão é `"Administrador"`.

### 4.2.2 A policy `SaasAdmin`

`SistemaDeCadastro/Program.cs`
```csharp
options.AddPolicy("SaasAdmin", policy =>
    policy.RequireAssertion(context =>
    {
        var user = context.User;
        if (user?.Identity?.IsAuthenticated != true) return false;
        if (!adminRoles.Any(role => user.IsInRole(role))) return false;
        var institutionId = user.FindFirst("institutionId")?.Value ?? user.FindFirst("InstitutionId")?.Value;
        return string.IsNullOrWhiteSpace(institutionId);   // admin SEM instituição
    }));
```

A regra é **papel administrativo E sem instituição**. Um administrador de ILPI não passa nessa policy, e assim não vê dados de outras ILPIs.

Onde ela é usada (verificado nos controllers):
- **Controller inteiro:** `AdminOverviewController`, `MaintenanceController`, `SubscriptionPaymentController`, `UserPermissionController`.
- **Só nas ações de escrita:** `Institution` (listar todas, criar, editar, excluir), `Plan`, `Subscription`, `ClinicalCondition` (catálogo compartilhado), `AvailablePermission`, `AccessLog` (criar, editar, excluir) e o `DeleteAll` de medicamentos programados.

Nos demais controllers (`Patient`, `Employee`, `Department`, `Medicine`, `MedicationAdministration`, `Responsible`, `Appointment`, `Payment`...) vale o `[Authorize]` simples: basta estar logado, e o isolamento entre ILPIs fica a cargo do filtro por instituição (seção 4.5).

Em alguns lugares a checagem é feita **no código**, além dos atributos:

`SistemaDeCadastro/Controller/V1/InstitutionController.cs`
```csharp
internal static async Task<bool> CanAccessInstitution(ClaimsPrincipal user, long institutionId, IAuthorizationService authorizationService)
{
    var claim = user.FindFirst("institutionId")?.Value ?? user.FindFirst("InstitutionId")?.Value;
    if (long.TryParse(claim, out var ownInstitutionId))
        return ownInstitutionId == institutionId;      // só a própria instituição
    return (await authorizationService.AuthorizeAsync(user, "SaasAdmin")).Succeeded;
}
```

O mesmo método é usado em `SubscriptionController.GetActiveByInstitutionId`. As regras de contas de acesso (`CanManage`, `CanView`) ficam em `LoginAccountApp`. Por exemplo, um admin de instituição sempre cria contas **na própria instituição**, porque o `institutionId` vem do token e não do formulário:

`SistemaDeCadastro.APP/APP/LoginAccountApp.cs`
```csharp
long? institutionId = IsPlatformAdmin
    ? (entity.InstitutionId is > 0 ? entity.InstitutionId : null)
    : _currentUser.InstitutionId;
```

### 4.2.3 Tabelas de permissões (`AvailablePermission` / `UserPermission`): existem, mas não são aplicadas

O modelo tem as tabelas `AvailablePermission` (nome, descrição, módulo, ativo) e `UserPermission` (usuário, permissão, data da concessão), com CRUD restrito à policy `SaasAdmin`.

**Mas nenhum controller, policy ou App consulta essas tabelas para liberar ou negar uma ação.** Uma busca por `Permission` nas Apps só encontra os próprios CRUDs. Na prática, a autorização é feita por **papel + instituição**, e essas tabelas são uma base preparada para uma evolução futura (permissões finas por módulo). Diga isso com tranquilidade se a banca perguntar: o mais grave seria afirmar que elas protegem algo.

### 4.2.4 Guards de rota no front e por que eles NÃO são segurança

`frontSistemaDeCadastro/src/router/index.js`
```js
router.beforeEach(to => {
  const isLoggedIn = auth.loggedIn()
  if (to.meta?.requiresAuth && !isLoggedIn)
    return { name: 'login', query: { redirect: to.fullPath } }
  if (to.meta?.superAdmin) {
    const user = auth.getUserStorage()
    const isPlatformAdmin = !!user && (user.institutionId === null || user.institutionId === undefined)
    if (!isPlatformAdmin) return { name: 'home' }
  }
  ...
```

O menu lateral (`vertical-nav/index.vue`) também esconde a seção "Administração", e `ClinicalConditions/index.vue` só mostra os botões de edição quando `canManage` (Administrador sem instituição).

**Por que isso não é segurança:**
- Tudo isso roda no navegador do usuário. Ele pode editar o `sessionStorage` (trocar `institutionId` para `null`), abrir o DevTools ou chamar a API com `curl` ou Postman.
- O `loggedIn()` só verifica se **existe** um token, não se ele é válido.
- O guard de `superAdmin` olha **só** a instituição, não o papel.

Tudo bem, porque nada disso decide acesso a dados. Quem decide é o back-end: a assinatura do JWT impede forjar claims, o `IsSessionValid` confere o banco e a policy `SaasAdmin` exige o papel. O front só faz **UX**, evitando mostrar telas que dariam erro 403.

---

## 4.3 Proteção contra força bruta

Há duas camadas, que se complementam.

### 4.3.1 Por e-mail: `LoginAttemptGuard`

`SistemaDeCadastro.APP/APP/LoginAttemptGuard.cs`
```csharp
public const int MaxFailedAttempts = 5;
public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

public void RegisterFailure(string email)
{
    var key = Key(email);                         // "login-attempts:" + e-mail minúsculo
    var attempts = _cache.GetOrCreate(key, _ => new Attempts())!;
    lock (attempts)
    {
        attempts.Failures++;
        if (attempts.Failures >= MaxFailedAttempts)
        {
            attempts.LockedUntil = DateTimeOffset.UtcNow.Add(LockoutDuration);
            attempts.Failures = 0;
        }
    }
    _cache.Set(key, attempts, LockoutDuration);
}
```

Como funciona:
- **Contagem:** cada senha errada soma 1 ao contador do e-mail, normalizado para minúsculas e sem espaços.
- **Bloqueio:** na 5ª falha, o e-mail fica bloqueado por 15 minutos, **mesmo que a senha seguinte esteja certa** (teste `Login_BlocksEmail_AfterFiveWrongPasswords_EvenWithRightPassword`).
- **Contas inexistentes:** também são contadas, para o bloqueio não revelar quais contas existem (`Login_UnknownEmail_SameMessage_AndAlsoGetsBlocked`).
- **Reset:** um login correto zera o contador, e a redefinição de senha também libera o bloqueio.
- **Armazenamento:** em memória (`IMemoryCache`), com o guard registrado como `AddSingleton`.

**Limitação conhecida (está no comentário da classe):** o estado fica na memória de **cada instância** do Cloud Run e se perde quando ela reinicia. Com várias instâncias, cada uma conta separado. A solução seria um cache distribuído (Redis) ou uma tabela no banco. Há também um efeito colateral: alguém pode **bloquear de propósito** o e-mail de outra pessoa errando a senha 5 vezes. É uma negação de serviço temporária, a troca clássica de qualquer bloqueio por conta.

### 4.3.2 Por IP: Rate Limiter nativo do ASP.NET Core

`SistemaDeCadastro/Program.cs`
```csharp
options.AddPolicy("login", httpContext =>
{
    var forwarded = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
    var ip = !string.IsNullOrWhiteSpace(forwarded) ? forwarded.Split(',')[0].Trim()
           : httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido";
    return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
    { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 });
});
```

É uma janela fixa de **10 requisições por minuto por IP**. O excedente recebe **HTTP 429**. A mesma policy protege `Login`, `ForgotPassword` e `ResetPassword`.

**Cuidado (fragilidade):** o IP é lido do **primeiro** valor do cabeçalho `X-Forwarded-For`, e esse valor pode ser enviado pelo próprio cliente. Proxies como o do Google costumam **acrescentar** o IP real ao final da lista. Um atacante poderia, então, trocar esse cabeçalho a cada requisição e contornar o limite por IP. O bloqueio por e-mail continua valendo. O ideal seria usar `ForwardedHeadersOptions` com os proxies confiáveis, ou pegar o IP acrescentado pelo proxy.

---

## 4.4 Redefinição de senha por e-mail

### 4.4.1 O que existe no back-end

São dois endpoints públicos com rate limit: `POST /api/LoginAccount/ForgotPassword` e `POST /api/LoginAccount/ResetPassword`.

`SistemaDeCadastro.APP/APP/AuthApp.cs`
```csharp
private static readonly TimeSpan ResetTokenLifetime = TimeSpan.FromMinutes(15);
...
if (user != null && user.Active)
{
    var code = GenerateResetCode();                       // 6 dígitos
    user.PasswordResetTokenHash = HashCode(code);         // SHA-256 do código
    user.PasswordResetTokenExpiresAt = DateTime.UtcNow.Add(ResetTokenLifetime);
    await _loginAccountRepository.Update(user);
    await _emailSender.SendAsync(user.Email, "Redefinição de senha", BuildResetEmailBody(user.Name, code));
}
response.Message = ForgotPasswordNeutralMessage;          // sempre a mesma resposta
...
private static string GenerateResetCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
```

- **Geração:** `RandomNumberGenerator`, um gerador **criptográfico**, e não o `Random` comum, que é previsível.
- **Armazenamento:** só o **hash SHA-256** do código vai para as colunas `token_reset_hash` e `token_reset_expira` (script `scripts/adiciona_token_reset_senha.sql`). Quem ler o banco não vê o código. SHA-256 basta aqui porque o código vive só 15 minutos; para senhas, que vivem anos, usamos BCrypt.
- **Expiração:** 15 minutos, em UTC.
- **Resposta neutra:** a mensagem é a mesma exista o e-mail ou não, para evitar enumeração de contas.
- **Verificação:** `CryptographicOperations.FixedTimeEquals` compara em tempo constante. Em seguida, o código confere a validade e a política de senha.
- **Uso único:** depois de redefinir, hash e expiração voltam a `null`.
- **Testes:** `ForgotPassword_ThenReset_WithCorrectCode_...`, `ResetPassword_CodeIsSingleUse`, `ResetPassword_WithWrongCode_IsRejected` e `ResetPassword_WithWeakPassword_IsRejected`.

### 4.4.2 Serviço de e-mail

`SistemaDeCadastro.Infra/Services/SmtpEmailSender.cs` usa `System.Net.Mail.SmtpClient`, com `EnableSsl` (STARTTLS na porta 587; o padrão do `appsettings.json` é `smtp.gmail.com`). A senha do SMTP pode vir da variável de ambiente `SMTP_PASSWORD`.

Se o SMTP não estiver configurado (`IsConfigured` falso), o sistema **não quebra**: só registra no console que o e-mail não foi enviado. Falhas de envio também não vazam detalhes para o cliente.

### 4.4.3 O que o front faz hoje (seja honesta)

A tela `ForgotPassword.vue` **não chama** esses endpoints. Ela só valida o e-mail e mostra a mensagem "Para redefinir sua senha, entre em contato com o administrador da instituição.". As funções `resetPassword` e `changePassword` de `auth.js` são *stubs* que devolvem `{ isOk: true }`, e não existe rota de "nova senha com código". Ou seja: **o fluxo está pronto e testado no back-end, mas ainda não foi integrado à interface.** Hoje, quem redefine a senha é o administrador, pela tela de contas (`LoginAccountApp.Update`, campo "Nova senha", permitido só para quem pode gerenciar a conta).

---

## 4.5 Isolamento multi-instituição e prevenção de IDOR

### 4.5.1 A instituição vem do token

`SistemaDeCadastro/Services/CurrentUserServiceContext.cs` lê `institutionId`, `UserId` e `Role` do `HttpContext.User`, ou seja, do JWT já validado. **Nada disso vem do corpo da requisição.**

### 4.5.2 Filtro global no DbContext (*fail-closed*)

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
private const long NoInstitution = -1;

private long? CurrentInstitutionId =>
    _currentUserService == null ? NoInstitution
    : _currentUserService.IsPlatformAdmin ? null
    : _currentUserService.InstitutionId ?? NoInstitution;
...
modelBuilder.Entity<Patient>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
modelBuilder.Entity<Responsible>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.Patient.InstitutionId == CurrentInstitutionId);
```

- **Toda consulta** do EF a `Patient`, `Employee`, `Department`, `Appointment`, `Medicine` ganha automaticamente um `WHERE instituicao = X`. As entidades filhas são filtradas pela **navegação até o dono**: `Responsible`, `PatientClinicalCondition`, `PatientEmployee` e `MedicationAdministration` pelo acolhido, `MedicinePatientClinicalCondition` pela condição do acolhido, `Payment` pelo agendamento e `AccessLog` pela instituição do usuário.
- **`null`** (sem filtro) só vale para o admin da plataforma.
- **Fail-closed:** se o token não traz instituição e o usuário **não** é admin da plataforma, o filtro usa `-1`, um id que nenhuma instituição tem, e a consulta não retorna nada. Na dúvida, o sistema nega. O teste é `TokenWithoutInstitution_NotPlatformAdmin_SeesNothingAndCannotCreate`.

**Por quê:** fazer o filtro **num único lugar** evita o erro mais comum em SaaS, que é um desenvolvedor esquecer o `Where(InstitutionId == ...)` em alguma consulta nova.

O `IgnoreQueryFilters()` só aparece em operações globais protegidas por `SaasAdmin`: `AdminOverviewRepository`, `MaintenanceRepository` e o `DeleteAllGlobal` de medicamentos.

`LoginAccount` **não** tem filtro global (o motivo está explicado no comentário de `LoginAccountApp`). Lá o isolamento é feito pelo código, com `CanManage` e `CanView`. Os testes `LoginAccount_InstitutionAdmin_*` cobrem esse caso.

### 4.5.3 IDOR: ids enviados pelo cliente

**IDOR** (*Insecure Direct Object Reference*) é quando o usuário troca um id na requisição (por exemplo, `patientId=57` → `58`) e acessa ou altera um registro de outra pessoa. O filtro global já protege leituras e edições do **registro principal**. Mas, numa criação, o cliente também manda ids de **outros** registros (medicamento, funcionário, acolhido), e é preciso conferir se esses também são da instituição dele:

`SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs`
```csharp
private async Task<string?> ValidateReferences(long medicinePatientClinicalConditionId, long patientId, long? employeeId)
{
    if (!await _patientRepository.Any(p => p.Id == patientId))
        return "Acolhido não encontrado para a instituição do usuário logado.";
    if (!await _medicinePatientClinicalConditionRepository.Any(m =>
            m.Id == medicinePatientClinicalConditionId &&
            m.PatientClinicalCondition.PatientId == patientId))
        return "Medicamento programado não encontrado para este acolhido.";
    if (employeeId.HasValue && !await _employeeRepository.Any(e => e.Id == employeeId.Value))
        return "Funcionário não encontrado para a instituição do usuário logado.";
    return null;
}
```

Como os repositórios já aplicam o filtro, um id de outra ILPI simplesmente "não existe" para quem consulta. `PatientApp.ValidateMedicineReferences` faz o mesmo com medicamento e funcionário responsável ao cadastrar ou editar um acolhido. Além disso, `CreatePatient` grava `InstitutionId = _currentUserService.InstitutionId`, ou seja, a instituição vem do token, nunca do formulário.

Testes: `CreatePatient_WithMedicineOrEmployeeOfOtherInstitution_IsRejected` (`SecurityHardeningTests.cs`), `PatientEmployeeApp_CannotLinkPatientOfOtherInstitution`, `DeletePatient_OfOtherInstitution_DeletesNothing` e `ResponsibleApp_CannotReadUpdateOrDelete_OtherInstitution` (`InstitutionIsolationTests.cs`).

---

## 4.6 Auditoria (log de acesso)

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs` sobrescreve o `SaveChanges`/`SaveChangesAsync`:

```csharp
public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
{
    var pending = CollectPendingAudits(acceptAllChangesOnSuccess);   // antes: guarda valores antigos
    var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
    if (pending.Count > 0)
    {
        var logs = AddAuditLogs(pending);
        try { await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct); }
        catch (Exception ex) { DiscardAuditLogs(logs, ex); }
    }
    return result;
}
```

**O que é registrado** (tabela `log_acesso`, entidade `AccessLog`):
- **Quem:** `UserId`, tirado do token.
- **O quê:** uma ação como "Criou Acolhido #12", "Alterou Medicamento #5" ou "Excluiu ...".
- **Quando:** horário de São Paulo.
- **De onde:** IP de origem.
- **Detalhes:** campo a campo, no formato `Campo: antigo → novo`.

**Campos sensíveis:** se o nome do campo contém `password`, `senha`, `hash`, `token` ou `secret`, o log grava só "(alterado)", nunca o valor (teste `Password_Value_Is_Never_Logged`).

**Quando é registrado:** em toda criação, alteração ou exclusão feita **por usuário logado**. Por ficar centralizado no DbContext, vale para todas as telas sem que cada App precise lembrar de gravar log.

**O que NÃO é registrado (seja honesta):**
- **Leituras** (quem abriu a ficha de um acolhido), o que seria relevante para dados de saúde.
- **Tentativas de login** e logins com sucesso: sem usuário no contexto, a auditoria é pulada (`Without_Logged_User_No_Log_Is_Written`). O `LastLogin` é atualizado, mas não gera log.
- **Se a gravação do log falhar,** a alteração do usuário continua salva. Foi uma decisão de disponibilidade em vez de "tudo ou nada".

**Quem lê:** qualquer usuário autenticado lê os logs da **própria instituição** (filtro em `AccessLog`), e o admin da plataforma lê todos. Criar, editar e excluir logs manualmente exige `SaasAdmin`. Ou seja, o log **não é imutável** para o admin da plataforma.

---

## 4.7 Segurança de transporte e do navegador

### 4.7.1 HTTPS

- **No back-end:** `app.UseHttpsRedirection()` está ativo. No Cloud Run, o container escuta HTTP na porta 8080 (`Dockerfile`), e o **TLS termina no balanceador do Google**, que só expõe HTTPS.
- **No front:** a Vercel serve HTTPS, e o `vercel.json` envia `Strict-Transport-Security`.
- **No banco:** a conexão com o MySQL (Aiven) usa `SslMode=Required`, conforme o `.env.example`.

### 4.7.2 CORS

`SistemaDeCadastro/Program.cs`
```csharp
options.AddPolicy("Frontend", policyBuilder =>
    policyBuilder.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader());
```

As origens vêm de `Cors:AllowedOrigins`: o domínio da Vercel em `appsettings.json` e `localhost:5173` em `appsettings.Development.json`. Não há `AllowCredentials` (não é preciso, porque o token vai no header) nem `AllowAnyOrigin`.

**O que é CORS:** uma regra **do navegador**. Uma página de um domínio só pode ler respostas de uma API em outro domínio se a API autorizar aquela origem. Isso impede que um site malicioso aberto na máquina da cuidadora use o navegador dela para ler dados da API. **CORS não é autenticação:** `curl` e Postman ignoram CORS. Quem protege os dados continua sendo o JWT.

### 4.7.3 Cabeçalhos de segurança e CSP (`vercel.json`)

`frontSistemaDeCadastro/vercel.json` (trecho)
```json
{ "key": "Content-Security-Policy",
  "value": "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; img-src 'self' data: blob:; font-src 'self' data: https://fonts.gstatic.com; connect-src 'self' https://<api-cloud-run> https://viacep.com.br; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'" }
```

| Diretiva / cabeçalho | Significado |
|---|---|
| `default-src 'self'` | Regra padrão: só carrega recursos do próprio domínio |
| `script-src 'self'` | Só executa JS do próprio domínio. **Bloqueia scripts inline e de terceiros**, a principal defesa contra XSS |
| `style-src 'self' 'unsafe-inline' fonts.googleapis.com` | CSS do domínio, estilos inline (exigidos pelo Vuetify) e Google Fonts |
| `img-src 'self' data: blob:` | Imagens locais e geradas em memória |
| `font-src 'self' data: fonts.gstatic.com` | Fontes locais e do Google |
| `connect-src 'self' <API> viacep.com.br` | O JS só faz requisições (XHR/fetch) para a própria origem, a API e o ViaCEP. Mesmo com XSS, dificulta mandar o token para um servidor do atacante |
| `object-src 'none'` | Proíbe plugins (`<object>`, `<embed>`) |
| `base-uri 'self'` | Impede trocar a `<base>` para desviar URLs relativas |
| `form-action 'self'` | Formulários só podem ser enviados ao próprio domínio |
| `frame-ancestors 'none'` | Ninguém pode colocar o sistema dentro de um `<iframe>` (anti-*clickjacking*) |
| `X-Frame-Options: DENY` | Mesma proteção anti-iframe, para navegadores antigos |
| `X-Content-Type-Options: nosniff` | O navegador não "adivinha" o tipo do arquivo (evita executar um texto como script) |
| `Referrer-Policy: strict-origin-when-cross-origin` | Para outros sites, envia só a origem, sem caminho nem parâmetros |
| `Permissions-Policy: camera=(), microphone=(), geolocation=()` | Desliga câmera, microfone e localização |
| `Strict-Transport-Security: max-age=63072000; includeSubDomains` | O navegador passa a usar só HTTPS por 2 anos (HSTS) |

> A API (.NET) não adiciona cabeçalhos de segurança próprios. Para uma API que só devolve JSON, o impacto é pequeno.

### 4.7.4 XSS: escape automático do Vue

O Vue escapa tudo o que é exibido com `{{ }}`: um nome de acolhido como `<script>...</script>` aparece como texto e não é executado. Uma busca no front não encontrou nenhum `v-html` nem `innerHTML`, que seriam as portas de entrada típicas de XSS. Somando o escape à CSP com `script-src 'self'`, ficam duas camadas de defesa.

Ponto menor: o corpo HTML do e-mail de redefinição (`BuildResetEmailBody`) interpola o `Name` da conta sem *HTML-encode*. O nome é cadastrado por um administrador, então o risco é baixo, mas o ideal seria usar `WebUtility.HtmlEncode`.

### 4.7.5 SQL Injection: parametrização do EF Core

Todas as consultas usam LINQ (`FindBy(p => p.Id == id)`, `Where`, `Any`). O EF Core/Pomelo transforma LINQ em SQL **parametrizado**: o valor vai separado do comando e nunca é "colado" no texto do SQL.

Os únicos usos de SQL "cru" estão em `MaintenanceRepository`. O `SqlQueryRaw` usa parâmetro (`{0}`), e o `ExecuteSqlRawAsync("DELETE FROM `" + table + "`")` concatena um nome de tabela que vem de uma **lista fixa no código** (`LegacyPatientTables`), nunca do usuário. Isso fica dentro de um controller `SaasAdmin`.

### 4.7.6 Vazamento de erros e CSV injection

- **Erros:** `ApiErrors.From(ex)` grava a exceção completa no log do servidor e devolve ao cliente só uma mensagem genérica com um código de rastreio, sem nomes de tabela ou *stack trace* (teste `ApiErrors_DoesNotExposeExceptionDetails`). O Swagger só é publicado em `Development`.
- **CSV/formula injection:** não se aplica, porque o sistema não exporta CSV/Excel (nenhuma ocorrência no código).

---

## 4.8 Segredos e configuração

Como cada segredo chega à aplicação:

| Segredo | Como chega |
|---|---|
| Senha do banco | `ConnectionStrings__DefaultConnection` (sem senha) + **variável `DB_PASSWORD`**. Sem ela a API não sobe (`Program.cs`) |
| Senha do SMTP | Variável `SMTP_PASSWORD` |
| Chave JWT | `Jwt:Key` no `appsettings.json`, que pode ser substituída pela variável `Jwt__Key` |
| Origens do CORS | `Cors:AllowedOrigins` / `Cors__AllowedOrigins__0` |

Em ambiente local, o `docker-compose.yml` lê um `.env`, ignorado pelo Git. O `.env.example` traz só *placeholders*. O container roda como usuário sem privilégio (`USER app` no `Dockerfile`).

**Pontos de atenção (verificados, sem copiar valores):**
- **Chave JWT versionada:** há uma chave JWT **padrão** versionada em `SistemaDeCadastro/appsettings.json` (e a mesma em `appsettings.sanitized.json`). Ela é uma frase de exemplo do tipo "troque este segredo", não uma chave aleatória, mas o `.env.example` diz que, **sem `Jwt__Key`, vale a chave do `appsettings.json`**. Se a variável não estiver configurada no Cloud Run, a produção assina tokens com uma chave que qualquer pessoa lê no repositório e pode **forjar tokens de qualquer usuário**. Verifique que `Jwt__Key` está definida (com 32+ caracteres aleatórios) e, de preferência, faça a API recusar subir com a chave padrão.
- **Senhas de banco no histórico:** versões antigas do `appsettings` no histórico do Git têm senhas de banco embutidas na connection string. Recomenda-se **rotacionar essas senhas** e, se o repositório for público, limpar o histórico.
- **Dados do servidor no "sanitized":** o `appsettings.sanitized.json`, apesar do nome, ainda traz o host e o usuário do banco na nuvem. Não é senha, mas é informação de infraestrutura.

---

## 4.9 LGPD e dados de saúde de pessoas idosas

**Por que importa:** a LGPD (Lei 13.709/2018) classifica dado de saúde como **dado pessoal sensível** (art. 5º, II), com regras mais rígidas (art. 11). O sistema guarda exatamente isso, sobre pessoas idosas e muitas vezes vulneráveis: nome, CPF, data de nascimento, tipo sanguíneo, condições clínicas, medicamentos, administração de doses e responsáveis.

**O que o sistema já faz e ajuda na conformidade:**
- **Segregação por instituição:** o filtro global (4.5) garante que cada ILPI, que é a controladora dos dados, só vê os próprios.
- **Controle de acesso:** login individual, senha com BCrypt e sessão revogada quando a conta é desativada.
- **Rastreabilidade:** auditoria de criação, alteração e exclusão, com usuário, data, IP e campos alterados, sem gravar senhas.
- **Criptografia em trânsito:** HTTPS, HSTS e TLS até o banco.
- **Minimização no token:** o JWT não carrega dado de saúde.
- **Erros sem vazar detalhes internos.**

**O que ainda não existe e seria necessário para uma operação real:**
- **Base legal e documentos:** termos de uso, política de privacidade e contrato operador/controlador entre o SaaS e cada ILPI. Não há nada disso no sistema.
- **Direitos do titular** (acesso, correção, portabilidade, eliminação): não há função de exportar os dados de um acolhido nem de anonimizá-lo.
- **Política de retenção e descarte:** quanto tempo guardar prontuário e logs. Não há.
- **Log de leitura:** quem **visualizou** os dados de saúde não é registrado.
- **Criptografia em repouso no nível da aplicação** (por exemplo, do CPF): não há. Depende da criptografia do provedor do banco.
- **Permissões finas por necessidade de saber:** hoje qualquer colaborador da ILPI vê todos os acolhidos dela, e as tabelas de permissão não são aplicadas (4.2.3).
- **Dados de saúde nos logs:** os detalhes da auditoria guardam valores antigos e novos, inclusive observações clínicas, e qualquer usuário da instituição pode lê-los. A retenção e o acesso a esses logs também precisariam de regras.
- **Papéis formais:** um encarregado (DPO) e um plano de resposta a incidentes (art. 48).

Na banca, uma boa frase: *"O sistema implementa as salvaguardas técnicas básicas que a LGPD exige (art. 46): controle de acesso, segregação, rastreabilidade e criptografia em trânsito. A conformidade completa depende também de processos e documentos, que ficam como trabalho futuro."*

---

## 4.10 Fragilidades conhecidas (verificadas no código)

Reconhecer limitações mostra maturidade. Todas abaixo foram conferidas no código:

1. **Token no `sessionStorage`:** pode ser lido por JavaScript em caso de XSS. Mitigado pela CSP e pelo escape do Vue. O ideal seria um cookie `HttpOnly`.
2. **Logout só no cliente:** `auth.logOut()` apaga o `sessionStorage`, mas o token continua válido no servidor até expirar (até 60 min), a menos que a conta seja alterada ou desativada. Não há lista de revogação nem *refresh token*.
3. **Chave JWT padrão versionada** em `appsettings.json` (vale se `Jwt__Key` não estiver definida) e senhas de banco no histórico do Git: garantir `Jwt__Key` no Cloud Run e trocar a senha do banco.
4. **Rate limit por IP contornável** pelo cabeçalho `X-Forwarded-For`, porque o código pega o primeiro valor da lista, que o cliente controla.
5. **Bloqueio de login só em memória:** cada instância do Cloud Run conta separado, e o estado zera quando ela reinicia. O bloqueio também pode ser usado para travar a conta de outra pessoa por 15 minutos.
6. **Código de redefinição sem limite próprio de tentativas:** são 6 dígitos (1 milhão de combinações), protegidos só pelo rate limit por IP, que é contornável (item 4). O ideal seria invalidar o código depois de N erros.
7. **Redefinição de senha não integrada ao front:** a tela só orienta procurar o administrador.
8. **Tabelas `AvailablePermission`/`UserPermission` não aplicadas:** a autorização é só por papel e instituição.
9. **`UserType` não é validado no back-end** contra uma lista fixa (o front oferece só "Administrador" e "Colaborador"). Qualquer texto diferente de "Administrador" vira, na prática, um colaborador.
10. **Endpoints sem `[Authorize]`:** só o `BloodTypeController` (catálogo público de tipos sanguíneos, só leitura) e os três endpoints de login e senha, que são públicos de propósito.
11. **Logs de auditoria editáveis e excluíveis pelo admin da plataforma**, e sem registro de leituras ou de logins.
12. **Mensagens de erro de autenticação no console do servidor** (`OnAuthenticationFailed`/`OnChallenge` usam `Console.WriteLine`). Não incluem o token, mas o ideal seria o `ILogger`. No front, não foram encontrados `console.log` com dados da sessão, só `console.error` em blocos `catch`.
13. **Código morto com bug:** `CurrentUserServiceApp.UserId` retorna a si mesmo (recursão infinita), mas a classe não está registrada na injeção de dependência, então não roda. O serviço usado é o `CurrentUserServiceContext`.
14. **Guard de rota `superAdmin` no front olha só a instituição,** não o papel. Não é falha de segurança (o back-end barra), mas pode mostrar uma tela que depois dá 403.

---

## 4.11 Perguntas prováveis da banca (com respostas-modelo)

**1. O que é JWT e por que vocês usaram?**
JWT (JSON Web Token) é um token assinado com três partes: cabeçalho, conteúdo (as *claims*) e assinatura. O servidor gera o token no login, assinado com HMAC-SHA256 e uma chave secreta, e o cliente o envia em cada requisição no cabeçalho `Authorization: Bearer`. Usamos JWT porque a API é *stateless* (roda no Cloud Run, com várias instâncias possíveis) e não precisamos guardar sessão em memória. A assinatura garante que ninguém altera o papel ou a instituição do token. Como um JWT puro não pode ser revogado, acrescentamos o `IsSessionValid`, que confere a conta no banco a cada requisição.

**2. Como a senha é armazenada?**
Como hash BCrypt (biblioteca BCrypt.Net-Next), nunca em texto. O BCrypt gera um salt aleatório por senha e é propositalmente lento, o que inviabiliza ataques de dicionário em massa caso o banco vaze. A API nunca devolve o hash: o DTO de saída não tem esse campo.

**3. Por que não MD5 ou SHA-256?**
Porque são rápidos demais: uma GPU calcula bilhões por segundo, e sem salt existem tabelas prontas. O BCrypt tem custo ajustável e salt embutido. Usamos SHA-256 só para o código de redefinição, que vale 15 minutos, porque ali a velocidade não é problema e o código nem é a senha.

**4. O que tem dentro do token? Dá para ler?**
Dá para ler, porque o conteúdo é só Base64URL, sem criptografia. Ele traz `UserId`, e-mail, papel e `institutionId`, e expira em 60 minutos. Por isso não colocamos nenhum dado sensível nele. O que não dá é para **alterar**: a assinatura deixaria de bater e a API responderia 401.

**5. O que impede um usuário de acessar dados de outra instituição?**
Três camadas. (1) A instituição vem da claim do JWT assinado, e o cliente não consegue trocá-la. (2) O `IsSessionValid` confere se essa instituição ainda é a da conta no banco. (3) O `HasQueryFilter` do EF Core acrescenta `WHERE instituicao = X` em toda consulta a acolhidos, funcionários, medicamentos etc., e as entidades filhas são filtradas pelo acolhido dono. Se o token não tem instituição e o usuário não é admin da plataforma, o filtro usa -1 e nada é retornado (*fail-closed*). Isso está coberto pelos testes de `InstitutionIsolationTests`.

**6. E se eu mandar na requisição o id de um medicamento de outra ILPI?**
Isso é um ataque IDOR. Nas criações que recebem ids de outros registros, o back-end valida cada um (`ValidateReferences` em `MedicationAdministrationApp`, `ValidateMedicineReferences` em `PatientApp`). Como os repositórios já aplicam o filtro, um id de outra instituição "não existe" para o usuário, e a operação é recusada. O teste `CreatePatient_WithMedicineOrEmployeeOfOtherInstitution_IsRejected` comprova isso.

**7. Qual a diferença entre autenticação e autorização no seu sistema?**
Autenticação é provar quem você é: e-mail e senha no login, depois o JWT validado pelo `AddJwtBearer`. Autorização é decidir o que você pode fazer: `[Authorize]` exige estar logado, `[Authorize(Policy = "SaasAdmin")]` exige ser administrador sem instituição, e as regras do código (`CanManage`/`CanView` em `LoginAccountApp`, `CanAccessInstitution`) decidem casos específicos.

**8. Se o front esconde o menu de administração, isso não basta?**
Não. O front roda no navegador do usuário, que pode editar o `sessionStorage` ou chamar a API direto pelo Postman. Os guards de rota e o `canManage` são só experiência de uso. A segurança real está no back-end: o token assinado, a policy `SaasAdmin` e o filtro por instituição.

**9. Como vocês se protegem contra força bruta no login?**
Com duas camadas. O `LoginAttemptGuard` bloqueia o e-mail por 15 minutos depois de 5 senhas erradas, inclusive para e-mails inexistentes, para não revelar quais contas existem. O Rate Limiter do ASP.NET Core limita a 10 requisições por minuto por IP, com resposta HTTP 429. Além disso, a mensagem de erro é sempre genérica e o tempo de resposta é igualado com um hash falso. Como limitação, o bloqueio fica em memória por instância, e o IP é lido de um cabeçalho que pode ser forjado.

**10. O que é CORS e como está configurado?**
É um mecanismo do navegador que impede uma página de um domínio de ler respostas de uma API de outro domínio sem autorização. A API libera só as origens de `Cors:AllowedOrigins`: o domínio da Vercel em produção e `localhost:5173` em desenvolvimento. CORS não substitui autenticação, porque ferramentas fora do navegador o ignoram. Quem protege os dados continua sendo o JWT.

**11. Como vocês evitam SQL injection?**
Todo acesso ao banco é feito pelo Entity Framework Core com LINQ, que gera SQL parametrizado: o valor digitado nunca vira parte do comando. Os dois únicos trechos de SQL manual estão na manutenção global (restrita ao `SaasAdmin`). Um usa parâmetro `{0}`, e o outro concatena um nome de tabela tirado de uma lista fixa no código, nunca do usuário.

**12. E XSS?**
O Vue escapa automaticamente todo conteúdo exibido com `{{ }}`, e o projeto não usa `v-html`. Além disso, a CSP do `vercel.json` tem `script-src 'self'`, que bloqueia scripts inline e de outros domínios, e `connect-src` restrito, que dificulta enviar dados para servidores de terceiros. São duas camadas.

**13. Por que guardar o token no `sessionStorage`? Não é inseguro?**
É uma escolha com prós e contras. Em relação ao `localStorage`, é melhor, porque some ao fechar a aba (bom para computadores compartilhados nas ILPIs). Como vai no cabeçalho `Authorization`, o token não é enviado automaticamente pelo navegador, o que elimina o CSRF. O ponto fraco é que um XSS conseguiria lê-lo, o que mitigamos com a CSP. A evolução seria usar cookie `HttpOnly` com proteção anti-CSRF.

**14. Como funciona a recuperação de senha?**
No back-end, `ForgotPassword` gera um código de 6 dígitos com `RandomNumberGenerator`, guarda só o hash SHA-256 e a expiração de 15 minutos, e envia o código por SMTP. A resposta é sempre neutra. `ResetPassword` compara o hash em tempo constante, confere a validade e a política de senha, troca a senha (com BCrypt) e invalida o código, que é de uso único. Com honestidade: a tela do front ainda não usa esses endpoints e hoje orienta procurar o administrador. A integração é o próximo passo.

**15. O que acontece se um funcionário for desligado e ainda tiver o token?**
O administrador desativa ou exclui a conta. Na requisição seguinte, o evento `OnTokenValidated` chama o `IsSessionValid`, que vê a conta inativa e falha a autenticação. A API responde 401, e o front apaga a sessão e volta ao login. O mesmo vale se o papel ou a instituição forem alterados. O teste é `Session_IsRevoked_WhenAccountDeactivatedDeletedOrChanged`.

**16. E se o usuário clicar em "Sair"? O token morre?**
No navegador, sim: a sessão é apagada. No servidor, não. Se alguém tiver copiado o token antes, ele funciona até expirar (no máximo 60 minutos), porque não temos lista de revogação. É uma limitação conhecida. A melhoria seria um token de vida mais curta com *refresh token*, ou uma lista de tokens revogados.

**17. Onde ficam os segredos (senha do banco, chave JWT)?**
A senha do banco e a do SMTP vêm de variáveis de ambiente (`DB_PASSWORD`, `SMTP_PASSWORD`), e a API não sobe sem a senha do banco. Localmente, o `.env` fica fora do Git. A chave JWT pode vir da variável `Jwt__Key`, mas reconheço que há uma chave versionada no `appsettings.json`. O correto é rotacioná-la e mantê-la só no ambiente (por exemplo, no Secret Manager do Google Cloud).

**18. O sistema registra o que cada usuário faz?**
Sim, para alterações. O `SaveChanges` do DbContext foi sobrescrito e toda criação, alteração ou exclusão gera um registro em `log_acesso` com usuário, data, IP e campos alterados (antes → depois). Campos de senha, hash ou token aparecem só como "(alterado)". Leituras e tentativas de login não são registradas, o que seria uma melhoria importante para dados de saúde.

**19. E a LGPD?**
Dado de saúde é dado pessoal sensível (art. 5º, II e art. 11). Tecnicamente, o sistema aplica as medidas do art. 46: controle de acesso individual, senha com hash forte, isolamento entre instituições, auditoria de alterações, HTTPS e TLS até o banco, e erros sem detalhes internos. Faltam processos e funcionalidades: termos e política de privacidade, contrato controlador/operador com as ILPIs, exportação e anonimização dos dados do titular, política de retenção, log de leitura e permissões por necessidade de saber. Fica como trabalho futuro.

**20. Por que o administrador da plataforma é "Administrador sem instituição", e não um papel próprio?**
Porque assim a mesma regra serve à policy `SaasAdmin`, ao `IsPlatformAdmin` e ao filtro do DbContext. Só quem não pertence a nenhuma ILPI pode ter visão global. Um administrador de ILPI tem o mesmo papel, mas está preso à instituição do token. A lista de papéis administrativos também é configurável (`AdminBackoffice:Roles`).

**21. As tabelas de permissões (`UserPermission`) controlam o acesso?**
Não, hoje elas só existem com CRUD para o admin da plataforma. A autorização é feita por papel (Administrador/Colaborador) combinado com a instituição. Elas foram modeladas como base para permissões finas por módulo, que seriam uma evolução: por exemplo, uma policy que consulte essas tabelas antes de liberar cada ação.

**22. O que significa `ClockSkew = TimeSpan.Zero`?**
Por padrão, o .NET aceita um token até 5 minutos depois do horário de expiração, para compensar diferenças de relógio entre servidores. Zeramos essa tolerância, então o token deixa de valer exatamente no horário de expiração.

---

# 5. Funcionalidades do sistema

Este capítulo percorre o sistema **módulo a módulo**, sempre na mesma ordem:

1. **Que problema o módulo resolve** para a instituição (ILPI).
2. **Tela(s)** do front (Vue 3, pasta `frontSistemaDeCadastro/src/views`).
3. **Endpoints** do controller (verbo HTTP + rota).
4. **Métodos de App e de Repository** envolvidos.
5. **Regras de negócio**, com trechos reais do código (o caminho do arquivo aparece acima de cada bloco).
6. **Casos de borda** e limitações honestas.

Tudo aqui foi conferido no código do repositório (branch `master`). Quando algo **não existe** ou **não funciona como o nome sugere**, isso está dito explicitamente. Na banca, é muito melhor você mesma apontar uma limitação e explicar como resolveria do que ser surpreendida por ela.

> Convenção de rotas: quase todos os controllers usam `[Route("api/[controller]")]`, então `PatientController` com `[HttpPost("CreatePatient")]` vira `POST api/Patient/CreatePatient`. A única exceção é o `BloodTypeController`, que usa `api/v1/BloodType`.

---

## 5.1 Conceitos que valem para todos os módulos

Antes dos módulos, quatro mecanismos aparecem em quase todas as regras. Entendê-los uma vez economiza explicação depois.

### 5.1.1 Caminho de uma requisição

`Controller` (recebe HTTP, aplica `[Authorize]`) → `App` (regras de negócio, validações, monta a resposta `ApiResponse`) → `Repository` (consulta/grava com Entity Framework Core no MySQL). Quase todas as Apps devolvem um `ApiResponse` com `Success`, `Message`, `ErrorMessage` e `Data`, e o controller responde `200 OK` com esse objeto mesmo quando há erro de negócio (o front olha o campo `success`).

### 5.1.2 Isolamento por instituição (multi-tenant)

O sistema é um SaaS: várias instituições usam o mesmo banco. Quem garante que uma ILPI não enxerga os dados de outra é um **filtro global do EF Core** (`HasQueryFilter`), aplicado automaticamente em toda consulta.

`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`
```csharp
private const long NoInstitution = -1;

// null = sem filtro, somente para o admin da plataforma.
private long? CurrentInstitutionId =>
    _currentUserService == null ? NoInstitution
    : _currentUserService.IsPlatformAdmin ? null
    : _currentUserService.InstitutionId ?? NoInstitution;
...
modelBuilder.Entity<Patient>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
...
modelBuilder.Entity<MedicinePatientClinicalCondition>()
    .HasQueryFilter(x =>
        CurrentInstitutionId == null ||
        x.PatientClinicalCondition.Patient.InstitutionId == CurrentInstitutionId);
```

- Entidades com `InstitutionId` próprio (acolhido, funcionário, departamento, agendamento, medicamento) são filtradas diretamente.
- Entidades "filhas" (responsável, condição do acolhido, prescrição, administração, vínculo, pagamento) são filtradas **pela navegação até o acolhido** (ou até o agendamento, no caso do pagamento).
- Se o token não tiver instituição e o usuário não for admin da plataforma, o filtro usa `-1` (nenhuma instituição tem esse id): **"fail-closed"**, ou seja, na dúvida não mostra nada.
- O admin da plataforma (papel `Administrador` **sem** instituição) tem o filtro desligado.

**Consequência prática que aparece em vários módulos:** quando a App faz `_patientRepository.Any(p => p.Id == patientId)`, esse `Any` já está filtrado pela instituição. Se o id vier de outra ILPI, o resultado é `false` e a App responde "não encontrado para a instituição do usuário logado". É assim que o sistema impede que alguém mande, pelo Postman, um id de acolhido de outra instituição.

### 5.1.3 Erros inesperados

Toda App usa `ApiErrors.From(ex)` no `catch`: o detalhe técnico vai para o log do servidor com um código de 8 caracteres e o usuário recebe uma mensagem genérica com esse código ("Não foi possível concluir a operação... (código AB12CD34)"). Por quê? Mensagens de exceção do banco revelam nomes de tabelas e constraints.

### 5.1.4 Auditoria automática

O `SaveChangesAsync` do contexto foi sobrescrito (`SistemaCadastroContext.Audit.cs`): toda inclusão, alteração ou exclusão feita por um usuário logado gera uma linha em `log_acesso` com quem fez, o que fez, quando, IP e os campos alterados (valor antigo → novo), escondendo campos sensíveis (senha, hash, token). Isso é detalhado na seção 5.21.

---

## 5.2 Acolhidos (Patient)

### Problema que resolve
É o cadastro central da ILPI: a ficha do idoso (nome, nascimento, sexo, CPF, tipo sanguíneo, observações) junto com **familiares responsáveis**, **condições clínicas** e **medicamentos programados**. Tudo o que vem depois (lembretes, administração, relatório) depende desse cadastro.

### Telas
| Tela | Arquivo | O que o usuário faz |
|---|---|---|
| Lista de acolhidos | `views/Patients/index.vue` | Lista paginada, filtro por condição clínica e por acolhido, botões de detalhes/editar/excluir |
| Novo acolhido | `views/Patients/Create.vue` | Formulário único com dados pessoais, responsáveis, condições clínicas e medicamentos programados |
| Detalhes | `views/Patients/details.vue` | Ficha completa só para leitura |
| Edição | `views/Patients/update.vue` | Mesmo formulário do cadastro, já preenchido, permitindo incluir e remover itens |

> Observação: existe o arquivo `views/Patients/ResposibleDetails.vue`, mas ele está **vazio** (0 linhas) e não tem rota.

### Endpoints (`PatientController`, todos com `[Authorize]`)
| Verbo e rota | App | Repository |
|---|---|---|
| `GET api/Patient/GetAllPatients` | `GetAllPatients` | `GetAllReadOnly` (BaseRepository) |
| `GET api/Patient/GetPatientById?id=` | `GetPatientById` | `GetPatientById` → `FindBy` |
| `POST api/Patient/GetPatientFilter` | `FilterPatient` | `FilterPatient` |
| `GET api/Patient/GetPatientDetails/{id}` | `DetailsPatient` | `DetailsPatient` |
| `POST api/Patient/CreatePatient` | `CreatePatient` | `CreatePatient`, `ResponsibleRepository.Create`, `PatientClinicalConditionRepository.Create`, `MedicinePatientClinicalConditionRepository.Create` |
| `PUT api/Patient/Update/{id}` | `UpdatePatient` | `GetByIdWithRelations`, `ExecuteInTransaction`, `RemovePatientItems` |
| `DELETE api/Patient/DeletePatient/{idPatient}` | `DeletePatient` | `DeletePatientWithDependencies` |
| `GET api/Patient/GetByAny?patient=` | `GetPatientByAny` | `GetPatientByAny` (**descarta o resultado; sempre responde 200 vazio — endpoint sem utilidade real**) |

### 5.2.1 Cadastro (CreatePatient)

**Regra 1 — o acolhido sempre nasce na instituição do usuário logado.** O `InstitutionId` não vem do front; vem do token.

`SistemaDeCadastro.APP/APP/PatientApp.cs`
```csharp
var institutionId = _currentUserService.InstitutionId;
if (!institutionId.HasValue)
{
    ret.Success = false;
    ret.ErrorMessage = "Não foi possível identificar a instituição do usuário logado.";
    return ret;
}
```
*Por quê:* se o front mandasse a instituição, um usuário mal-intencionado poderia cadastrar acolhidos em outra ILPI.

**Regra 2 — CPF validado e único dentro da instituição** (quando preenchido; o campo é opcional).

`SistemaDeCadastro.APP/APP/PatientApp.cs`
```csharp
if (!CpfValidator.IsValid(patient.Cpf)) { ... CpfValidator.MensagemInvalido ... }
// Armazena apenas os números; a máscara fica para o frontend.
patient.Cpf = CpfValidator.Normalize(patient.Cpf);
var existingPatient = await _patientRepository.FindPatientByCPF(patient.Cpf, institutionId.Value);
if (existingPatient != null) { ... "CPF já é atribuido a outro paciente" ... }
```

O validador não é só "formato": ele recalcula os **dois dígitos verificadores** (módulo 11) e rejeita CPFs com todos os dígitos iguais (ex.: `111.111.111-11`, que passaria no cálculo).

`SistemaDeCadastro.Domain/Validators/CpfValidator.cs`
```csharp
if (digits.Length != 11) return false;
if (digits.Distinct().Count() == 1) return false;   // 11111111111
var firstCheck = CalculateCheckDigit(numbers, 9, 10);
if (numbers[9] != firstCheck) return false;
var secondCheck = CalculateCheckDigit(numbers, 10, 11);
if (numbers[10] != secondCheck) return false;
...
var remainder = sum % 11;
return remainder < 2 ? 0 : 11 - remainder;
```
*Por quê guardar só os números:* busca e comparação ficam consistentes ("123.456.789-09" e "12345678909" são o mesmo CPF); a máscara é responsabilidade da tela.

**Regra 3 — telefones dos responsáveis validados antes de gravar qualquer coisa.**

`SistemaDeCadastro.Domain/Validators/PhoneValidator.cs`
```csharp
if (digits.Length != 10 && digits.Length != 11) return false;
var areaCode = int.Parse(digits.Substring(0, 2));
if (!ValidAreaCodes.Contains(areaCode)) return false;          // DDDs da Anatel
if (digits.Length == 11) return subscriberFirstDigit == '9';  // celular
return subscriberFirstDigit >= '2' && subscriberFirstDigit <= '5'; // fixo
```

**Regra 4 — medicamento e funcionário responsável precisam ser da instituição** (`ValidateMedicineReferences`, que usa os repositórios já filtrados).

**Regra 5 — cada medicamento programado precisa estar ligado a uma condição clínica.** No modelo de dados, a prescrição (`MedicinePatientClinicalCondition`) pertence a um vínculo acolhido + condição (`PatientClinicalCondition`). O cadastro monta um dicionário "id da condição do catálogo → id do vínculo criado"; se o medicamento não indicar a condição, vai para a primeira condição criada; se não houver nenhuma, é erro.

`SistemaDeCadastro.APP/APP/PatientApp.cs`
```csharp
if (!clinicalConditionMap.TryGetValue(medicineDto.ClinicalConditionId, out var patientClinicalConditionId))
{
    if (clinicalConditionMap.Count == 0)
    {
        ret.Success = false;
        ret.ErrorMessage = "Não é possível cadastrar medicamento sem uma condição clínica associada.";
        return ret;
    }
    patientClinicalConditionId = clinicalConditionMap.Values.First();
}
```
*Por quê:* clinicamente um remédio é prescrito **para tratar algo**; isso também permite filtrar e agrupar prescrições por condição.

#### Atenção: o cadastro NÃO é transacional (ponto importante para a banca)
O próprio comentário do método admite: *"o acolhido já gravado não é desfeito, pois não há transação"*. O `CreatePatient` chama `Create` do `BaseRepository` várias vezes, e **cada `Create` faz seu próprio `SaveChangesAsync`**:

`SistemaDeCadastro.Infra/Repository/BaseRepository.cs`
```csharp
public async Task Create(T entity)
{
    await _context.Set<T>().AddAsync(entity);
    await _context.SaveChangesAsync();
}
```

Ou seja: acolhido → grava; cada responsável → grava; cada condição → grava; cada medicamento → grava. Se der erro no meio, o que já foi gravado **fica**. Exemplo concreto: o front envia medicamentos mas nenhuma condição clínica; o acolhido e os responsáveis já foram gravados quando a Regra 5 retorna erro — sobra um acolhido "pela metade".

O que **diminui** o risco: as validações de CPF, telefone e referências acontecem **antes** de qualquer gravação. O que **resolveria**: envolver o bloco de gravação em `_patientRepository.ExecuteInTransaction(...)` (método que já existe e já é usado na edição e na exclusão) e mover a checagem "medicamento sem condição" para antes da primeira gravação.

### 5.2.2 Edição (UpdatePatient) — a parte mais elaborada

O front **sempre envia as listas completas** (responsáveis, condições, medicamentos). A App compara o que está no banco com o que chegou:

| Situação do item | O que acontece |
|---|---|
| Veio com `Id` que existe | É atualizado (só os campos preenchidos) |
| Veio sem `Id` (0) | É criado |
| Existe no banco e **não veio** | Foi removido na tela → é excluído |
| Lista inteira veio `null` | Aquele grupo não é mexido |

`SistemaDeCadastro.APP/APP/PatientApp.cs`
```csharp
// O front sempre envia as listas completas: o que o acolhido tem no banco e
// nao veio na requisicao foi removido na tela. Lista null = nao mexe no grupo.
var responsiblesToRemove = patient.Responsibles == null
    ? new List<Responsible>()
    : updatePatient.Responsibles
        .Where(r => patient.Responsibles.All(d => d.Id != r.Id))
        .ToList();
```

**Regra anti-duplicação de prescrição:** um medicamento enviado sem `Id`, mas igual a um existente (mesmo medicamento **e** mesmo horário), é tratado como o existente — atualiza em vez de criar outro.

```csharp
var existingMedicine = medicineDto.Id != 0
    ? patientMedicines.FirstOrDefault(x => x.Id == medicineDto.Id)
    : patientMedicines.FirstOrDefault(x =>
        x.MedicineId == medicineDto.MedicineId &&
        x.AdministrationTime == medicineDto.AdministrationTime);
```
*Por quê:* um duplo clique ou uma tela desatualizada poderia gerar duas prescrições idênticas, e o lembrete apareceria duas vezes.

**Regra de integridade:** não se remove uma condição clínica mantendo os remédios dela.
```csharp
if (patient.ScheduledMedicines != null && keptMedicinesOfRemovedConditions.Any())
{
    ret.ErrorMessage = "Remova os medicamentos programados da condição clínica antes de removê-la.";
    return ret;
}
```

**Tudo numa transação:** aqui sim há transação. Se qualquer etapa falhar, nada permanece.

`SistemaDeCadastro.Infra/Repository/PatientRepository.cs`
```csharp
public async Task ExecuteInTransaction(Func<Task> action)
{
    if (!_context.Database.IsRelational() || _context.Database.CurrentTransaction != null)
    {
        await action();
        return;
    }
    await using var transaction = await _context.Database.BeginTransactionAsync();
    await action();
    await transaction.CommitAsync();
    // Em caso de excecao o "await using" desfaz (rollback) tudo o que foi gravado.
}
```
O truque do `await using`: se `action()` lançar exceção, o `CommitAsync` não roda e, ao sair do escopo, a transação é descartada sem commit — o banco faz rollback. O `if` inicial existe porque o banco em memória dos testes não tem transação, e porque transações aninhadas não são necessárias.

**Exclusão dos itens removidos** (`RemovePatientItems`): apaga primeiro as **administrações** dos medicamentos removidos, depois os medicamentos, condições e responsáveis, num único `SaveChanges`. *Por quê:* todas as chaves estrangeiras são `DeleteBehavior.Restrict` — o banco recusa apagar um "pai" que ainda tem "filhos".

**Casos de borda da edição:**
- Campo vazio não apaga o valor antigo (`if (!string.IsNullOrWhiteSpace(patient.Name)) ...`). Consequência: pela edição, **não dá para limpar** um campo de texto (ex.: apagar as observações).
- A edição **não verifica CPF duplicado** (o comentário do método diz isso). Quem barra é o índice único do banco, e o usuário recebe a mensagem genérica com código.
- Remover um medicamento programado na edição **apaga também o histórico de administrações** dele. Isso é uma decisão com custo: perde-se rastreabilidade. A alternativa seria preencher `EndDate` (encerrar a prescrição) em vez de excluir.

### 5.2.3 Detalhes (DetailsPatient)
Uma consulta com vários *left joins* (responsáveis, condições, agendamentos, tipo sanguíneo, medicamentos). Como joins múltiplos geram "produto cartesiano" (uma linha por combinação), o repositório junta as listas em memória e remove duplicados com `GroupBy(x => x.Id).Select(g => g.First())`. Uma segunda consulta preenche `ScheduledMedicines` com o registro completo de cada prescrição (id, horário, frequência, responsável), que é o que a tela de edição usa.

### 5.2.4 Lista paginada (FilterPatient)
Filtros opcionais: lista de ids de condições clínicas (acolhido que tenha **pelo menos uma**) e id do acolhido. Ordena do mais novo para o mais antigo, 15 por página.

`SistemaDeCadastro.Infra/Repository/PatientRepository.cs`
```csharp
if (filter.ClinicalConditionIds != null && filter.ClinicalConditionIds.Any())
    query = query.Where(p => p.PatientClinicalConditions
        .Any(c => filter.ClinicalConditionIds.Contains(c.ClinicalConditionId)));
```

### 5.2.5 Exclusão com dependentes (DeletePatient)
1. Busca o acolhido **pelo filtro de instituição** antes de apagar qualquer coisa — se for de outra ILPI, nada é apagado.
2. Em uma transação e um único `SaveChanges`, remove: administrações → prescrições → condições → pagamentos → agendamentos → vínculos com funcionários → responsáveis → acolhido.

`SistemaDeCadastro.Infra/Repository/PatientRepository.cs`
```csharp
// Um unico SaveChanges: o EF ordena as exclusoes respeitando as chaves
// estrangeiras (filhos antes dos pais) e a auditoria registra tudo junto.
_context.MedicationAdministrations.RemoveRange(administrations);
_context.MedicinePatientClinicalConditions.RemoveRange(scheduledMedicines);
...
_context.Patients.Remove(patient);
await _context.SaveChangesAsync();
```

### Casos de borda do módulo
- **CPF vazio e índice único:** a configuração do EF e a migration criam índice **único** na coluna `acolhidos.cpf` (coluna `NOT NULL`). O front envia `''` quando o CPF não é preenchido. Assim, o **segundo** acolhido sem CPF tende a violar o índice (duas strings vazias iguais) e receber a mensagem genérica. Vale testar antes da banca; a correção seria gravar `NULL` quando vazio (o MySQL permite vários `NULL` num índice único).
- **Unicidade em dois níveis diferentes:** a App verifica CPF repetido **por instituição**, mas o índice do banco é **global**. Na prática, o mesmo CPF em duas ILPIs diferentes é bloqueado pelo banco (com mensagem genérica), não pela regra de negócio.

---

## 5.3 Responsáveis (Responsible)

**Problema:** registrar familiares/contatos do idoso (nome, parentesco, telefone, endereço) para emergências e comunicação.

**Tela:** não há tela própria. Os responsáveis são incluídos/editados/removidos **dentro** do cadastro e da edição do acolhido (seção 5.2). O `responsiblesApi` do front não é usado por nenhuma view.

**Endpoints (`ResponsibleController`, `[Authorize]`):** `GET GetResponsibleById?id=`, `GET GetAllResponsibles`, `POST CreateResponsible`, `PUT Update/{id}`, `DELETE DeleteResponsible/{idResponsible}`. App: `ResponsibleApp`; Repository: `ResponsibleRepository` (CRUD do `BaseRepository`).

**Regras:**
- Telefone validado com `PhoneValidator` e gravado só com números.
- O acolhido informado precisa ser da instituição; na edição, se trocar de acolhido, o novo também é verificado.

`SistemaDeCadastro.APP/APP/ResponsibleApp.cs`
```csharp
// O acolhido vem do cliente: precisa ser da instituicao do usuario.
if (!await _patientRepository.Any(p => p.Id == entity.PatientId))
{
    ret.ErrorMessage = PatientNotFound;
    return ret;
}
```
**Isolamento:** o responsável não tem `InstitutionId`; é filtrado pela navegação `x.Patient.InstitutionId`.

---

## 5.4 Tipos sanguíneos (BloodType)

**Problema:** lista fixa (A+, O-, ...) para o campo do acolhido.

**Tela:** usado como combo em `Patients/Create.vue` e `Patients/update.vue`.

**Endpoints (`BloodTypeController`, rota `api/v1/BloodType`):** apenas leitura — `GET api/v1/BloodType` e `GET api/v1/BloodType/{id}`. **Este controller não tem `[Authorize]`** (o próprio comentário diz "nao exige login"). É aceitável por ser um dado público e não sensível, mas é bom saber explicar.

A `BloodTypeApp` tem métodos `CreateBloodType` e `DeleteIllness` (nome herdado de uma versão antiga), mas **nenhum endpoint os expõe**: o catálogo é mantido direto no banco.

---

## 5.5 Condições clínicas (catálogo global) e condições do acolhido

### 5.5.1 Catálogo (ClinicalCondition)
**Problema:** padronizar os nomes das condições (hipertensão, diabetes, Alzheimer...). Um catálogo único evita que cada ILPI escreva "Diabetes", "diabete", "DM2" e quebre filtros e relatórios.

**Tela:** `views/ClinicalConditions/index.vue`. Os botões de criar/editar/excluir aparecem só quando `canManage` é verdadeiro (v-if na tela); para usuário de instituição a tela é de consulta.

**Endpoints (`ClinicalConditionController`):**
| Verbo e rota | Quem pode |
|---|---|
| `GET GetClinicalConditionById?id=`, `GET GetAllClinicalConditions`, `POST GetClinicalConditionByFilter` | qualquer usuário autenticado |
| `POST CreateClinicalCondition`, `PUT Update/{id}`, `DELETE DeleteClinicalCondition/{id}` | só `[Authorize(Policy = "SaasAdmin")]` |

**Regra central — só o admin da plataforma inclui no catálogo.** Além da policy no controller, há um reforço no fluxo de prescrição: o usuário comum só pode **reaproveitar** uma condição existente (por id ou por nome).

`SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs`
```csharp
if (referenceError == null &&
    entity.PatientClinicalConditionDTO.Id == 0 &&
    entity.PatientClinicalConditionDTO.ClinicalConditionId == 0 &&
    !_currentUserService.IsPlatformAdmin)
{
    var nomeInformado = (entity.ClinicalConditionDTO?.Name ?? string.Empty).Trim().ToLower();
    if (!await _clinicalConditionRepository.Any(c => c.Name.ToLower() == nomeInformado))
        referenceError = "Condição clínica não cadastrada. Peça ao administrador da plataforma para cadastrá-la.";
}
```
*Por quê o reforço:* sem ele, um usuário comum poderia "criar" uma condição nova indiretamente, pela tela de prescrição, contornando a policy.

**Filtro:** nome, descrição e tipo. **Não há filtro de instituição** no catálogo (é global de propósito).

**Borda:** excluir uma condição usada por algum acolhido falha pela FK `Restrict` e retorna a mensagem genérica (não há checagem amigável de "em uso", diferente de Medicamentos e Funcionários).

### 5.5.2 Condição do acolhido (PatientClinicalCondition)
É a tabela de ligação acolhido ↔ condição, com data de diagnóstico e observações.

**Endpoints (`PatientClinicalConditionController`):** `GET GetPatientClinicalConditionById?id=`, `GET GetPatientClinicalConditionByPatientId/{id}`, `GET GetAllPatientClinicalConditions`, `POST CreatePatientClinicalCondition`, `PUT Update/{id}`, `DELETE DeletePatientClinicalCondition/{id}`, `POST GetPatientClinicalConditionByFilter`. Usado pelo front em `Patients/update.vue` e `PatientMedicines/edit.vue`.

**Regras:** acolhido precisa ser da instituição; na exclusão, apaga antes as prescrições daquela condição e as administrações dessas prescrições (por causa das FKs). **Borda:** essa exclusão em cascata manual **não está numa transação** (são três gravações separadas).

---

## 5.6 Medicamentos — catálogo da instituição (Medicine)

**Problema:** cada ILPI mantém seu próprio "estoque de nomes" de medicamentos (nome, descrição, dosagem padrão, via de administração). Diferente das condições clínicas, **o catálogo de medicamentos é por instituição**.

**Tela:** `views/Medicine/index.vue` (rota `/medicamentos`): lista com filtro, diálogo de criar/editar, excluir.

**Endpoints (`MedicineController`, `[Authorize]`):** `GET GetMedicineById?id=`, `GET GetAllMedicines`, `POST CreateMedicine`, `PUT Update/{id}`, `DELETE DeleteMedicine/{idMedicine}`, `POST GetMedicineByFilter` (filtros: id, nome, descrição, dosagem, via).

**Regras:**
- `CreateMedicine` grava o `InstitutionId` do usuário logado (recusa se não houver).
- Exclusão bloqueada com mensagem clara se o medicamento estiver prescrito:

`SistemaDeCadastro.APP/APP/MedicineApp.cs`
```csharp
// Medicamento usado em prescricao de acolhido (FK Restrict): o MySQL bloquearia a
// exclusao com um erro generico, entao avisa com uma mensagem clara.
if (await this._medicineRepository.IsInUse(idToDelete.Id))
{
    ret.ErrorMessage = "Não é possível excluir o medicamento: ele está programado para um ou mais acolhidos.";
    return ret;
}
```
*Por quê:* a FK já protegeria os dados; a checagem existe para a **experiência do usuário** (mensagem compreensível em vez de "erro (código X)").

---

## 5.7 Medicamentos programados / prescrição (MedicinePatientClinicalCondition)

### Problema que resolve
É a **prescrição**: qual remédio, para qual acolhido (via condição clínica), em que dose, em que **horário do dia**, com que frequência (texto), em que período (início/fim) e qual funcionário é responsável. É a "agenda" que alimenta lembretes e relatório.

### Telas
| Tela | Arquivo | Função |
|---|---|---|
| Administração de medicamentos | `views/PatientMedicines/index.vue` (rota `/patient-medicines`) | Lista paginada de prescrições com filtros; botão para **registrar a administração** de cada uma; excluir |
| Nova prescrição | `views/PatientMedicines/create.vue` | Formulário de prescrição |
| Editar prescrição | `views/PatientMedicines/edit.vue` | Edição |

### Endpoints (`MedicinePatientClinicalConditionController`)
| Verbo e rota | App | Observação |
|---|---|---|
| `GET GetById?id=` / `GET GetAll` | `GetById` / `GetAll` | |
| `POST Create` | `Create` | regras abaixo |
| `PUT Update/{id}` | `Update` | sem checagem de duplicado |
| `DELETE Delete/{id}` | `Delete` | apaga administrações junto, em transação |
| `DELETE DeleteAll` | `DeleteAllScheduledMedicinesGlobal` | **SaasAdmin**, limpeza global (seção 5.20) |
| `GET GetByPatientClinicalConditionId?patientClinicalConditionId=` | idem | |
| `POST GetMedicinePatientClinicalConditionByFilter` | idem | filtros por acolhido, medicamento, condição, responsável, textos e horário (janela de 1 min) |

### Modelo (o que é guardado)
`SistemaDeCadastro.Domain/Models/Stage/MedicinePatientClinicalCondition.cs`
```csharp
public string PrescribedDosage { get; set; }
public string Frequency { get; set; }          // texto livre (ex.: "1x ao dia")
public TimeSpan? AdministrationTime { get; set; } // horário do dia (ex.: 08:00)
public long? ResponsibleEmployeeId { get; set; }
public DateTime? StartDate { get; set; }
public DateTime? EndDate { get; set; }        // null = uso contínuo
```

> **Ponto-chave para a banca:** `Frequency` é **apenas informativo** (texto). O cálculo de lembretes usa **somente `AdministrationTime`** — **um horário por prescrição por dia**. Um remédio dado 3x ao dia é modelado como **três prescrições** do mesmo medicamento, em horários diferentes. A regra de duplicidade abaixo permite isso, porque só bloqueia o **mesmo horário**.

### Regras do Create, na ordem em que acontecem
1. **Valida referências** (medicamento, condição do acolhido, funcionário e acolhido da instituição) **antes de gravar**.
2. **Catálogo de condições protegido** (seção 5.5.1).
3. **Resolve o medicamento:** usa o id, ou procura pelo **nome** (sem diferenciar maiúsculas/espaços) no catálogo da instituição, ou cria um novo carimbando o `InstitutionId`.
4. **Resolve o vínculo acolhido + condição**, reaproveitando o existente (mesmo acolhido + mesma condição).
5. **Bloqueia duplicado no mesmo horário:**

`SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs`
```csharp
// Impede programar o mesmo medicamento no mesmo horario para o mesmo
// acolhido/condicao (evita duplicados em "Proximos Medicamentos").
var jaProgramado = await _repo.FindBy(m =>
    m.PatientClinicalConditionId == patientClinicalConditionId &&
    m.MedicineId == medicineId &&
    m.AdministrationTime == entity.AdministrationTime);

if (jaProgramado.Any())
{
    ret.IsBusinessExcpetion = true;
    ret.ErrorMessage = "Já existe esse medicamento cadastrado nesse horário.";
    return ret;
}
```
6. Cria a prescrição e devolve o id em `Data`.

*Por quê reaproveitar por nome:* evita catálogo poluído com "Losartana", "losartana " e "LOSARTANA".

### Delete
Apaga as administrações da prescrição e depois a prescrição, **dentro de `ExecuteInTransaction`** (se a segunda falhar, a primeira é desfeita).

### Casos de borda
- O `Create` **não é transacional**: se o medicamento novo for criado no passo 3 e o passo 5 detectar duplicado, o medicamento novo fica no catálogo (efeito pequeno, mas real).
- O `Update` **não repete** a checagem de duplicado: editando, é possível colocar duas prescrições do mesmo remédio no mesmo horário.
- A checagem de duplicado é "consulta e depois insere", sem índice único no banco: duas requisições simultâneas idênticas poderiam passar (condição de corrida, improvável no uso normal).
- O duplicado é por **vínculo** (acolhido + condição): o mesmo remédio no mesmo horário em **duas condições diferentes** do mesmo acolhido não é barrado.

---

## 5.8 Fluxo completo da medicação

```mermaid
flowchart TD
    A["Prescrever<br/>POST MedicinePatientClinicalCondition/Create<br/>(ou dentro do cadastro do acolhido)"] --> B{"Mesmo medicamento + mesmo horário<br/>no mesmo vínculo?"}
    B -- sim --> B1["Recusa: 'Já existe esse medicamento<br/>cadastrado nesse horário.'"]
    B -- não --> C["Prescrição gravada:<br/>AdministrationTime, StartDate, EndDate,<br/>responsável"]
    C --> D["Lembrete do dia<br/>GET MedicationAdministration/GetMedicineReminders<br/>próxima dose = hoje (SP) + AdministrationTime"]
    D --> E{"Já existe registro hoje<br/>para esta prescrição + acolhido?"}
    E -- sim --> E1["Some da lista de lembretes"]
    E -- não --> F["Exibe 'Em X min' / 'Administrar agora' /<br/>'Atrasado há X' (front atualiza a cada 60 s)"]
    F --> G["Administrar<br/>POST MedicationAdministration/CreateMedicationAdministration<br/>(diálogo na tela Administração de medicamentos)"]
    G --> H{"Já há registro da mesma prescrição<br/>no mesmo minuto previsto?"}
    H -- sim --> H1["Recusa: duplicado"]
    H -- não --> I["Registro gravado (status, horário previsto,<br/>horário administrado em SP)"]
    I --> J["Histórico<br/>POST GetPagedMedicationAdministrationByFilter"]
    I --> K["Relatório diário<br/>GET GetDailyMedicationReport<br/>Administrado / Não administrado / Cancelado / Atrasado / Pendente"]
    K --> L["Impressão / PDF<br/>/daily-medication-report/print + window.print()"]
    I --> E1
```

---

## 5.9 Lembretes de medicação (GetMedicineReminders)

### Problema
A equipe de enfermagem precisa saber, **agora**, o que dar, para quem e o que está atrasado. É a tela inicial do sistema: depois do login, o router redireciona para `patient-reminders`.

### Tela
`views/PatientReminders/index.vue` (rota `/patient-reminders`). Tabela com acolhido, medicamento, frequência, horário, próxima dose, responsável e tempo restante; botão de tela cheia (para deixar num monitor do posto de enfermagem). **Esta tela só exibe**; o registro da dose é feito na tela "Administração de medicamentos" (`PatientMedicines/index.vue`).

Atualização no front:
`frontSistemaDeCadastro/src/views/PatientReminders/index.vue`
```js
// Busca a lista na API a cada minuto (novos/administrados)...
refreshInterval = window.setInterval(getPatientReminders, 60_000)
// ...e atualiza a contagem na tela a cada 5 segundos.
clockInterval = window.setInterval(() => { now.value = Date.now() }, 5_000)
```
Cores: vermelho se atrasado, amarelo se faltam até 15 minutos, verde nos demais.

### Endpoint
`GET api/MedicationAdministration/GetMedicineReminders` → `MedicationAdministrationApp.GetMedicineReminders` → `MedicationAdministrationRepository.GetMedicineReminders`.

### Como calcula a próxima dose (passo a passo)
1. **"Agora" no fuso de São Paulo** (não no relógio do servidor):
```csharp
var now = SistemaDeCadastro.Domain.Utils.DateTimeUtils.NowSaoPaulo();
var today = now.Date;
var tomorrow = today.AddDays(1);
```
2. **Carrega os registros de hoje** (por horário previsto **ou** administrado, usando intervalo `>= hoje e < amanhã` para o banco poder usar índice):
```csharp
.Where(x =>
    (x.ScheduledDateTime >= today && x.ScheduledDateTime < tomorrow) ||
    (x.AdministeredDateTime != null &&
     x.AdministeredDateTime >= today && x.AdministeredDateTime < tomorrow))
```
3. **Busca as prescrições vigentes hoje** e com horário definido:
```csharp
where mpcc.AdministrationTime != null
      && (mpcc.StartDate == null || mpcc.StartDate < tomorrow)
      && (mpcc.EndDate == null || mpcc.EndDate >= today)
```
4. **Monta a próxima dose = hoje + horário da prescrição**:
```csharp
var nextDoseDateTime = today.Add(item.AdministrationTime.Value);
```
5. **Remove o que já foi tratado hoje** — qualquer registro do dia (dado, não dado ou cancelado) da mesma prescrição e mesmo acolhido:
```csharp
var alreadyAdministered = administrationsToday.Any(a =>
     a.MedicinePatientClinicalConditionId == item.MedicinePatientClinicalConditionId &&
     a.PatientId == item.PatientId);
if (alreadyAdministered) return null;
```
*Por quê também os "não administrados":* a equipe já **decidiu** o que fazer com aquela dose (ex.: o idoso recusou). Quem diferencia "dada" de "não dada" é o relatório do dia.

6. **Minutos restantes arredondados sempre "para cima" em módulo** e texto do alerta:
```csharp
var totalMinutes = (nextDoseDateTime - now).TotalMinutes;
var minutesRemaining = totalMinutes >= 0
    ? (int)Math.Ceiling(totalMinutes)
    : -(int)Math.Ceiling(-totalMinutes);
```
`BuildAlertText` gera "Administrar agora" (0), "Em 2h 05min" (positivo) ou "Atrasado há 1h 10min" (negativo).

7. **Ordena pelo menor tempo restante** (atrasados primeiro, porque são negativos) e envia `NextDoseDateTime` com offset explícito (`-03:00`), para o navegador calcular o instante correto.

### Casos de borda
- **Só o dia de hoje.** Uma dose de ontem não registrada **some** à meia-noite (não há "carry-over"). Ela continua visível como "Atrasado" no relatório diário **da data de ontem**.
- **Não há job/notificação push.** Os comentários no código registram isso como trabalho futuro ("vou ter que fazer um job..."). Os lembretes são calculados **sob demanda**, quando a tela pede (polling de 60 s).
- Prescrição sem `AdministrationTime` **nunca** aparece nos lembretes.
- Registrar uma dose de um acolhido A não afeta B: o filtro usa prescrição **e** acolhido.

---

## 5.10 Administração de medicamento (registro da dose)

### Problema
Registrar, com rastreabilidade, que a dose foi dada (ou não), por quem, quando estava prevista e quando de fato foi administrada.

### Tela
Diálogo "Registrar administração" em `views/PatientMedicines/index.vue`. Opções de status no front: `'Administrado', 'Não administrado', 'Atrasado', 'Cancelado'`. Data/hora administrada vem preenchida com "agora".

Detalhe importante do front, comentado no próprio código: o horário é enviado **sem `toISOString()`**, porque converter para UTC somaria 3 horas.

`frontSistemaDeCadastro/src/views/PatientMedicines/index.vue`
```js
// Horário previsto = dia da administração + horário planejado da prescrição.
const plannedTime = formatTime(selectedItem.value.administrationTime)
const scheduledDateTime = `${administeredLocal.slice(0, 10)}T${plannedTime === '-' ? '00:00' : plannedTime}:00`
const payload = {
  medicinePatientClinicalConditionId: selectedItem.value.id,
  patientId: selectedItem.value.patientId,
  employeeId: selectedItem.value.responsibleEmployeeId,
  ...
}
```
> Note que o `employeeId` enviado é o **funcionário responsável pela prescrição**, e não o usuário logado. Ou seja, o registro diz "responsável: Fulano", mesmo que quem clicou tenha sido outra pessoa (quem clicou fica registrado na **auditoria**, seção 5.21).

### Endpoints (`MedicationAdministrationController`, `[Authorize]`)
| Verbo e rota | App |
|---|---|
| `POST CreateMedicationAdministration` | `Create` |
| `PUT Update/{id}` | `Update` |
| `GET` **e** `DELETE DeleteMedicationAdministration/{id}` | `Delete` |
| `GET GetMedicationAdministrationById?id=` | `GetById` |
| `POST GetPagedMedicationAdministrationByFilter` | histórico (5.11) |
| `GET GetMedicineReminders` | lembretes (5.9) |
| `GET GetDailyMedicationReport?date=&patientId=` | relatório (5.12) |

> O endpoint `GetAllMedicationAdministrations` está **comentado** no controller (não existe).

### Regras do Create
1. **Referências da instituição:** acolhido existe na instituição; a prescrição é **daquele acolhido**; funcionário (se informado) é da instituição.

`SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs`
```csharp
if (!await _medicinePatientClinicalConditionRepository.Any(m =>
        m.Id == medicinePatientClinicalConditionId &&
        m.PatientClinicalCondition.PatientId == patientId))
    return "Medicamento programado não encontrado para este acolhido.";
```
*Por quê:* sem isso, seria possível registrar a dose do remédio do acolhido A como se fosse do acolhido B.

2. **Horário de São Paulo** para "agora": `DateTimeUtils.NowSaoPaulo()`.

3. **Horário previsto obrigatório na prática:** se não vier (ou vier 00:00), é derivado de "data + horário da prescrição".
```csharp
if (scheduled == default || scheduled.TimeOfDay == TimeSpan.Zero)
{
    var mpcc = await _medicinePatientClinicalConditionRepository.GetById(...);
    if (mpcc?.AdministrationTime != null)
    {
        var baseDate = scheduled == default ? now.Date : scheduled.Date;
        scheduled = baseDate.Add(mpcc.AdministrationTime.Value);
    }
    else if (scheduled == default) scheduled = now;
}
```

4. **Bloqueio de duplicado no mesmo minuto:**
```csharp
var minutoInicio = new DateTime(scheduled.Year, scheduled.Month, scheduled.Day,
    scheduled.Hour, scheduled.Minute, 0);
var minutoFim = minutoInicio.AddMinutes(1);

var jaExiste = await _medicationAdministrationRepository.FindBy(a =>
    a.MedicinePatientClinicalConditionId == medicationAdministration.MedicinePatientClinicalConditionId &&
    a.PatientId == medicationAdministration.PatientId &&
    a.ScheduledDateTime >= minutoInicio &&
    a.ScheduledDateTime < minutoFim);
if (jaExiste.Any()) { ... "Já existe esse medicamento cadastrado nesse horário." ... }
```
*Por quê "no mesmo minuto" e não "igual":* `DateTime` tem segundos e frações; dois cliques podem gerar 08:00:00 e 08:00:01. Comparar a janela `[08:00, 08:01)` trata os dois como a mesma dose. Como o front manda o previsto como "data + horário planejado", na prática isso significa **uma dose por prescrição por dia**.

5. **Status padrão "Administrado"** e regra do horário administrado:
```csharp
AdministeredDateTime =
    MedicationStatus.IsNotAdministered(status)
        ? null
        : medicationAdministration.AdministeredDateTime ?? now,
```
*Por quê:* uma dose "Não administrada" ou "Cancelada" **não pode ter horário de administração**; se tivesse, contaria como dose dada no relatório e na adesão.

### Regra única de status (`MedicationStatus`)
O status é texto livre, então existe **uma única classe** que decide "a dose foi dada?", usada no registro, nos lembretes, no relatório e no painel administrativo:

`SistemaDeCadastro.Domain/Utils/MedicationStatus.cs`
```csharp
public static bool WasGiven(string? status, DateTime? administeredDateTime) =>
    !IsNotAdministered(status) &&
    (administeredDateTime != null || IsAdministered(status));
```
Aceita variações em português e inglês ("Administrado", "Administrada", "Realizado", "Cancelado", "Canceled"...), ignorando maiúsculas e espaços.

### Casos de borda
- **Update** copia os campos como vierem e **não repete** a checagem de duplicado.
- **Delete aceita GET** além de DELETE (o comentário explica que é por compatibilidade com outros deletes). Apagar via GET não é boa prática REST (um link ou pré-carregamento do navegador poderia disparar exclusão); o ideal é aceitar só `DELETE`.
- Duplicado é "consulta + insere" sem índice único: há janela teórica de condição de corrida.
- Status "Atrasado" escolhido pelo usuário, com horário administrado, é tratado como **dose dada** (`WasGiven` é verdadeiro), e o relatório mostra "Administrado".

---

## 5.11 Histórico de administração

**Problema:** consultar o que foi dado no passado (auditoria clínica, conferência de plantão, resposta a familiares).

**Tela:** `views/MedicationAdministrations/history.vue` (rota `/administered-medicines-history`), com filtros de acolhido, medicamento e status.

**Endpoint:** `POST api/MedicationAdministration/GetPagedMedicationAdministrationByFilter` → `MedicationAdministrationRepository.GetMedicationAdministrationByFilter`.

**Regras:**
- Junta administração + acolhido (inner) + funcionário (**left join**, para registros sem funcionário não sumirem) + prescrição + medicamento.
- Filtros opcionais: id, status exato, acolhido, funcionário, medicamento, horário previsto e administrado (janela de 1 minuto), observações (texto exato).
- 15 por página, mais recentes primeiro.
- **Correção de dados antigos:** registros cujo previsto foi gravado como 00:00 (versão antiga do sistema) são exibidos com o horário da prescrição.

`SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs`
```csharp
if (dto.ScheduledDateTime.TimeOfDay == TimeSpan.Zero)
{
    dto.ScheduledDateTime = dto.ScheduledDateTime.Date.Add(dto.AdministrationTime.Value);
}
```
**Borda:** o filtro de status é **igualdade exata** (não usa `MedicationStatus`), então "administrado" em minúsculas não acha "Administrado" (o front envia o valor do combo, então funciona pela tela).

---

## 5.12 Relatório diário (e versão para impressão/PDF)

### Problema
No fim do plantão, ver **todas** as doses previstas para o dia e a situação de cada uma — inclusive as que **ninguém registrou**, que o histórico não mostra (o histórico só lista o que foi registrado).

### Telas
- `views/MedicationAdministrations/daily-report.vue` (rota `/daily-medication-report`): filtros de **data** e **acolhido**.
- `views/MedicationAdministrations/daily-report-print.vue` (rota `/daily-medication-report/print`, layout `blank`): versão limpa, agrupada por acolhido, que chama `window.print()` automaticamente. O "PDF" é o **"Salvar como PDF" do próprio navegador**; não há biblioteca de PDF no backend nem no front. O título da aba é trocado para virar o nome sugerido do arquivo.

### Endpoint
`GET api/MedicationAdministration/GetDailyMedicationReport?date=&patientId=` → `MedicationAdministrationRepository.GetDailyMedicationReport`.

### Como funciona
1. Dia de referência = `date` informado ou hoje em São Paulo.
2. Pega **todas as prescrições vigentes** naquele dia (mesmo critério dos lembretes) e, opcionalmente, de um só acolhido.
3. Para cada prescrição, procura os registros do dia e decide o status:

`SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs`
```csharp
var administration = records.FirstOrDefault(a =>
    MedicationStatus.WasGiven(a.Status, a.AdministeredDateTime));
var notGiven = administration == null
    ? records.FirstOrDefault(a => MedicationStatus.IsNotAdministered(a.Status))
    : null;

if (administration != null)      status = "Administrado";
else if (notGiven != null)       status = notGiven.Status!.Trim()
                                     .StartsWith("Cancel", StringComparison.OrdinalIgnoreCase)
                                     ? "Cancelado" : "Não administrado";
else                             status = scheduled < now ? "Atrasado" : "Pendente";
```
4. Ordena por acolhido e depois por horário.

| Status calculado | Significado |
|---|---|
| Administrado | Há registro de dose dada |
| Não administrado / Cancelado | Há registro explícito de que não foi dada |
| Atrasado | Sem registro e o horário já passou |
| Pendente | Sem registro e o horário ainda não chegou |

**Bordas:** para uma data **passada**, tudo o que não foi registrado aparece como "Atrasado" (não existe um status "Perdido"). Para data futura, tudo é "Pendente". A regra de "dose dada" é a mesma `MedicationStatus` dos outros módulos, garantindo consistência entre tela, relatório e painel.

---

## 5.13 Agendamentos/atendimentos (Appointment) e Pagamentos (Payment)

### 5.13.1 Agendamentos
**Problema:** organizar consultas, exames e atendimentos dos acolhidos (tipo, data/hora, responsável, status, observações).

**Telas:** `views/Appointments/index.vue` (lista com filtros e botão "cancelar", que faz update para status `Cancelado`), `create.vue`, `update.vue`. Status no front: `Pendente`, `Confirmado`, `Realizado`, `Cancelado`.

**Endpoints (`AppointmentController`, `[Authorize]`):** `GET GetAppointmentById/{id}`, `GET GetAllAppointments`, `POST CreateAppointment`, `PUT Update/{id}`, `DELETE DeleteAppointment/{id}`, `POST GetPagedAppointmentByFilter` (filtros: acolhido por id/nome, tipo, data, responsável, status, observações).

**Regras:**
`SistemaDeCadastro.APP/APP/AppointmentApp.cs`
```csharp
var patient = (await _patientRepository.GetPatientById(entity.PatientId)).FirstOrDefault();
if (patient == null || patient.InstitutionId != institutionId.Value)
{
    ret.ErrorMessage = "Paciente não encontrado para a instituição do usuário logado.";
    return ret;
}
var appointment = new Appointment { ..., InstitutionId = institutionId.Value };
```
O `InstitutionId` vem **sempre** do usuário logado. Na edição, trocar de acolhido exige que o novo seja da instituição; o `UserId` original não é alterado.

**Bordas honestas:**
- Não há validação de conflito de horário (dois agendamentos no mesmo horário para o mesmo acolhido são aceitos).
- Excluir um agendamento que tenha **pagamentos** falha pela FK `Restrict` com mensagem genérica (a exclusão do agendamento não apaga os pagamentos; só a exclusão do acolhido faz essa cascata).
- O front de criação envia a data com `toISOString()` (UTC), enquanto o módulo de medicação trabalha com "horário de parede" de São Paulo. Vale conferir como a data aparece após salvar — é um ponto de possível inconsistência de fuso entre módulos.
- Existe um modelo `CareService` ("atendimento") e DTOs dele, mas **não há controller** para ele.

### 5.13.2 Pagamentos (Payment)
**Problema:** registrar pagamentos ligados a um agendamento (valor, forma, data, status, id externo).

**Tela:** **não existe tela** no front (o `paymentsApi` não é usado por nenhuma view). O módulo existe só na API.

**Endpoints (`PaymentController`, `[Authorize]`):** `GET GetPaymentById?id=`, `GET GetAllPayments`, `POST CreatePayment`, `PUT Update/{id}`, `DELETE DeletePayment/{id}`.

**Regra:** o agendamento precisa ser da instituição (o pagamento é filtrado pela instituição do agendamento). Não há integração com gateway de pagamento; `ExternalTransactionId` é apenas um campo.

---

## 5.14 Funcionários, Departamentos e Vínculo acolhido-funcionário

### 5.14.1 Departamentos (Department)
**Problema:** organizar a equipe por setor (Enfermagem, Cozinha, Administração...).
**Tela:** `views/Departments/index.vue` (rota `/departamentos`).
**Endpoints (`DepartmentController`):** `GET GetDepartmentById?id=`, `GET GetAllDepartments`, `POST CreateDepartment`, `PUT Update/{id}`, `DELETE DeleteDepartment/{id}`, `POST GetDepartmentByFilter` (nome, descrição).
**Regras:** criado com `InstitutionId` do usuário logado. **Borda:** a exclusão **não verifica** se há funcionários no departamento; a FK bloqueia e o usuário vê a mensagem genérica.

### 5.14.2 Funcionários (Employee)
**Problema:** cadastrar a equipe que é responsável por prescrições, administrações e vínculos.
**Telas:** `views/Employees/index.vue`, `create.vue`, `details.vue`, `update.vue`.
**Endpoints (`EmployeeController`):** `GET GetEmployeeById/{id}`, `GET GetAllEmployees`, `POST CreateEmployee`, `PUT Update/{id}`, `DELETE DeleteEmployee/{id}`, `POST GetEmployeeByFilter` (nome, CPF, cargo, telefone, e-mail, departamento, admissão).

**Regras do Create:** instituição identificada; **departamento obrigatório** e da mesma instituição; CPF e telefone validados (quando preenchidos) e gravados só com números; `AdmissionDate = DateTime.Now` (data do cadastro, não uma data escolhida).

**Exclusão protegida:**
`SistemaDeCadastro.Infra/Repository/EmployeeRepository.cs`
```csharp
public async Task<bool> HasDependencies(long employeeId) =>
    await _context.PatientEmployees.AnyAsync(pe => pe.EmployeeId == employeeId)
    || await _context.MedicinePatientClinicalConditions.AnyAsync(m => m.ResponsibleEmployeeId == employeeId)
    || await _context.MedicationAdministrations.AnyAsync(a => a.EmployeeId == employeeId);
```
*Por quê:* um funcionário que já administrou doses faz parte do histórico clínico; apagá-lo destruiria a rastreabilidade.

**Bordas:** CPF de funcionário também tem índice único global no banco, sem checagem amigável na App (mesmo risco do CPF vazio descrito em 5.2). `AdmissionDate` usa o relógio do servidor, não São Paulo.

### 5.14.3 Vínculo acolhido-funcionário (PatientEmployee)
**Problema:** registrar que um funcionário é "cuidador de referência" de um acolhido (função, início e fim).
**Tela:** **não existe tela** (o `patientEmployeesApi` não é usado).
**Endpoints (`PatientEmployeeController`):** `GET GetPatientEmployeeById?id=`, `GET GetAllPatientEmployees`, `POST CreatePatientEmployee`, `PUT Update/{id}`, `DELETE DeletePatientEmployee/{id}`, `POST GetPagedPatientEmployeeByFilter`.
**Regra:** acolhido e funcionário precisam ser da instituição (`ValidateReferences`). Não há checagem de vínculo duplicado nem de datas (fim antes do início).

---

## 5.15 Dashboard e Home

### Home (`views/Home/index.vue`, rota `/home`)
Página de navegação com cartões dos módulos; ao clicar, navega pela rota nomeada. Não consulta a API.

### Dashboard (`views/dashboard/index.vue`, rota `/dashboard`)
Não há endpoint próprio de dashboard: a tela **compõe** dados de endpoints existentes.

| Cartão/área | Fonte | Como calcula |
|---|---|---|
| Pacientes ativos | `GET Patient/GetAllPatients` | conta ativos se houver campo de situação; senão, todos |
| Agendamentos hoje / próximos | `GET Appointment/GetAllAppointments` | conta os de hoje; mostra os 5 próximos não cancelados |
| Programadas hoje / Atrasadas / próximas 5 | `GET MedicationAdministration/GetMedicineReminders` | total de lembretes; atrasadas = minutos negativos |
| Últimas administrações / Administradas hoje | `POST GetPagedMedicationAdministrationByFilter` (5 registros) | ordena e conta |

**Bordas honestas (bom saber antes da banca):**
- "Administradas hoje" é contado **apenas entre os 5 registros** buscados; se houve 20 administrações hoje, o cartão mostra no máximo 5.
- "Programadas hoje" é o tamanho da lista de **lembretes**, que já **exclui** o que foi registrado; ou seja, na prática é "pendentes de hoje", não "programadas".
- "Hoje" no dashboard é o dia do **navegador** (o comentário do código diz isso), não necessariamente São Paulo.

---

## 5.16 Painel administrativo SaaS (AdminOverview)

### Problema
O dono da plataforma precisa acompanhar o negócio: faturamento, assinaturas, instituições ativas e indicadores de uso (doses, adesão).

### Telas (rotas `meta.superAdmin`; o router manda para `home` quem tem instituição)
- `views/AdminOverview/index.vue` (`/admin/overview`): KPIs, quatro gráficos (`RevenueTrendChart`, `SubscriptionMovementChart`, `RevenueByPlanChart`, `SubscriptionStatusChart`) e tabela de instituições (`InstitutionsTable.vue`), seletor de período.
- `views/AdminOverview/print.vue` (`/admin/overview/print`): versão de impressão. Busca **todas** as instituições dos filtros (de 100 em 100) e chama `window.print()` → "Salvar como PDF" do navegador.

### Endpoints (`AdminOverviewController`, classe inteira com `[Authorize(Policy = "SaasAdmin")]`)
| Verbo e rota | O que devolve |
|---|---|
| `GET api/AdminOverview/Kpis?period=` | KPIs |
| `GET RevenueTrend?period=` | faturamento mês a mês (sempre últimos 12 meses; o período é ignorado) |
| `GET SubscriptionMovement?period=` | novas × encerradas por mês |
| `GET RevenueByPlan?period=` | faturamento e contas por plano |
| `GET SubscriptionStatus` | contagem por situação |
| `GET Institutions?search=&status=&planId=&sort=&page=&perPage=` | tabela paginada |
| `GET Plans` | planos ativos (para filtro) |

### Regras
- **Período validado:** só `30d`, `90d` ou `12m`; qualquer outro valor vira `90d` (`NormalizePeriod` na `AdminOverviewApp`).
- **Comparação com período anterior** de mesmo tamanho (ex.: últimos 90 dias × 90 dias antes), com variação percentual (`null` se o anterior for zero, para não dividir por zero).
- **Status normalizados:** o banco tem textos variados ("Ativo", "active", "inadimplente"...); o repositório converte para `active`, `trial`, `past_due`, `canceling`.
- **Faturamento** = soma de `SubscriptionPayments` com status pago (`paid`, `pago`, `aprovado`, `approved`) e data de pagamento no período.
- **Visão global:** idosos e doses usam `IgnoreQueryFilters()` — é o único lugar de leitura que atravessa todas as instituições, por isso fica atrás da policy.
- **Doses no prazo:** tolerância de 60 minutos.

`SistemaDeCadastro.Infra/Repository/AdminOverviewRepository.cs`
```csharp
private const int OnTimeToleranceMinutes = 60;
...
OnTime = g.Count(m =>
    m.AdministeredDateTime != null
    && m.AdministeredDateTime <= m.ScheduledDateTime.AddMinutes(OnTimeToleranceMinutes)
    && (m.Status == null || !NotAdministeredStatuses.Contains(m.Status)))
```
- Agregações feitas **no banco** (`GROUP BY`/`COUNT`), sem trazer todas as administrações para a memória.

### Bordas honestas
- **Adesão = doses no prazo ÷ doses registradas**, e não ÷ doses **previstas**. Doses que ninguém registrou não entram no denominador, o que pode **inflar** a adesão. (O comentário do KPI fala em "previstas", mas o código conta registradas.)
- "No prazo" só tem limite superior: uma dose dada **muito antes** do horário conta como no prazo.
- Os cálculos usam `DateTime.Now` do servidor, não `NowSaoPaulo()`; em servidor UTC, os limites de mês/período ficariam deslocados 3 horas. (No container publicado esse risco é **mitigado**: o `Dockerfile` define `ENV TZ=America/Sao_Paulo`, então `DateTime.Now` já devolve o horário de São Paulo lá. O problema reaparece se a API rodar fora desse container, por exemplo localmente num servidor em UTC, por isso o ideal continua sendo usar `NowSaoPaulo()` em tudo.)
- A tabela de instituições é montada e paginada **em memória** (aceitável porque instituições são poucas, como o próprio comentário justifica).
- O "PDF" depende do navegador (impressão), não é gerado no servidor.

---

## 5.17 Instituições, Planos, Assinaturas e Pagamentos de assinatura

**Problema:** a base comercial do SaaS — quem é cliente (instituição), o que contratou (plano), a assinatura vigente e os pagamentos dela.

**Telas:** **não há telas de cadastro** desses quatro módulos. O front usa `institutionsApi` apenas para listar/ler instituições em `AdminAccounts` (escolher a instituição de uma conta) e em `Profile`. Os dados aparecem de forma agregada no painel (5.16). O gerenciamento é feito pela API (Swagger/Postman) ou direto no banco.

| Controller | Endpoints | Autorização |
|---|---|---|
| `InstitutionController` | `GET GetInstitutionById/{id}`, `GET GetAllInstitutions`, `POST CreateInstitution`, `PUT Update/{id}`, `DELETE DeleteInstitution/{id}` | `GetInstitutionById`: usuário da própria instituição ou SaasAdmin (`CanAccessInstitution`, senão 403); demais: SaasAdmin |
| `PlanController` | `GET GetPlanById?id=`, `GET GetAllPlans`, `POST CreatePlan`, `PUT Update/{id}`, `DELETE DeletePlan/{id}` | leitura: autenticado; escrita: SaasAdmin |
| `SubscriptionController` | `GET GetSubscriptionById`, `GET GetAllSubscriptions`, `POST CreateSubscription`, `PUT Update/{id}`, `DELETE DeleteSubscription/{id}`, `GET GetActiveSubscriptionByInstitution/{institutionId}` | SaasAdmin; a última aceita a própria instituição (`CanAccessInstitution`) |
| `SubscriptionPaymentController` | `GET GetSubscriptionPaymentById`, `GET GetAllSubscriptionsPayment`, `POST CreateSubscriptionPayment`, `PUT Update/{id}`, `DELETE DeleteSubscriptionPayment/{id}` | classe inteira SaasAdmin |

**Regra de acesso cruzado** (impede uma ILPI de ler dados comerciais de outra):
`SistemaDeCadastro/Controller/V1/InstitutionController.cs`
```csharp
var claim = user.FindFirst("institutionId")?.Value ?? user.FindFirst("InstitutionId")?.Value;
if (long.TryParse(claim, out var ownInstitutionId))
    return ownInstitutionId == institutionId;
return (await authorizationService.AuthorizeAsync(user, "SaasAdmin")).Succeeded;
```

**Outras regras:** telefone da instituição validado; CNPJ com índice único no banco (sem validação de dígitos na App); assinatura criada com `StartDate = DateTime.Now`, `EndDate = null`, status `"Ativo"`; "assinatura ativa" = status `active/ativo/ativa`, a mais recente.

**Limitações honestas:**
- `Plan.MaxPatients` e `Plan.MaxUsers` são **gravados mas não aplicados**: nada impede cadastrar mais acolhidos/usuários que o plano permite.
- Não há bloqueio de acesso por assinatura vencida/inadimplente (o login não consulta a assinatura).
- Não há integração com gateway (os campos `External...Id` existem para uma integração futura).
- As mensagens da `SubscriptionApp` dizem "Pagamento ... criado/atualizado" (texto copiado do módulo de pagamento).
- Excluir instituição/plano com dependentes cai na FK `Restrict` (mensagem genérica).

---

## 5.18 Contas de acesso (LoginAccount) e Permissões

### 5.18.1 Contas de acesso
**Problema:** quem pode entrar no sistema, com qual papel e em qual instituição.

**Telas:** `views/AdminAccounts/index.vue` e `Create.vue` (rotas `/admin/accounts*`, só admin da plataforma no front); `views/Profile/index.vue` (o próprio usuário edita nome/e-mail).

**Endpoints (`LoginAccountController`):** `POST Login`, `POST ForgotPassword`, `POST ResetPassword` (anônimos, cobertos no capítulo de segurança); `GET GetLoginAccountById/{id}`, `GET GetAllLoginAccounts`, `POST CreateLoginAccount`, `PUT Update/{id}`, `DELETE DeleteLoginAccount/{id}` (`[Authorize]`, com regras na App).

**Três níveis de poder, decididos na App** (contas **não** usam `HasQueryFilter`, porque outras entidades têm navegação obrigatória para elas):
`SistemaDeCadastro.APP/APP/LoginAccountApp.cs`
```csharp
// Pode administrar a conta (alterar papel/status, apagar).
private bool CanManage(LoginAccount account) =>
    IsPlatformAdmin ||
    (IsInstitutionAdmin && account.InstitutionId == _currentUser.InstitutionId);

private bool CanView(LoginAccount account) => CanManage(account) || IsOwnAccount(account);
```
| Quem | Vê | Pode alterar papel/status/senha e excluir |
|---|---|---|
| Admin da plataforma (Administrador sem instituição) | todas | todas |
| Admin de instituição | as da sua instituição | as da sua instituição |
| Demais | só a própria | não (edita só nome/e-mail) |

**Regras de criação:** só administradores criam; e-mail, senha **forte** (`PasswordValidator`) e nome obrigatórios; e-mail único; senha com **hash BCrypt**; admin de instituição sempre cria na **própria** instituição (nunca "sem instituição", o que criaria um admin da plataforma); `Id` e `UserId` recebem o mesmo valor. As respostas usam um DTO que **nunca** traz o `PasswordHash`.

**Edição parcial:** campo ausente mantém o valor atual (antes, um envio sem `active` reativava a conta — o comentário registra essa correção).

### 5.18.2 Permissões (AvailablePermission e UserPermission)
**O que existe:** CRUD de "permissões disponíveis" (nome, descrição, módulo, ativa) e de "permissões do usuário" (usuário × permissão × data). Endpoints em `AvailablePermissionController` (leitura autenticada, escrita SaasAdmin) e `UserPermissionController` (classe inteira SaasAdmin).

**O que NÃO existe (diga com honestidade):** essas permissões **não são verificadas em nenhum lugar** da autorização. O controle de acesso real é feito por: `[Authorize]`, policy `SaasAdmin`, papel `Administrador` e o filtro de instituição. Também **não há tela** que use esses endpoints. É uma estrutura preparada para um controle fino (por módulo) que ainda não foi ligado.

---

## 5.19 Assistente interno (InternalAssistant)

### Problema
Responder perguntas rápidas da equipe em linguagem simples ("Quais medicamentos estão atrasados?") sem navegar por várias telas.

### Tela
`views/InternalAgent/index.vue` (rota `/internal-agent`): chat com seletor **opcional** de acolhido e quatro perguntas prontas:
```js
'Quais medicamentos estão atrasados hoje?',
'Quais medicamentos estão vinculados a este paciente?',
'Quais administrações foram feitas hoje?',
'Resumo do dia.',
```
O front envia `{ patientId (ou null), question, referenceDate: new Date().toISOString() }`.

### Endpoint
`POST api/InternalAssistant/Ask` (`[Authorize]`) → `InternalAssistantApp.Ask`.

### Chama uma IA/LLM? **Não.**
É um assistente **baseado em regras e palavras-chave**. Não há chamada a OpenAI, Gemini, Anthropic nem a qualquer API externa (a única integração HTTP externa do backend é a ViaCEP). O comentário do controller confirma: *"baseado em regras, sem IA externa"*.

Funcionamento:
1. **Normaliza o texto:** minúsculas e remoção de acentos (Unicode FormD + remoção das marcas), para "Atrasados", "atrasados" e "atrasádos" casarem igual.
2. **Escolhe a resposta nesta ordem:**

`SistemaDeCadastro.APP/APP/InternalAssistantApp.cs`
```csharp
if (IsDelayedMedicinesQuestion(question))          // contém "atrasado"
    answer = await AnswerDelayedMedicinesQuestion(dto);
else if (dto.PatientId != 0)                        // atenção: ver "bugs" abaixo
    answer = await AnswerPatientMedicineQuestion(dto);
else if (IsTodayAdministrationsQuestion(question))
    answer = await AnswerTodayAdministrationsQuestion(dto);
else if (IsDailySummaryQuestion(question))
    answer = await AnswerDailySummaryQuestion(dto);
else
    answer = "Ainda não consigo responder essa pergunta. ...";
```
3. Cada resposta é uma **consulta LINQ** ao banco, formatada como texto com `StringBuilder`.

### Como limita os dados à instituição
A App recebe o `SistemaDeCadastroContext` por injeção e consulta `context.Patients`, `context.MedicinePatientClinicalConditions` etc. Como o **filtro global por instituição está no próprio contexto**, todas essas consultas já vêm restritas à ILPI do usuário logado — sem nenhum `Where(InstitutionId == ...)` manual. Mesmo que alguém envie um `patientId` de outra instituição, a consulta não encontra o acolhido ("Não encontrei medicamentos vinculados a esse acolhido."). E como **nenhum dado sai do servidor** para terceiros, não há risco de vazamento para um provedor de IA.

### Bugs reais (é melhor você saber antes da banca)
1. **Ramo do acolhido "engole" as outras perguntas.** `PatientId` é `long?`; quando o front manda `null`, a expressão `null != 0` é **verdadeira** em C#. Resultado: sem acolhido selecionado, qualquer pergunta que não fale de "atrasado" cai no ramo do acolhido e responde "Selecione um acolhido...". Com acolhido selecionado, qualquer pergunta (exceto "atrasado") devolve os medicamentos dele. Na prática, **"Resumo do dia" e "administrações de hoje" nunca são alcançados pela tela**. Correção: `else if (dto.PatientId is > 0 && IsPatientMedicineQuestion(question))` (o método `IsPatientMedicineQuestion` existe, mas não é chamado).
2. **A pergunta pronta nº 3 não casa com as palavras-chave:** normalizada, ela vira "quais administracoes foram feitas hoje?", que não contém "administracoes feitas hoje".
3. **Fuso:** usa `DateTime.Now` (relógio do servidor), não `NowSaoPaulo()`; e o `referenceDate` chega do front em UTC (`toISOString()`), então perto da meia-noite o "hoje" pode virar o dia seguinte.
4. **Critérios diferentes dos lembretes:** "atrasados" desconta só registros com horário administrado e compara o horário previsto **exato** por acolhido (não por prescrição); o resumo conta como atrasados todos os horários passados, **sem descontar** o que já foi dado.

---

## 5.20 Manutenção (limpezas globais e contagens)

### Problema
Operações de suporte da plataforma: ver o volume de dados e "limpar" ambientes (ex.: zerar dados de teste/demonstração).

### Tela
`views/AdminMaintenance/index.vue` (`/admin/maintenance`, só admin da plataforma). Mostra contadores e três ações destrutivas, cada uma exigindo **digitar uma palavra de confirmação** (`APAGAR` ou `ZERAR`) e explicando o que remove e o que mantém.

### Endpoints
| Verbo e rota | App / Repository | Efeito |
|---|---|---|
| `GET api/Maintenance/Summary` | `MaintenanceApp.GetSummary` / `MaintenanceRepository.GetSummary` | um `COUNT` por tabela, todas as instituições |
| `DELETE api/MedicinePatientClinicalCondition/DeleteAll` | `DeleteAllScheduledMedicinesGlobal` / `DeleteAllGlobal` (MPCC e administrações) | apaga **todas** as prescrições e administrações |
| `DELETE api/Maintenance/DeleteAllPatients` | `DeleteAllPatients` | apaga todos os acolhidos e dependentes |
| `DELETE api/Maintenance/ResetSystemData` | `ResetSystemData` | o anterior + funcionários, departamentos e medicamentos |

### Regras
**Defesa em profundidade:** policy `SaasAdmin` no controller **e** checagem `IsPlatformAdmin` na App.
`SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs`
```csharp
if (!_currentUserService.IsPlatformAdmin)
{
    ret.ErrorMessage = "Apenas o administrador da plataforma pode executar esta operação.";
    return ret;
}
await _patientRepository.ExecuteInTransaction(async () =>
{
    administracoesRemovidas = await _medicationAdministrationRepository.DeleteAllGlobal();
    programadosRemovidos = await _repo.DeleteAllGlobal();
    // ExecuteDelete nao passa pela auditoria automatica do SaveChanges:
    // registra explicitamente quem fez a limpeza e quanto foi apagado.
    if (_currentUserService.UserId.HasValue)
        await _repo.LogGlobalCleanup(...);
});
```
- **Ordem filhos → pais** (FKs `Restrict`): administrações, prescrições, condições, pagamentos, agendamentos, vínculos, responsáveis, acolhidos; no reset, depois funcionários, departamentos e medicamentos.
- **`IgnoreQueryFilters()` + `ExecuteDeleteAsync()`**: alcance global e um único `DELETE` por tabela (rápido).
- **Tudo ou nada:** transação em cada operação.
- **Log explícito**, porque `ExecuteDelete` não passa pelo `SaveChanges` auditado.
- **Tabelas legadas** (`atendimentos`, `acolhido_doenca`) da primeira versão do banco são esvaziadas antes, se existirem, porque ainda teriam FKs para acolhidos. O nome da tabela vem de uma lista fixa (não de entrada do usuário), então não há risco de SQL injection no `ExecuteSqlRawAsync`.
- **Mantém:** contas de acesso, instituições, planos, assinaturas, tipos sanguíneos, catálogo de condições e os logs.

**Borda:** se `UserId` não estiver no token, a limpeza roda **sem** gerar log (o `if` pula o registro).

---

## 5.21 Logs de acesso (auditoria)

**Problema:** saber **quem fez o quê e quando** — requisito importante em saúde (rastreabilidade de quem registrou ou alterou uma dose).

**Tela:** `views/AdminLogs/index.vue` (`/admin/logs`, admin da plataforma no front), com filtros por usuário, e-mail, ação e dia.

**Endpoints (`AccessLogController`):** `POST GetAccessLogsByFilter` (autenticado; o filtro global faz cada instituição ver só os logs dos próprios usuários), `GET GetAccessLogById`, `GET GetAllAccessLogs` (os mais recentes, limitados por `MaxRecentLogs`), e `POST CreateAccessLog`, `PUT Update/{id}`, `DELETE DeleteAccessLog/{id}` restritos a SaasAdmin.

**Como os logs nascem:** automaticamente no `SaveChangesAsync` do contexto.
`SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs`
```csharp
var pending = CollectPendingAudits(acceptAllChangesOnSuccess);
var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
if (pending.Count > 0)
{
    var logs = AddAuditLogs(pending);
    try { await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken); }
    catch (Exception ex) { DiscardAuditLogs(logs, ex); }
}
```
- Antes de salvar, guarda o que mudou (depois do save os valores originais se perdem).
- Registra criação, alteração (campos antigo → novo) e exclusão, com nomes amigáveis ("Acolhido", "Medicamento programado"...).
- Campos sensíveis (password, senha, hash, token, secret) têm o **valor omitido**.
- Se gravar o log falhar, a alteração do usuário **continua salva** (escolha consciente: não perder o trabalho do usuário por falha de log).

**Limitações honestas:**
- Sem usuário logado não há log — o **próprio login** (e falhas de login) não gera registro em `log_acesso` (o comentário do código diz isso).
- O admin da plataforma pode **editar e apagar** logs pela API, o que enfraquece a garantia de "trilha imutável".

---

## 5.22 Tratamento de fuso horário (America/Sao_Paulo)

### Por que isso importa
O backend roda em contêiner (o código cita Cloud Run), cujo relógio normalmente está em **UTC** (o `Dockerfile` deste projeto define `TZ=America/Sao_Paulo`, mas o código de medicação não depende disso: usa `NowSaoPaulo()`, que funciona em qualquer servidor). Às 21:00 em Brasília, o servidor acha que são 00:00 do **dia seguinte**. Sem tratamento:
- o lembrete das 08:00 apareceria com 3 horas de diferença;
- doses registradas à noite cairiam no dia seguinte no relatório;
- "atrasado" seria calculado errado.

### Como o sistema resolve
`SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`
```csharp
foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" })
{
    try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
    catch (TimeZoneNotFoundException) { }
    catch (InvalidTimeZoneException) { }
}
// Ultimo recurso: offset fixo de Brasilia (-03:00).
return TimeZoneInfo.CreateCustomTimeZone("America/Sao_Paulo_Fixed", TimeSpan.FromHours(-3), ...);
...
public static DateTime NowSaoPaulo()
{
    return DateTime.SpecifyKind(ConvertUtcToWallClock(DateTime.UtcNow), DateTimeKind.Unspecified);
}
```
- **Dois ids** porque Linux usa o padrão IANA (`America/Sao_Paulo`) e Windows usa `E. South America Standard Time`; sem isso o app quebraria em um dos ambientes.
- **Fallback −03:00** se o sistema não tiver a base de fusos (o Brasil não tem horário de verão desde 2019).
- **"Horário de parede"**: as datas de medicação são guardadas como o relógio da parede em São Paulo (sem fuso), porque é assim que a equipe pensa ("o remédio das 8h").
- **Na saída**, lembretes, histórico e relatório enviam `DateTimeOffset` com `-03:00` (`ToSaoPauloOffset`), para o navegador interpretar o instante corretamente sem "adivinhar" o fuso.
- **No front**, o registro de administração evita `toISOString()` para não converter para UTC.

### Onde o fuso NÃO é tratado (inconsistências reais)
`DateTime.Now` (relógio do servidor) ainda aparece em: `CreatedAt` do acolhido, `AdmissionDate` do funcionário, `DiagnosisDate` padrão, `StartDate` da assinatura, `CreatedAt` da instituição, `LastLogin`, **todo o `AdminOverviewRepository`** e **todo o `InternalAssistantApp`**. O padrão correto já existe (`NowSaoPaulo()`); falta aplicá-lo nesses pontos. (No container publicado esse risco é **mitigado**: o `Dockerfile` define `ENV TZ=America/Sao_Paulo`, então `DateTime.Now` já devolve o horário de São Paulo lá. O problema reaparece se a API rodar fora desse container, por exemplo localmente num servidor em UTC, por isso o ideal continua sendo usar `NowSaoPaulo()` em tudo.)

---

## 5.23 Resumo das limitações encontradas (para você não ser pega de surpresa)

| # | Onde | O que acontece | Como corrigir |
|---|---|---|---|
| 1 | `PatientApp.CreatePatient` | Cadastro sem transação; pode deixar acolhido parcial | `ExecuteInTransaction` + validar "medicamento sem condição" antes de gravar |
| 2 | `InternalAssistantApp.Ask` | `PatientId != 0` é verdadeiro para `null`; resumo e "administrações de hoje" inalcançáveis | `PatientId is > 0` e usar `IsPatientMedicineQuestion` |
| 3 | Assistente / AdminOverview | `DateTime.Now` em vez de São Paulo | Trocar por `DateTimeUtils.NowSaoPaulo()` |
| 4 | Índice único de CPF | CPF vazio `''` repetido e unicidade global × por instituição | Gravar `NULL` quando vazio; índice (InstitutionId, Cpf) |
| 5 | Adesão no painel | Divide por doses registradas, não previstas | Calcular previstas a partir das prescrições |
| 6 | Dashboard | "Administradas hoje" contado em 5 registros | Endpoint de contagem ou filtro por data |
| 7 | Permissões | CRUD existe mas não é usado na autorização | Policy por permissão ou remover |
| 8 | Planos | `MaxPatients`/`MaxUsers` não aplicados | Checar no Create de acolhido/conta |
| 9 | Delete de administração | Aceita `GET` | Só `DELETE` |
| 10 | Updates de prescrição/administração | Não checam duplicado | Reaproveitar a regra do Create |
| 11 | Remoção de prescrição | Apaga o histórico de doses | Encerrar (`EndDate`) em vez de excluir |
| 12 | Duplicados | "Consulta e insere" sem índice único | Índice único no banco |

---

## 5.24 Perguntas prováveis da banca

**1. Como o sistema sabe qual é a próxima dose?**
Cada prescrição tem um horário do dia (`AdministrationTime`). O método `GetMedicineReminders` pega "agora" no fuso de São Paulo, busca as prescrições vigentes hoje (início ≤ hoje, fim ≥ hoje ou nulo) e calcula `próxima dose = data de hoje + AdministrationTime`. Depois retira as que já têm registro hoje para a mesma prescrição e acolhido, calcula os minutos restantes (negativo = atrasado) e ordena da mais urgente para a menos urgente. O campo "frequência" é só informativo: um remédio de 3x ao dia é cadastrado como três prescrições em horários diferentes.

**2. O que impede registrar a mesma dose duas vezes?**
No `Create` da administração, antes de gravar, o sistema procura um registro da **mesma prescrição**, do **mesmo acolhido**, com horário previsto **no mesmo minuto** (janela `[hh:mm, hh:mm+1)`). Se existir, recusa com "Já existe esse medicamento cadastrado nesse horário.". Como o front envia o previsto como "data + horário planejado", isso equivale a uma dose por prescrição por dia. Além disso, a dose some da tela de lembretes assim que é registrada. Limitação: é uma checagem na aplicação, sem índice único no banco; o ideal seria acrescentar esse índice para cobrir requisições simultâneas.

**3. Por que o cadastro do acolhido é uma transação?**
Resposta honesta: **a edição e a exclusão são transacionais; o cadastro, no código atual, não é**. A edição usa `ExecuteInTransaction`: dados pessoais, responsáveis, condições, medicamentos e remoções são gravados juntos ou nada é gravado — se a etapa de medicamentos falhar, não fica um acolhido com responsáveis atualizados e remédios antigos. A exclusão também apaga tudo numa transação e num único `SaveChanges`. No cadastro, cada `Create` faz seu próprio `SaveChanges`; as validações (CPF, telefone, referências) vêm antes para reduzir o risco, mas um erro no meio pode deixar um acolhido parcial. A correção é envolver o cadastro no mesmo `ExecuteInTransaction` que já existe.

**4. Como funciona o relatório diário?**
Para a data escolhida (padrão: hoje em São Paulo) e, opcionalmente, um acolhido, o sistema lista **todas as prescrições vigentes** naquele dia, não só o que foi registrado. Para cada uma, procura registros do dia: se há dose dada → "Administrado"; se há registro de recusa/cancelamento → "Não administrado"/"Cancelado"; se não há registro → "Atrasado" (horário já passou) ou "Pendente" (ainda não chegou). A decisão de "dose dada" usa a classe `MedicationStatus`, a mesma dos lembretes e do painel. A versão de impressão abre `window.print()`, e o PDF é gerado pelo "Salvar como PDF" do navegador.

**5. O que o assistente interno faz e como protege os dados?**
É um assistente por **regras e palavras-chave**, sem IA externa: normaliza a pergunta (minúsculas, sem acento), identifica o assunto (atrasados, medicamentos de um acolhido, administrações de hoje, resumo do dia) e executa uma consulta LINQ, devolvendo texto. A proteção vem do filtro global por instituição no `DbContext`: toda consulta do assistente já é restrita à ILPI do usuário logado, e nenhum dado é enviado a terceiros. Conheço uma limitação: a condição `PatientId != 0` é verdadeira quando o id vem nulo, o que faz o ramo do acolhido capturar as perguntas de resumo; a correção é `PatientId is > 0`.

**6. Como uma instituição é impedida de ver os dados de outra?**
Por três camadas: (a) `HasQueryFilter` no contexto, que acrescenta "instituição = a do token" em toda consulta (e, sem instituição no token, usa −1, que não devolve nada); (b) as Apps gravam `InstitutionId` sempre a partir do token, nunca do corpo da requisição; (c) as Apps validam todos os ids recebidos (acolhido, medicamento, funcionário) com repositórios já filtrados, devolvendo "não encontrado para a instituição". Para dados comerciais, `CanAccessInstitution` devolve 403 se o id não for da própria instituição.

**7. Por que o sistema usa o fuso de São Paulo e não `DateTime.Now`?**
Porque o servidor roda em UTC. `DateTime.Now` às 21:00 de Brasília retornaria 00:00 do dia seguinte, deslocando lembretes, atrasos e o relatório. `DateTimeUtils.NowSaoPaulo()` converte o UTC para o horário de parede de São Paulo, com fallback de id Linux/Windows e de offset fixo −03:00. Na saída, as datas vão com `-03:00` explícito. Reconheço que alguns módulos (painel administrativo, assistente, datas de criação) ainda usam `DateTime.Now`.

**8. Por que uma dose "Não administrada" não tem horário de administração?**
Porque todas as regras de "dose dada" (relatório, adesão) consideram que existe horário administrado. Se uma recusa tivesse horário, contaria como dose dada. Por isso, no registro e na edição, status de não administração força `AdministeredDateTime = null`, e a regra única `MedicationStatus.WasGiven` exige "não é status de não-administrado E (tem horário OU status diz administrado)".

**9. Se a dose foi recusada, por que ela some dos lembretes?**
Porque o lembrete existe para indicar o que ainda **precisa de decisão**. Qualquer registro do dia (dado, recusado ou cancelado) significa que a equipe já tratou aquela dose. A diferença entre dada e não dada aparece no relatório diário e no histórico.

**10. O que acontece com uma dose de ontem que ninguém registrou?**
Ela não aparece mais nos lembretes de hoje (eles só calculam o dia atual). Ela aparece como "Atrasado" no relatório diário quando se escolhe a data de ontem. Não existe hoje um status "perdida" nem notificação automática; isso seria uma evolução (um job agendado).

**11. Por que existe a regra "mesmo medicamento no mesmo horário" na prescrição?**
Para evitar lembretes duplicados e risco de dose dupla. Ela bloqueia o mesmo medicamento, no mesmo horário, para o mesmo vínculo acolhido + condição. Horários diferentes são permitidos, que é como se representa um remédio tomado várias vezes ao dia. A edição do acolhido aplica a mesma ideia: um medicamento sem id igual a um existente (mesmo remédio e horário) é atualizado em vez de duplicado.

**12. Como funciona a edição do acolhido quando o usuário remove um responsável ou um remédio na tela?**
O front envia sempre as listas completas. A App compara com o banco: item com id é atualizado, sem id é criado, e o que existe no banco mas não veio é excluído. Uma lista `null` significa "não mexer". Antes de gravar, impede remover uma condição clínica mantendo os remédios dela. Tudo roda numa transação, e as exclusões apagam também as administrações dos remédios removidos, por causa das chaves estrangeiras `Restrict`.

**13. Por que o banco usa `DeleteBehavior.Restrict` e não cascata?**
Para que nenhuma exclusão apague dados clínicos "sem querer". Com `Restrict`, o banco recusa apagar um registro pai que ainda tenha filhos; a aplicação precisa apagar os dependentes explicitamente e na ordem certa (como em `DeletePatientWithDependencies`). Para funcionários e medicamentos em uso, a App bloqueia a exclusão com uma mensagem clara, preservando o histórico.

**14. Por que o catálogo de condições clínicas é global e só o admin da plataforma edita?**
Para padronizar a nomenclatura entre instituições e permitir filtros e indicadores consistentes. A escrita é protegida pela policy `SaasAdmin` no controller e reforçada no fluxo de prescrição, onde o usuário comum só pode reaproveitar uma condição existente. Já o catálogo de **medicamentos** é por instituição, porque cada ILPI trabalha com seus próprios produtos e apresentações.

**15. Como o painel administrativo calcula os indicadores?**
O `AdminOverviewRepository` usa o período (30d, 90d ou 12m; inválido vira 90d) e compara com o período anterior de mesmo tamanho. Faturamento é a soma dos pagamentos de assinatura com status pago; assinaturas ativas são instituições distintas com status ativo e sem fim vencido; idosos e doses usam `IgnoreQueryFilters` para a visão global; "no prazo" é até 60 minutos depois do previsto. As contagens são feitas no banco com `GROUP BY`/`COUNT`. A limitação que conheço é que a adesão divide pelas doses registradas, e não pelas previstas.

**16. Como o PDF é gerado?**
Não há geração de PDF no servidor. As páginas `/admin/overview/print` e `/daily-medication-report/print` usam um layout limpo, carregam todos os dados (o painel busca as instituições de 100 em 100) e chamam `window.print()`; o usuário escolhe "Salvar como PDF". O título da aba é trocado para servir de nome do arquivo. Vantagem: sem dependência extra e com o mesmo visual da tela. Desvantagem: depende do navegador.

**17. Quem pode apagar todos os dados e como isso é protegido?**
Só o administrador da plataforma: a policy `SaasAdmin` exige papel administrativo **e** ausência de instituição no token, e a App verifica de novo `IsPlatformAdmin` (defesa em profundidade). A tela exige digitar "APAGAR" ou "ZERAR". As operações rodam em transação, apagam filhos antes de pais e registram explicitamente no log quem fez e quantos registros foram removidos, porque `ExecuteDeleteAsync` não passa pela auditoria automática.

**18. Como o sistema registra quem alterou um dado?**
O `SaveChangesAsync` do contexto foi sobrescrito: antes de salvar, coleta as entidades criadas/alteradas/excluídas; depois, grava em `log_acesso` o usuário do token, a ação, a data/hora, o IP e os campos alterados (antigo → novo), escondendo valores sensíveis. Fica centralizado, então nenhuma tela precisa lembrar de gravar log. Se o log falhar, a alteração do usuário é mantida.

**19. As permissões cadastradas controlam o acesso?**
Não. As tabelas e os endpoints de permissões existem, mas a autorização real é feita por `[Authorize]`, policy `SaasAdmin`, papel `Administrador` e filtro de instituição. As permissões por módulo são uma estrutura preparada para uma evolução futura.

**20. O que acontece se o funcionário responsável for excluído?**
A exclusão é bloqueada se ele tiver vínculos com acolhidos, prescrições ou administrações (`HasDependencies`), com a mensagem "Não é possível excluir o funcionário...". Isso preserva a rastreabilidade de quem era responsável por cada dose.

---

# 6. Front-end e o CRUD de ponta a ponta

Este capítulo explica **como a tela que o usuário vê conversa com o banco de dados**. Primeiro apresentamos as tecnologias do front-end e como ele está organizado; depois seguimos um cadastro real — **Departamentos** — do clique do usuário até a linha gravada no MySQL e de volta à tela. Tudo aqui foi conferido no código: o front fica em `D:\TCC\TCC\frontSistemaDeCadastro` e o back em `D:\TCC\TCC\Backend\SistemaDeCadastro2.0`. Onde o código tem limitações, elas aparecem explicitamente, porque é melhor você conhecê-las antes da banca do que ser surpreendida por elas.

---

## 6.1 A pilha tecnológica (e o porquê de cada escolha)

As versões abaixo saíram do `package.json` do front.

| Tecnologia | Versão | Papel no sistema | Por que foi usada |
|---|---|---|---|
| **Vue 3** | 3.5.13 | Framework de interface (componentes reativos) | Curva de aprendizado suave, templates parecidos com HTML, reatividade automática |
| **Composition API + `<script setup>`** | (parte do Vue 3) | Forma de escrever a lógica de cada tela | Código mais curto, lógica agrupada por assunto, variáveis do script ficam disponíveis direto no template |
| **Vuetify** | 3.7.7 | Biblioteca de componentes visuais (Material Design) | Tabelas, formulários, diálogos, stepper, menus prontos e responsivos, com validação embutida |
| **Vite** | 6.0.11 | Servidor de desenvolvimento e empacotador (build) | Inicia em segundos, recarrega a tela ao salvar (HMR), gera um build otimizado |
| **vue-router** | 4.5.0 | Rotas da SPA (qual tela abre em qual URL) | Roteador oficial do Vue; permite guardas de navegação (login) |
| **axios** | 1.7.9 | Cliente HTTP (chamadas à API) | Interceptors (para colocar o token JWT e tratar o 401 em um lugar só), JSON automático |
| **vue3-toastify** | ^0.2.8 | Mensagens flutuantes ("toasts") de sucesso/erro | Feedback rápido ao usuário sem bloquear a tela |
| **ApexCharts** (`apexcharts` 4.3.0 + `vue3-apexcharts` 1.8.0) | — | Gráficos do Painel Administrativo | Gráficos interativos (área, barras, donut) configurados por objeto JavaScript |

**Origem em template.** O `package.json` se chama `"prime-dash"` (versão 2.3.0) e o projeto traz estruturas típicas de um template comercial de painel administrativo para Vuetify: `appConfig.js` com *skins* (`classic | modern | decent | bordered`), menu vertical/horizontal, i18n, alias `@axios`, além de várias dependências que **as telas do sistema não usam** (por exemplo `chart.js`/`vue-chartjs`, FullCalendar, video.js; Pinia está registrado, mas não existe nenhum `defineStore` no projeto). Isso é normal e é bom dizer à banca: *"partimos de um template de dashboard em Vuetify para ganhar o layout base (menu, barra superior, tema claro/escuro) e construímos em cima dele as telas e a integração com a API"*.

### SPA versus páginas renderizadas no servidor

- **Páginas renderizadas no servidor** (ex.: PHP tradicional, ASP.NET MVC com Razor): a cada clique o navegador pede uma página HTML inteira nova ao servidor.
- **SPA (Single Page Application)**: o navegador baixa **uma única página** (`index.html`) e o JavaScript do Vue. A partir daí, trocar de tela é só o JavaScript trocar componentes; o servidor é consultado apenas para **dados** (JSON), via API REST.

Por que SPA aqui? Separa claramente as responsabilidades (o front cuida da interface, o back .NET cuida das regras e dos dados), deixa a navegação mais rápida (não recarrega a página inteira) e permite hospedar cada parte onde faz mais sentido: o front, que são arquivos estáticos, na **Vercel**; a API no **Google Cloud Run** (a URL `...southamerica-east1.run.app` aparece em `src/api/urls.js`).

O próprio `index.html` mostra isso: é praticamente uma `<div id="app">` vazia, que o Vue preenche.

```js
// src/main.js
const app = createApp(App)

// Registra Vuetify, o router (rotas e guard de autenticação), o i18n e o Pinia
// (ver plugins/vuetify/index.js) e depois monta a aplicação na div #app do index.html.
registerPlugins(app)
app.mount('#app')
```

```js
// src/plugins/vuetify/index.js
export function registerPlugins(app) {
  loadFonts()
  app
    .use(vuetify)
    .use(router)
    .use(i18n)
    .use(createPinia())
}
```

> Detalhe: `createApp`, `ref`, `computed` etc. aparecem sem `import` em alguns arquivos porque o `vite.config.js` usa o plugin **unplugin-auto-import** (`imports: ['vue', 'vue-router']`), que importa essas funções automaticamente.

### Composition API e `<script setup>` em uma frase

Na Composition API, a lógica de uma tela é escrita como **funções e variáveis reativas** (`ref`, `computed`, `onMounted`...) dentro de `<script setup>`. Tudo que é declarado ali fica automaticamente disponível no `<template>`. Na API antiga (Options API) a mesma tela seria dividida em blocos fixos (`data`, `methods`, `computed`, `mounted`), espalhando um mesmo assunto por vários lugares.

---

## 6.2 Estrutura do projeto, layouts e rotas

### Pastas e papéis

| Pasta / arquivo | Papel |
|---|---|
| `src/main.js` | Ponto de entrada: cria o app Vue e registra plugins |
| `src/App.vue` | Componente raiz: escolhe o **layout** conforme a rota |
| `src/router/index.js` | Lista de rotas e **guard** de autenticação (`beforeEach`) |
| `src/auth.js` | Login, logout e leitura da sessão (token JWT no `sessionStorage`) |
| `src/api/` | Camada de acesso à API: `api-service.js` (axios + interceptors), `urls.js` (endereço da API) e **um arquivo por recurso** (`departments-api.js`, `employees-api.js`, `patients-api.js`...) |
| `src/views/` | As telas, uma pasta por módulo (`Departments`, `Employees`, `Patients`, `AdminOverview`...) |
| `src/layouts/` | `default.vue` (com menu lateral e barra) e `blank.vue` (tela limpa) + componentes do menu |
| `src/menus/vertical.js` | Itens do menu lateral |
| `src/components/` | Componentes reaproveitáveis (logo, troca de tema, menu do usuário, "voltar ao topo") |
| `src/utils/` | Funções puras: `apiResponse.js` (tratar respostas), `validators.js` (CPF, CEP, telefone), `dailyMedicationReport.js`, `medicationTime.js` |
| `src/plugins/` | Configuração do Vuetify (tema, ícones, padrões), i18n, fontes |
| `src/styles/` | SCSS global, skins e sobrescritas do Vuetify |
| `vercel.json` | Regras de hospedagem: reescrita para SPA e cabeçalhos de segurança |

### Layouts: `content` versus `blank`

Cada rota diz, no seu `meta.layout`, qual "moldura" usar. O `App.vue` lê isso e renderiza o layout certo:

```js
// src/App.vue
const resolveLayoutVariant = computed(() => {
  if (route.currentRoute.value.meta.layout === 'content')
    return Default
  if (route.currentRoute.value.meta.layout === 'blank')
    return Blank

  return false
})
```

- **`content` → `layouts/default.vue`**: menu lateral (`VerticalNav`), barra superior (`Navbar`), rodapé e a área de conteúdo. Repare que esses elementos têm a classe `d-print-none` (do Vuetify), ou seja, **somem na impressão**.
- **`blank` → `layouts/blank.vue`**: só o `<RouterView>`, sem nada em volta. Usado no login, no "esqueci a senha", na página 404 e nas **páginas de impressão/PDF**.

### Rotas com `meta`

```js
// src/router/index.js
{
  path: '/departamentos',
  name: 'departamentos',
  component: () => import('@/views/Departments/index.vue'),
  meta: { requiresAuth: true, layout: 'content', },
},
...
{
  path: '/admin/overview',
  name: 'admin-overview',
  component: () => import('@/views/AdminOverview/index.vue'),
  meta: { requiresAuth: true, superAdmin: true, layout: 'content', },
},
```

- `component: () => import(...)` é **carregamento sob demanda** (*lazy loading*): o código de cada tela vira um arquivo JS separado e só é baixado quando o usuário entra nela. A primeira carga fica mais leve.
- `requiresAuth: true`: exige usuário logado.
- `superAdmin: true`: exclusiva do administrador da plataforma (usuário **sem** `institutionId`).
- A última rota, `/:pathMatch(.*)*`, captura qualquer caminho desconhecido e mostra a página 404.

### O guard `beforeEach`

```js
// src/router/index.js
router.beforeEach(to => {
  const isLoggedIn = auth.loggedIn()

  if (to.meta?.requiresAuth && !isLoggedIn)
    return { name: 'login', query: { redirect: to.fullPath } }

  if (to.meta?.superAdmin) {
    const user = auth.getUserStorage()
    const isPlatformAdmin = !!user && (user.institutionId === null || user.institutionId === undefined)

    if (!isPlatformAdmin)
      return { name: 'home' }
  }

  if (isLoggedIn && to.name === 'login')
    return { name: 'patient-reminders' }

  return true
})
```

Antes de **cada** troca de tela o guard roda: (1) sem sessão em rota protegida → vai para o login guardando o destino em `?redirect=`; (2) rota de super admin acessada por usuário de instituição → volta para `home`; (3) usuário logado tentando abrir o login → vai para os lembretes. Depois do login, a tela `Login.vue` lê `route.query.redirect` e leva o usuário de volta para onde ele queria ir.

O `auth.loggedIn()` simplesmente lê o `sessionStorage` (chave `"tltkn"`) e verifica se existe token:

```js
// src/auth.js
loggedIn() {
  const user = this.getUserStorage();
  this._user = user ? { ...user } : { ...defaultUser };
  return Boolean(this._user.token);
},
```

> **Ponto importante para a banca:** o guard do front é **conforto de navegação, não segurança**. Qualquer pessoa pode alterar o JavaScript ou o `sessionStorage` no navegador. A segurança de verdade está no back-end: `[Authorize]` nos controllers, validação do JWT e o filtro global por instituição no `DbContext`. Se alguém "enganar" o front, a API responde 401/403 ou devolve listas vazias.

Há ainda um tratamento esperto em `router.onError`: depois de um novo deploy, uma aba antiga pode tentar baixar um *chunk* JS que não existe mais; o código detecta esse erro e recarrega a página **uma única vez** (marca `chunk-reload-attempted` no `sessionStorage` para evitar loop).

---

## 6.3 Comunicação com a API

A comunicação tem três camadas no front:

```
Tela (.vue)  →  arquivo do recurso (departments-api.js)  →  api-service.js (axios + interceptors)  →  HTTP  →  API .NET
```

### O endereço da API

```js
// src/api/urls.js
//const apiHost = 'https://localhost:7176/api'
const apiHost = 'https://sistemadecadastro2-0-git-110409574501.southamerica-east1.run.app/api'

export const config = {
    apiHost
}
```

**Honestidade:** o endereço da API está **fixo no código**, não vem de variável de ambiente. Não há nenhum `import.meta.env` nem `VITE_*` no projeto. Para trocar entre local e produção é preciso comentar/descomentar a linha. O ideal seria `const apiHost = import.meta.env.VITE_API_URL` com arquivos `.env.development` / `.env.production` e a variável configurada no painel da Vercel. Se a banca perguntar, reconheça e apresente essa melhoria.

### Interceptors: o token entra em toda requisição

```js
// src/api/api-service.js
axios.interceptors.request.use(
  async (config) => {
    if (config.url?.includes('viacep')) return config;

    const storedData = sessionStorage.getItem("tltkn");
    if (storedData) {
      try {
        const user = JSON.parse(storedData);
        if (user?.token) {
          config.headers.Authorization = `Bearer ${user.token}`;
        }
      } catch (error) {
        console.error("Erro ao ler token:", error);
      }
    }
    return config;
  },
  (error) => Promise.reject(error)
);
```

Um **interceptor** é uma função que o axios executa automaticamente antes de enviar cada requisição (ou ao receber cada resposta). Assim nenhuma tela precisa lembrar de colocar o token: ele é colocado em um só lugar. A exceção é o ViaCEP (serviço público de CEP), que não deve receber o token do sistema.

### Interceptor de resposta: tratando o 401

```js
// src/api/api-service.js
axios.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401 && router.currentRoute.value.name !== 'login') {
      sessionStorage.removeItem('tltkn');
      toast.info('Sua sessão expirou. Faça login novamente para continuar.');

      const current = router.currentRoute.value.fullPath;
      router.push({
        name: 'login',
        query: current && current !== '/' ? { redirect: current } : {},
      });
    }
    return Promise.reject(error);
  }
);
```

**401 Unauthorized** significa "não sei quem você é" (token ausente, inválido ou expirado). O front então apaga a sessão, avisa o usuário e o manda ao login, lembrando a tela atual.

### `api-service.js`: funções genéricas

```js
// src/api/api-service.js
const get = async (url) => await axios.get(`${apiHost}${url}`);
const put = async (url, json) => await axios.put(`${apiHost}${url}`, json);
const deletar = async (url) => await axios.delete(`${apiHost}${url}`);
const post = async (url, json, isWebhookApi = false) => { /* ... */ return await axios.post(`${baseUrl}${url}`, json); };

export const apiService = { get, getFullUrl, put, post, getFile, delete: deletar, postFile, getHostedService };
```

(Resumido.) Cada função só concatena o `apiHost` com o caminho do endpoint. Observação: `getHostedService` e o ramo `isWebhookApi` usam variáveis (`hostserviceApi`, `apiWebhook`) que **não existem** no arquivo — são restos do template e falhariam se fossem chamados; nenhuma tela do sistema os usa.

Também existe `src/plugins/axios.js` (alias `@axios`), uma instância separada do axios herdada do template. Ela **não** passa pelos interceptors acima; as telas do sistema usam o `apiService`.

### Um arquivo por recurso

```js
// src/api/departments-api.js
const getAll  = async ()          => await apiService.get('/Department/GetAllDepartments');
const getById = async (id)        => await apiService.get(`/Department/GetDepartmentById/${id}`);
const create  = async (model)     => await apiService.post('/Department/CreateDepartment', model);
const update  = async (id, model) => await apiService.put(`/Department/Update/${id}`, model);
const remove  = async (id)        => await apiService.delete(`/Department/DeleteDepartment/${id}`);
const filter  = async (filter)    => await apiService.post('/Department/FilterDepartment', filter);

export const departmentsApi = { getAll, getById, create, update, remove, filter };
```

Por quê? A tela fala "quero criar um departamento" (`departmentsApi.create(payload)`) sem saber a URL. Se a rota mudar no back, corrige-se um só arquivo.

> **Achado ao comparar com o back:** duas funções deste arquivo **não batem** com o controller. `getById` monta `/GetDepartmentById/{id}` (id na rota), mas o back declara `[HttpGet("GetDepartmentById")]` com `id` na *query string* (`?id=`); e `filter` chama `/FilterDepartment`, mas o back expõe `GetDepartmentByFilter`. Essas duas chamadas resultariam em **404**. Na prática não quebram nada porque **a tela de Departamentos não as usa** (ela usa `getAll`, `create`, `update` e `remove`), mas é bom saber.

### O padrão `ApiResponse` e o `ensureSuccessfulResponse`

No back, as operações de escrita devolvem um objeto `ApiResponse`:

```csharp
// SistemaDeCadastro.Domain/.../ApiResponse.cs
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string ErrorMessage { get; set; }
    public bool IsBusinessExcpetion { get; set; }
    public object Data { get; set; }
}
```

E os controllers respondem quase sempre `return Ok(ret);` (há só 3 exceções no projeto: um `NotFound` e dois `Forbid`, ver Capítulo 7) — ou seja, **HTTP 200 mesmo quando a operação falhou** (`success: false`). O ASP.NET serializa em JSON com nomes em *camelCase* (`success`, `errorMessage`). Por isso o front precisa olhar o **corpo**, não só o status:

```js
// src/utils/apiResponse.js
const apiMessage = (body, fallback) => {
  const validationMessages = body?.errors && typeof body.errors === 'object'
    ? Object.values(body.errors).flat().filter(Boolean)
    : []

  return body?.errorMessage ?? body?.message ?? body?.title ?? validationMessages[0] ?? fallback
}

export const ensureSuccessfulResponse = (response, fallback) => {
  const body = response?.data

  if (body?.success === false || body?.isOk === false || body?.succeeded === false)
    throw new Error(apiMessage(body, fallback))
}
```

Se `success` for `false`, a função **lança um erro** com a mensagem da API; a tela captura no `catch` e mostra um `toast.error(...)`. Assim, os dois tipos de falha — erro HTTP (4xx/5xx, que o axios já transforma em exceção) e "200 com success false" — caem no mesmo `catch`.

Erros inesperados no back não vazam detalhes técnicos: `ApiErrors.From(ex)` registra a exceção no log do servidor e devolve uma mensagem genérica com um código, por exemplo *"Não foi possível concluir a operação. Tente novamente mais tarde. (código AB12CD34)"*.

---

## 6.4 CRUD de ponta a ponta: o cadastro de Departamentos

Escolhemos **Departamentos** porque é o cadastro mais simples (nome e descrição) e mesmo assim passa por **todas as camadas** e por todos os mecanismos importantes: token JWT, filtro por instituição, `ApiResponse`, auditoria. A tela inteira está em `src/views/Departments/index.vue`: uma tabela, um diálogo de formulário (criar/editar) e um diálogo de confirmação (excluir).

### Mapa das camadas no back-end

```
DepartmentController  (SistemaDeCadastro/Controller/V1)    → recebe HTTP, devolve JSON
        ↓ IDepartmentApp
DepartmentApp         (SistemaDeCadastro.APP/APP)          → regras de negócio, ApiResponse
        ↓ IDepartmentRepository
DepartmentRepository  (SistemaDeCadastro.Infra/Repository) → acesso a dados (EF Core)
  : BaseRepository<Department>                              → Create/Update/Delete/FindBy genéricos
        ↓
SistemaDeCadastroContext (EF Core + MySQL)                  → filtro por instituição + auditoria
        ↓
Tabela `departamentos` (id_departamento, nome_departamento, descricao, id_instituicao)
```

O controller inteiro tem `[Authorize]`: sem token JWT válido, nem chega na action (o ASP.NET responde 401). As dependências são ligadas por **injeção de dependência** no `Program.cs`:

```csharp
// SistemaDeCadastro/Program.cs
builder.Services.AddScoped<IDepartmentApp, DepartmentApp>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
```

E o mapeamento para a tabela física está no contexto:

```csharp
// SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs
modelBuilder.Entity<Department>(entity =>
{
    entity.ToTable("departamentos");
    entity.HasKey(e => e.Id);
    entity.Property(e => e.Id).HasColumnName("id_departamento").ValueGeneratedOnAdd();
    entity.Property(e => e.Name).HasColumnName("nome_departamento").HasMaxLength(150).IsRequired();
    entity.Property(e => e.Description).HasColumnName("descricao").HasColumnType("text");
    entity.Property(e => e.InstitutionId).HasColumnName("id_instituicao");
    ...
});
```

### O "segredo" multi-instituição: filtro global

Antes de ver as operações, entenda uma peça que atua **em todas elas sem aparecer no código do CRUD**:

```csharp
// SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs
private long? CurrentInstitutionId =>
    _currentUserService == null ? NoInstitution
    : _currentUserService.IsPlatformAdmin ? null
    : _currentUserService.InstitutionId ?? NoInstitution;
...
modelBuilder.Entity<Department>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
```

O `CurrentUserServiceContext` lê a *claim* `institutionId` **do token JWT**. O `HasQueryFilter` faz o EF Core acrescentar automaticamente `WHERE id_instituicao = <instituição do token>` em **toda consulta** à tabela de departamentos. Resultado: uma ILPI nunca vê nem altera departamentos de outra, mesmo que alguém mande um `id` alheio na URL — a consulta simplesmente não encontra o registro. Se o token não tiver instituição e o usuário não for admin, usa-se `-1` (nenhuma instituição tem esse id): é o princípio *fail-closed*, "na dúvida, não mostra nada".

### 6.4.1 READ — listar

**Passo 1 — a tela abre e pede os dados.**

```js
// src/views/Departments/index.vue
const loading = ref(false)
const departments = ref([])

const getData = response => response?.data?.data ?? response?.data ?? []
const extractList = data => Array.isArray(data) ? data : data?.items ?? data?.data ?? data?.$values ?? []

const loadDepartments = async () => {
  loading.value = true
  try {
    departments.value = extractList(getData(await departmentsApi.getAll()))
  } catch (error) {
    console.error('Erro ao carregar departamentos:', error)
    toast.error('Não foi possível carregar os departamentos.')
  } finally {
    loading.value = false
  }
}

onMounted(loadDepartments)
```

`onMounted` é um *hook* de ciclo de vida: roda quando o componente acabou de ser colocado na tela. `loading = true` liga o indicador de carregamento da tabela; o `finally` desliga, dê certo ou errado. `getData`/`extractList` são defensivos: aceitam a lista direto ou embrulhada.

**Passo 2 — a requisição HTTP.** `departmentsApi.getAll()` → `apiService.get('/Department/GetAllDepartments')` → interceptor coloca `Authorization: Bearer <token>` → `GET https://...run.app/api/Department/GetAllDepartments`.

**Passo 3 — controller e App.**

```csharp
// SistemaDeCadastro/Controller/V1/DepartmentController.cs
[HttpGet("GetAllDepartments")]
public async Task<IActionResult> GetAllDepartments()
{
    var departments = await _departmentApp.GetAll();
    return Ok(departments);
}
```

```csharp
// SistemaDeCadastro.APP/APP/DepartmentApp.cs
public async Task<List<Department>> GetAll() => await _departmentRepository.GetAllReadOnly();
```

**Passo 4 — repositório e EF Core.**

```csharp
// SistemaDeCadastro.Infra/Repository/BaseRepository.cs
public async Task<List<T>> GetAllReadOnly()
{
    return await _context.Set<T>().AsNoTracking().ToListAsync();
}
```

`AsNoTracking()` diz ao EF: "só vou ler, não guarde cópia para detectar alterações" — gasta menos memória e CPU. O EF gera um SQL parecido com:

```sql
SELECT d.id_departamento, d.descricao, d.id_instituicao, d.nome_departamento
FROM departamentos AS d
WHERE d.id_instituicao = @institutionId;   -- acrescentado pelo HasQueryFilter
```

**Passo 5 — volta.** O MySQL devolve as linhas, o EF as transforma em objetos `Department`, o ASP.NET serializa em JSON (`[{ "id": 1, "name": "Enfermagem", "description": "...", "institutionId": 3, ... }]`), o axios converte em objetos JavaScript e a linha `departments.value = ...` atualiza o `ref`. Como `departments` é reativo, o `VDataTable` se redesenha sozinho:

```vue
<!-- src/views/Departments/index.vue -->
<VDataTable
  :headers="headers"
  :items="filteredDepartments"
  :loading="loading"
  loading-text="Carregando departamentos..."
  no-data-text="Nenhum departamento encontrado."
>
```

**Filtro e paginação nesta tela.** A pesquisa é feita **no navegador**, com um `computed` sobre a lista já carregada; a paginação também é a interna do `VDataTable` (no cliente):

```js
// src/views/Departments/index.vue
const filteredDepartments = computed(() => {
  const term = search.value?.trim().toLocaleLowerCase('pt-BR')
  if (!term)
    return departments.value

  return departments.value.filter(item => [item.name, item.description]
    .some(value => String(value ?? '').toLocaleLowerCase('pt-BR').includes(term)))
})
```

Isso é adequado para departamentos (são poucos por instituição). Para tabelas que crescem, o sistema usa **filtro e paginação no servidor**. O back de Departamentos até tem esse método pronto (`GetDepartmentByFilter`), mas como vimos, o front chama a rota com nome errado e a tela não o utiliza. O exemplo **real e funcionando** de paginação no servidor é a tela de **Funcionários**, que segue exatamente o mesmo padrão:

```js
// src/views/Employees/index.vue
const getEmployees = async () => {
  loading.value = true
  try {
    filterModel.value.page = paginationData.value.page
    const ret = await employeesApi.filter(filterModel.value)   // POST /Employee/GetEmployeeByFilter
    const data = getResponseData(ret)

    employees.value = data?.employees ?? data?.itens ?? data?.items ?? data?.data ?? []
    paginationData.value.page = data?.page ?? 1
    paginationData.value.count = data?.count ?? employees.value.length
    paginationData.value.totalPages = data?.totalPages ?? 1
    paginationData.value.itensPerPage = data?.itensPerPage ?? 20
  } catch (error) {
    toast.error('Não foi possível buscar os funcionários.')
  } finally {
    loading.value = false
  }
}
```

```vue
<!-- src/views/Employees/index.vue -->
<VPagination
  v-model="paginationData.page"
  :length="paginationData.totalPages"
  :total-visible="10"
  @update:model-value="getEmployees"
/>
```

E o repositório monta a consulta com LINQ, aplica os filtros opcionais e pagina com `Skip`/`Take` (o código de Departamentos é idêntico na forma):

```csharp
// SistemaDeCadastro.Infra/Repository/DepartmentRepository.cs
public async Task<PagedDepartmentDTO> GetDepartmentByFilter(DepartmentFilterDTO filter)
{
    var page = filter.Page <= 0 ? 1 : filter.Page;
    var query = from d in _context.Departments
                select new DepartmentListDTO { Id = d.Id, Name = d.Name, Description = d.Description };

    if (!string.IsNullOrEmpty(filter.Name))
        query = query.Where(d => d.Name.ToLower().Contains(filter.Name.ToLower()));
    if (!string.IsNullOrEmpty(filter.Description))
        query = query.Where(d => d.Description.ToLower().Contains(filter.Description.ToLower()));

    var ret = new PagedDepartmentDTO();
    ret.Page = page;
    ret.Count = await query.CountAsync();
    ret.TotalPages = ret.Count % ret.ItensPerPage > 0
        ? (ret.Count / ret.ItensPerPage) + 1
        : ret.Count / ret.ItensPerPage;

    ret.Departments = await query
        .OrderByDescending(c => c.Id)
        .Skip((page - 1) * ret.ItensPerPage)
        .Take(ret.ItensPerPage)
        .ToListAsync();
    return ret;
}
```

Pontos para explicar: (a) a `query` é um `IQueryable` — **nada vai ao banco** até `CountAsync()` ou `ToListAsync()`; os `Where` vão sendo "empilhados" e viram um único SQL; (b) `ItensPerPage` é fixo em **15** (`PagedDepartmentDTO`); (c) `Skip((page-1)*15).Take(15)` vira `LIMIT 15 OFFSET n` no MySQL; (d) são **duas** idas ao banco: uma para contar (`SELECT COUNT(*)`) e calcular o total de páginas, outra para buscar a página; (e) o `select new DepartmentListDTO` projeta só as colunas necessárias. SQL aproximado da página 2 com filtro de nome:

```sql
SELECT COUNT(*) FROM departamentos AS d
WHERE d.id_instituicao = @inst AND LOWER(d.nome_departamento) LIKE '%enf%';

SELECT d.id_departamento, d.nome_departamento, d.descricao
FROM departamentos AS d
WHERE d.id_instituicao = @inst AND LOWER(d.nome_departamento) LIKE '%enf%'
ORDER BY d.id_departamento DESC
LIMIT 15 OFFSET 15;
```

### 6.4.2 CREATE — cadastrar

**Passo 1 — o formulário com validação Vuetify.**

```vue
<!-- src/views/Departments/index.vue -->
<VForm ref="formRef" @submit.prevent="submit">
  <VTextField v-model="model.name" label="Nome" :rules="requiredRules" />
  <VTextarea v-model="model.description" label="Descrição" rows="3" auto-grow />
</VForm>
...
<VBtn color="primary" prepend-icon="mdi-content-save" :loading="saving" @click="submit">Salvar</VBtn>
```

```js
// src/views/Departments/index.vue
const requiredRules = [value => Boolean(String(value ?? '').trim()) || 'Campo obrigatório']

const emptyModel = () => ({ id: 0, name: '', description: '' })
const model = ref(emptyModel())
const editing = computed(() => model.value.id > 0)

const openCreate = () => {
  model.value = emptyModel()
  formDialog.value = true
}
```

No Vuetify, uma **regra** é uma função que recebe o valor e devolve `true` (válido) ou uma **string** (a mensagem de erro exibida embaixo do campo). `v-model="model.name"` liga o campo ao objeto `model` nos dois sentidos. O mesmo diálogo serve para criar e editar: `id: 0` significa "novo", e o `computed` `editing` decide o título e qual endpoint chamar.

**Passo 2 — validar, montar o payload e enviar.**

```js
// src/views/Departments/index.vue
const submit = async () => {
  const validation = await formRef.value?.validate()
  if (!validation?.valid) {
    toast.warning('Preencha os campos obrigatórios.')
    return
  }

  saving.value = true
  try {
    const payload = {
      name: model.value.name.trim(),
      description: model.value.description?.trim() || '',
    }

    const response = editing.value
      ? await departmentsApi.update(Number(model.value.id), { id: Number(model.value.id), ...payload })
      : await departmentsApi.create(payload)

    ensureSuccessfulResponse(response, 'Não foi possível salvar o departamento.')

    toast.success(editing.value ? 'Departamento atualizado com sucesso.' : 'Departamento cadastrado com sucesso.')
    formDialog.value = false
    await loadDepartments()
  } catch (error) {
    console.error('Erro ao salvar departamento:', error)
    toast.error(error.response?.data?.errorMessage ?? error.response?.data?.message ?? error.message ?? 'Não foi possível salvar o departamento.')
  } finally {
    saving.value = false
  }
}
```

Repare: o payload **não manda `institutionId`**. Quem define a instituição é o back, a partir do token. Isso impede que um usuário malicioso cadastre algo em outra instituição. A requisição sai como `POST /api/Department/CreateDepartment` com corpo `{"name":"Enfermagem","description":"Equipe de enfermagem"}`.

**Passo 3 — controller.** O ASP.NET converte o JSON no `CreateDepartmentDTO` (*model binding*):

```csharp
// SistemaDeCadastro/Controller/V1/DepartmentController.cs
[HttpPost("CreateDepartment")]
public async Task<IActionResult> CreateDepartment(CreateDepartmentDTO department)
{
    var ret = await _departmentApp.Create(department);
    return Ok(ret);
}
```

**Passo 4 — App: regra de negócio.**

```csharp
// SistemaDeCadastro.APP/APP/DepartmentApp.cs
public async Task<ApiResponse> Create(CreateDepartmentDTO entity)
{
    var ret = new ApiResponse();
    try
    {
        var institutionId = _currentUserService.InstitutionId;
        if (!institutionId.HasValue)
        {
            ret.Success = false;
            ret.ErrorMessage = "Não foi possível identificar a instituição do usuário logado.";
            return ret;
        }
        var department = new Department
        {
            Name = entity.Name,
            Description = entity.Description,
            InstitutionId = institutionId.Value
        };
        await _departmentRepository.Create(department);
        ret.Success = true;
    }
    catch (Exception ex)
    {
        ret.Success = false;
        ret.ErrorMessage = ApiErrors.From(ex);
    }
    return ret;
}
```

A validação de negócio aqui é **a instituição do usuário**: sem ela, recusa. O DTO vira a entidade `Department` (a App nunca expõe a entidade diretamente para receber dados — usa DTO, que só tem os campos permitidos).

**Passo 5 — repositório e banco.**

```csharp
// SistemaDeCadastro.Infra/Repository/BaseRepository.cs
public async Task Create(T entity)
{
    if (entity == null) throw new ArgumentNullException(nameof(entity));
    await _context.Set<T>().AddAsync(entity);
    await _context.SaveChangesAsync();
}
```

`AddAsync` só marca a entidade como "Added" na memória; quem realmente grava é o `SaveChangesAsync()`, que gera:

```sql
INSERT INTO departamentos (descricao, id_instituicao, nome_departamento)
VALUES (@p0, @p1, @p2);
SELECT id_departamento FROM departamentos WHERE ROW_COUNT() = 1 AND id_departamento = LAST_INSERT_ID();
```

O id gerado (`AUTO_INCREMENT`) volta para a propriedade `department.Id`. Além disso, o `SaveChangesAsync` é **sobrescrito** em `SistemaCadastroContext.Audit.cs`: depois de salvar os dados, grava um registro na tabela `log_acesso` (quem fez, o quê, quando) num segundo `SaveChanges`; se o log falhar, o dado do usuário continua salvo.

**Passo 6 — volta ao front.** A API responde `200 {"success": true, "message": null, "errorMessage": null, ...}`. O `ensureSuccessfulResponse` não lança nada, o toast verde aparece, o diálogo fecha (`formDialog.value = false`) e `loadDepartments()` busca a lista de novo — o novo departamento aparece na tabela.

#### Diagrama de sequência do CREATE

```mermaid
sequenceDiagram
    actor U as Usuário
    participant V as Departments/index.vue
    participant A as departments-api.js / api-service.js
    participant C as DepartmentController
    participant P as DepartmentApp
    participant R as BaseRepository (EF Core)
    participant DB as MySQL (departamentos, log_acesso)

    U->>V: Clica "Salvar"
    V->>V: formRef.validate() (regras Vuetify)
    alt inválido
        V-->>U: toast.warning("Preencha os campos obrigatórios.")
    else válido
        V->>A: departmentsApi.create({ name, description })
        A->>A: interceptor adiciona Authorization: Bearer <JWT>
        A->>C: POST /api/Department/CreateDepartment
        Note over C: [Authorize] valida o JWT (senão 401)
        C->>P: Create(CreateDepartmentDTO)
        P->>P: InstitutionId do token? (senão success=false)
        P->>R: Create(new Department{..., InstitutionId})
        R->>DB: INSERT INTO departamentos ...
        R->>DB: INSERT INTO log_acesso ... (auditoria)
        DB-->>R: id gerado
        R-->>P: ok
        P-->>C: ApiResponse { Success = true }
        C-->>A: 200 OK { "success": true }
        A-->>V: response
        V->>V: ensureSuccessfulResponse(response)
        V-->>U: toast.success + fecha diálogo
        V->>A: loadDepartments() → GET GetAllDepartments
        A-->>V: lista atualizada → VDataTable redesenha
    end
```

### 6.4.3 UPDATE — editar

**Passo 1 — carregar os dados no formulário.** Nesta tela, o formulário é preenchido **com a própria linha da tabela** (que já está na memória), sem nova ida à API — por isso o `getById` com rota errada não faz falta aqui:

```js
// src/views/Departments/index.vue
const openEdit = item => {
  model.value = {
    id: Number(item.id),
    name: item.name ?? '',
    description: item.description ?? '',
  }
  formDialog.value = true
}
```

Note que se cria um **objeto novo** (cópia). Se fosse `model.value = item`, editar o campo alteraria a linha da tabela antes de salvar.

(Nas telas de Funcionários e Acolhidos, a edição é uma **rota própria** — `/employees/update/:id` — que lê o `id` da URL e busca o registro na API com `getById`, padrão "carregar por id".)

**Passo 2 — enviar.** O mesmo `submit` detecta `editing === true` e chama `departmentsApi.update(id, { id, name, description })` → `PUT /api/Department/Update/5`.

**Passo 3 — controller.**

```csharp
// SistemaDeCadastro/Controller/V1/DepartmentController.cs
[HttpPut("Update/{id}")]
public async Task<IActionResult> UpdateDepartment(UpdateDepartmentDTO department)
{
    var ret = await _departmentApp.Update(department);
    return Ok(ret);
}
```

Detalhe honesto: o `{id}` da rota **não é usado**; o id efetivo vem do corpo (`UpdateDepartmentDTO.Id`). Por isso o front manda o id nos dois lugares.

**Passo 4 — App: encontrar, alterar, salvar.**

```csharp
// SistemaDeCadastro.APP/APP/DepartmentApp.cs
public async Task<ApiResponse> Update(UpdateDepartmentDTO entity)
{
    var ret = new ApiResponse();
    try
    {
        var existingDepartment = (await _departmentRepository.FindBy(d => d.Id == entity.Id)).FirstOrDefault();
        if (existingDepartment != null) {
            existingDepartment.Name = entity.Name;
            existingDepartment.Description = entity.Description;
            await _departmentRepository.Update(existingDepartment);
            ret.Success = true;
        }
        else
        {
            ret.Success = false;
            ret.ErrorMessage = "Departamento não encontrado.";
        }
    }
    catch (Exception ex) { ret.Success = false; ret.ErrorMessage = ApiErrors.From(ex); }
    return ret;
}
```

O `FindBy(d => d.Id == entity.Id)` passa pelo **filtro de instituição**: se o id for de outra ILPI, o resultado é vazio e a resposta é "Departamento não encontrado." — não há como editar dados alheios. Só `Name` e `Description` são copiados; `InstitutionId` continua o original.

**Passo 5 — repositório.**

```csharp
// SistemaDeCadastro.Infra/Repository/BaseRepository.cs
public async Task Update(T entity)
{
    if (entity == null) throw new ArgumentNullException(nameof(entity));
    _context.Entry(entity).State = EntityState.Modified;
    await _context.SaveChangesAsync();
}
```

SQL aproximado (um `SELECT` do `FindBy` e depois o `UPDATE`; como o estado é marcado como `Modified` inteiro, **todas** as colunas são regravadas):

```sql
SELECT ... FROM departamentos AS d WHERE d.id_instituicao = @inst AND d.id_departamento = @id;

UPDATE departamentos SET descricao = @p0, id_instituicao = @p1, nome_departamento = @p2
WHERE id_departamento = @p3;
```

### 6.4.4 DELETE — excluir

**Passo 1 — confirmação.** Excluir é irreversível, então a tela pede confirmação em um `VDialog`:

```vue
<!-- src/views/Departments/index.vue -->
<VDialog v-model="deleteDialog" max-width="480" persistent>
  <VCard>
    <VCardTitle class="pa-6">Excluir departamento</VCardTitle>
    <VCardText>
      Deseja excluir <strong>{{ selectedDepartment?.name }}</strong>? Essa ação não poderá ser desfeita.
    </VCardText>
    <VCardActions class="pa-6 justify-end">
      <VBtn variant="outlined" color="secondary" :disabled="deleting" @click="deleteDialog = false">Cancelar</VBtn>
      <VBtn color="error" :loading="deleting" @click="removeDepartment">Excluir</VBtn>
    </VCardActions>
  </VCard>
</VDialog>
```

`persistent` impede fechar clicando fora. `:loading="deleting"` mostra um *spinner* no botão e evita duplo clique.

```js
// src/views/Departments/index.vue
const openDelete = item => {
  selectedDepartment.value = item
  deleteDialog.value = true
}

const removeDepartment = async () => {
  if (!selectedDepartment.value?.id)
    return
  deleting.value = true
  try {
    const response = await departmentsApi.remove(selectedDepartment.value.id)
    ensureSuccessfulResponse(response, 'Não foi possível excluir o departamento.')
    toast.success('Departamento excluído com sucesso.')
    deleteDialog.value = false
    selectedDepartment.value = null
    await loadDepartments()
  } catch (error) {
    toast.error(error.response?.data?.errorMessage ?? error.response?.data?.message ?? error.message ?? 'Não foi possível excluir o departamento.')
  } finally {
    deleting.value = false
  }
}
```

**Passo 2 — controller e App.** `DELETE /api/Department/DeleteDepartment/5`:

```csharp
// SistemaDeCadastro/Controller/V1/DepartmentController.cs
[HttpDelete("DeleteDepartment/{idDepartment}")]
public async Task<IActionResult> DeleteDepartment(long idDepartment)
{
    var ret = await _departmentApp.Delete(idDepartment);
    return Ok(ret);
}
```

```csharp
// SistemaDeCadastro.APP/APP/DepartmentApp.cs (formatado para leitura)
public async Task<ApiResponse> Delete(long id)
{
    var ret = new ApiResponse();
    try
    {
        var entity = (await _departmentRepository.FindBy(d => d.Id == id)).FirstOrDefault();
        if (entity == null) { ret.Success = false; ret.ErrorMessage = "Departamento não encontrado."; return ret; }
        await _departmentRepository.Delete(entity);
        ret.Success = true;
    }
    catch (Exception ex) { ret.Success = false; ret.ErrorMessage = ApiErrors.From(ex); }
    return ret;
}
```

**Passo 3 — repositório.**

```csharp
// SistemaDeCadastro.Infra/Repository/BaseRepository.cs
public async Task Delete(T entity)
{
    if (entity == null) throw new ArgumentNullException(nameof(entity));
    _context.Set<T>().Remove(entity);
    await _context.SaveChangesAsync();
}
```

```sql
DELETE FROM departamentos WHERE id_departamento = @p0;
```

É uma **exclusão física** (o registro some da tabela; o rastro fica no `log_acesso`). E se o departamento tiver funcionários? A chave estrangeira `funcionarios.id_departamento` foi configurada com `OnDelete(DeleteBehavior.Restrict)`: o MySQL **recusa** a exclusão, o EF lança exceção, o `catch` devolve a mensagem genérica com código. O dado fica protegido (integridade referencial), mas o usuário não recebe uma explicação específica ("há funcionários vinculados") — melhoria possível: checar com `Any` antes de excluir.

### 6.4.5 Tabela-resumo do CRUD de Departamentos

| Operação | Verbo HTTP | Rota (prefixo `/api`) | Controller | App | Repositório | SQL (aprox.) |
|---|---|---|---|---|---|---|
| Listar todos | GET | `/Department/GetAllDepartments` | `GetAllDepartments()` | `GetAll()` | `GetAllReadOnly()` (Base) | `SELECT ... FROM departamentos WHERE id_instituicao = @inst` |
| Listar com filtro/página | POST | `/Department/GetDepartmentByFilter` | `GetDepartmentByFilter(filter)` | `GetDepartmentByFilter(filter)` | `GetDepartmentByFilter(filter)` | `SELECT COUNT(*) ...` + `SELECT ... ORDER BY id DESC LIMIT 15 OFFSET n` |
| Buscar por id | GET | `/Department/GetDepartmentById?id=5` | `GetDepartmentById(id)` | `GetById(id)` | `FindBy(d => d.Id == id)` | `SELECT ... WHERE id_instituicao = @inst AND id_departamento = 5` |
| Criar | POST | `/Department/CreateDepartment` | `CreateDepartment(dto)` | `Create(dto)` | `Create(entity)` | `INSERT INTO departamentos (...) VALUES (...)` |
| Atualizar | PUT | `/Department/Update/{id}` | `UpdateDepartment(dto)` | `Update(dto)` | `FindBy` + `Update(entity)` | `SELECT ...` + `UPDATE departamentos SET ... WHERE id_departamento = @id` |
| Excluir | DELETE | `/Department/DeleteDepartment/{idDepartment}` | `DeleteDepartment(id)` | `Delete(id)` | `FindBy` + `Delete(entity)` | `SELECT ...` + `DELETE FROM departamentos WHERE id_departamento = @id` |

Em todas as escritas há também um `INSERT INTO log_acesso` (auditoria). Lembrete: as linhas "filtro/página" e "buscar por id" existem no back, mas a tela de Departamentos não as chama (e o `departments-api.js` usa nomes/formatos de rota diferentes para elas).

---

## 6.5 Reatividade: como a tela "se atualiza sozinha"

**Reatividade** é o Vue observar variáveis e redesenhar automaticamente as partes da tela que dependem delas. Você muda o dado; o Vue muda o HTML.

- **`ref`**: guarda um valor reativo. No script se lê/escreve com `.value` (`loading.value = true`); no template, sem `.value` (`:loading="loading"`). Exemplos na tela: `loading`, `saving`, `deleting`, `departments`, `formDialog`, `model`.
- **`computed`**: valor **derivado**, recalculado só quando suas dependências mudam. Exemplos: `filteredDepartments` (depende de `search` e `departments`) e `editing` (depende de `model.id`).
- **`watch`**: executa uma ação quando algo muda. A tela de Departamentos não precisa de `watch`, mas o Relatório do Dia usa para recarregar quando o filtro muda:

```js
// src/views/MedicationAdministrations/daily-report.vue
watch(() => [filtermodel.value.date, filtermodel.value.patientId], loadReport)
```

- **`v-model`**: ligação de mão dupla entre campo e variável. Digitar no campo altera `model.name`; alterar `model.name` no código altera o campo. Também abre/fecha diálogos: `<VDialog v-model="formDialog">`.

**Como a tela se atualiza depois de uma operação:** a estratégia é simples e segura — após criar, editar ou excluir, chama-se `loadDepartments()` de novo. A lista vem do servidor (fonte da verdade), `departments.value` recebe a nova lista e a tabela se redesenha. A alternativa (inserir/remover o item localmente) economizaria uma requisição, mas arriscaria a tela divergir do banco.

**Estados de carregamento:** três `ref` booleanos com papéis distintos — `loading` (tabela mostra "Carregando departamentos..."), `saving` (botão Salvar com *spinner*, Cancelar/fechar desabilitados, `closeForm` ignora o clique) e `deleting` (o mesmo no diálogo de exclusão). Todos são desligados no `finally`, para nunca "travar" a tela se a API falhar.

**Validação de formulário:** em três níveis —
1. **Front (Vuetify)**: `:rules` em cada campo + `formRef.value.validate()` antes de enviar. Para CPF, CEP e telefone há regras em `src/utils/validators.js` (CPF com cálculo dos dígitos verificadores módulo 11), que, segundo o próprio comentário do arquivo, espelham as regras do back.
2. **Back (App)**: regras de negócio (instituição do usuário, registro existente).
3. **Banco**: `NOT NULL`, tamanho máximo (150 para o nome), chaves estrangeiras.

A validação do front é para **experiência do usuário** (resposta imediata); a do back é a que **garante** a regra, porque o front pode ser contornado.

---

## 6.6 Outros padrões de tela que vale conhecer

### Formulário em etapas (cadastro de acolhido com *stepper*)

O cadastro de acolhido (`src/views/Patients/Create.vue`) é grande, então foi dividido em quatro etapas com `VStepper`:

```js
// src/views/Patients/Create.vue
const steps = [
  { value: 1, title: 'Dados do acolhido', icon: 'mdi-account' },
  { value: 2, title: 'Responsáveis', icon: 'mdi-account-group' },
  { value: 3, title: 'Condições clínicas', icon: 'mdi-medical-bag' },
  { value: 4, title: 'Medicamentos', icon: 'mdi-pill' },
]

const goNext = async () => {
  const isValid = await validateCurrentStep()
  if (!isValid)
    return
  if (currentStep.value < steps.length)
    currentStep.value += 1
}
```

Só avança se a validação passar; voltar não valida. No fim, **um único** `patientsApi.create(payload)` envia tudo junto (dados, lista de responsáveis etc.), e o back grava o conjunto. Ao abrir, a tela carrega as opções dos *selects* (tipos sanguíneos, condições clínicas, medicamentos, funcionários) com chamadas `getAll`. Por quê etapas? Reduz a carga cognitiva para quem cadastra e organiza dados de naturezas diferentes.

### Páginas de impressão / PDF (relatório diário e painel admin)

Em vez de gerar PDF no servidor, o sistema usa o **próprio navegador** ("Imprimir → Salvar como PDF"). A tela normal leva os filtros para uma rota de impressão via *query string*:

```js
// src/views/MedicationAdministrations/daily-report.vue
const query = { date: filtermodel.value.date || getToday() }
...
router.push({ name: 'daily-medication-report-print', query })
```

A rota de impressão usa `layout: 'blank'` (sem menu). Ao montar, ela busca os dados e abre a impressão:

```js
// src/views/MedicationAdministrations/daily-report-print.vue
onMounted(async () => {
  // O título vira o nome sugerido do arquivo ao "Salvar como PDF"
  document.title = `relatorio-medicamentos-${date}${patientId ? `-${patientLabel.value}` : ''}`
  window.addEventListener('afterprint', () => { document.title = previousTitle }, { once: true })
  await loadReport()

  if (!error.value) {
    await nextTick()
    print()          // const print = () => window.print()
  }
})
```

```scss
/* src/views/MedicationAdministrations/daily-report-print.vue */
@media print {
  .no-print { display: none !important; }
}

@page {
  margin: 12mm;
  size: A4 landscape;
}
```

`nextTick()` espera o Vue desenhar os dados antes de imprimir; `@media print` esconde botões; `@page` define A4 paisagem; o `document.title` vira o nome do arquivo PDF. O painel administrativo faz o mesmo (`AdminOverview/print.vue`, rota `admin-overview-print`), levando na URL período, busca, status, plano e ordenação. Vantagens: zero dependência extra, o PDF sai igual à tela. Limitação: depende do usuário confirmar a janela de impressão; não é um PDF gerado automaticamente.

### Gráficos no Painel Administrativo

`src/views/AdminOverview/` tem quatro componentes de gráfico com **ApexCharts** (`vue3-apexcharts`): `RevenueTrendChart` (área, faturamento por mês), `SubscriptionMovementChart` (colunas, novas × canceladas), `RevenueByPlanChart` (barras horizontais por plano) e `SubscriptionStatusChart` (donut por situação). Cada um recebe os dados por **props** e monta `series` e `chartOptions` com `computed`:

```js
// src/views/AdminOverview/RevenueTrendChart.vue
const props = defineProps({
  data: { type: Array, default: () => [] },
  loading: { type: Boolean, default: false },
  error: { type: String, default: '' },
})

const series = computed(() => [{ name: 'Faturamento', data: props.data.map(item => item.amount) }])
```

A tela-mãe carrega tudo em paralelo com `Promise.allSettled`, para que a falha de um bloco não impeça os outros, e recarrega ao trocar o período (`VBtnToggle` com `@update:model-value="loadAll"`):

```js
// src/views/AdminOverview/index.vue
await Promise.allSettled([
  loadKpis(), loadRevenueTrend(), loadMovement(), loadByPlan(), loadStatus(), loadInstitutions(1),
])
```

### Interface conforme o perfil (*role-based UI*)

- **Menu lateral** (`layouts/components/vertical-nav/index.vue`): o admin da plataforma (sem `institutionId`) vê tudo; os demais não veem a seção "Administração" nem links `admin-*`.
- **Condições clínicas** (`views/ClinicalConditions/index.vue`): o catálogo é global, e só o administrador da plataforma pode alterá-lo:

```js
// src/views/ClinicalConditions/index.vue
const canManage = !!currentUser
  && (currentUser.institutionId === null || currentUser.institutionId === undefined)
  && String(currentUser.userType ?? '').toLowerCase() === 'administrador'
...
...(canManage ? [{ title: 'Ações', key: 'actions', sortable: false }] : []),
```

Com `canManage` falso, o botão "Nova" (`v-if="canManage"`) e a coluna "Ações" nem são renderizados, e `openCreate`/`openEdit` retornam sem fazer nada. Novamente: isso **esconde** a funcionalidade; quem **impede** é o back (policy `SaasAdmin` nos endpoints administrativos).

---

## 6.7 Build e deploy do front

**Desenvolvimento:** `npm run dev` → `vite --host` (porta 5173). O Vite serve os arquivos sob demanda e aplica HMR (a tela atualiza ao salvar o arquivo, sem perder o estado). Ao instalar dependências, o `postinstall` roda `build:icons` (gera o CSS de ícones Iconify).

**Build:** `npm run build` → `vite build`. O Vite compila os `.vue` em JavaScript, junta e minifica, gera nomes com *hash* (ex.: `index-a1b2c3.js`, para o navegador não usar versão velha em cache) e cria um *chunk* por tela por causa do `import()` dinâmico nas rotas. Tudo vai para `dist/` — apenas arquivos estáticos (HTML, JS, CSS, imagens). `chunkSizeWarningLimit: 5000` no `vite.config.js` só aumenta o limite do aviso de tamanho.

**Deploy na Vercel:** a Vercel detecta o projeto Vite, roda o build e publica a pasta `dist` em uma CDN com HTTPS. Não há configuração de build no `vercel.json`; ele cuida de duas coisas:

```json
// vercel.json (resumido)
{
  "rewrites": [ { "source": "/(.*)", "destination": "/index.html" } ],
  "headers": [ { "source": "/(.*)", "headers": [
    { "key": "Content-Security-Policy", "value": "default-src 'self'; script-src 'self'; ... connect-src 'self' https://sistemadecadastro2-0-git-110409574501.southamerica-east1.run.app https://viacep.com.br; object-src 'none'; frame-ancestors 'none'" },
    { "key": "X-Content-Type-Options", "value": "nosniff" },
    { "key": "X-Frame-Options", "value": "DENY" },
    { "key": "Referrer-Policy", "value": "strict-origin-when-cross-origin" },
    { "key": "Permissions-Policy", "value": "camera=(), microphone=(), geolocation=()" },
    { "key": "Strict-Transport-Security", "value": "max-age=63072000; includeSubDomains" }
  ] } ]
}
```

1. **Rewrite para SPA:** se alguém abrir direto `https://.../departamentos` ou der F5 nessa página, o servidor não tem um arquivo `departamentos`; sem a regra, daria 404. O *rewrite* entrega sempre o `index.html`, e o vue-router (modo `createWebHistory`, URLs sem `#`) decide qual tela mostrar.
2. **Cabeçalhos de segurança:**
   - **CSP (Content-Security-Policy):** lista branca do que a página pode carregar. Scripts só do próprio domínio (`script-src 'self'`); chamadas de rede (`connect-src`) só para a própria origem, a API no Cloud Run e o ViaCEP. Se um invasor conseguir injetar um script (XSS), ele não consegue enviar o token para um servidor dele. Isso é importante porque o token fica no `sessionStorage`, acessível a JavaScript.
   - **X-Frame-Options: DENY** e `frame-ancestors 'none'`: o site não pode ser embutido em `<iframe>` de terceiros (protege contra *clickjacking*).
   - **nosniff**: o navegador não "adivinha" tipo de arquivo.
   - **HSTS**: o navegador passa a usar sempre HTTPS.
   - **Permissions-Policy**: desliga câmera, microfone e geolocalização.

Do lado da API, o **CORS** (`Program.cs`, policy `"Frontend"` com `Cors:AllowedOrigins`) libera somente a origem do front para chamá-la pelo navegador.

**Variáveis de ambiente (`VITE_*`):** **não são usadas hoje.** A URL da API está fixa em `src/api/urls.js` e repetida na CSP do `vercel.json`. Explicação para a banca: no Vite, só variáveis com prefixo `VITE_` são expostas ao código do navegador (via `import.meta.env.VITE_...`), e elas são **embutidas no build** — portanto nunca devem conter segredos. Seria a forma correta de separar ambientes; fica registrado como melhoria.

---

## 6.8 Perguntas prováveis da banca (com respostas-modelo)

**1. Como o front conversa com o back?**
Por HTTP, trocando JSON com uma API REST em ASP.NET Core. Cada tela chama um arquivo de recurso em `src/api` (ex.: `departmentsApi.create`), que usa o `apiService` (axios). Um interceptor do axios adiciona `Authorization: Bearer <token>` em toda requisição. O back valida o token (`[Authorize]`), processa e responde JSON; o front atualiza as variáveis reativas e a tela se redesenha.

**2. O que é uma SPA?**
*Single Page Application*: o navegador baixa uma única página HTML e o JavaScript da aplicação; a troca de telas acontece no próprio navegador (vue-router), e o servidor só é consultado para dados. A navegação fica mais fluida e front e back ficam desacoplados — tanto que estão hospedados em lugares diferentes (Vercel e Cloud Run).

**3. Por que Vue e não React ou Angular?**
Vue tem curva de aprendizado menor, templates próximos do HTML e reatividade automática sem precisar de bibliotecas extras de estado; para um projeto de uma pessoa com prazo de TCC, isso significou produtividade. Pesou também a existência do Vuetify, que entrega componentes prontos e consistentes (tabelas, formulários com validação, diálogos, stepper), e de um template de dashboard que deu o layout base. React seria igualmente viável; a escolha foi de produtividade e familiaridade, não de "um ser melhor que o outro".

**4. O que é a Composition API e o `<script setup>`?**
É a forma do Vue 3 de escrever a lógica com funções (`ref`, `computed`, `watch`, `onMounted`) em vez de blocos fixos (`data`, `methods`). Agrupa o código por assunto e facilita reaproveitar lógica. O `<script setup>` é um açúcar sintático: tudo que é declarado nele fica disponível no template, com menos código.

**5. Como o front sabe que o usuário está logado?**
No login, a API devolve um token JWT, que o `auth.js` salva no `sessionStorage` (chave `tltkn`) junto com dados básicos (nome, tipo, `institutionId`). O `auth.loggedIn()` verifica se há token, e o `router.beforeEach` usa isso para liberar ou bloquear rotas com `requiresAuth`. Mas quem decide de verdade é o back: se o token estiver expirado ou inválido, a API responde 401 e o interceptor manda o usuário ao login. Por ser `sessionStorage`, a sessão acaba quando a aba é fechada.

**6. Explique um CRUD do clique até o banco.**
Usando o cadastro de departamento: o usuário preenche o formulário; o Vuetify valida as regras; o `submit` monta `{ name, description }` e chama `departmentsApi.create`; o axios faz `POST /api/Department/CreateDepartment` com o token; o `DepartmentController` recebe o DTO e chama `DepartmentApp.Create`, que pega a instituição do token, monta a entidade e chama o repositório; o `BaseRepository.Create` faz `AddAsync` e `SaveChangesAsync`; o EF Core gera o `INSERT` no MySQL e grava a auditoria em `log_acesso`; a App devolve `ApiResponse { Success = true }`; o front confere com `ensureSuccessfulResponse`, mostra o toast de sucesso, fecha o diálogo e recarrega a lista.

**7. O que são verbos HTTP e status codes?**
Verbos indicam a intenção: **GET** lê, **POST** cria (ou envia dados para processar, como um filtro), **PUT** atualiza, **DELETE** remove. Status codes indicam o resultado: **2xx** sucesso (200 OK), **4xx** erro do cliente (400 dados inválidos, 401 não autenticado, 403 sem permissão, 404 não encontrado, 429 excesso de requisições — usado no limite de tentativas de login), **5xx** erro do servidor. No nosso CRUD, os erros de negócio voltam como **200 com `success: false`** dentro do `ApiResponse`; erros de autenticação usam os códigos HTTP normais (401/403).

**8. O que é REST? A API de vocês é REST?**
REST é um estilo de arquitetura em que recursos são acessados por URLs, com verbos HTTP padronizados, comunicação sem estado (cada requisição carrega o token, o servidor não guarda sessão) e representação em JSON. A API segue os pontos principais: usa os verbos corretamente, é *stateless* com JWT e troca JSON. Não é "REST puro": as rotas têm nomes de ação (`/Department/CreateDepartment` em vez de `POST /departments`) e os erros de negócio vêm com status 200. Foi uma escolha de clareza para o desenvolvimento; uma evolução seria adotar rotas por recurso e status como 404/400 para erros de negócio.

**9. Por que não mandar o `institutionId` do front?**
Porque o front é controlado pelo usuário e pode ser adulterado. A instituição vem da *claim* do token JWT, que é assinado pelo servidor e não pode ser alterado sem invalidar a assinatura. Além disso, o `HasQueryFilter` do EF aplica o filtro de instituição em todas as consultas, então mesmo um id de outra instituição na URL resulta em "não encontrado".

**10. Se eu desabilitar o guard do router no navegador, consigo ver dados de outra instituição ou do admin?**
Não. Você veria a "casca" da tela, mas toda busca de dados passa pela API, que exige token válido (`[Authorize]`), aplica a policy `SaasAdmin` nas rotas administrativas e filtra por instituição no banco. O guard e o `canManage` são recursos de usabilidade, não de segurança.

**11. Como a tela se atualiza depois de salvar?**
Pela reatividade do Vue. Após o sucesso, `loadDepartments()` busca a lista de novo e atribui a `departments.value`; como `departments` é um `ref` e `filteredDepartments` é um `computed` que depende dele, o `VDataTable` se redesenha automaticamente. Recarregar do servidor garante que a tela mostre exatamente o que está no banco.

**12. Qual a diferença entre `ref`, `computed` e `watch`?**
`ref` guarda um estado reativo (ex.: `loading`, `model`). `computed` é um valor derivado e cacheado, recalculado só quando as dependências mudam (ex.: a lista filtrada pela busca). `watch` executa um efeito colateral quando algo muda (ex.: no Relatório do Dia, recarregar da API quando a data ou o acolhido mudam).

**13. Como funciona a paginação?**
Há dois modos no sistema. Em listas pequenas (departamentos, medicamentos), a lista vem inteira e o `VDataTable` pagina e filtra no navegador. Em listas que crescem (funcionários, acolhidos), o front envia o filtro e a página (`POST /Employee/GetEmployeeByFilter`); o repositório monta um `IQueryable`, conta o total (`CountAsync`), ordena e aplica `Skip((page-1)*15).Take(15)`, que vira `LIMIT/OFFSET` no MySQL, e devolve `{ count, page, totalPages, itensPerPage, employees }`; o `VPagination` usa `totalPages` e, ao trocar de página, busca de novo.

**14. Como vocês tratam erros na tela?**
Todo acesso à API fica em `try/catch/finally`. O `ensureSuccessfulResponse` transforma `success: false` em exceção com a mensagem da API; erros HTTP já chegam como exceção do axios. No `catch`, um `toast.error` mostra a mensagem (do back, se houver, ou um texto padrão); o `finally` desliga o *loading*. Um 401 é tratado globalmente pelo interceptor. Erros inesperados do back chegam com mensagem genérica e um código para localizar no log, sem expor detalhes do banco.

**15. Por que validar no front e no back?**
No front, para dar resposta imediata e evitar requisições inúteis (regras do Vuetify, CPF com dígito verificador). No back, porque é a única validação confiável: o front pode ser contornado com uma ferramenta como Postman. O banco ainda garante `NOT NULL`, tamanhos e chaves estrangeiras.

**16. Como o PDF dos relatórios é gerado?**
Pelo próprio navegador. A tela abre uma rota de impressão com layout `blank` (sem menu), passando os filtros pela URL; essa página busca os dados, espera o Vue desenhar (`nextTick`) e chama `window.print()`. O CSS `@media print` esconde botões e `@page` define A4 paisagem; o `document.title` vira o nome sugerido do arquivo. Não depende de biblioteca de PDF nem de processamento no servidor.

**17. O que o Vite faz? E a Vercel?**
O Vite é o servidor de desenvolvimento (rápido, com recarga instantânea) e o empacotador: no `vite build` compila os `.vue`, minifica, divide o código por rota e gera a pasta `dist` só com arquivos estáticos. A Vercel executa esse build e publica o `dist` em uma CDN com HTTPS; o `vercel.json` redireciona qualquer URL para o `index.html` (necessário para a SPA) e acrescenta cabeçalhos de segurança como CSP e X-Frame-Options.

**18. Onde fica o token e isso é seguro?**
No `sessionStorage`, que é acessível a JavaScript — portanto exposto se houver XSS. As mitigações são: o Vue escapa automaticamente o conteúdo exibido com `{{ }}`; a CSP só permite scripts do próprio domínio e conexões só com a API e o ViaCEP; a sessão termina ao fechar a aba; e o token expira. A alternativa mais robusta seria um cookie `HttpOnly`, que exigiria mudanças no back (cookies, proteção CSRF).

**19. O que é CORS e por que aparece no projeto?**
É a regra do navegador que impede uma página de um domínio de ler respostas de outro domínio sem permissão. Como o front está na Vercel e a API no Cloud Run (domínios diferentes), a API declara no `Program.cs` uma policy `"Frontend"` com as origens permitidas (`Cors:AllowedOrigins`). Origens não listadas são bloqueadas pelo navegador.

**20. O que acontece se o deploy mudar enquanto o usuário está com a aba aberta?**
Os arquivos JS antigos (com *hash* antigo) deixam de existir. Ao trocar de tela, o carregamento do *chunk* falharia; o `router.onError` detecta esse erro e recarrega a página uma vez, já com a versão nova.

---

### Pontos fracos conhecidos do front (para você não ser pega de surpresa)

- URL da API **fixa no código** (`src/api/urls.js`), sem `VITE_*`; mudar de ambiente exige editar código e a CSP do `vercel.json`.
- Em `departments-api.js`, `getById` e `filter` usam rotas que **não existem** no back (404 se chamadas); a tela não as usa.
- O back responde **200 mesmo em erro de negócio**; o front compensa com `ensureSuccessfulResponse`.
- Excluir departamento com funcionários vinculados falha com mensagem genérica (FK `Restrict`), sem explicar o motivo.
- O `{id}` da rota de `PUT` é ignorado no back (vale o id do corpo).
- Restos de template: `getHostedService`/`apiWebhook` com variáveis indefinidas, `plugins/axios.js` sem interceptors, Pinia e várias dependências não usadas, `auth.resetPassword`/`changePassword`/`createAccount` são *stubs* que sempre retornam sucesso.
- Não há testes automatizados no front (os testes existentes, como `DepartmentRepositoryTests.cs`, são do back).

---

# 7. Comunicação entre front-end e back-end: HTTP, REST, status e erros

> **Objetivo deste capítulo.** Explicar, do zero até o nível de detalhe que a banca pode cobrar, *como* o front-end Vue conversa com a API .NET: o que trafega em cada requisição, quais códigos de status o sistema **realmente** produz, como erros nascem no back-end e viram um *toast* na tela, e em quantas camadas os dados são validados. Tudo foi conferido no código. Quando algo **não existe**, o texto diz isso explicitamente.
>
> Os capítulos anteriores já tratam de assuntos vizinhos: o pipeline de middlewares e o `ApiResponse` em linhas gerais (Capítulo 2, seções 2.3 e 2.6.2), JWT, policy `SaasAdmin`, rate limiter e CORS do ponto de vista de segurança (Capítulo 4) e os interceptors do axios e o CRUD de Departamentos (Capítulo 6, seções 6.3 e 6.4). Aqui o foco é o **contrato HTTP** entre as duas pontas.

**Resumo para dizer em 30 segundos:** *"O front usa axios com dois interceptors: um coloca o `Authorization: Bearer` em toda chamada e outro trata o 401 mandando o usuário ao login. A API é organizada por recursos, mas as rotas têm nome de ação (`/Department/GetAllDepartments`) e quase todas as respostas são HTTP 200 com um envelope `ApiResponse` (`success`, `message`, `errorMessage`, `data`). Erros inesperados são capturados nas classes App e trocados por uma mensagem genérica com um código de rastreio que também vai para o log. A validação é feita em quatro camadas: formulário Vuetify, model binding do ASP.NET, regras de negócio nas Apps e constraints do MySQL."*

---

## 7.1 Fundamentos, do mais simples ao mais preciso

### 7.1.1 O que é uma requisição e uma resposta HTTP

HTTP (*HyperText Transfer Protocol*) é um protocolo **requisição–resposta**: o cliente (o navegador executando o Vue) envia uma mensagem e o servidor (a API no Cloud Run) devolve outra. Toda **requisição** tem:

| Parte | O que é | Exemplo real deste sistema |
|---|---|---|
| **Método (verbo)** | A intenção da operação | `PUT` |
| **URL** | Qual recurso, em qual servidor | `https://...run.app/api/Department/Update/3` |
| **Cabeçalhos (*headers*)** | Metadados em pares chave: valor | `Authorization: Bearer eyJ...`, `Content-Type: application/json` |
| **Corpo (*body*)** | Os dados enviados (opcional) | `{"id":3,"name":"Enfermagem","description":""}` |

E toda **resposta** tem:

| Parte | O que é | Exemplo real |
|---|---|---|
| **Código de status** | Número de 3 dígitos com o resultado | `200 OK` |
| **Cabeçalhos** | Metadados | `Content-Type: application/json; charset=utf-8`, `Access-Control-Allow-Origin: https://front-...vercel.app` |
| **Corpo** | O conteúdo devolvido | `{"success":true,"message":null,"errorMessage":null,"isBusinessExcpetion":false,"data":null}` |

As famílias de status: **1xx** informativo, **2xx** sucesso, **3xx** redirecionamento, **4xx** erro do cliente (pedido inválido, sem permissão, recurso inexistente) e **5xx** erro do servidor.

Uma requisição real, montada a partir de `src/api/departments-api.js` e do interceptor de `src/api/api-service.js`, fica assim na rede:

```http
PUT /api/Department/Update/3 HTTP/1.1
Host: sistemadecadastro2-0-git-110409574501.southamerica-east1.run.app
Origin: https://front-sistema-de-gest-o-assistencia.vercel.app
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
Content-Type: application/json

{"id":3,"name":"Enfermagem","description":""}
```

### 7.1.2 JSON e a convenção camelCase

JSON (*JavaScript Object Notation*) é o formato texto usado nos corpos. É leve, legível e o JavaScript o entende nativamente. No back-end, o ASP.NET Core usa o serializador **System.Text.Json**. O `Program.cs` chama apenas `builder.Services.AddControllers();`, **sem** `AddJsonOptions`. Isso tem três consequências que convém saber:

1. **camelCase por padrão.** A propriedade C# `ErrorMessage` vira `errorMessage` no JSON. Por isso o front lê `body.success` e `body.errorMessage`, e não `Success`.
2. **Leitura sem diferenciar maiúsculas.** No sentido contrário (front para back), o padrão web do ASP.NET aceita `name` ou `Name` para preencher `Name`.
3. **Sem `ReferenceHandler`.** Nenhuma opção contra referências circulares foi configurada. Se um endpoint devolvesse uma entidade com navegações carregadas nos dois sentidos (ex.: `Institution.Medicines` e `Medicine.Institution`), a serialização falharia com uma exceção e a resposta seria 500. Os DTOs evitam isso (ver Capítulo 2, seção 2.6.3). Os poucos endpoints que devolvem entidades funcionam porque as navegações não são carregadas.

Há uma exceção de nomenclatura: `AdminInstitutionsDTO` usa `[JsonPropertyName("items")]`, `[JsonPropertyName("perPage")]` e outros, fixando os nomes explicitamente.

### 7.1.3 O que é REST

REST (*Representational State Transfer*) é um **estilo arquitetural** descrito por Roy Fielding em 2000. Não é um protocolo nem uma biblioteca. Seus princípios principais:

- **Recursos identificados por URI.** Cada "coisa" do domínio tem um endereço: `/departments`, `/departments/3`.
- **Interface uniforme com os verbos HTTP.** A ação vem do método, não da URL: `GET` lê, `POST` cria, `PUT` substitui ou atualiza, `DELETE` remove. `GET` deve ser **seguro** (não altera nada) e **idempotente** (repetir dá o mesmo efeito). `PUT` e `DELETE` também são idempotentes.
- **Sem estado no servidor (*stateless*).** Cada requisição carrega tudo o que é preciso para ser entendida. Aqui isso é cumprido: o servidor não guarda sessão, e a identidade vai no JWT de cada chamada (ver Capítulo 4, seção 4.1).
- **Representações.** O cliente recebe uma *representação* do recurso (aqui, sempre JSON), não o recurso em si.
- **Códigos de status com significado.** 201 para criado, 404 para inexistente, 409 para conflito etc.
- **HATEOAS** (*Hypermedia as the Engine of Application State*): as respostas trazem links para as próximas ações possíveis.

### 7.1.4 O modelo de maturidade de Richardson

Leonard Richardson propôs uma escada para medir "quão REST" uma API é:

| Nível | Nome | Característica | Exemplo típico |
|---|---|---|---|
| **0** | *Swamp of POX* | Uma URL só, tudo via `POST`, a operação vai no corpo | SOAP, XML-RPC |
| **1** | Recursos | Várias URLs, uma por recurso | `/api/Department/...`, `/api/Patient/...` |
| **2** | Verbos HTTP | Usa `GET`/`POST`/`PUT`/`DELETE` corretamente **e** códigos de status com significado | `DELETE /departments/3` → `204` ou `404` |
| **3** | Controles hipermídia | Respostas trazem links (HATEOAS) | `"_links": {"self": ..., "delete": ...}` |

### 7.1.5 Avaliação honesta: quão REST é esta API?

| Princípio | Situação no código | Avaliação |
|---|---|---|
| Recursos por URI | Um controller por recurso (`DepartmentController`, `PatientController`...) com `[Route("api/[controller]")]` | ✔ cumpre |
| Ação no verbo, não na URL | As rotas carregam o nome da ação: `GET /api/Department/GetAllDepartments`, `POST /api/Department/CreateDepartment`, `DELETE /api/Department/DeleteDepartment/{idDepartment}` | ✘ estilo RPC |
| Verbos corretos | Em geral sim (GET lê, POST cria, PUT atualiza, DELETE remove), **mas** há buscas por `POST` (11 rotas `...ByFilter`) e uma exclusão que aceita `GET` (`MedicationAdministrationController`) | ◐ parcial |
| Id na URL do PUT | Todas as 20 rotas são `PUT Update/{id}`, mas **18 delas ignoram o `{id}` da rota** e usam o `Id` que vem no corpo | ◐ parcial |
| Status com significado | 136 ocorrências de `Ok(` contra 1 `NotFound()` e 2 `Forbid()`. Erros de negócio voltam como 200 com `success: false` | ✘ quase não cumpre |
| *Stateless* | JWT em toda requisição, nenhuma sessão no servidor | ✔ cumpre |
| Versionamento | Pasta `V1`, mas só o `BloodTypeController` tem `api/v1` na URL | ◐ inconsistente |
| HATEOAS | Não existe | ✘ |

**Classificação:** a API está no **nível 1** de Richardson, com **uso parcial do nível 2**. Usa recursos e, na maior parte, os verbos certos, mas não usa códigos de status de forma semântica e põe verbos de ação nas URLs. Uma frase para a banca: *"É uma API HTTP/JSON orientada a recursos, no estilo RPC sobre HTTP. Ela não é REST pleno: está entre os níveis 1 e 2 de Richardson. Isso foi uma escolha de simplicidade para o front, que lê sempre o mesmo envelope, e sei exatamente o que mudaria para chegar ao nível 2."*

O `BloodTypeController` é o único que segue o estilo REST "de livro" nas rotas:

`SistemaDeCadastro/Controller/V1/BloodTypeController.cs`
```csharp
[ApiController]
[Route("api/v1/[controller]")]
public class BloodTypeController : ControllerBase
{
    [HttpGet]                       // GET api/v1/BloodType
    public async Task<IActionResult> GetAll() { ... }

    [HttpGet("{id:long}")]          // GET api/v1/BloodType/5
    public async Task<IActionResult> GetById(long id)
    {
        var item = await _bloodTypeApp.GetBloodTypeById(id);
        if (item == null) return NotFound();
        return Ok(item);
    }
}
```

Mesmo nele há uma ressalva, que o próprio comentário do código admite: a App devolve uma **lista** (nunca `null`), então o `NotFound()` na prática nunca acontece. Um id inexistente gera 200 com lista vazia.

---

## 7.2 Convenções de endpoints: como cada verbo é usado

Contagem feita sobre os 24 controllers de `SistemaDeCadastro/Controller/V1/`, ignorando atributos comentados: **57 `[HttpGet]`, 35 `[HttpPost]`, 20 `[HttpPut]`, 23 `[HttpDelete]`**. Todos os controllers têm `[ApiController]`.

| Verbo | Para que o sistema usa | Padrão de rota | Exemplos reais | Observações |
|---|---|---|---|---|
| **GET** | Listar tudo, buscar por id, relatórios, KPIs | `Get{All}{Recurso}s`, `Get{Recurso}ById` | `GET /api/Department/GetAllDepartments`; `GET /api/Department/GetDepartmentById?id=3`; `GET /api/Employee/GetEmployeeById/3`; `GET /api/MedicationAdministration/GetDailyMedicationReport?date=&patientId=`; `GET /api/AdminOverview/Institutions?page=1&perPage=10` | O id vai às vezes na **query string** (16 rotas `...ById`) e às vezes na **rota** (4 rotas `...ById/{id}`, mais `GetPatientDetails/{id}` e outras). Inconsistente. |
| **GET usado para excluir** | Exclusão de administração de medicamento | `DeleteMedicationAdministration/{id}` | `[HttpGet(...)]` **e** `[HttpDelete(...)]` no mesmo método | Viola a regra de que GET é "seguro". Ver o trecho abaixo. |
| **POST** | Criar (≈20 rotas), **consultar com filtro** (11 rotas), ações (`Login`, `ForgotPassword`, `ResetPassword`, `InternalAssistant/Ask`) | `Create{Recurso}`, `Get{Recurso}ByFilter`, `GetPaged{Recurso}ByFilter` | `POST /api/Department/CreateDepartment`; `POST /api/Medicine/GetMedicineByFilter`; `POST /api/LoginAccount/Login` | Filtro por POST: o corpo JSON comporta vários campos com facilidade, mas a consulta perde o cache HTTP e a semântica de "leitura". |
| **PUT** | Atualizar | `Update/{id}` (todas as 20) | `PUT /api/Department/Update/3`; `PUT /api/Medicine/Update/7` | Só `MedicineController` (preenche o id da rota se o corpo vier com 0) e `MedicinePatientClinicalConditionController` (sempre sobrescreve com o id da rota) usam o `{id}`. Os outros 18 o ignoram. |
| **DELETE** | Excluir (exclusão física) | `Delete{Recurso}/{id{Recurso}}` | `DELETE /api/Department/DeleteDepartment/3`; `DELETE /api/Maintenance/DeleteAllPatients`; `DELETE /api/MedicinePatientClinicalCondition/DeleteAll` | Também há exclusões em massa restritas à policy `SaasAdmin` (Capítulo 4). |
| **PATCH** | Não é usado | — | — | Não existe atualização parcial. |

O caso do GET que exclui:

`SistemaDeCadastro/Controller/V1/MedicationAdministrationController.cs`
```csharp
// Aceita GET, padrao dos outros deletes do backend, e DELETE, que e o que o
// medication-administrations-api.js do front envia.
[HttpGet("DeleteMedicationAdministration/{idMedicationAdministration}")]
[HttpDelete("DeleteMedicationAdministration/{idMedicationAdministration}")]
public async Task<IActionResult> DeleteMedicationAdministration(long idMedicationAdministration)
```

**Por que isso é ruim, e por que o risco é limitado:** um GET pode ser repetido, pré-carregado ou disparado por um link sem que ninguém perceba, e nunca deveria alterar dados. Aqui o estrago é limitado porque a API exige o cabeçalho `Authorization`, que um simples link ou `<img>` não consegue enviar (o token não está em cookie). Mesmo assim, é uma dívida técnica. O front já usa `DELETE` (`src/api/medication-administrations-api.js`), então bastaria remover a linha do `[HttpGet]`. Observação: o comentário no código diz que GET é o "padrão dos outros deletes", mas isso não confere: todos os demais deletes são `[HttpDelete]`.

O caso do PUT que ignora o id da rota:

`SistemaDeCadastro/Controller/V1/DepartmentController.cs`
```csharp
[HttpPut("Update/{id}")]
public async Task<IActionResult> UpdateDepartment(UpdateDepartmentDTO department)
{
    var ret = await _departmentApp.Update(department);   // usa department.Id (do corpo)
    return Ok(ret);
}
```

Uma chamada `PUT /Update/5` com `{"id": 7, ...}` no corpo atualiza o registro **7**. Isso não é falha de segurança, porque o filtro global do DbContext só deixa enxergar registros da própria instituição (Capítulo 4, seção 4.5), mas a URL "mente". O front sempre manda os dois iguais (`departmentsApi.update(Number(model.value.id), { id: Number(model.value.id), ...payload })`), por isso nunca deu problema. O `MedicineController` mostra o motivo de existir a correção: o comentário registra que, sem ela, `entity.Id` ficava 0 e o update respondia 200 sem salvar nada.

**Rotas chamadas pelo front que não existem no back** (resultariam em **404**):

- `src/api/blood-types-api.js`: `create`, `update` e `remove` chamam `/BloodType/CreateBloodType`, `/BloodType/UpdateBloodType` e `/BloodType/DeleteBloodType/{id}`, sem o `v1`, e o `BloodTypeController` só tem os dois GET.
- `src/api/departments-api.js`: `getById` e `filter`, já descritos no Capítulo 6, seção 6.3.

Nenhuma tela usa essas funções, por isso o sistema não quebra. Mas a banca pode perguntar "o que acontece se...?".

---

## 7.3 Códigos de status que o sistema REALMENTE produz

### 7.3.1 Contagem nos controllers

Busca textual em `SistemaDeCadastro/Controller/V1/*.cs`:

| Helper | Ocorrências | Onde |
|---|---|---|
| `Ok(` | **136** | Praticamente todas as ações |
| `NotFound(` | **1** | `BloodTypeController.GetById` (na prática inalcançável) |
| `Forbid(` | **2** | `InstitutionController.GetInstitutionById` e `SubscriptionController.GetActiveSubscriptionByInstitution` |
| `BadRequest(` | 0 | — |
| `StatusCode(` | 0 | — |
| `Unauthorized(` | 0 | — |
| `Problem(` / `ValidationProblem(` | 0 | — |
| `Created(` / `CreatedAtAction(` / `NoContent(` | 0 | — |

Ou seja, **os controllers praticamente só produzem 200**. Todos os outros códigos vêm do **framework e do pipeline de middlewares**. Para não depender só da leitura de código, os comportamentos abaixo que dependem do framework (204, 400, 404, 405, 415 e 500) foram confirmados em um projeto mínimo ASP.NET Core 8 com a mesma configuração (`AddControllers()` + `[ApiController]` + `Nullable` habilitado, sem `UseExceptionHandler`). Você pode repetir o teste pelo Swagger em desenvolvimento.

### 7.3.2 Tabela-mestre

| Código | Quem produz | Quando | Corpo | Como o front reage |
|---|---|---|---|---|
| **200 OK** | Controllers (`return Ok(ret)`) | Sucesso **e também erro de negócio** (`success: false`) | `ApiResponse` em escritas; lista ou DTO puro em leituras | Escritas: `ensureSuccessfulResponse` lança `Error` se `success === false`, e o `catch` mostra `toast.error`. Leituras: usa `response.data.data ?? response.data` |
| **204 No Content** | Framework (`HttpNoContentOutputFormatter`) | `Ok(null)`, por exemplo `GetDepartmentById` ou `GetEmployeeById` com id inexistente ou de outra instituição | vazio | `response.data` chega como `''`, e a tela fica sem dados |
| **400 Bad Request** | `[ApiController]` (filtro automático de validação de modelo) | JSON malformado, tipo errado (`?id=abc`), campo `string` não anulável ausente ou `null` | `ValidationProblemDetails` (`type`, `title`, `status`, `errors`, `traceId`) | O axios lança erro. A maioria das telas mostra `error.message` ("Request failed with status code 400") |
| **401 Unauthorized** | Middleware de autenticação JWT | Sem token, token inválido, expirado (`ClockSkew = 0`) **ou** `IsSessionValid` falhou | vazio + `WWW-Authenticate: Bearer ...` | Interceptor de resposta: limpa `tltkn`, `toast.info("Sua sessão expirou...")`, redireciona para `login?redirect=...` |
| **403 Forbidden** | Middleware de autorização (policy `SaasAdmin`) **ou** `Forbid()` explícito | Usuário autenticado sem permissão | vazio | Sem tratamento específico: cai no `catch` genérico da tela |
| **404 Not Found** | Roteamento | URL que não corresponde a nenhuma rota (ex.: as de `blood-types-api.js` acima) | vazio | `catch` genérico. Observação: a página `NotFound.vue` do front é uma **rota do Vue Router** (`/:pathMatch(.*)*`), não tem relação com o 404 HTTP |
| **405 Method Not Allowed** | Roteamento | Rota existe, verbo errado (ex.: `GET /api/Department/CreateDepartment`) | vazio | `catch` genérico |
| **415 Unsupported Media Type** | `[ApiController]` | Corpo enviado sem `Content-Type: application/json` | `ProblemDetails` | Não ocorre na prática: o axios define o `Content-Type` sozinho ao enviar objeto |
| **429 Too Many Requests** | Rate limiter (`options.RejectionStatusCode = 429`) | Mais de 10 requisições por minuto, por IP, em `Login`, `ForgotPassword` e `ResetPassword` | vazio | `auth.logIn` captura e devolve "Falha ao autenticar usuário.", e a tela mostra o alerta fixo "Usuário e/ou senha inválidos" |
| **500 Internal Server Error** | Kestrel/ASP.NET (exceção **não tratada**) | Exceção fora de um `try/catch` de App (ex.: leituras sem `try`) | Produção: **vazio**. Desenvolvimento: página de exceção do desenvolvedor | `catch` genérico com a mensagem de fallback |

Os códigos 201 (*Created*), 409 (*Conflict*) e 422 (*Unprocessable Entity*) **nunca** são produzidos.

### 7.3.3 Detalhando cada um

**200 com envelope.** É o caso geral. O comentário do `LoginAccountController.Login` resume a filosofia: *"Sempre responde 200; o sucesso vem em Success."*

**204 escondido.** Este caso não aparece no código e por isso surpreende. Quando uma ação faz `return Ok(department)` e `department` é `null`, o ASP.NET Core não escreve `null` no corpo: o formatador padrão `HttpNoContentOutputFormatter` converte a resposta em **204 No Content**. Então "buscar por id inexistente" responde 204 em `DepartmentController`, `EmployeeController` e outros cujas Apps devolvem `FirstOrDefault()`.

**400 automático e "required implícito".** O `[ApiController]` liga um filtro que, se o `ModelState` for inválido, responde 400 **antes de a ação executar**. Os DTOs não têm nenhum `[Required]`, `[MaxLength]` ou `[EmailAddress]`: a busca por DataAnnotations em `Domain/DataTransferObject` não encontra nenhuma. Mesmo assim há validação automática, porque o projeto Domain tem `<Nullable>enable</Nullable>` e, nesse caso, o ASP.NET trata toda propriedade `string` **não anulável** como obrigatória. Teste com um DTO igual ao `CreateDepartmentDTO` (`public string Name`, `public string Description`):

```text
POST {"name":"Enf","description":""}    -> 200  (string vazia é aceita)
POST {"name":"Enf"}                      -> 400  "The Description field is required."
POST {"name":"Enf","description":null}   -> 400  "The Description field is required."
GET  ...ById?id=abc                      -> 400  "The value 'abc' is not valid."
```

Por isso a tela de Departamentos envia `description: model.value.description?.trim() || ''`: string vazia passa, `null` não passaria. Essa validação é **acidental**, não um projeto deliberado: as mensagens saem em inglês e nenhuma tela as lê (ver 7.5.4).

**401 e o `IsSessionValid`.** Além das validações clássicas do token (emissor, audiência, assinatura e validade com `ClockSkew = TimeSpan.Zero`), o evento `OnTokenValidated` consulta o banco:

`SistemaDeCadastro/Program.cs`
```csharp
OnTokenValidated = async context =>
{
    var authApp = context.HttpContext.RequestServices.GetRequiredService<IAuthApp>();
    if (context.Principal == null || !await authApp.IsSessionValid(context.Principal))
        context.Fail("Sessão inválida: a conta foi removida, desativada ou alterada.");
},
```

`IsSessionValid` (em `SistemaDeCadastro.APP/APP/AuthApp.cs`) recusa se a conta não existe, está inativa, ou se o papel ou a instituição mudaram desde a emissão do token. Em todos esses casos a resposta é **401**, e o motivo vai **apenas** para o console do servidor (`OnAuthenticationFailed` e `OnChallenge` fazem `Console.WriteLine`). O detalhamento de segurança está no Capítulo 4, seção 4.1.8.

**403.** Duas origens. (1) A policy `SaasAdmin` negada para um usuário **autenticado** (se não estiver autenticado, é 401). (2) O `Forbid()` explícito quando uma instituição tenta ler os dados de outra:

`SistemaDeCadastro/Controller/V1/InstitutionController.cs`
```csharp
if (!await CanAccessInstitution(User, id, _authorizationService))
    return Forbid();
```

Diferença para lembrar: **401 = "não sei quem você é"**; **403 = "sei quem você é, mas você não pode"**.

**429.** Configurado no `Program.cs` (`PermitLimit = 10`, janela de 1 minuto, `QueueLimit = 0`, partição pelo IP lido do `X-Forwarded-For`). Detalhes no Capítulo 4, seção 4.3.2. Do lado do front, vale notar uma perda de informação: `auth.logIn` (`src/auth.js`) captura **qualquer** exceção e devolve "Falha ao autenticar usuário.", e `views/Login.vue` **ignora** `result.message` e mostra sempre o texto fixo "Usuário e/ou senha inválidos". Consequência: nem o 429 nem a mensagem de bloqueio por e-mail do `LoginAttemptGuard` ("Muitas tentativas de login. Tente novamente em N minuto(s).", que volta em `message` com 200) chegam ao usuário.

**500.** Não existe `UseExceptionHandler`, `UseDeveloperExceptionPage` explícito, `IExceptionHandler` nem `AddProblemDetails` no `Program.cs` (ver também Capítulo 2, seção 2.3.1). Assim:

- Exceções **dentro** de um `try/catch` de App viram `200` com `success: false` (seção 7.5).
- Exceções **fora** de qualquer `try` sobem até o servidor. Exemplos: `DepartmentApp.GetDepartmentByFilter`, `EmployeeApp.GetAll` e `EmployeeApp.GetEmployeeByFilter` são métodos de uma linha sem `try`; banco fora do ar ou erro de serialização também caem aqui. Em **produção** a resposta é `500` com corpo vazio, e o Kestrel registra a exceção no log. Em **desenvolvimento**, o `WebApplication` do .NET 8 ativa sozinho a página de exceção do desenvolvedor, com o *stack trace*.

---

## 7.4 O contrato `ApiResponse`

### 7.4.1 A classe

`SistemaDeCadastro.Domain/Models/Stage/ApiResponse.cs`
```csharp
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string ErrorMessage { get; set; }
    public bool IsBusinessExcpetion { get; set; }
    public object Data { get; set; }
}
```

No JSON (camelCase): `{ "success", "message", "errorMessage", "isBusinessExcpetion", "data" }`. O significado de cada campo está no Capítulo 2, seção 2.6.2. Três detalhes que só aparecem olhando o uso:

- **Nem todo endpoint usa o envelope.** As **escritas** (Create, Update, Delete), o login e alguns serviços (`AdminOverview`, `BloodType.GetAll`) devolvem `ApiResponse`. A maioria das **leituras** (`GetAll...`, `Get...ById`, `...ByFilter`) devolve a lista ou o DTO paginado **sem envelope**. Por isso o front se protege com `response?.data?.data ?? response?.data` (ex.: `views/Employees/create.vue`, `loadDepartments`).
- **`Message` e `ErrorMessage` se sobrepõem.** O login põe o erro em `Message` ("E-mail ou senha inválidos"), a maioria das Apps põe em `ErrorMessage`, e `MedicationAdministrationApp.Create` preenche os dois com o mesmo texto. O front compensa lendo `errorMessage ?? message`.
- **`IsBusinessExcpetion` quase não é usado.** Só é marcado como `true` em **dois** lugares, ambos de duplicidade de horário: `MedicationAdministrationApp.Create` e `MedicinePatientClinicalConditionApp` ("Já existe esse medicamento cadastrado nesse horário."). **Nenhum arquivo do front lê esse campo**: a busca por `isBusinessExcpetion` em `src/` não encontra nada.

### 7.4.2 O erro de digitação

`IsBusinessExcpetion` deveria ser `IsBusinessException`. Corrigir significa mudar o **nome no contrato JSON**, uma mudança que quebra clientes (*breaking change*). Neste caso específico, como o front não lê o campo, a correção seria segura. Resposta honesta para a banca: *"É um erro de digitação que ficou no contrato. Como nenhum cliente o lê hoje, eu o corrigiria, e, se houvesse clientes, faria a transição publicando os dois nomes por um tempo ou usando `[JsonPropertyName]`."*

### 7.4.3 Por que um envelope uniforme? Prós e contras

| Envelope único com HTTP 200 (escolha do projeto) | Códigos de status semânticos (REST nível 2) |
|---|---|
| ✔ O front trata todas as respostas do mesmo jeito (`ensureSuccessfulResponse`) | ✔ Ferramentas (axios, navegador, monitoramento, Cloud Run) entendem o resultado só pelo código |
| ✔ Mensagem de negócio sempre em um campo conhecido | ✔ Métricas de erro reais: um painel de 4xx/5xx mostra falhas que hoje aparecem como 200 |
| ✔ Simples de implementar e de ensinar | ✔ Cache e *retries* corretos (ninguém repete um 400, pode-se repetir um 503) |
| ✘ "Mente" para a infraestrutura: um erro aparece como sucesso nos logs HTTP | ✘ Exige mapear cada erro para um código (404, 409, 422...) |
| ✘ Cada tela precisa lembrar de chamar `ensureSuccessfulResponse`, senão trata falha como sucesso | ✘ O front precisa tratar mais casos no interceptor |
| ✘ Dois formatos de erro convivem: `ApiResponse` (200) e `ProblemDetails` (400 automático) | |

Os dois modelos **não são excludentes**. O melhor caminho é manter um corpo padronizado **e** usar o status correto (seção 7.9).

### 7.4.4 Como o front lê o envelope

`src/utils/apiResponse.js`
```js
const apiMessage = (body, fallback) => {
  const validationMessages = body?.errors && typeof body.errors === 'object'
    ? Object.values(body.errors).flat().filter(Boolean)
    : []

  return body?.errorMessage ?? body?.message ?? body?.title ?? validationMessages[0] ?? fallback
}

export const ensureSuccessfulResponse = (response, fallback) => {
  const body = response?.data

  if (body?.success === false || body?.isOk === false || body?.succeeded === false)
    throw new Error(apiMessage(body, fallback))
}
```

**Por que lançar um erro?** Para que os dois tipos de falha caiam no **mesmo `catch`**: o erro HTTP (4xx e 5xx, que o axios já transforma em exceção) e o "200 com `success: false`" (que o axios trata como sucesso). `ensureSuccessfulResponse` é chamado 24 vezes em 17 telas. Note o `??` (*nullish coalescing*): ele pula `null` e `undefined`, mas **não** pula string vazia.

---

## 7.5 Tratamento de erros de ponta a ponta

### 7.5.1 No back-end: o padrão `try/catch` das Apps

Cada método de escrita de uma App segue o mesmo molde:

`SistemaDeCadastro.APP/APP/EmployeeApp.cs` (resumido)
```csharp
public async Task<ApiResponse> Delete(long id)
{
    var ret = new ApiResponse();
    try
    {
        var entity = (await _employeeRepository.FindBy(e => e.Id == id)).FirstOrDefault();
        if (entity == null)
        {
            ret.Success = false;
            ret.ErrorMessage = "Funcionário não encontrado.";
            return ret;
        }

        // Vinculos, prescricoes e administracoes guardam o funcionario (FK Restrict): sem
        // esta checagem o MySQL bloqueia e a tela so mostraria um erro generico.
        if (await _employeeRepository.HasDependencies(id))
        {
            ret.Success = false;
            ret.ErrorMessage = "Não é possível excluir o funcionário: ele está vinculado a acolhidos, medicamentos programados ou administrações de medicamento.";
            return ret;
        }

        await _employeeRepository.Delete(entity);
        ret.Success = true;
    }
    catch (Exception ex) { ret.Success = false; ret.ErrorMessage = ApiErrors.From(ex); }
    return ret;
}
```

São **dois tipos de erro** com tratamentos diferentes:

1. **Erro esperado (regra de negócio):** detectado por um `if` **antes** de tocar no banco. Devolve uma mensagem específica e útil ("Funcionário não encontrado.", "CPF inválido.").
2. **Erro inesperado (exceção):** qualquer `Exception` cai no `catch`, que chama `ApiErrors.From`.

Todos os `catch` das Apps capturam `Exception` genérico. Não há nenhum `catch (DbUpdateException)` nem outro tipo específico no projeto APP.

### 7.5.2 `ApiErrors.From`, na íntegra

`SistemaDeCadastro.Domain/Models/Stage/ApiErrors.cs`
```csharp
public static class ApiErrors
{
    public const string GenericMessage = "Não foi possível concluir a operação. Tente novamente mais tarde.";

    public static ILogger? Logger { get; set; }

    public static string From(Exception ex)
    {
        var code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

        if (Logger != null)
            Logger.LogError(ex, "Erro inesperado (código {ErrorCode})", code);
        else
            Console.Error.WriteLine($"[ERRO {code}] {DateTime.UtcNow:O} {ex}");

        return $"{GenericMessage} (código {code})";
    }
}
```

Linha a linha:

1. `Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()` cria um GUID, tira os hífens, pega os 8 primeiros caracteres (operador de intervalo `[..8]` do C# 8) e põe em maiúsculas. Resultado: algo como `AB12CD34`.
2. Se o `Logger` foi configurado (o `Program.cs` faz `ApiErrors.Logger = ...CreateLogger("SistemaDeCadastro.Erros")`), registra um **log estruturado** de nível *Error* com a exceção completa (tipo, mensagem, *stack trace*, exceções internas) e o código como propriedade `ErrorCode`. Sem logger, como em testes, escreve no `stderr`.
3. Devolve ao usuário **só** a mensagem genérica com o código.

**Importante: `ApiErrors.From` trata todos os tipos de exceção da mesma forma.** Não existe distinção entre `DbUpdateException`, `TimeoutException`, `NullReferenceException` etc. Todas geram a mesma mensagem genérica com um código novo. Se perguntarem "e se for violação de chave estrangeira?", a resposta correta é: *"Vira mensagem genérica com código. Por isso, nos casos mais comuns, eu antecipo a regra com um `if` (como o `HasDependencies` do funcionário) e aí a mensagem é específica."*

**Por que esconder a mensagem original?** A mensagem de uma `DbUpdateException` do MySQL traz nomes de tabela, coluna e constraint (ex.: `Cannot delete or update a parent row: a foreign key constraint fails (... funcionarios ... id_departamento ...)`), o que é útil para um atacante e incompreensível para a cuidadora. O **código** liga as duas pontas: o usuário informa "deu erro AB12CD34" e o suporte procura `ErrorCode = AB12CD34` no Cloud Logging. É uma versão simplificada do *correlation id*.

### 7.5.3 O que é registrado e onde

| Evento | Onde é registrado | Como |
|---|---|---|
| Exceção capturada em App | `ILogger` categoria `SistemaDeCadastro.Erros` → console → **Cloud Logging** (no Cloud Run, o que sai no console é coletado) | `LogError` com exceção e `ErrorCode` |
| Exceção **não** capturada (500) | Log do próprio ASP.NET/Kestrel | Automático do framework |
| Token inválido ou expirado | Console (`"JWT ERRO: ..."`, `"JWT CHALLENGE: ..."`) | `Console.WriteLine` em `OnAuthenticationFailed` e `OnChallenge` |
| SQL gerado | Console, **só em desenvolvimento** | `options.LogTo(Console.WriteLine, LogLevel.Information)` |
| Alterações de dados | Tabela `log_acesso` (auditoria) | Sobrescrita de `SaveChangesAsync` (Capítulo 4, seção 4.6) |
| Erro no navegador | Console do navegador | `console.error(...)` em cada `catch` |

### 7.5.4 No front-end: o que o usuário vê

Padrão repetido nas telas (ex.: `src/views/Departments/index.vue`):

```js
try {
  const response = await departmentsApi.remove(selectedDepartment.value.id)
  ensureSuccessfulResponse(response, 'Não foi possível excluir o departamento.')
  toast.success('Departamento excluído com sucesso.')
} catch (error) {
  console.error(...)
  toast.error(error.response?.data?.errorMessage ?? error.response?.data?.message ?? error.message ?? 'Não foi possível excluir o departamento.')
}
```

O que aparece no *toast* em cada situação:

| Situação | `error` no `catch` | Texto mostrado |
|---|---|---|
| 200 com `success:false` e `errorMessage` | `Error` lançado pelo `ensureSuccessfulResponse` (sem `.response`) | A `errorMessage` da API, ex.: "Departamento não encontrado." |
| 200 com `success:false` e exceção no back | idem | "Não foi possível concluir a operação. Tente novamente mais tarde. (código AB12CD34)" |
| 400 automático | Erro do axios; `data` é `ProblemDetails`, sem `errorMessage` nem `message` | `error.message` = **"Request failed with status code 400"** (em inglês) |
| 403, 404, 500 (corpo vazio) | Erro do axios; `data` = `''` | `error.message` = "Request failed with status code 403/404/500" |
| Sem rede ou CORS bloqueado | Erro do axios sem `.response` | "Network Error" |
| 401 | O interceptor age **antes**; depois o erro chega ao `catch` da tela | `toast.info` da sessão expirada **e** o `toast.error` da tela |

Duas sutilezas para a banca:

- O `apiMessage` sabe ler `title` e `errors` do `ProblemDetails`, mas só é chamado dentro de `ensureSuccessfulResponse`, que só roda em respostas 2xx. Para um 400 o axios lança **antes**, então esse ramo fica sem efeito na maioria das telas. As exceções são `views/AdminAccounts/Create.vue` e `index.vue`, que têm um helper próprio que lê `title` e `errors` do `error.response`.
- Como a cadeia `??` termina em `error.message`, que sempre existe em erros do axios, o texto de *fallback* específico da tela (ex.: "Não foi possível excluir o departamento.") **nunca** é usado nesse ramo. Ele só aparece pelo `ensureSuccessfulResponse` quando a API não manda mensagem.

---

## 7.6 Validação em camadas

### 7.6.1 Por que validar em mais de uma camada

A regra de ouro: **nunca confie no cliente**. O JavaScript do front roda na máquina do usuário. Qualquer pessoa pode abrir as ferramentas do navegador, desligar uma regra, ou chamar a API diretamente com `curl` ou Postman, ignorando o formulário. Por isso:

- a validação do **front** é para **usabilidade** (resposta imediata, sem ida ao servidor);
- a validação do **back-end** é para **correção e segurança** (a única que garante algo);
- o **banco** é a **última linha de defesa** (garante a integridade mesmo que exista um bug no código).

### 7.6.2 (a) Front: regras Vuetify e `utils/validators.js`

O Vuetify aceita em `:rules` um array de funções que devolvem `true` ou a mensagem de erro. O `VForm.validate()` executa todas antes do envio:

`src/views/Employees/create.vue`
```js
const requiredRules = [
  v => !!v || 'Este campo é obrigatório',
]

const emailRule = v => {
  return !v || /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(v) || 'E-mail inválido'
}
```
```html
<VTextField :rules="[...requiredRules, ...cpfRules()]" ... />
<VTextField :rules="[...requiredRules, ...phoneRules()]" ... />
```
```js
const submit = async () => {
  const { valid } = await formRef.value.validate()
  if (!valid) return
  ...
}
```

`src/utils/validators.js` reimplementa **as mesmas regras** do back-end (`isValidCpf` com módulo 11, `isValidPhone` com a mesma lista de DDDs da Anatel, `isValidCep`) e usa **as mesmas mensagens** ("CPF inválido.", "Telefone inválido."). O comentário do arquivo diz que elas "espelham as regras do backend (SistemaDeCadastro.Domain/Validators)". **Por quê?** Para o usuário ver o mesmo texto, seja o erro pego no navegador ou na API.

### 7.6.3 (b) API: model binding e DataAnnotations

- **DataAnnotations: não existem.** Nenhum DTO em `Domain/DataTransferObject` ou `Domain/Filters` usa `[Required]`, `[StringLength]`, `[EmailAddress]` ou `[Range]`. O único `using System.ComponentModel.DataAnnotations.Schema` é de mapeamento, não de validação.
- **O que existe é implícito**, como mostrado em 7.3.3: conversão de tipos (texto em `long` falha e gera 400), JSON malformado gera 400, e `string` não anulável ausente ou `null` gera 400 por causa do `<Nullable>enable</Nullable>`.

Seja precisa na banca: *"Não usei DataAnnotations. A validação estrutural é a do model binding do ASP.NET, e as regras de verdade estão nas Apps."*

### 7.6.4 (c) Aplicação: regras de negócio nas classes App

Os validadores reutilizáveis ficam em **`SistemaDeCadastro.Domain/Validators/`** (`CpfValidator`, `PhoneValidator`, `CepValidator`, `PasswordValidator`). A pasta `Domain/Utils` contém só `DateTimeUtils` e `MedicationStatus`.

`SistemaDeCadastro.Domain/Validators/CpfValidator.cs` (núcleo)
```csharp
public static bool IsValid(string? cpf)
{
    var digits = Normalize(cpf);                       // remove máscara
    if (digits.Length != 11) return false;
    if (digits.Distinct().Count() == 1) return false;  // 111.111.111-11
    var numbers = digits.Select(c => c - '0').ToArray();
    if (numbers[9]  != CalculateCheckDigit(numbers, 9, 10))  return false;
    if (numbers[10] != CalculateCheckDigit(numbers, 10, 11)) return false;
    return true;
}
```

Tipos de validação encontrados nas Apps:

| Tipo | Exemplo real | Arquivo |
|---|---|---|
| Formato (CPF, telefone) | `if (!string.IsNullOrWhiteSpace(entity.Cpf) && !CpfValidator.IsValid(entity.Cpf))` | `EmployeeApp.cs`, `PatientApp.cs`, `InstitutionApp.cs` |
| Normalização | Grava só os dígitos: `CpfValidator.Normalize(entity.Cpf)` | idem |
| Obrigatoriedade | "Departamento do funcionário é obrigatório.", "Nome deve ser preenchido.", "Email e Senha devem ser preenchidos." | `EmployeeApp.cs`, `LoginAccountApp.cs` |
| Força de senha | 8 ou mais caracteres, com letras e números (`PasswordValidator`) | `LoginAccountApp.cs` |
| Duplicidade | CPF de acolhido na mesma instituição ("CPF já é atribuido a outro paciente"); e-mail de conta ("Já existe uma conta com este email."); mesmo medicamento no mesmo horário | `PatientApp.cs`, `LoginAccountApp.cs`, `MedicationAdministrationApp.cs`, `MedicinePatientClinicalConditionApp.cs` |
| Posse de referências (anti-IDOR) | `ValidateReferences` confere se acolhido, medicamento programado e funcionário são da instituição do usuário; `DepartmentIsVisible` faz o mesmo com o departamento | `MedicationAdministrationApp.cs`, `MedicinePatientClinicalConditionApp.cs`, `EmployeeApp.cs` |
| Dependências antes de excluir | `HasDependencies` no funcionário | `EmployeeApp.cs` + `EmployeeRepository.cs` |
| Contexto do usuário | "Não foi possível identificar a instituição do usuário logado." | quase todas as Apps de criação |

`ValidateReferences` merece destaque porque une validação e segurança:

`SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs`
```csharp
// Os ids vem do cliente: confere que acolhido, medicamento programado e
// funcionario sao da instituicao do usuario (os repositorios ja aplicam o
// filtro de instituicao). Retorna a mensagem de erro ou null se estiver ok.
private async Task<string?> ValidateReferences(long medicinePatientClinicalConditionId, long patientId, long? employeeId)
{
    if (!await _patientRepository.Any(p => p.Id == patientId))
        return "Acolhido não encontrado para a instituição do usuário logado.";
    ...
}
```

### 7.6.5 (d) Banco de dados: constraints

Configuradas no `SistemaCadastroContext.cs` (Fluent API) e materializadas pelas migrations:

- **NOT NULL** (`.IsRequired()`) e **tamanho máximo** (`.HasMaxLength(...)`) em várias colunas, por exemplo `nome` com 150 e `cpf` com 14.
- **Chaves estrangeiras com `DeleteBehavior.Restrict`** em todos os relacionamentos configurados (21 ocorrências no *snapshot* das migrations): o MySQL **recusa** apagar um "pai" que tenha "filhos". Exemplo: `funcionarios.id_departamento → departamentos`.
- **Índices únicos:** `Patient.Cpf`, `Employee.Cpf`, `LoginAccount.Email`, `Institution.Cnpj` e `Payment.ExternalTransactionId`.

**Desalinhamentos entre camadas** (bom mostrar que você conhece):

1. O índice único de `Patient.Cpf` é **global**, mas a checagem da App é **por instituição** (`FindPatientByCPF(cpf, institutionId)`). Se duas ILPIs cadastrarem o mesmo CPF, a App deixa passar, o MySQL recusa com violação de índice único, e o usuário vê a **mensagem genérica com código**, não "CPF já cadastrado".
2. `Employee.Cpf` também é único, mas `EmployeeApp` **não verifica duplicidade**. Um CPF repetido só é barrado pelo banco, de novo com a mensagem genérica.
3. Excluir **departamento** com funcionários: `DepartmentApp.Delete` **não** faz checagem prévia (ao contrário do funcionário). Quem barra é a FK `Restrict`, e a mensagem é genérica (o Capítulo 6, seção 6.4.4, já aponta isso).

### 7.6.6 Tabela-resumo

| Validação | Front (Vuetify) | API (binding) | App (negócio) | Banco |
|---|---|---|---|---|
| Campo obrigatório (nome etc.) | `requiredRules` em cada tela | `string` não anulável ausente ou `null` → 400 | `IsNullOrWhiteSpace` em alguns campos (`LoginAccountApp`, `EmployeeApp`) | `IsRequired()` → NOT NULL |
| CPF válido | `cpfRules()` — `utils/validators.js` | — | `CpfValidator.IsValid` — `Domain/Validators/CpfValidator.cs` | `HasMaxLength(14)` |
| Telefone válido | `phoneRules()` | — | `PhoneValidator.IsValid` | `HasMaxLength(20)` |
| CEP válido | `cepRules()` | — | `CepValidator` em `Infra/Services/ViaCepClient.cs` | — |
| E-mail | `emailRule` (regex) — `Employees/create.vue` | — | Duplicidade de conta — `LoginAccountApp.cs` | Índice único `LoginAccount.Email` |
| Senha forte | — | — | `PasswordValidator` (8 ou mais, letras e números) | — |
| Tipo numérico, data, JSON | `type` do input | Conversão automática → 400 | — | Tipos das colunas |
| CPF duplicado | — | — | Só acolhido, e por instituição — `PatientApp.cs` | Índice único global (acolhido e funcionário) |
| Referência de outra instituição | — | — | `ValidateReferences`, `DepartmentIsVisible` + filtro global | FK garante só a existência |
| Excluir registro em uso | — | — | `HasDependencies` (só funcionário) | FK `Restrict` |
| Duplicidade de horário de medicamento | — | — | `MedicationAdministrationApp`, `MedicinePatientClinicalConditionApp` (`IsBusinessExcpetion = true`) | — |

---

## 7.7 CORS, preflight, serialização, datas e paginação

### 7.7.1 CORS e o preflight `OPTIONS`

O que é CORS e por que ele não é autenticação está no Capítulo 4, seção 4.7.2. O que interessa aqui é **o efeito na comunicação**:

- Toda requisição do front envia `Authorization` e, nos POST e PUT, `Content-Type: application/json`. Esses cabeçalhos tornam a requisição "não simples", e então o navegador envia **antes** uma requisição `OPTIONS` (o **preflight**) perguntando se pode. Na prática, **cada chamada autenticada vira duas idas ao servidor**.
- No pipeline, `UseCors("Frontend")` vem **antes** de `UseAuthentication()` e `UseAuthorization()`. Isso é essencial: o preflight não leva token e, se passasse pela autenticação primeiro, levaria 401 e o navegador bloquearia a chamada real. O middleware de CORS responde o `OPTIONS` sozinho (204, com os cabeçalhos `Access-Control-Allow-*`).
- A policy usa `WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader()`. **Não** há `SetPreflightMaxAge`, então o navegador guarda a resposta do preflight por pouco tempo e repete o `OPTIONS` com frequência. É uma otimização possível.
- Se a origem não estiver na lista (ex.: o front rodando em outra porta), a API até processa a requisição, mas o navegador **esconde a resposta**. No axios isso aparece como `Network Error`, sem `error.response`.

### 7.7.2 Serialização

Já visto em 7.1.2: System.Text.Json com camelCase padrão, sem `AddJsonOptions`, sem `ReferenceHandler`, sem conversores personalizados. Enums e datas usam o formato padrão do serializador.

### 7.7.3 Datas e horas: horário de parede de São Paulo versus UTC

Este é um ponto delicado, e o sistema **não é totalmente uniforme**.

**No back-end**, a regra para tudo que envolve medicação é o **horário de parede de São Paulo**, independente de o servidor rodar em UTC (Cloud Run):

`SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`
```csharp
// "Agora" no horario de parede de Sao Paulo (Kind Unspecified), independente do
// fuso em que o servidor roda (ex.: UTC no Cloud Run).
public static DateTime NowSaoPaulo() { ... }

// Transforma um horario de parede de Sao Paulo em DateTimeOffset com o offset
// explicito (ex.: "2026-10-14T14:41:00-03:00").
public static DateTimeOffset ToSaoPauloOffset(DateTime wallClock) { ... }
```

O serializador escreve um `DateTime` com `Kind = Unspecified` **sem fuso** (`"2026-10-14T14:41:00"`), um `DateTime` UTC com `Z` e um `DateTimeOffset` com o *offset* (`"-03:00"`). Os lembretes (`NextDoseDateTime`) usam `ToSaoPauloOffset`, o formato mais seguro.

**No front**, convivem duas estratégias:

| Estratégia | Onde | O que é enviado |
|---|---|---|
| **Horário local sem fuso** (correto para o back) | `views/PatientMedicines/index.vue` (registrar administração), `utils/dailyMedicationReport.js` | `"2026-10-14T22:30:00"`. O comentário do código explica que `toISOString()` "somaria 3 horas (uma dose das 22:30 seria gravada como 01:30 do dia seguinte)" |
| **UTC via `toISOString()`** | `views/Appointments/create.vue` e `update.vue` (`dateTime`), `views/Patients/Create.vue` e `update.vue` (`birthDate`, `diagnosisDate`), `views/InternalAgent/index.vue` (`referenceDate`) | `"2026-10-14T13:00:00.000Z"` |

Para as datas de nascimento, enviar `"...T03:00:00.000Z"` não causa problema, porque a coluna é `date` e o dia não muda. Já para **agendamentos**, o valor chega como UTC e as Apps (`AppointmentApp`) gravam `entity.DateTime` sem conversão. Ao voltar sem indicação de fuso, o front o interpreta como horário local. **Existe risco de deslocamento de 3 horas** nesse fluxo. Teste antes da banca e, se perguntarem, reconheça: *"A padronização ideal é trafegar sempre `DateTimeOffset` com offset explícito, ou sempre UTC com conversão na borda. Fiz isso nos medicamentos, que são o fluxo crítico, mas ainda não nos agendamentos."*

### 7.7.4 Contrato de paginação

Há **dois** contratos.

**(1) Filtros por POST (a maioria):** o corpo é um `*FilterDTO` com os campos opcionais e `Page` (padrão 1). A resposta é um `Paged*DTO` **sem** envelope:

`SistemaDeCadastro.Domain/Pageds/PagedDepartmentDTO.cs`
```csharp
public class PagedDepartmentDTO
{
    public int Count { get; set; }                 // total de registros
    public int Page { get; set; }                  // página atual
    public int TotalPages { get; set; }            // ceil(Count / 15)
    public int ItensPerPage { get => 15; }         // fixo, só leitura
    public List<DepartmentListDTO> Departments { get; set; } = new();
}
```

JSON: `{ "count", "page", "totalPages", "itensPerPage", "departments": [...] }`. Observações: o tamanho da página é **fixo em 15** e o cliente não consegue mudá-lo (a propriedade só tem `get`). O nome `ItensPerPage` mistura português e inglês. E **o nome da lista muda por recurso** (`departments`, `medicines`, `patients`...), o que impede um componente de paginação genérico no front. A mecânica `Skip/Take` está no Capítulo 2, seção 2.6.4.

**(2) Painel administrativo por GET:** `GET /api/AdminOverview/Institutions?search=&status=&plan=&sort=&page=1&perPage=10`, com `perPage` escolhido pelo cliente (padrão 10). A resposta vem **dentro** de um `ApiResponse`, com `items`, `page`, `perPage`, `totalPages` (nomes fixados com `[JsonPropertyName]`). É o formato mais próximo do REST. A tela `views/AdminOverview/print.vue` pede até `perPage: 100` para imprimir.

---

## 7.8 Diagramas de sequência

### 7.8.1 Erro de negócio: excluir um funcionário vinculado

O back-end trata esse caso com uma mensagem específica. Observação honesta: **o front não tem botão de excluir funcionário** (nenhuma tela chama `employeesApi.remove`), então esse fluxo é exercitado pela API, por exemplo pelo Swagger. O cliente abaixo representa qualquer chamador. Com o front, o comportamento seria o mesmo das outras telas: `ensureSuccessfulResponse` seguido de `toast.error`.

```mermaid
sequenceDiagram
    autonumber
    participant C as Cliente - tela ou Swagger
    participant MW as Pipeline ASP.NET - CORS, JWT, Authorization
    participant Ctl as EmployeeController
    participant App as EmployeeApp
    participant Repo as EmployeeRepository
    participant DB as MySQL

    C->>MW: DELETE /api/Employee/DeleteEmployee/12 com Bearer token
    MW->>MW: valida assinatura, expiracao e IsSessionValid
    MW->>Ctl: requisicao autenticada
    Ctl->>App: Delete 12
    App->>Repo: FindBy Id igual a 12
    Repo->>DB: SELECT com filtro global da instituicao
    DB-->>Repo: 1 linha
    App->>Repo: HasDependencies 12
    Repo->>DB: EXISTS em vinculos, prescricoes e administracoes
    DB-->>Repo: true
    Repo-->>App: true
    App-->>Ctl: ApiResponse success false com errorMessage especifica
    Ctl-->>C: HTTP 200 com success false
    Note over C: no front, ensureSuccessfulResponse lancaria Error e o catch mostraria toast.error com a mensagem
```

**Contraste: excluir um departamento com funcionários (tela real `views/Departments/index.vue`).** Como `DepartmentApp.Delete` não verifica dependências antes, o erro só aparece no banco:

```mermaid
sequenceDiagram
    autonumber
    participant U as Usuario
    participant V as Departments index.vue
    participant AX as axios e interceptors
    participant App as DepartmentApp
    participant DB as MySQL
    participant LOG as Cloud Logging

    U->>V: clica em Excluir
    V->>AX: departmentsApi.remove 3
    AX->>App: DELETE /api/Department/DeleteDepartment/3 com Bearer
    App->>DB: DELETE FROM departamentos WHERE id 3
    DB-->>App: erro de FK Restrict, existem funcionarios
    App->>App: catch Exception e chama ApiErrors.From
    App->>LOG: LogError com excecao completa e ErrorCode AB12CD34
    App-->>AX: HTTP 200 success false errorMessage generica com codigo AB12CD34
    AX-->>V: response
    V->>V: ensureSuccessfulResponse lanca Error
    V->>U: toast.error Nao foi possivel concluir a operacao, codigo AB12CD34
```

### 7.8.2 Token expirado: 401, interceptor e login

```mermaid
sequenceDiagram
    autonumber
    participant U as Usuario
    participant V as Tela Vue
    participant RQ as Interceptor de requisicao
    participant API as API - JwtBearer
    participant RS as Interceptor de resposta
    participant R as Vue Router
    participant L as Login.vue

    U->>V: abre a lista de acolhidos
    V->>RQ: apiService.get /Patient/GetAllPatients
    RQ->>RQ: le tltkn do sessionStorage e adiciona Authorization Bearer
    RQ->>API: GET com token expirado
    API->>API: ValidateLifetime falha, ClockSkew zero
    API-->>RS: HTTP 401 com WWW-Authenticate Bearer
    RS->>RS: status 401 e rota atual diferente de login
    RS->>RS: sessionStorage.removeItem tltkn
    RS->>U: toast.info Sua sessao expirou
    RS->>R: push login com redirect igual a rota atual
    RS-->>V: Promise.reject error
    V->>U: toast.error do catch da tela
    R->>L: exibe a tela de login
    U->>L: informa e-mail e senha
    L->>R: push para a rota do redirect
```

O mesmo fluxo acontece quando o token ainda é válido mas a conta foi desativada ou teve o papel alterado: o `OnTokenValidated` chama `context.Fail(...)` e o resultado também é 401.

---

## 7.9 Limitações e dívida técnica deste tema, e como melhorar

| # | Limitação (verificada) | Impacto | Melhoria proposta |
|---|---|---|---|
| 1 | Erros de negócio voltam como **200** | Monitoramento não enxerga falhas; cada tela depende de `ensureSuccessfulResponse` | Mapear: não encontrado → **404**, duplicidade ou em uso → **409**, regra violada → **422** ou **400**, criação → **201** |
| 2 | Dois formatos de erro (`ApiResponse` e `ProblemDetails`) | Front com lógica duplicada; 400 aparece em inglês | Adotar **ProblemDetails (RFC 7807, atualizada pela RFC 9457)** para todos os erros: `AddProblemDetails()` e `return Problem(...)` / `ValidationProblem(...)` |
| 3 | **Sem middleware global de exceção**; leituras sem `try` geram 500 vazio | Usuário recebe "Request failed with status code 500" | `app.UseExceptionHandler()` + uma classe `IExceptionHandler` (.NET 8) que registre o log com código e devolva ProblemDetails. Isso tiraria o `try/catch` repetido de dezenas de métodos |
| 4 | `ApiErrors.From` não distingue tipos de exceção | Violação de FK ou índice único vira mensagem genérica | No handler global, tratar `DbUpdateException` (FK → 409 "registro em uso", único → 409 "já cadastrado") |
| 5 | Rotas com nome de ação, `api/v1` só em um controller | Pouco REST, versionamento inconsistente | `GET /api/v1/departments`, `GET /api/v1/departments/{id}`, `POST /api/v1/departments`, `PUT /api/v1/departments/{id}`, `DELETE /api/v1/departments/{id}`; versionamento com `Asp.Versioning` |
| 6 | PUT ignora o `{id}` da rota (18 de 20) | URL e corpo podem divergir | Usar o id da rota ou validar `if (id != dto.Id) return BadRequest()` |
| 7 | GET que exclui (`DeleteMedicationAdministration`) | Viola a semântica de GET seguro | Remover `[HttpGet]` (o front já usa DELETE) |
| 8 | Filtros por POST | Sem cache HTTP, semântica de escrita | `GET` com `[FromQuery]`, como já faz o `AdminOverview` |
| 9 | Sem DataAnnotations nem FluentValidation | Regras estruturais espalhadas pelas Apps; 400 acidental e em inglês | `[Required]`, `[StringLength]`, `[EmailAddress]` nos DTOs, com mensagens em português, ou FluentValidation |
| 10 | Mensagens de bloqueio de login e 429 não chegam ao usuário | Usuário bloqueado não sabe esperar | `Login.vue` exibir `result.message`; `auth.logIn` tratar `error.response.status === 429` |
| 11 | Datas: agendamentos em UTC, medicamentos em horário de parede | Risco de deslocamento de 3 h | Padronizar `DateTimeOffset` em todos os DTOs de data e hora |
| 12 | Paginação fixa em 15, nome da lista variável | Componente genérico impossível | `PagedResult<T>` com `items`, `page`, `pageSize`, `totalCount`, `totalPages` |
| 13 | Funções de API apontando para rotas inexistentes | 404 se alguém usar | Remover ou corrigir; gerar o cliente a partir do Swagger (OpenAPI) |
| 14 | `IsBusinessExcpetion` com erro de digitação e não lido pelo front | Contrato confuso | Renomear (o front não usa) ou substituir pelo próprio status 409/422 |

Como seria a melhoria nº 3 (**não existe no código, é proposta**):

```csharp
// PROPOSTA - nao implementado no projeto
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var code = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        log.LogError(ex, "Erro inesperado (código {ErrorCode})", code);

        var (status, title) = ex is DbUpdateException
            ? (StatusCodes.Status409Conflict, "O registro está em uso ou já existe.")
            : (StatusCodes.Status500InternalServerError, ApiErrors.GenericMessage);

        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status, Title = title, Extensions = { ["errorCode"] = code }
        }, ct);
        return true;
    }
}
// Program.cs: builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
//             builder.Services.AddProblemDetails();  app.UseExceptionHandler();
```

E no front bastaria **um** interceptor de resposta que lesse `error.response.data.title` e `errors` para todas as telas, em vez de repetir a cadeia `??` em cada `catch`.

---

## 7.10 Perguntas da banca (com respostas fundamentadas no código)

**1. [Fácil] O que é uma requisição HTTP e quais são suas partes?**
Método, URL, cabeçalhos e corpo opcional. A resposta tem código de status, cabeçalhos e corpo. Exemplo do sistema: `PUT /api/Department/Update/3` com `Authorization: Bearer ...` e corpo JSON, respondido com `200` e um `ApiResponse` (seção 7.1.1).

**2. [Fácil] Por que o front lê `success` e não `Success`?**
O System.Text.Json do ASP.NET Core serializa em camelCase por padrão, e o `Program.cs` não muda isso (`AddControllers()` sem `AddJsonOptions`). Por isso `src/utils/apiResponse.js` testa `body?.success === false`.

**3. [Fácil] Qual a diferença entre 401 e 403 no sistema?**
401: o middleware JWT não reconheceu o usuário (sem token, token inválido ou expirado, ou `IsSessionValid` falhou). 403: o usuário é conhecido, mas a policy `SaasAdmin` negou ou o controller chamou `Forbid()` (`InstitutionController`, `SubscriptionController`). Só o 401 tem tratamento no front (interceptor em `src/api/api-service.js`).

**4. [Fácil] Onde o token é colocado em cada requisição?**
No interceptor de requisição de `src/api/api-service.js`, que lê `sessionStorage.getItem("tltkn")` e define `config.headers.Authorization = \`Bearer ${user.token}\``. Chamadas ao ViaCEP são excluídas.

**5. [Fácil] A API é RESTful?**
Parcialmente. Tem recursos por controller e é *stateless* (JWT), mas usa nomes de ação nas rotas (`GetAllDepartments`), filtros por POST e quase sempre 200. Fica entre os níveis 1 e 2 de Richardson e não tem HATEOAS (seção 7.1.5).

**6. [Intermediária] Explique o modelo de maturidade de Richardson e situe a API.**
Nível 0: um endpoint, tudo via POST. Nível 1: recursos. Nível 2: verbos HTTP e status semânticos. Nível 3: hipermídia. A API cumpre o nível 1 e usa verbos razoavelmente (57 GET, 35 POST, 20 PUT, 23 DELETE), mas os status não são semânticos (136 `Ok(` contra 1 `NotFound()` e 2 `Forbid()`), então não chega ao nível 2 completo.

**7. [Intermediária] Por que devolver 200 com `success: false` em vez de 400 ou 404?**
Para ter um envelope único e tratar tudo com `ensureSuccessfulResponse`. Prós: simplicidade e uniformidade. Contras: a infraestrutura vê erro como sucesso, cada tela precisa lembrar de checar o corpo e existem dois formatos de erro. Eu manteria o envelope e adotaria os status corretos (seções 7.4.3 e 7.9).

**8. [Intermediária] O que acontece quando ocorre uma exceção no banco ao salvar?**
Dentro do `try` da App, o `catch (Exception ex)` chama `ApiErrors.From(ex)`, que gera um código de 8 caracteres, registra a exceção completa com `LogError` (categoria `SistemaDeCadastro.Erros`, coletada pelo Cloud Logging) e devolve "Não foi possível concluir a operação. Tente novamente mais tarde. (código XXXXXXXX)". A resposta é 200 com `success: false`, e o front mostra o texto no `toast.error`.

**9. [Intermediária] `ApiErrors.From` trata `DbUpdateException` de forma especial?**
Não. Todo tipo de exceção recebe a mesma mensagem genérica (`SistemaDeCadastro.Domain/Models/Stage/ApiErrors.cs`). Mensagens específicas existem só quando a regra é antecipada por um `if`, como o `HasDependencies` em `EmployeeApp.Delete`.

**10. [Intermediária] Existe um middleware global de tratamento de exceções?**
Não. Não há `UseExceptionHandler` nem `IExceptionHandler` no `Program.cs`. Exceções fora dos `try/catch` das Apps (ex.: `EmployeeApp.GetEmployeeByFilter`, que é uma linha sem `try`) geram 500 com corpo vazio em produção. É a primeira melhoria que eu faria (seção 7.9, item 3).

**11. [Intermediária] Seus DTOs têm `[Required]`? Então como o 400 acontece?**
Não têm nenhuma DataAnnotation. O 400 vem do `[ApiController]`: JSON malformado, tipos inválidos, e propriedades `string` não anuláveis ausentes ou `null`, que o ASP.NET trata como obrigatórias porque o projeto Domain tem `<Nullable>enable</Nullable>`. String vazia passa. As regras de negócio reais estão nas Apps.

**12. [Intermediária] Por que validar no front e no back?**
O front valida para usabilidade (`:rules` do Vuetify, `src/utils/validators.js`). O back valida porque o cliente não é confiável: qualquer um pode chamar a API pelo Postman e pular o formulário. Por isso `CpfValidator` e `PhoneValidator` (`Domain/Validators`) são aplicados de novo em `EmployeeApp`, `PatientApp` e `InstitutionApp`. O banco é a última defesa (FK `Restrict`, índices únicos, NOT NULL).

**13. [Intermediária] O que é o preflight e por que `UseCors` vem antes de `UseAuthentication`?**
É o `OPTIONS` que o navegador envia antes de uma requisição "não simples" (com `Authorization` ou `Content-Type: application/json`) para perguntar se a origem pode chamar. O preflight não leva token. Se a autenticação viesse antes, ele levaria 401 e a chamada real seria bloqueada. O middleware de CORS responde o `OPTIONS` sozinho.

**14. [Difícil] O que acontece se o front chamar `GET /api/Department/GetDepartmentById?id=999` e o departamento não existir?**
A App devolve `null`, a ação faz `Ok(null)` e o `HttpNoContentOutputFormatter` do ASP.NET transforma isso em **204 No Content**, não em 404. O front recebe `response.data` vazio. Para seguir REST, o controller deveria devolver `NotFound()`.

**15. [Difícil] Por que o PUT tem `{id}` na rota se o controller não o usa?**
É herança de convenção: 18 dos 20 métodos `Update/{id}` recebem só o DTO e usam o `Id` do corpo. Só `MedicineController` (preenche se vier 0) e `MedicinePatientClinicalConditionController` (sobrescreve) usam a rota. Não é falha de segurança graças ao filtro global por instituição, mas a URL pode divergir do corpo. O correto é usar o id da rota ou rejeitar a divergência com 400.

**16. [Difícil] Há algum GET que altera dados?**
Sim: `DeleteMedicationAdministration/{id}` aceita `[HttpGet]` e `[HttpDelete]` (`MedicationAdministrationController.cs`). Isso viola a segurança e a idempotência esperadas do GET. O risco de CSRF é baixo porque a autenticação usa o cabeçalho `Authorization` (não cookie), mas o `[HttpGet]` deveria ser removido, já que o front usa DELETE.

**17. [Difícil] Um usuário bloqueado por excesso de tentativas vê a mensagem de bloqueio?**
Não. `AuthApp.Login` devolve 200 com `message: "Muitas tentativas de login..."` e o rate limiter devolve 429, mas `auth.logIn` (`src/auth.js`) converte falhas em `{ isAuthorized: false }` e `views/Login.vue` mostra sempre o texto fixo "Usuário e/ou senha inválidos", sem usar `result.message`. A proteção funciona, mas a mensagem se perde.

**18. [Difícil] Como o sistema lida com fuso horário entre front e back?**
Nos medicamentos, o back usa `DateTimeUtils.NowSaoPaulo()` e devolve `DateTimeOffset` com `-03:00` (`ToSaoPauloOffset`), e o front envia horário local sem `Z` (`views/PatientMedicines/index.vue` explica que `toISOString` somaria 3 horas). Em agendamentos e datas de cadastro do acolhido, o front usa `toISOString()` (UTC). Para datas puras isso é inofensivo, mas em agendamentos há risco de deslocamento. A correção é padronizar `DateTimeOffset`.

**19. [Difícil] Se duas instituições cadastrarem um acolhido com o mesmo CPF, o que acontece?**
`PatientApp.CreatePatient` só verifica duplicidade **na mesma instituição** (`FindPatientByCPF(cpf, institutionId)`), mas o índice único de `Patient.Cpf` no `SistemaCadastroContext.cs` é **global**. O MySQL recusa o segundo cadastro, a App cai no `catch` e o usuário vê a mensagem genérica com código. As duas camadas estão desalinhadas: ou o índice passa a ser composto (`InstitutionId` + `Cpf`), ou a checagem passa a ser global com uma mensagem clara.

**20. [Difícil] Como você levaria a API ao nível 2 de Richardson sem quebrar o front?**
(1) Criar um `IExceptionHandler` global com ProblemDetails (RFC 7807/9457). (2) Devolver 404, 409, 422 e 201 conforme o caso, mantendo um corpo padronizado. (3) Ajustar **um** interceptor de resposta no `api-service.js` para ler `title`/`errors`, removendo a cadeia `??` das telas. (4) Introduzir rotas REST em `api/v1/...` em paralelo às antigas e migrar tela por tela, por exemplo com um alias no `departments-api.js`, removendo as antigas no fim.

---

# 8. Testes, infraestrutura e implantação

> **Objetivo deste capítulo:** explicar como o sistema é testado, como ele é empacotado em container, onde e como roda em produção, como as configurações e os segredos são tratados e quais são as limitações reais dessa parte do projeto. Tudo aqui foi conferido no código dos dois repositórios (backend .NET 8 e front Vue 3). Quando algo **não existe**, o texto diz isso claramente, porque a banca costuma perguntar exatamente sobre essas lacunas.

---

## 8.1 Estratégia de testes

### 8.1.1 O que é testado e com quais ferramentas

O backend tem **um projeto de testes ativo**: `SistemadeCadastro.Test`, que usa:

| Ferramenta | Para que serve |
|---|---|
| **xUnit** (`xunit` 2.9.2) | framework de testes: marca métodos com `[Fact]` (um caso) ou `[Theory]` + `[InlineData]` (vários casos com dados diferentes) |
| **EF Core InMemory** (`Microsoft.EntityFrameworkCore.InMemory` 8.0.0) | banco de dados "de mentira", que vive só na memória durante o teste |
| **Microsoft.NET.Test.Sdk** + `xunit.runner.visualstudio` | permitem rodar os testes pelo `dotnet test` e pelo Visual Studio |
| `coverlet.collector` | coletor de cobertura de código (está instalado, mas **nenhum relatório de cobertura é gerado hoje**) |

Arquivo: `SistemadeCadastro.Test/SistemadeCadastro.Test.csproj`

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.0.0" />
<PackageReference Include="coverlet.collector" Version="6.0.0" />
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.12.0" />
<PackageReference Include="xunit" Version="2.9.2" />
...
<ProjectReference Include="..\SistemaDeCadastro.APP\SistemaDeCadastro.APP.csproj" />
<ProjectReference Include="..\SistemaDeCadastro.Domain\SistemaDeCadastro.Domain.csproj" />
<ProjectReference Include="..\SistemaDeCadastro.Infra\SistemaDeCadastro.Infra.csproj" />
```

Repare que o projeto de testes referencia as camadas **APP** (regras de negócio), **Domain** (entidades, `DbContext`, validadores) e **Infra** (repositórios), mas **não** referencia o projeto da API (`SistemaDeCadastro`, onde ficam os controllers). Ou seja: os testes exercitam a lógica abaixo dos controllers; as rotas HTTP em si não são testadas.

> **Sobre a pasta `SistemaDeCadastroTeste`:** ela contém apenas `bin/` e `obj/` (restos de compilação), nenhum arquivo `.cs` versionado no Git e não faz parte da solução (`SistemaDeCadastro.sln`). É um projeto antigo abandonado; se a banca perguntar, o projeto de testes oficial é o `SistemadeCadastro.Test`.

### 8.1.2 Unitário x integração: onde cada teste se encaixa

- **Teste unitário** testa uma peça isolada, sem banco, sem rede, sem outras classes reais. No projeto, o melhor exemplo são os testes de validadores (`ValidatorsTests.cs`): chamam `CpfValidator.IsValid("...")` e conferem `true`/`false`. Nada mais participa.
- **Teste de integração** testa várias peças reais trabalhando juntas. A maior parte dos testes do projeto é desse tipo: cria a **App real** (ex.: `PatientApp`), com os **repositórios reais**, sobre um **`DbContext` real** (o mesmo `SistemaDeCadastroContext` da produção, com os filtros por instituição e a auditoria), trocando apenas o banco MySQL pelo banco em memória.

Por isso, a forma honesta de descrever a suíte é: **"testes de integração das camadas de aplicação e de dados, com banco em memória, mais alguns testes unitários de validadores e de segurança"**. Não há testes de ponta a ponta (navegador → API → banco) nem testes do front.

### 8.1.3 Por que EF Core InMemory

| Vantagem | Explicação simples |
|---|---|
| **Rápido** | Não abre conexão de rede nem disco. A suíte inteira (226 casos) roda em cerca de **7 segundos**. |
| **Isolado** | Cada teste cria um banco com nome único (`Guid.NewGuid()`), então um teste não "suja" o outro e a ordem de execução não importa. |
| **Sem dependência externa** | Não precisa do MySQL da Aiven nem de senha. Qualquer pessoa clona o repositório e roda `dotnet test`. |
| **Usa o `DbContext` real** | Os filtros globais por instituição (`HasQueryFilter`) e a auditoria (`SaveChangesAsync` sobrescrito) são executados de verdade. |

**Limitações (a banca adora perguntar):**

1. **Não impõe chaves estrangeiras (FKs).** No MySQL, apagar um funcionário que está ligado a um medicamento é bloqueado pela FK `Restrict`. No InMemory, não. Por isso o código passou a **verificar as dependências antes de excluir** (ver 7.2) e os testes conferem essa verificação, mas o comportamento da FK em si não é testado.
2. **Não traduz LINQ para SQL.** O InMemory executa a consulta como código C# comum. Uma consulta que o provedor Pomelo/MySQL não consegue traduzir (e que, portanto, quebraria em produção) pode passar no teste.
3. **Não tem transações reais, tipos de coluna, tamanho de campo, collation nem índices únicos do banco.** Um texto maior que a coluna, ou uma comparação que no MySQL ignora maiúsculas/minúsculas, se comporta diferente.
4. **Não testa os scripts SQL manuais** da pasta `scripts/`.

Resumo para a defesa: *"O InMemory garante a lógica de negócio e o isolamento entre instituições de forma rápida e repetível; erros que só aparecem no MySQL real não são pegos por ele — isso é uma limitação conhecida e está nos trabalhos futuros."*

### 8.1.4 O truque do `FakeUser`: simulando quem está logado

O `DbContext` decide **o que cada usuário enxerga** a partir da interface `ICurrentUserServiceContext`. Em produção, ela lê as *claims* do token JWT. Nos testes, ela é substituída por uma classe falsa.

Arquivo: `SistemaDeCadastro.Domain/Interface/ICurrentUserServiceContext.cs`

```csharp
public interface ICurrentUserServiceContext
{
    long? InstitutionId { get; }
    long? UserId => null;
    string? IpAddress => null;
    string? Role => null;

    // Administrador da plataforma: papel administrativo E sem instituicao no token.
    bool IsPlatformAdmin =>
        !InstitutionId.HasValue &&
        string.Equals(Role, "Administrador", StringComparison.OrdinalIgnoreCase);
}
```

Arquivo: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`

```csharp
private const long NoInstitution = -1;

// null = sem filtro, somente para o admin da plataforma.
private long? CurrentInstitutionId =>
    _currentUserService == null ? NoInstitution
    : _currentUserService.IsPlatformAdmin ? null
    : _currentUserService.InstitutionId ?? NoInstitution;
...
.HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
```

Nos testes, cada arquivo declara um `FakeUser` que implementa essa interface. Assim, o mesmo banco em memória pode ser lido "como se" fosse um colaborador da instituição 1, da instituição 2, ou o administrador da plataforma.

Arquivo: `SistemadeCadastro.Test/CrudSaasModulesTests.cs`

```csharp
private class FakeUser : SistemaDeCadastro.APP.Interface.ICurrentUserServiceContext
{
    public FakeUser(long? institutionId, long? userId = null, string? role = null)
    { InstitutionId = institutionId; UserId = userId; Role = role; }
    public long? InstitutionId { get; }
    public long? UserId { get; }
    public string? Role { get; }
}

// Admin da plataforma (policy SaasAdmin): Administrador sem instituicao.
private static readonly FakeUser PlatformAdmin = new(null, 1, "Administrador");
// Usuario de instituicao
private static readonly FakeUser InstitutionUser = new(Inst, 10, "Colaborador");
// Usuario sem UserId: usado so para semear dados (nao gera auditoria e nao filtra instituicao).
private static readonly FakeUser Seeder = new(null, null, "Administrador");

private static SistemaDeCadastroContext CreateContext(string dbName, FakeUser user)
{
    var options = new DbContextOptionsBuilder<SistemaDeCadastroContext>()
        .UseInMemoryDatabase(databaseName: dbName)
        .Options;
    return new SistemaDeCadastroContext(options, user);
}

private static string NewDb() => "crud_saas_" + Guid.NewGuid();
```

**Por quê:** isso é **injeção de dependência** a favor do teste. Como o `DbContext` depende de uma *interface* e não de uma classe concreta que lê o HTTP, basta entregar outra implementação. Não é preciso gerar token, subir servidor nem fazer login.

Os testes mais antigos (ex.: `DepartmentRepositoryTests.cs`) usam a classe `TestCurrentUserService` do arquivo `TestDbContextFactory.cs`, que sempre se apresenta como admin da plataforma (`IsPlatformAdmin => true`), ou seja, sem filtro.

### 8.1.5 Padrão Arrange–Act–Assert e "um contexto para agir, outro para conferir"

Todos os testes seguem o padrão **AAA**:

- **Arrange (preparar):** semear o banco (instituições, acolhidos, medicamentos...).
- **Act (agir):** chamar o método da App que está sendo testado.
- **Assert (verificar):** conferir o resultado.

Os testes de CRUD acrescentam um cuidado importante: **o contexto usado para agir é descartado, e a conferência é feita em um contexto novo**. O EF Core guarda em memória (no *change tracker*) as entidades que já carregou; se a conferência fosse feita no mesmo contexto, o teste poderia "ver" um objeto alterado em memória que **nunca foi gravado**. Abrindo um contexto novo, a leitura vem do "banco", e o teste prova que houve persistência de fato. Foi exatamente assim que se descobriu que o `Create` de pagamento não gravava nada (ver 7.2).

### 8.1.6 Quatro testes representativos

**(a) Teste de CRUD — criar pagamento e confirmar que foi gravado**

Arquivo: `SistemadeCadastro.Test/CrudSaasModulesTests.cs`

```csharp
[Fact]
public async Task Payment_Create_PersistsRow()
{
    // Arrange
    var db = NewDb();
    await SeedBase(db);
    var appointmentId = await SeedAppointment(db, Inst, "a");

    // Act (contexto 1, como usuário da instituição)
    using (var ctx = CreateContext(db, InstitutionUser))
    {
        var ret = await PaymentAppFor(ctx).Create(new CreatePaymentDTO
        {
            AppointmentId = appointmentId, UserId = 10, TotalAmount = 150m, PaymentMethod = "Pix",
            PaymentDate = DateTime.Today, Status = "Pago", ExternalTransactionId = "tx-create-1"
        });
        Assert.True(ret.Success, ret.ErrorMessage);
    }

    // Assert (contexto 2, novo)
    using var check = CreateContext(db, PlatformAdmin);
    var saved = await check.Payments.SingleOrDefaultAsync(p => p.ExternalTransactionId == "tx-create-1");
    Assert.NotNull(saved);
    Assert.Equal(appointmentId, saved!.AppointmentId);
    Assert.Equal(150m, saved.TotalAmount);
}
```

**(b) Teste de isolamento entre instituições — não pode apagar acolhido de outra ILPI**

Arquivo: `SistemadeCadastro.Test/InstitutionIsolationTests.cs`

```csharp
[Fact]
public async Task DeletePatient_OfOtherInstitution_DeletesNothing()
{
    var db = NewDb();
    var s = await SeedTwoInstitutions(db);

    using (var ctx = CreateContext(db, new FakeUser(InstA)))
    {
        var app = new PatientApp(/* repositórios reais sobre ctx */ ..., new FakeUser(InstA), ...);
        var ret = await app.DeletePatient(s.PatientB.Id);   // tenta apagar acolhido da instituição B
        Assert.False(ret.Success);
    }

    using var check = Unfiltered(db);   // contexto sem filtro, para enxergar tudo
    Assert.True(await check.Patients.AnyAsync(p => p.Id == s.PatientB.Id));
    Assert.True(await check.Responsibles.AnyAsync(r => r.PatientId == s.PatientB.Id));
    Assert.True(await check.Payments.AnyAsync(p => p.Id == s.PaymentB.Id));
}
```

Esse arquivo também testa o comportamento *fail-closed*: um token **sem instituição e que não é administrador** não enxerga nada e não consegue criar nada (`TokenWithoutInstitution_NotPlatformAdmin_SeesNothingAndCannotCreate`).

**(c) Teste de segurança — bloqueio após 5 senhas erradas**

Arquivo: `SistemadeCadastro.Test/LoginSecurityTests.cs`

```csharp
[Fact]
public async Task Login_BlocksEmail_AfterFiveWrongPasswords_EvenWithRightPassword()
{
    var (ctx, app, _) = await Setup();
    using var _ctx = ctx;

    for (var i = 0; i < LoginAttemptGuard.MaxFailedAttempts; i++)
        Assert.False((await Login(app, Email, "errada123")).Success);

    var ret = await Login(app, Email, Password);   // agora com a senha CERTA
    Assert.False(ret.Success);
    Assert.Contains("Muitas tentativas", ret.Message);
}
```

O `Setup()` monta o `AuthApp` real com um `LoginAttemptGuard` sobre `MemoryCache` e um `CapturingEmailSender` (um falso enviador de e-mail que só guarda a mensagem, para testar o "esqueci minha senha" sem mandar e-mail de verdade). Outro teste do mesmo arquivo garante que um e-mail **inexistente** recebe a **mesma mensagem** de um e-mail existente, para não revelar quais e-mails têm conta.

**(d) Teste unitário de validador — `[Theory]` com vários CPFs**

Arquivo: `SistemadeCadastro.Test/ValidatorsTests.cs`

```csharp
[Theory]
[InlineData("11111111111")]      // todos iguais
[InlineData("00000000000")]      // todos iguais
[InlineData("111.444.777-00")]   // dígitos verificadores errados
[InlineData("123456789")]        // menos de 11 dígitos
[InlineData("123456789012")]     // mais de 11 dígitos
[InlineData("")]                 // vazio
[InlineData(null)]               // nulo
public void Cpf_Invalido_DeveRejeitar(string? cpf)
{
    Assert.False(CpfValidator.IsValid(cpf));
}
```

Um único método `[Theory]` vira **7 casos de teste**. É por isso que o projeto tem 201 métodos de teste, mas o `dotnet test` conta **226** casos (8 métodos `[Theory]` somam 33 `[InlineData]`).

### 8.1.7 Mapa dos arquivos de teste

| Arquivo | Casos | O que cobre |
|---|---:|---|
| `CrudPatientModulesTests.cs` | 37 | CRUD completo de Acolhido (com responsáveis, condições e medicamentos), Responsável, Tipo sanguíneo, Condição clínica, Condição clínica do acolhido e Departamento; isolamento de cada um |
| `CrudMedicationModulesTests.cs` | 38 | CRUD de Funcionário, Vínculo acolhido–funcionário, Medicamento, Medicamento programado, Administração de medicamento e Agendamento; duplicidade no mesmo horário; exclusão de registro referenciado; isolamento |
| `CrudSaasModulesTests.cs` | 27 | CRUD dos módulos SaaS: Instituição, Plano, Assinatura (incl. assinatura ativa), Pagamento de assinatura, Pagamento, Conta de acesso |
| `CrudAccessModulesTests.cs` | 20 | CRUD de Log de acesso, Permissão disponível e Permissão de usuário; isolamento do log; detecção de entidade não mapeada (código morto) |
| `InstitutionIsolationTests.cs` | 13 | Isolamento multi-instituição (leitura, edição, exclusão, vínculos cruzados), admin da plataforma, regras de quem pode criar/gerenciar contas |
| `LoginSecurityTests.cs` | 17 | Bloqueio por tentativas, mensagens neutras, conta inativa, "esqueci minha senha" (código correto, errado, uso único), força da senha, revogação de sessão |
| `CodeReviewFixesTests.cs` | 10 | Regressões da revisão de código: edição de acolhido sem duplicar medicamento, status de dose não administrada, histórico sem funcionário, exclusão com dependentes |
| `ValidatorsTests.cs` | 28 | CPF, CEP e telefone (válidos, inválidos, normalização da máscara) |
| `MaintenanceTests.cs` | 5 | Tela de manutenção: contagens, limpeza de acolhidos/dados, registro na auditoria, bloqueio para usuário de instituição |
| `AuditLogTests.cs` | 3 | Criar/alterar/excluir gera log; senha nunca vai para o log; sem usuário logado não grava log |
| `SecurityHardeningTests.cs` | 3 | Mensagem de erro não vaza detalhes do banco; não aceita medicamento/funcionário de outra instituição; catálogo não cresce com condição desconhecida |
| `LoginAccountCreateAndDeleteTests.cs` | 4 | Criação de conta (nome e `UserId`), exclusão de administração de medicamento |
| `RepositoryTests.cs` | 4 | Repositório base genérico (criar, buscar, alterar, excluir) |
| `MedicationAdministrationRepositoryTests.cs` | 4 | Consultas por status, filtro paginado, filtro por medicamento, lembretes |
| `PatientRepositoryTests.cs` | 3 | Detalhes do acolhido, filtro por nome e condição, carga com relacionamentos |
| `AppointmentRepositoryTests.cs`, `EmployeeRepositoryTests.cs`, `MedicineRepositoryTests.cs`, `PatientClinicalConditionRepositoryTests.cs` | 2 cada | Consultas específicas dos repositórios |
| `DepartmentRepositoryTests.cs`, `MedicinePatientClinicalConditionRepositoryTests.cs` | 1 cada | Filtro paginado de departamento; medicamentos por condição |
| `PatientAppTest.cs` | 0 | **Arquivo inteiro comentado** (testes antigos que dependiam de MySQL real); não roda |
| `TestDbContextFactory.cs` | — | Classe de apoio (`TestCurrentUserService`); o método `CreateDbContext` com `UseMySql` só era usado pelo arquivo comentado |

**Resultado real da execução (25/11/2026):**

```
Aprovado!  – Com falha: 0, Aprovado: 226, Ignorado: 0, Total: 226, Duração: 7 s - SistemadeCadastro.Test.dll (net8.0)
```

A compilação emitiu 33 avisos (*warnings*), nenhum erro.

---

## 8.2 Como rodar os testes e o que a campanha de CRUD encontrou

### 8.2.1 Comando

Na pasta do backend (`SistemaDeCadastro2.0`):

```bash
dotnet test SistemadeCadastro.Test -nologo
```

Rodar só um arquivo ou um teste:

```bash
dotnet test SistemadeCadastro.Test --filter "FullyQualifiedName~CrudSaasModulesTests"
dotnet test SistemadeCadastro.Test --filter "Name=Payment_Create_PersistsRow"
```

**Não há pipeline automático** (CI) que rode os testes a cada *push*: a pasta `.github/workflows/` do backend existe, mas está **vazia**, e o front não tem pasta `.github`. Os testes são rodados manualmente antes de cada *merge*.

### 8.2.2 A campanha de testes de CRUD (commit `89b49bc`)

Os quatro arquivos `Crud*ModulesTests.cs` (cerca de 3.700 linhas) foram escritos para percorrer **criar, consultar, alterar e excluir** de cada módulo, usando a App real. A regra de cada teste era: *"faça o que o front faz e confira no banco o que de fato ficou gravado"*. Os nomes dos testes contam a história. Os defeitos encontrados e corrigidos no mesmo commit foram:

| # | Defeito encontrado | Teste que expôs | Correção |
|---|---|---|---|
| 1 | **Criar pagamento não gravava nada**: o método montava o objeto e devolvia `Success = true`, mas nunca chamava o repositório | `Payment_Create_PersistsRow` | `PaymentApp.Create` passou a chamar `await _repo.Create(newPayment)` e a validar se o agendamento é da instituição do usuário |
| 2 | **Assinatura ativa não era encontrada**: a busca exigia `Status == "Active"`, mas o `Create` grava `"Ativo"` | `Subscription_Select_GetActiveByInstitution_ReturnsCreatedSubscription` | `SubscriptionRepository` aceita `active/ativo/ativa` em qualquer caixa e pega a mais recente |
| 3 | **Excluir Id inexistente respondia sucesso** (pagamento, funcionário, tipo sanguíneo, condição clínica do acolhido etc.) | todos os `*_Delete_MissingId_ReturnsNotFound` | as Apps passaram a devolver `Success = false` com mensagem "... não encontrado(a)." |
| 4 | **Editar acolhido não removia itens apagados na tela** (responsável, condição, medicamento) | `Patient_Update_ResponsibleRemovedInFront_IsRemoved` | `UpdatePatient` compara a lista enviada pelo front com a do banco e remove o que sumiu, na mesma transação |
| 5 | **Medicamento sem funcionário era gravado com `0`** em vez de `null` (o front manda `0` quando o campo fica vazio; no MySQL isso viola a FK) | `Patient_Create_MedicineWithoutEmployee_AsFrontSends_StoresNullEmployee` | `ResponsibleEmployeeId is > 0 ? ... : null` |
| 6 | **Condições clínicas por acolhido devolviam só a primeira**, e lançavam exceção (`FirstAsync`) quando o acolhido não tinha nenhuma | `PatientClinicalCondition_Select_GetAllGetByIdAndByPatient`, `PatientClinicalCondition_GetByPatientId_PatientWithoutConditions_DoesNotThrow` | o repositório passou a devolver `List<...>` com `ToListAsync()` |
| 7 | **Excluir registro referenciado mostrava erro genérico** (no MySQL a FK bloqueia; a tela dizia apenas "erro") | `Employee_Delete_Referenced_ReturnsClearErrorAndKeepsRows`, `Medicine_Delete_Referenced_...` | `HasDependencies(id)` no repositório e mensagem clara antes de tentar excluir |
| 8 | Criar tipo sanguíneo gravava, mas devolvia `Success = false` | `BloodType_Create_ReturnsSuccessAndPersists` | `ret.Success = true` após gravar |

Exemplo da correção nº 1, arquivo: `SistemaDeCadastro.APP/APP/PaymentApp.cs`

```csharp
// O agendamento vem do cliente: precisa ser da instituicao do usuario.
if (!await _appointmentRepository.Any(a => a.Id == entity.AppointmentId))
{
    ret.Success = false;
    ret.ErrorMessage = "Agendamento não encontrado para a instituição do usuário logado.";
    return ret;
}
var newPayment = new Payment { /* ... */ };
await _repo.Create(newPayment);      // <- esta linha não existia
ret.Data = newPayment;
ret.Success = true;
```

Exemplo da correção nº 7, arquivo: `SistemaDeCadastro.APP/APP/EmployeeApp.cs`

```csharp
// Vinculos, prescricoes e administracoes guardam o funcionario (FK Restrict): sem
// esta checagem o MySQL bloqueia e a tela so mostraria um erro generico.
if (await _employeeRepository.HasDependencies(id))
{
    ret.Success = false;
    ret.ErrorMessage = "Não é possível excluir o funcionário: ele está vinculado a acolhidos, medicamentos programados ou administrações de medicamento.";
    return ret;
}
```

O teste correspondente usa um auxiliar que exige uma mensagem **clara**, e não a mensagem genérica de exceção:

Arquivo: `SistemadeCadastro.Test/CrudMedicationModulesTests.cs`

```csharp
private static void AssertClearError(ApiResponse ret)
{
    Assert.False(ret.Success, "Esperava falha, mas a operacao retornou Success = true.");
    Assert.False(string.IsNullOrWhiteSpace(ret.ErrorMessage));
    Assert.False(ret.ErrorMessage.StartsWith(ApiErrors.GenericMessage),
        "Esperava mensagem clara, veio a mensagem generica de excecao: " + ret.ErrorMessage);
}
```

**Lição para a banca:** a campanha mostrou que **"a tela não deu erro" não significa "o dado foi gravado"**. Vários defeitos (o pagamento é o caso mais claro) passavam despercebidos porque a API respondia sucesso. Os testes agora funcionam como **testes de regressão**: se alguém reintroduzir o defeito, o teste falha.

---

## 8.3 Containerização (Docker)

### 8.3.1 Por que containers

Um container empacota a aplicação **junto com o ambiente de execução** (.NET 8 runtime, bibliotecas do sistema, fuso horário, usuário). O resultado:

- **"Funciona na minha máquina" = funciona no servidor**: a mesma imagem roda no notebook e no Google Cloud Run.
- **Implantação simples**: o Cloud Run só precisa de uma imagem que escute uma porta HTTP.
- **Isolamento e segurança**: a aplicação roda com um usuário sem privilégios, separada do sistema hospedeiro.

### 8.3.2 `Dockerfile` explicado

O arquivo usa **build multi-estágio** (*multi-stage*): um estágio pesado para compilar e um estágio leve para rodar.

Arquivo: `Dockerfile` (raiz do backend)

```dockerfile
# Etapa usada para compilar a aplicação
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia primeiro os projetos para restaurar as dependências
COPY ["SistemaDeCadastro/SistemaDeCadastro.csproj", "SistemaDeCadastro/"]
COPY ["SistemaDeCadastro.APP/SistemaDeCadastro.APP.csproj", "SistemaDeCadastro.APP/"]
COPY ["SistemaDeCadastro.Domain/SistemaDeCadastro.Domain.csproj", "SistemaDeCadastro.Domain/"]
COPY ["SistemaDeCadastro.Infra/SistemaDeCadastro.Infra.csproj", "SistemaDeCadastro.Infra/"]
RUN dotnet restore "SistemaDeCadastro/SistemaDeCadastro.csproj"

# Copia o restante do código
COPY . .
RUN dotnet publish "SistemaDeCadastro/SistemaDeCadastro.csproj" \
    -c Release -o /app/publish --no-restore

# Etapa que executará a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV TZ=America/Sao_Paulo

EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "SistemaDeCadastro.dll"]
```

| Linha(s) | O que faz | Por quê |
|---|---|---|
| `FROM .../sdk:8.0 AS build` | imagem com o **SDK** completo (compilador) | é preciso compilar; essa imagem é grande, mas só é usada nesta etapa |
| `COPY *.csproj` + `dotnet restore` | copia **só** os arquivos de projeto e baixa os pacotes NuGet | **cache de camadas**: se só o código mudou (e não os pacotes), o Docker reaproveita a camada do `restore` e o build fica muito mais rápido |
| `COPY . .` + `dotnet publish -c Release --no-restore` | copia o código e gera a versão otimizada em `/app/publish` | `Release` = compilação otimizada para produção |
| `FROM .../aspnet:8.0 AS final` | imagem só com o **runtime** ASP.NET | imagem final menor e com menos ferramentas, ou seja, menos superfície de ataque |
| `COPY --from=build` | traz apenas o resultado compilado | o código-fonte e o SDK não vão para produção |
| `ASPNETCORE_URLS=http://+:8080` | a API escuta na porta 8080, em todas as interfaces | 8080 é a porta padrão do Cloud Run |
| `ASPNETCORE_ENVIRONMENT=Production` | ambiente de produção | desliga o Swagger e o log de SQL (ver `Program.cs`) |
| `TZ=America/Sao_Paulo` | fuso de Brasília dentro do container | partes do código ainda usam `DateTime.Now`; sem isso, o horário seria UTC (3 h adiantado) |
| `USER app` | roda sem ser *root* | se a aplicação for comprometida, o invasor tem menos poder no container |
| `ENTRYPOINT` | comando que inicia a API | |

O arquivo `.dockerignore` impede que entrem na imagem: `bin/` e `obj/` gerados no Windows (quebrariam o `--no-restore`), os **projetos de teste**, a pasta `openspec/`, os scripts SQL, arquivos `.md`, e principalmente **`.env`, `appsettings.sanitized.json` e `appsettings.Development.json`** (segredos e configurações locais).

### 8.3.3 `docker-compose.yml`

Arquivo: `docker-compose.yml`

```yaml
services:
  api:
    build: .
    image: sistemadecadastro-api
    container_name: sistemadecadastro-api
    ports:
      - "8080:8080"
    # Connection string, senha do banco e demais configs vêm do arquivo .env
    env_file:
      - .env
    restart: unless-stopped
```

Há **um único serviço** (`api`). **Não existe serviço de banco** no compose: mesmo rodando localmente em Docker, a API se conecta ao MySQL gerenciado na nuvem (Aiven), cujos dados vêm do `.env`. O compose serve para **testar localmente a mesma imagem que vai para produção**: `cp .env.example .env`, preencher, e `docker compose up --build`. O front **não** é containerizado (não precisa: a Vercel compila e serve os arquivos estáticos).

---

## 8.4 Implantação (deploy)

### 8.4.1 Visão geral

```mermaid
flowchart LR
    U["Navegador do usuário<br/>(cuidador, gestor, admin)"]
    subgraph Vercel["Vercel (CDN global)"]
        F["Front Vue 3 + Vuetify<br/>arquivos estáticos (npm run build)<br/>vercel.json: rewrites + CSP + HSTS"]
    end
    subgraph GCP["Google Cloud Run<br/>região southamerica-east1"]
        A["Container da API .NET 8<br/>porta 8080, usuário sem root<br/>TZ=America/Sao_Paulo"]
    end
    subgraph Aiven["Aiven (MySQL gerenciado)"]
        D[("MySQL 8<br/>sistema_cadastro_tcc")]
    end
    V["ViaCEP<br/>(consulta de CEP)"]

    U -- "1. HTTPS: baixa HTML/JS/CSS" --> F
    U -- "2. HTTPS + JWT (Authorization: Bearer)<br/>origem verificada por CORS" --> A
    A -- "3. TCP 25124 (MySQL)<br/>usuário + DB_PASSWORD" --> D
    U -- "HTTPS" --> V
```

Ponto importante: o navegador **baixa o front da Vercel**, mas depois **chama a API diretamente** no Cloud Run. A Vercel não faz *proxy* da API. Por isso é preciso configurar **CORS** (7.4.4).

### 8.4.2 Backend no Google Cloud Run

**O que é o Cloud Run:** um serviço "serverless de containers" do Google. Você entrega uma imagem de container; o Google cuida de servidores, HTTPS, balanceamento e **escala automática** (sobe mais instâncias quando chegam mais requisições e pode reduzir até zero quando não há uso, cobrando apenas pelo tempo de processamento).

Evidências no código de que a API roda no Cloud Run:

- `Dockerfile`: comentário "Porta padrão esperada pelo Google Cloud Run" e `ASPNETCORE_URLS=http://+:8080`.
- `SistemaDeCadastro/Program.cs`: o *rate limit* do login lê o IP real do cabeçalho `X-Forwarded-For`, "Atrás do Cloud Run", e o log de SQL é desligado em produção por "custo e ruído no Cloud Run".
- `frontSistemaDeCadastro/src/api/urls.js` aponta para um endereço `https://sistemadecadastro2-0-git-…southamerica-east1.run.app/api` (região de São Paulo).

**Sobre a porta (`PORT`):** o Cloud Run informa a porta pela variável `PORT` (padrão 8080). O `Program.cs` **não lê** a variável `PORT`; a API escuta na 8080 por causa do `ASPNETCORE_URLS` fixo no `Dockerfile`. Funciona porque os dois valores coincidem; se alguém mudar a porta no Cloud Run, a API não acompanha.

**Sobre o horário (UTC):** servidores em nuvem rodam em UTC. O projeto trata isso de duas formas: (1) `TZ=America/Sao_Paulo` no container e (2) a classe `DateTimeUtils`, que converte explicitamente para o horário de Brasília nos pontos críticos (lembretes de medicação, relatório do dia).

Arquivo: `SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`

```csharp
// Resolve o fuso de Sao Paulo tanto em Linux/containers (IANA: "America/Sao_Paulo")
// quanto no Windows ("E. South America Standard Time").
foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" })
{
    try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
    catch (TimeZoneNotFoundException) { }
    catch (InvalidTimeZoneException) { }
}
// Ultimo recurso: offset fixo de Brasilia (-03:00).
```

**Como a imagem chega ao Cloud Run:** o repositório **não contém** script de deploy (`cloudbuild.yaml`, workflow do GitHub Actions ou comando `gcloud`). O nome do serviço (`...-git-...`) sugere que ele foi criado pela opção do console do Google que compila a partir do repositório Git, mas isso **não pode ser confirmado pelo código**. Na defesa, descreva o processo que você realmente executa no console.

### 8.4.3 Banco de dados MySQL gerenciado (Aiven)

O `.env.example` documenta que o banco é um **MySQL na Aiven**, porta 25124, banco `sistema_cadastro_tcc`, com `SslMode=Required`. "Gerenciado" significa que a Aiven cuida de instalação, atualizações, disponibilidade e backups do servidor. O `Program.cs` usa o provedor Pomelo para MySQL 8.4:

```csharp
options.UseMySql(connectionString, ServerVersion.Parse("8.4.8-mysql"));
```

**Esquema do banco:** existe **uma única migration do EF** (`SistemaDeCadastro.Domain/Migrations/20260706224309_InitialCreateMySqlComBloodType`). As mudanças posteriores foram feitas com **scripts SQL manuais** na pasta `scripts/` (índices de performance, token de redefinição de senha, correção de `id_usuario`, limpeza de duplicados), que devem ser rodados uma vez no banco. A API **não** aplica migrations automaticamente ao iniciar (não há `Database.Migrate()`).

### 8.4.4 Front na Vercel, CORS e HTTPS

O front é uma SPA (aplicação de página única) gerada pelo Vite (`npm run build`). A Vercel serve os arquivos por uma CDN.

Arquivo: `frontSistemaDeCadastro/vercel.json` (resumido)

```json
{
  "rewrites": [ { "source": "/(.*)", "destination": "/index.html" } ],
  "headers": [ { "source": "/(.*)", "headers": [
    { "key": "Content-Security-Policy", "value": "default-src 'self'; script-src 'self'; ... connect-src 'self' https://...run.app https://viacep.com.br; object-src 'none'; frame-ancestors 'none'" },
    { "key": "X-Content-Type-Options", "value": "nosniff" },
    { "key": "X-Frame-Options", "value": "DENY" },
    { "key": "Strict-Transport-Security", "value": "max-age=63072000; includeSubDomains" }
  ] } ]
}
```

- **`rewrites`**: qualquer rota (ex.: `/acolhidos/12`) devolve o `index.html`; quem resolve a rota é o Vue Router. Sem isso, dar F5 numa rota interna geraria erro 404.
- **CSP (`connect-src`)**: o navegador só deixa o front fazer requisições para o próprio domínio, para a API no Cloud Run e para o ViaCEP. Isso limita o estrago de um eventual script malicioso.
- **HSTS**: obriga o navegador a usar sempre HTTPS nesse domínio por 2 anos.

**CORS (Cross-Origin Resource Sharing):** como o front (`*.vercel.app`) e a API (`*.run.app`) estão em **domínios diferentes**, o navegador só entrega a resposta da API ao front se a API declarar que aquela origem é permitida.

Arquivo: `SistemaDeCadastro/Program.cs`

```csharp
// CORS: so os enderecos do front listados em Cors:AllowedOrigins podem chamar a API
// pelo navegador (em producao, defina tambem pela variavel Cors__AllowedOrigins__0).
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins").Get<string[]>()?
    .Where(origin => !string.IsNullOrWhiteSpace(origin))
    .Select(origin => origin.Trim().TrimEnd('/'))
    .ToArray() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policyBuilder =>
    {
        policyBuilder.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
    });
});
```

Em `appsettings.json` a origem permitida é o domínio do front na Vercel; em `appsettings.Development.json`, `http://localhost:5173` e `https://localhost:5173`. Ou seja: **lista explícita de origens, sem `AllowAnyOrigin`**.

**HTTPS:** tanto a Vercel quanto o Cloud Run fornecem certificado TLS automaticamente. O Cloud Run recebe a conexão HTTPS na borda e repassa ao container em HTTP na porta 8080 (por isso `ASPNETCORE_URLS=http://...`). O `app.UseHttpsRedirection()` existe no pipeline, mas dentro do container (que só escuta HTTP e não usa o *middleware* de *forwarded headers*) ele praticamente não tem efeito; a garantia de HTTPS vem da plataforma.

**Ordem do pipeline**, arquivo `SistemaDeCadastro/Program.cs`:

```csharp
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
```

O Swagger (documentação interativa da API) **só aparece em desenvolvimento**, para não expor o mapa da API em produção.

---

## 8.5 Configuração e segredos

O ASP.NET Core monta a configuração em camadas, e **a última vence**:

1. `appsettings.json` (valores padrão, versionado no Git);
2. `appsettings.{Ambiente}.json` (ex.: `appsettings.Development.json`);
3. **variáveis de ambiente** (no Cloud Run, no `.env` do Docker etc.).

Uma variável com `__` (dois sublinhados) substitui uma chave aninhada: `Jwt__Key` substitui `Jwt:Key`; `ConnectionStrings__DefaultConnection` substitui a connection string; `Cors__AllowedOrigins__0` substitui a primeira origem do CORS.

**Como o projeto trata cada segredo:**

| Segredo | Onde fica | Como é lido |
|---|---|---|
| Senha do banco | variável de ambiente `DB_PASSWORD` | o `Program.cs` acrescenta `password=...` à connection string; **se faltar, a API não sobe** |
| Chave do JWT | `Jwt:Key` no `appsettings.json` **ou** `Jwt__Key` | o `Program.cs` recusa iniciar se a chave, o emissor ou a audiência estiverem vazios |
| Senha do SMTP (e-mail de "esqueci a senha") | variável `SMTP_PASSWORD` | sobrescreve `Email:Password` |

Arquivo: `SistemaDeCadastro/Program.cs`

```csharp
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
// Se a senha não estiver na connection string, exige variável de ambiente
if (!baseConnection.Contains("password=", StringComparison.OrdinalIgnoreCase) &&
    !baseConnection.Contains("pwd=", StringComparison.OrdinalIgnoreCase))
{
    if (string.IsNullOrWhiteSpace(dbPassword))
        throw new InvalidOperationException(
            "Senha do banco não encontrada. Defina a variável de ambiente 'DB_PASSWORD'.");
    ...
    baseConnection += $"password={dbPassword};";
}
```

Esse comportamento se chama **fail-fast**: é melhor a aplicação **não iniciar** e mostrar um erro claro do que iniciar mal configurada.

O `.env.example` (versionado) mostra **quais** variáveis existem, com valores de exemplo; o `.env` real está no `.gitignore` e no `.dockerignore`, então **nunca vai para o Git nem para a imagem**.

**Pontos de atenção (honestos):**

- A `Jwt:Key` presente no `appsettings.json` versionado é o **valor de exemplo** ("troque em produção"). A segurança dos tokens em produção depende de a variável `Jwt__Key` estar definida no Cloud Run. Isso não pode ser verificado pelo código; **confirme no console antes da banca**.
- O arquivo `appsettings.sanitized.json` (versionado) não tem senha, mas contém o **nome real do servidor do banco**. Não é um segredo crítico, mas o ideal seria trocar por um nome genérico, como já é feito no `.env.example`.
- O front **não usa variáveis de ambiente** (`import.meta.env`): o endereço da API está fixo em `src/api/urls.js`, e para desenvolvimento local é preciso comentar/descomentar uma linha.

---

## 8.6 Controle de versão (Git)

São **dois repositórios** no GitHub: backend (`SistemaDeCadastro2.0`, ramo principal `master`) e front (ramo principal `main`).

**Prática de branches visível no histórico:** cada funcionalidade ou correção é feita em um ramo separado e depois integrada ao principal. Ramos existentes:

- Backend: `feat/login-account-institution`, `feat/platform-admin-cross-institution-visibility`, `feat/auditoria-alteracoes`, `fix/isolamento-instituicoes`, `fix/endurecimento-seguranca`, `fix/medicamento-duplicado-mesmo-horario`, `fix/historico-medicacao-filtros-medicamento-periodo`, `chore/docker-backend`, `feature/validacoes-cpf-cep-telefone` (remoto).
- Front: `feature/relatorio-medicamentos-dia`, `fix/condicoes-clinicas-somente-admin`, `fix/contagem-lembretes-historico`, `fix/historico-remove-filtro-data`, `fix/seguranca-exclusao-e-senha`.

Merges no backend (`git log --merges`):

```
7cc30d7 Merge branch 'chore/docker-backend'
b14dcf3 Merge branch 'fix/historico-medicacao-filtros-medicamento-periodo'
e0fda9a Merge branch 'fix/medicamento-duplicado-mesmo-horario'
0e8b151 Merge pull request #4 from maraaujo/fix/medicamentos-horario-duplicados-relatorio
4be5188 Merge pull request #3 from maraaujo/feat/platform-admin-cross-institution-visibility
3c70e13 Merge pull request #2 from maraaujo/feat/login-account-institution
```

Ou seja, parte das integrações passou por **Pull Request no GitHub** (#2, #3, #4) e parte foi feita com `git merge` local.

**Convenção de commits:** prefixos de ramo no estilo *Conventional Commits* (`feat/`, `fix/`, `chore/`) e mensagens no **imperativo em português** descrevendo o efeito ("Corrige brechas de isolamento entre instituições", "Impede medicamento duplicado no mesmo horário", "Adiciona Content-Security-Policy e cabeçalhos de segurança").

**Ponto fraco:** há vários commits com mensagem **"."** nos dois repositórios, inclusive o `89b49bc`, que contém toda a campanha de testes de CRUD e as correções (32 arquivos, cerca de 3.970 linhas). Isso dificulta entender o histórico; o ideal seria uma mensagem como "Adiciona testes de CRUD de todos os módulos e corrige defeitos encontrados".

---

## 8.7 Qualidade de código

**ESLint no front.** O arquivo `.eslintrc.cjs` estende as regras recomendadas de Vue 3 (`plugin:vue/vue3-recommended`), de imports, de promises, do **SonarJS** (detecta código duplicado e complexo) e de expressões regulares, além de regras de estilo (vírgulas, indentação, quebras de linha). O script é:

```json
"lint": "eslint . -c .eslintrc.cjs --fix --ext .ts,.js,.vue,.tsx,.jsx"
```

Atenção: o `--fix` **altera os arquivos** automaticamente. Rodando o ESLint **sem** `--fix` (somente leitura), o resultado atual é **1.460 problemas (945 erros, 515 avisos)**, dos quais **1.326 seriam corrigidos automaticamente**. Quase todos são de **formatação** (ponto e vírgula, atributos por linha, indentação), não de lógica. Ou seja: o lint está configurado, mas **não é aplicado de forma obrigatória** (não há CI nem *hook* de pré-commit que barre um commit com erros). Também existe `.stylelintrc.json` para CSS/SCSS.

**Comentários e documentação no código.** O backend tem comentários `/// <summary>` em português nos métodos (commit `7660d60`), explicando inclusive comportamentos não óbvios; o front tem JSDoc em português (commit `491afa1`). Os próprios testes têm comentários explicando o cenário. Isso facilita a manutenção e a defesa.

**Pasta `openspec/`.** É a estrutura da ferramenta **OpenSpec**, de *desenvolvimento orientado a especificação* com assistentes de IA: cada mudança teria uma proposta (`proposal.md`), um desenho (`design.md`) e tarefas (`tasks.md`). Os comandos estão em `.github/prompts/opsx-*.prompt.md` e `.github/skills/`. **Porém, as pastas `openspec/specs/` e `openspec/changes/archive/` estão vazias** e o `config.yaml` só tem o modelo padrão. Ela foi instalada, mas **não foi usada** para documentar as mudanças. As decisões e alterações estão documentadas, na prática, no `RELATORIO-MUDANCAS-FRONT-E-BACK.md` e em `src/especificacao-painel-admin.md` (front).

**Tratamento de erros sem vazar detalhes** (testado em `SecurityHardeningTests.cs`):

```csharp
var message = ApiErrors.From(new InvalidOperationException("Duplicate entry for key 'contas_login.IX_email'"));
Assert.StartsWith(ApiErrors.GenericMessage, message);
Assert.DoesNotContain("contas_login", message);
```

O usuário vê uma mensagem genérica; o detalhe técnico vai para o log do servidor (`ApiErrors.Logger`, ligado ao `ILogger` do ASP.NET no `Program.cs`).

---

## 8.8 Limitações e trabalhos futuros

| Limitação atual (verificada) | Risco | Trabalho futuro sugerido |
|---|---|---|
| **Sem CI/CD**: `.github/workflows/` vazio; deploy sem script versionado | uma alteração pode ir para produção sem rodar os 226 testes | GitHub Actions rodando `dotnet test` e `npm run build` a cada PR; deploy automático no Cloud Run após aprovação |
| **Testes só com InMemory** | erros de SQL, FK, tamanho de coluna e collation do MySQL não são detectados | testes de integração com MySQL real em container (ex.: Testcontainers) |
| **Controllers/rotas não testados** | erros de rota, de autorização (`[Authorize]`, policies) ou de serialização JSON passam | testes com `WebApplicationFactory` (API em memória chamada por HTTP) |
| **Sem testes no front** (não há Vitest/Jest/Cypress/Playwright) | regressões de tela só aparecem no uso manual | testes de componente (Vitest) e de ponta a ponta (Playwright) dos fluxos críticos: login, cadastro de acolhido, administração de medicamento |
| **Cobertura não medida** (`coverlet` instalado, sem relatório) | não se sabe que porcentagem do código é exercitada | `dotnet test --collect:"XPlat Code Coverage"` + relatório |
| **Testes legados**: `PatientAppTest.cs` todo comentado; pasta `SistemaDeCadastroTeste` só com `bin/obj`; alguns testes antigos usam nome de banco fixo (ex.: `"dept_filter"`) | confusão e possível interferência entre testes | apagar o legado e usar `Guid` em todos os nomes de banco |
| **Esquema por scripts SQL manuais** (uma única migration) | o banco de produção pode ficar diferente do modelo do código | voltar a usar migrations do EF para cada mudança |
| **Observabilidade básica**: logs no console (lidos pelo Cloud Logging), sem *health check* (`MapHealthChecks` não existe), sem métricas ou alertas | falhas só são percebidas quando o usuário reclama | endpoint `/health`, alertas de erro 5xx e de latência no Google Cloud |
| **Backups** dependem do plano da Aiven; nada no projeto agenda ou testa restauração | perda de dados de saúde de idosos | política de backup documentada e teste periódico de restauração |
| **Escalabilidade**: o `LoginAttemptGuard` e o *rate limit* guardam contadores **na memória de cada instância** | com várias instâncias no Cloud Run, o limite de 5 tentativas vale por instância | cache distribuído (ex.: Redis) ou limitar o serviço a uma instância |
| `PORT` do Cloud Run não é lido; `DateTime.Now` ainda aparece em 16 pontos (mitigado pelo `TZ`) | mudança de porta ou de fuso quebra a aplicação | ler `PORT` e padronizar em UTC + `DateTimeUtils` |
| URL da API fixa no front; chave JWT padrão no `appsettings.json` | erro de configuração ao trocar de ambiente; risco se `Jwt__Key` não estiver definida | `VITE_API_URL` por ambiente; remover a chave padrão do arquivo versionado |
| ESLint com 1.460 problemas; commits com mensagem "." | qualidade e rastreabilidade menores | `npm run lint` + *hook* de pré-commit; mensagens descritivas |

---

## 8.9 Perguntas prováveis da banca

**1. Como você testou o sistema?**
Com uma suíte automatizada de **226 casos de teste em xUnit**, todos passando, que roda em cerca de 7 segundos. A maioria são testes de integração: usam as classes de regra de negócio reais (Apps), os repositórios reais e o `DbContext` real do sistema, trocando apenas o MySQL por um banco em memória do EF Core. Eles cobrem o CRUD de todos os módulos, o isolamento entre instituições, a segurança do login (bloqueio após 5 tentativas, redefinição de senha, revogação de sessão), a auditoria e os validadores de CPF, CEP e telefone. Além disso, fiz testes manuais das telas no navegador. Não há testes automatizados do front nem de ponta a ponta.

**2. Qual a diferença entre teste unitário e de integração? Quais você tem?**
O unitário testa uma unidade isolada, sem banco nem outras classes reais; por exemplo, `CpfValidator.IsValid` recebendo vários CPFs. O de integração testa várias partes reais funcionando juntas; por exemplo, `PatientApp` + repositórios + `DbContext` gravando um acolhido com responsáveis e medicamentos, e conferindo o que ficou no banco. Tenho os dois tipos, com predominância de integração, porque os riscos maiores do sistema (vazar dados entre instituições, não gravar o que a tela mostra) aparecem justamente na interação entre as camadas.

**3. Por que usar banco em memória e não o MySQL nos testes?**
Por velocidade, isolamento e reprodutibilidade: cada teste cria um banco novo e vazio, não depende de rede nem de senha, e a suíte inteira roda em segundos em qualquer máquina. A desvantagem é que o InMemory não aplica chaves estrangeiras nem traduz a consulta para SQL, então erros exclusivos do MySQL não aparecem. Para compensar, o código verifica as dependências antes de excluir, e, como trabalho futuro, proponho testes com MySQL real em container.

**4. Como os testes simulam usuários de instituições diferentes?**
O `DbContext` filtra os dados pela instituição do usuário logado, que ele obtém da interface `ICurrentUserServiceContext`. Em produção essa interface lê o token JWT; nos testes eu passo uma classe `FakeUser` que diz "sou da instituição 1", "sou da 2" ou "sou admin da plataforma". Assim, no mesmo banco, consigo provar que o usuário da instituição 2 não vê, não altera e não exclui dados da instituição 1. Isso só é possível porque o sistema usa injeção de dependência.

**5. Por que, nos testes de CRUD, você usa um contexto para agir e outro para conferir?**
Porque o EF Core guarda em memória os objetos que já carregou. Se eu conferisse no mesmo contexto, poderia ver o objeto alterado em memória mesmo que ele nunca tivesse sido gravado. Com um contexto novo, a leitura vem do banco e prova a persistência. Foi assim que descobri que criar pagamento devolvia sucesso, mas não gravava nada.

**6. Os testes encontraram algum defeito real?**
Sim. A campanha de CRUD encontrou, entre outros: pagamento que não era gravado; assinatura ativa que nunca era encontrada porque o código gravava "Ativo" e buscava "Active"; exclusão de Id inexistente respondendo sucesso; edição de acolhido que não removia responsáveis, condições ou medicamentos apagados na tela; medicamento sem funcionário gravado com 0 em vez de nulo; lista de condições clínicas do acolhido que trazia só a primeira e quebrava quando não havia nenhuma; e exclusão de funcionário ou medicamento em uso que mostrava erro genérico. Todos foram corrigidos e os testes ficaram como proteção contra regressão.

**7. Como você garante que uma alteração não quebrou outra coisa?**
Rodando a suíte completa (`dotnet test`) antes de integrar cada ramo ao principal: os 226 testes funcionam como testes de regressão. O trabalho é feito em ramos `feat/` e `fix/` e integrado por merge ou Pull Request. A limitação honesta é que isso é manual: ainda não existe um pipeline de CI que rode os testes automaticamente a cada *push*; esse é o primeiro trabalho futuro que eu faria.

**8. Por que Docker?**
Para empacotar a API com tudo de que ela precisa (runtime .NET 8, fuso horário, usuário sem privilégios) numa imagem que roda igual na minha máquina e no Google Cloud Run. Usei build multi-estágio: uma imagem com o SDK compila e uma imagem só com o runtime executa, o que deixa a imagem final menor e mais segura. O `.dockerignore` garante que testes, `.env` e configurações locais não entrem na imagem.

**9. O que é o Cloud Run? O que significa "serverless de containers"?**
É um serviço do Google que executa containers sem que eu precise administrar servidores. Eu entrego a imagem; ele fornece HTTPS, distribui as requisições, sobe mais instâncias quando a carga aumenta e reduz quando ela cai, podendo chegar a zero, cobrando pelo uso. "Serverless" não quer dizer que não há servidor, e sim que o servidor é responsabilidade do provedor. A exigência é que o container escute HTTP na porta informada, que é 8080 no meu caso.

**10. Como é feito o deploy de cada parte?**
O front é compilado pelo Vite e publicado na Vercel, que serve os arquivos por CDN com os cabeçalhos de segurança do `vercel.json`. A API é publicada como container no Google Cloud Run, na região de São Paulo. O banco é um MySQL gerenciado na Aiven, com SSL. O navegador baixa o front da Vercel e chama a API diretamente, enviando o token JWT. O repositório não tem script de deploy automatizado; a publicação é feita pelos painéis das plataformas.

**11. Front e API estão em domínios diferentes. Como isso funciona?**
Por CORS. O navegador só entrega a resposta da API ao front se a API declarar que a origem do front é permitida. No `Program.cs`, a política "Frontend" usa `WithOrigins` com a lista de `Cors:AllowedOrigins`: em produção, só o domínio da Vercel; em desenvolvimento, `localhost:5173`. Não uso `AllowAnyOrigin`. Do lado do front, a CSP do `vercel.json` só permite conexões com a própria origem, com a API e com o ViaCEP.

**12. Como o sistema garante HTTPS?**
A Vercel e o Cloud Run emitem e renovam os certificados TLS automaticamente e só expõem HTTPS publicamente. O Cloud Run termina o TLS na borda e repassa ao container em HTTP interno na porta 8080. O front ainda envia o cabeçalho HSTS, que obriga o navegador a usar HTTPS por dois anos, e a conexão com o banco usa `SslMode=Required`.

**13. Onde ficam as senhas e chaves? Elas estão no GitHub?**
A senha do banco não está no repositório: ela vem da variável de ambiente `DB_PASSWORD`, e a API se recusa a iniciar sem ela. O mesmo vale para a senha do SMTP (`SMTP_PASSWORD`). A chave do JWT pode ser sobrescrita por `Jwt__Key`. O `.env` com valores reais está no `.gitignore` e no `.dockerignore`; no Git só existe o `.env.example`, com valores fictícios. Um ponto de melhoria é tirar do `appsettings.json` a chave JWT de exemplo, para que a produção dependa obrigatoriamente da variável de ambiente.

**14. O servidor roda em UTC. Como você lida com horário de medicação?**
De duas formas: o container define `TZ=America/Sao_Paulo`, e os cálculos críticos (lembretes, relatório do dia) usam a classe `DateTimeUtils`, que converte explicitamente para o horário de Brasília e funciona tanto no Linux do container quanto no Windows de desenvolvimento. Isso importa porque, sem esse cuidado, um lembrete das 8h apareceria às 5h ou às 11h.

**15. Quais são as principais limitações dessa parte do trabalho?**
Não há CI/CD; os testes usam banco em memória e, por isso, não pegam erros específicos do MySQL; não há testes dos controllers, do front nem de ponta a ponta; a cobertura não é medida; o esquema do banco evoluiu por scripts SQL manuais; a observabilidade se limita aos logs; e o controle de tentativas de login fica na memória de cada instância. Todos esses pontos estão listados como trabalhos futuros, com a solução proposta para cada um.

**16. Para que serve a pasta `openspec`?**
É a estrutura de uma ferramenta de desenvolvimento orientado a especificação, em que cada mudança teria proposta, desenho e lista de tarefas. Ela foi instalada no projeto, mas as pastas de especificações estão vazias, então não foi usada na prática. A documentação real das mudanças está no `RELATORIO-MUDANCAS-FRONT-E-BACK.md` e nos comentários XML (`<summary>`) do código.

---

# 9. Simulado da banca: perguntas por nível e perguntas críticas

> **Objetivo do capítulo:** treinar a defesa oral. As perguntas estão em quatro níveis (fáceis, intermediárias, difíceis e críticas do tipo "por que X e não Y?"), mais uma seção de "pegadinhas". Cada resposta foi escrita a partir do código real e é coerente com os capítulos 2 a 8. Quando algo **não está implementado**, a resposta diz isso com clareza e explica como seria feito. Leia em voz alta: a banca avalia tanto o conteúdo quanto a segurança com que você o explica.

**Convenção dos caminhos:** caminhos que começam com `SistemaDeCadastro`, `SistemadeCadastro.Test`, `scripts/`, `Dockerfile` ou `docker-compose.yml` são do backend (`D:\TCC\TCC\Backend\SistemaDeCadastro2.0`). Caminhos que começam com `frontSistemaDeCadastro/` são do front (`D:\TCC\TCC\frontSistemaDeCadastro`).

---

## 9.1 Como usar este simulado

### 9.1.1 A fórmula de resposta em quatro passos

Toda resposta boa de banca tem a mesma estrutura. Treine até ela sair natural:

1. **Afirmação** (1 frase): responda à pergunta diretamente. "Sim, uso transação na edição do acolhido."
2. **Evidência no código** (1–2 frases): diga **onde** está. "Está no `PatientApp.UpdatePatient`, que chama o `ExecuteInTransaction` do `PatientRepository`."
3. **Trade-off** (1–2 frases): o que se ganhou e o que se pagou. "Ganho atomicidade; o custo é que o `BaseRepository` salva a cada chamada, então precisei de transação explícita."
4. **Melhoria** (1 frase): o que você faria a seguir. "O cadastro ainda não é transacional; o próximo passo é envolvê-lo no mesmo método."

Essa fórmula resolve três problemas de uma vez: mostra que você **conhece o próprio código**, mostra **maturidade técnica** (toda decisão tem custo) e **neutraliza a crítica** antes que ela venha.

### 9.1.2 Regras de ouro

- **Nunca invente.** Se a banca perguntar por algo que não existe (CQRS, cache distribuído, testes de front), diga "não está implementado" e explique como faria. Afirmar algo falso é muito pior do que admitir uma lacuna.
- **Diga a limitação antes que perguntem.** "Reconheço que..." soa como domínio; "ah, isso eu não sabia" soa como surpresa.
- **Não se defenda demais.** Uma frase de justificativa basta. Depois, vá para a melhoria.
- **Se não souber, raciocine em voz alta:** "Não medi isso, mas pelo código o comportamento seria X, porque Y. Para ter certeza eu faria Z." Isso conta pontos.
- **Use os números certos:** 24 controllers, 226 casos de teste passando, 15 itens por página, token de 60 minutos, bloqueio após 5 falhas por 15 minutos, rate limit de 10 requisições por minuto por IP, código de redefinição de 6 dígitos com validade de 15 minutos.
- **Tenha três frases-âncora prontas:** (1) "A segurança é garantida no back-end; o front só faz experiência de uso." (2) "A instituição vem do token, nunca do cliente, e o filtro global do EF aplica isso em toda consulta." (3) "É uma arquitetura em camadas inspirada na Clean Architecture, com desvios que eu conheço e sei corrigir."

### 9.1.3 Como estudar este capítulo

Faça três rodadas: na primeira, leia pergunta e resposta; na segunda, cubra a resposta e responda em voz alta; na terceira, peça para alguém sortear perguntas das seções 9.4, 9.5 e 9.6, que são as que mais derrubam candidatos. Marque as que você travou e volte ao capítulo de origem (2 a 7).

---

## 9.2 Perguntas fáceis

**[Fácil] O que é CRUD e onde ele aparece no sistema?**
Resposta: CRUD são as quatro operações básicas sobre dados: *Create* (criar), *Read* (ler), *Update* (alterar) e *Delete* (excluir). No sistema, cada cadastro (acolhidos, medicamentos, funcionários, departamentos, agendamentos etc.) implementa as quatro, do formulário Vue até o `INSERT`, `SELECT`, `UPDATE` e `DELETE` no MySQL. O exemplo mais simples é Departamentos, que passa por todas as camadas.
Evidência no código: `frontSistemaDeCadastro/src/views/Departments/index.vue`; `SistemaDeCadastro/Controller/V1/DepartmentController.cs`; `SistemaDeCadastro.APP/APP/DepartmentApp.cs`; `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (`Create`, `FindBy`, `Update`, `Delete`).

**[Fácil] O que é uma API e qual é a do projeto?**
Resposta: API (*Application Programming Interface*) é um conjunto de rotas que um programa oferece para outro usar. Aqui, a API é o backend em ASP.NET Core 8: o front Vue chama rotas HTTP como `POST /api/Department/CreateDepartment` e recebe JSON. São 24 controllers na pasta `Controller/V1`.
Evidência no código: `SistemaDeCadastro/Program.cs` (`AddControllers`, `MapControllers`); `SistemaDeCadastro/Controller/V1/` (24 arquivos).

**[Fácil] O que é REST?**
Resposta: REST é um estilo de arquitetura para APIs HTTP: os dados são tratados como recursos acessados por URLs, a operação é indicada pelo verbo HTTP e cada requisição é independente (*stateless*), carregando a própria credencial. A API segue os pontos principais: usa `GET`, `POST`, `PUT` e `DELETE`, troca JSON e não guarda sessão (o JWT vai em cada requisição). Ela não é "REST pura", porque as rotas têm nome de ação (`CreateDepartment`) e os erros de negócio voltam com status 200 (ver 9.6).
Evidência no código: `SistemaDeCadastro/Controller/V1/DepartmentController.cs` (`[HttpPost("CreateDepartment")]`, `[HttpPut("Update/{id}")]`, `[HttpDelete("DeleteDepartment/{idDepartment}")]`).

**[Fácil] O que é JSON e onde ele é usado?**
Resposta: JSON (*JavaScript Object Notation*) é um formato de texto para representar objetos com pares chave-valor e listas. É o formato de todas as requisições e respostas entre o front e a API. O ASP.NET serializa as propriedades C# em *camelCase*, por isso `Success` chega ao front como `success`.
Evidência no código: `SistemaDeCadastro.Domain/Models/Stage/ApiResponse.cs`; `frontSistemaDeCadastro/src/utils/apiResponse.js` (lê `body?.success`, `body?.errorMessage`).

**[Fácil] Quais verbos HTTP o sistema usa e para quê?**
Resposta: `GET` para ler (`GetAllDepartments`), `POST` para criar e também para enviar filtros com vários campos (`GetMedicineByFilter`), `PUT` para alterar (`Update/{id}`) e `DELETE` para excluir. Há uma exceção a conhecer: a exclusão de administração de medicamento aceita também `GET`, por compatibilidade, o que não é boa prática.
Evidência no código: `SistemaDeCadastro/Controller/V1/MedicineController.cs`; `SistemaDeCadastro/Controller/V1/MedicationAdministrationController.cs` (`[HttpGet]` e `[HttpDelete]` em `DeleteMedicationAdministration/{id}`).

**[Fácil] Quais são as camadas do backend?**
Resposta: São quatro projetos: **API** (`SistemaDeCadastro`, controllers e `Program.cs`), **Aplicação** (`SistemaDeCadastro.APP`, classes `*App` com regras de negócio), **Infraestrutura** (`SistemaDeCadastro.Infra`, repositórios e serviços externos como SMTP e ViaCEP) e **Domínio** (`SistemaDeCadastro.Domain`, entidades, DTOs, validadores e também o `DbContext`). Há ainda o projeto de testes `SistemadeCadastro.Test`. As dependências vão num único sentido, sem ciclos.
Evidência no código: `SistemaDeCadastro.sln`; `ProjectReference` nos arquivos `.csproj` de cada projeto.

**[Fácil] O que é um controller?**
Resposta: É a classe que recebe a requisição HTTP, chama a regra de negócio e devolve a resposta. No projeto, os controllers são "magros": não têm regra de negócio, só recebem o DTO, chamam a App e retornam `Ok(ret)`.
Evidência no código: `SistemaDeCadastro/Controller/V1/MedicineController.cs` (`CreateMedicine` chama `_app.CreateMedicine(entity)` e retorna `Ok(ret)`).

**[Fácil] O que é ORM e qual o projeto usa?**
Resposta: ORM (*Object-Relational Mapping*) é a ferramenta que mapeia classes da linguagem para tabelas do banco e traduz consultas escritas no código para SQL. O projeto usa o **Entity Framework Core 8** com o provedor **Pomelo** para MySQL. As classes ficam em inglês (`Patient`) e as tabelas em português (`acolhidos`), porque o mapeamento é feito pela Fluent API.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`entity.ToTable("acolhidos")`, `HasColumnName("id_acolhido")`); `SistemaDeCadastro/Program.cs` (`UseMySql(..., ServerVersion.Parse("8.4.8-mysql"))`).

**[Fácil] O que é chave primária e chave estrangeira? Dê um exemplo do sistema.**
Resposta: Chave primária (PK) identifica unicamente cada linha; chave estrangeira (FK) é uma coluna que aponta para a PK de outra tabela e garante que a referência existe. Exemplo: `administracoes_medicamento.id_medicamento_acond` é FK para `medicamento_acolhido_condicaoclinica.id_medicamento_acond`, então não existe dose registrada para uma prescrição inexistente. Todas as PKs são `bigint` autoincremento e todas as FKs usam `Restrict`.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`HasKey`, `HasForeignKey(...).OnDelete(DeleteBehavior.Restrict)`).

**[Fácil] O que é uma entidade e o que é um DTO?**
Resposta: A entidade representa uma tabela, com chaves, relacionamentos e campos internos; o DTO (*Data Transfer Object*) carrega só o que uma operação precisa. Exemplo: `LoginAccount` tem `PasswordHash`, mas o DTO de listagem de contas não tem; e `CreateMedicineDTO` não tem `InstitutionId`, porque a instituição vem do token.
Evidência no código: `SistemaDeCadastro.Domain/Models/Stage/LoginAccount.cs`; `SistemaDeCadastro.Domain/DataTransferObject/` (DTOs `Create*`, `Update*`, `*ListDTO`); `SistemaDeCadastro.APP/APP/MedicineApp.cs` (`newMedicine.InstitutionId = institutionId.Value`).

**[Fácil] O que é um componente Vue? Dê um exemplo.**
Resposta: Componente é um pedaço reutilizável de tela, com template (HTML), lógica (JavaScript) e estilo, num arquivo `.vue`. Cada tela é um componente (por exemplo `Departments/index.vue`), e há componentes menores reutilizados, como os gráficos do painel, que recebem os dados por *props*.
Evidência no código: `frontSistemaDeCadastro/src/views/AdminOverview/RevenueTrendChart.vue` (`defineProps({ data, loading, error })`).

**[Fácil] O que é uma SPA?**
Resposta: *Single Page Application*: o navegador baixa uma única página (`index.html`) e o JavaScript; a troca de telas é feita pelo vue-router no próprio navegador, e o servidor só é consultado para dados. Por isso a Vercel precisa de uma regra que devolve o `index.html` para qualquer URL.
Evidência no código: `frontSistemaDeCadastro/src/main.js` (`app.mount('#app')`); `frontSistemaDeCadastro/vercel.json` (`"rewrites": [{ "source": "/(.*)", "destination": "/index.html" }]`).

**[Fácil] O que é JWT?**
Resposta: JSON Web Token é um token assinado em três partes (cabeçalho, conteúdo e assinatura). O servidor o gera no login com as claims `UserId`, e-mail, papel e `institutionId`, assinado com HMAC-SHA256, válido por 60 minutos. O conteúdo pode ser lido por qualquer um, mas não pode ser alterado sem a chave, porque a assinatura deixaria de bater.
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs` (`GenerateJwtToken`); `SistemaDeCadastro/appsettings.json` (`"ExpiresInMinutes": 60`).

**[Fácil] O que é hash de senha? Qual algoritmo o sistema usa?**
Resposta: Hash é uma transformação de mão única: dá para conferir uma senha contra o hash, mas não dá para recuperar a senha a partir dele. O sistema usa **BCrypt** (biblioteca BCrypt.Net-Next 4.2.0), que é propositalmente lento e embute um *salt* aleatório em cada hash. O banco guarda só o hash, na coluna `senha_hash`.
Evidência no código: `SistemaDeCadastro.APP/APP/LoginAccountApp.cs` (`BCrypt.Net.BCrypt.HashPassword(entity.Password)`); `SistemaDeCadastro.APP/APP/AuthApp.cs` (`BCrypt.Net.BCrypt.Verify`).

**[Fácil] O que é *salt*?**
Resposta: É um valor aleatório misturado à senha antes de calcular o hash. Com ele, duas pessoas com a mesma senha ficam com hashes diferentes e tabelas pré-calculadas (*rainbow tables*) deixam de funcionar. No BCrypt, o salt é gerado automaticamente e guardado dentro do próprio hash, por isso o projeto não tem coluna separada para ele.
Evidência no código: `SistemaDeCadastro.APP/APP/LoginAccountApp.cs` (`HashPassword` sem salt explícito).

**[Fácil] O que é uma migration?**
Resposta: É uma classe gerada pelo EF Core que descreve como levar o esquema do banco de uma versão para a próxima (`Up`) e como desfazer (`Down`). O projeto tem uma única migration, que criou o esquema inicial no MySQL; depois o banco evoluiu por scripts SQL manuais, o que é uma limitação conhecida.
Evidência no código: `SistemaDeCadastro.Domain/Migrations/20260706224309_InitialCreateMySqlComBloodType.cs`; `scripts/adiciona_token_reset_senha.sql` (cabeçalho: banco gerido por SQL manual).

**[Fácil] O que é injeção de dependência?**
Resposta: É quando a classe recebe as dependências prontas, normalmente pelo construtor, em vez de criá-las com `new`. O contêiner do ASP.NET monta essa "árvore": para criar o `MedicineController` ele entrega um `IMedicineApp`, que recebe um `IMedicineRepository`, que recebe o `DbContext`. Isso reduz o acoplamento e permite trocar implementações nos testes.
Evidência no código: `SistemaDeCadastro/Program.cs` (`AddScoped<IMedicineApp, MedicineApp>()`); `SistemaDeCadastro.APP/APP/MedicineApp.cs` (construtor).

**[Fácil] O que é o padrão Repository?**
Resposta: É uma camada que encapsula o acesso a dados, como se fosse uma coleção de objetos: a regra de negócio pede "me dê o medicamento 10" sem saber o SQL. No projeto há um repositório genérico (`BaseRepository<T>`) com o CRUD e repositórios específicos que herdam dele e acrescentam consultas próprias.
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs`; `SistemaDeCadastro.Infra/Repository/MedicineRepository.cs` (`: BaseRepository<Medicine>, IMedicineRepository`).

**[Fácil] O que é middleware?**
Resposta: É um componente por onde toda requisição passa, em ordem, antes de chegar ao controller. No projeto, a ordem é: redirecionamento HTTPS, roteamento, CORS, autenticação, autorização, *rate limiter* e controllers (o Swagger só entra em desenvolvimento). A ordem importa: não dá para autorizar antes de autenticar.
Evidência no código: `SistemaDeCadastro/Program.cs` (bloco final `app.UseHttpsRedirection()` ... `app.MapControllers()`).

**[Fácil] O que é CORS?**
Resposta: É uma regra do navegador que impede uma página de um domínio de ler respostas de uma API em outro domínio sem autorização. Como o front está na Vercel e a API no Cloud Run, a API libera só as origens listadas em `Cors:AllowedOrigins`. CORS não é autenticação: Postman e `curl` ignoram CORS.
Evidência no código: `SistemaDeCadastro/Program.cs` (`AddPolicy("Frontend", ... WithOrigins(allowedOrigins))`); `SistemaDeCadastro/appsettings.json` (`Cors:AllowedOrigins`).

**[Fácil] O que é multi-tenant?**
Resposta: É uma única instalação atendendo vários clientes (*tenants*) com dados isolados. Aqui, cada tenant é uma instituição (ILPI): todas ficam no mesmo banco, cada registro sabe a que instituição pertence, e um filtro global do EF garante que cada usuário só veja a própria.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId)`).

**[Fácil] O que é uma transação?**
Resposta: É um grupo de operações gravado por inteiro ou desfeito por inteiro (atomicidade). Cada `SaveChanges` do EF já é atômico; quando uma operação precisa de vários `SaveChanges`, o projeto abre uma transação explícita com `ExecuteInTransaction`, usada na edição e na exclusão do acolhido.
Evidência no código: `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`ExecuteInTransaction`, `BeginTransactionAsync`, `CommitAsync`).

**[Fácil] O que é um índice no banco e quais o projeto criou?**
Resposta: Índice é uma estrutura (B-Tree, no InnoDB) que permite achar linhas sem ler a tabela inteira. Além das PKs, FKs e índices únicos (CPF, e-mail, CNPJ, id de transação externa), foram criados manualmente quatro índices em colunas de data usadas pelos lembretes, pelo relatório do dia, pela auditoria e pela agenda.
Evidência no código: `scripts/adiciona_indices_performance.sql` (`ix_adm_medicamento_data_prevista`, `ix_adm_medicamento_data_administrada`, `ix_log_acesso_data_hora`, `ix_agendamentos_data_hora`).

**[Fácil] O que é Docker e para que serve no projeto?**
Resposta: Docker empacota a aplicação com o ambiente de execução numa imagem que roda igual em qualquer lugar. O `Dockerfile` usa build multi-estágio (SDK para compilar, runtime ASP.NET para rodar), escuta na porta 8080, define o fuso de São Paulo e roda sem root (`USER app`). O `docker-compose.yml` sobe só a API; o banco é externo.
Evidência no código: `Dockerfile`; `docker-compose.yml`.

**[Fácil] Qual a diferença entre teste unitário e teste de integração no projeto?**
Resposta: O unitário testa uma peça isolada, como `CpfValidator.IsValid` com vários CPFs. O de integração testa várias peças reais juntas, como `PatientApp` com os repositórios reais e o `DbContext` real sobre o banco em memória. A maior parte da suíte de 226 casos é de integração.
Evidência no código: `SistemadeCadastro.Test/ValidatorsTests.cs` (unitário, `[Theory]`); `SistemadeCadastro.Test/CrudPatientModulesTests.cs` (integração).

**[Fácil] O que é o Swagger e por que ele só aparece em desenvolvimento?**
Resposta: Swagger é uma documentação interativa gerada a partir dos controllers, onde dá para testar os endpoints colando o token JWT. Ele só é ligado em `Development` para não publicar o "mapa" da API em produção.
Evidência no código: `SistemaDeCadastro/Program.cs` (`AddSwaggerGen` com esquema Bearer; `if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }`).

---

## 9.3 Perguntas intermediárias

**[Intermediária] Descreva o ciclo de vida de uma requisição, do clique até o banco.**
Resposta: No front, a tela chama o arquivo do recurso (ex.: `departmentsApi.create`), que usa o `apiService`; o interceptor do axios anexa `Authorization: Bearer <token>`. Na API, a requisição passa por HTTPS, roteamento, CORS, autenticação (o `JwtBearer` valida o token e o `OnTokenValidated` chama `IsSessionValid`), autorização (`[Authorize]` e policies) e *rate limiter*. O controller chama a App, que valida, carimba a instituição do token e chama o repositório; o EF gera o SQL (com o filtro de instituição) e o `SaveChanges` sobrescrito grava também a auditoria. A volta é um `ApiResponse` em JSON com HTTP 200, que o front confere com `ensureSuccessfulResponse`.
Evidência no código: `frontSistemaDeCadastro/src/api/api-service.js`; `SistemaDeCadastro/Program.cs` (pipeline e `OnTokenValidated`); `SistemaDeCadastro.APP/APP/DepartmentApp.cs`; `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs`.

**[Intermediária] Quais lifetimes de injeção de dependência o projeto usa e por quê?**
Resposta: **Scoped** (uma instância por requisição) para o `DbContext`, todas as Apps, todos os repositórios, o `CurrentUserServiceContext` e o `SmtpEmailSender`. **Singleton** para o `LoginAttemptGuard`, que precisa lembrar das tentativas entre requisições, e para o `EmailSettings`, que é configuração imutável. **Transient** para o cliente tipado do ViaCEP, registrado por `AddHttpClient`, que reaproveita conexões pelo `IHttpClientFactory`.
Evidência no código: `SistemaDeCadastro/Program.cs` (`AddDbContext`, `AddScoped`, `AddSingleton<ILoginAttemptGuard, LoginAttemptGuard>()`, `AddHttpClient<IViaCepClient, ViaCepClient>`).

**[Intermediária] Por que o DbContext não pode ser Singleton neste projeto?**
Resposta: Por três motivos. O `DbContext` não é *thread-safe*; ele mantém um *change tracker* que cresceria sem limite; e, o motivo decisivo aqui, ele recebe o `ICurrentUserServiceContext` e usa a instituição do usuário logado nos filtros globais. Como o usuário muda a cada requisição, um contexto Singleton aplicaria o filtro da instituição errada e quebraria o isolamento. Os repositórios também são Scoped para não "capturar" um contexto antigo (*captive dependency*).
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (construtor recebe `ICurrentUserServiceContext`; propriedade `CurrentInstitutionId`).

**[Intermediária] Quais métodos o `BaseRepository<T>` oferece e qual o comportamento de cada um?**
Resposta: `Create`, `FindBy`, `GetAll`, `GetAllReadOnly`, `Any`, `Delete`, `DeleteRange` e `Update`. Os de escrita chamam `SaveChangesAsync()` na hora; `Update` marca a entidade inteira como `Modified` (regrava todas as colunas); `DeleteRange` remove vários num único `SaveChanges`; `GetAllReadOnly` usa `AsNoTracking`. Todos passam por `Set<T>()`, então recebem automaticamente o filtro de instituição.
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs`.

**[Intermediária] Por que o `FindBy` recebe `Expression<Func<T,bool>>` e não `Func<T,bool>`?**
Resposta: Porque uma `Expression` é uma árvore que descreve o código, e o EF consegue traduzi-la para um `WHERE` em SQL; um `Func` seria só código compilado, e o EF teria de trazer a tabela inteira para filtrar em memória. Assim, `FindBy(d => d.Id == id)` vira `SELECT ... WHERE id_departamento = @id`, já com o filtro de instituição acrescentado.
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (`_context.Set<T>().Where(expression).ToListAsync()`).

**[Intermediária] O que o `AsNoTracking` faz e quando o projeto usa?**
Resposta: Diz ao EF para não guardar uma cópia de cada linha no *change tracker*, o que gasta menos memória e CPU. É usado em leituras que não serão alteradas: `GetAllReadOnly` (listas e combos), lembretes, relatório do dia e painel administrativo. Não deve ser usado quando a entidade será alterada e salva em seguida, e o próprio comentário do método avisa isso.
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (`GetAllReadOnly`); `SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs` (`GetMedicineReminders`).

**[Intermediária] Como o `HasQueryFilter` funciona por baixo?**
Resposta: O filtro é uma expressão registrada no modelo que o EF acrescenta a **toda** consulta daquela entidade. Como ela referencia uma propriedade do próprio contexto (`CurrentInstitutionId`), o EF transforma o valor em parâmetro SQL e o reavalia por instância do contexto, ou seja, por requisição. Entidades com `InstitutionId` próprio são filtradas direto; as filhas (responsável, prescrição, administração, pagamento, log) são filtradas pela navegação até o dono, o que gera os `JOIN`s necessários.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`:
```csharp
modelBuilder.Entity<Patient>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.InstitutionId == CurrentInstitutionId);
modelBuilder.Entity<MedicationAdministration>()
    .HasQueryFilter(x => CurrentInstitutionId == null || x.Patient.InstitutionId == CurrentInstitutionId);
```

**[Intermediária] O que é o "fail-closed" do filtro de instituição?**
Resposta: Se não há usuário (ex.: ferramentas do EF) ou se o token não tem instituição e o usuário não é admin da plataforma, o filtro usa o id `-1`, que nenhuma instituição tem, e a consulta não devolve nada. Ou seja, na dúvida o sistema nega acesso em vez de liberar tudo. Há teste específico para isso.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`private const long NoInstitution = -1;`); `SistemadeCadastro.Test/InstitutionIsolationTests.cs` (`TokenWithoutInstitution_NotPlatformAdmin_SeesNothingAndCannotCreate`).

**[Intermediária] Como o administrador da plataforma enxerga todas as instituições?**
Resposta: Para ele, `CurrentInstitutionId` é `null`, e a condição `CurrentInstitutionId == null || ...` deixa passar todas as linhas. Nos relatórios globais do back-office, o código usa também `IgnoreQueryFilters()`, mas só em repositórios alcançados por endpoints com a policy `SaasAdmin`, que exige papel administrativo **e** token sem instituição. A `MaintenanceApp` ainda confere `IsPlatformAdmin` (defesa em profundidade).
Evidência no código: `SistemaDeCadastro/Program.cs` (policy `SaasAdmin`); `SistemaDeCadastro.Infra/Repository/AdminOverviewRepository.cs` (`.IgnoreQueryFilters().CountAsync()`); `SistemaDeCadastro/Services/CurrentUserServiceContext.cs` (`IsPlatformAdmin`).

**[Intermediária] Explique a transação do `UpdatePatient`.**
Resposta: A edição do acolhido grava dados pessoais, responsáveis, condições, medicamentos e as remoções dentro de `ExecuteInTransaction`. O método abre a transação, executa a ação (vários `SaveChanges` de repositórios diferentes, que compartilham o mesmo `DbContext` Scoped e, portanto, a mesma conexão) e faz `CommitAsync`. Se algo lançar exceção, o commit não ocorre e o `await using` descarta a transação, provocando o *rollback*. O `if` inicial permite rodar no InMemory dos testes e participar de uma transação já aberta.
Evidência no código: `SistemaDeCadastro.Infra/Repository/PatientRepository.cs`:
```csharp
if (!_context.Database.IsRelational() || _context.Database.CurrentTransaction != null)
{ await action(); return; }
await using var transaction = await _context.Database.BeginTransactionAsync();
await action();
await transaction.CommitAsync();
```
`SistemaDeCadastro.APP/APP/PatientApp.cs` (`UpdatePatient`, chamada a `_patientRepository.ExecuteInTransaction`).

**[Intermediária] Como a edição do acolhido sabe o que foi removido na tela?**
Resposta: O front sempre envia as listas completas. A App compara: item com `Id` existente é atualizado, item sem `Id` é criado, e o que está no banco mas não veio é excluído; uma lista `null` significa "não mexer nesse grupo". Também impede remover uma condição clínica mantendo os medicamentos dela, e evita duplicar um medicamento enviado sem `Id` que seja igual a um existente (mesmo medicamento e horário).
Evidência no código: `SistemaDeCadastro.APP/APP/PatientApp.cs` (`responsiblesToRemove`, `existingMedicine`, mensagem "Remova os medicamentos programados da condição clínica antes de removê-la."); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`RemovePatientItems`).

**[Intermediária] Como a senha é verificada no login?**
Resposta: O `AuthApp.Login` busca a conta pelo e-mail e chama `BCrypt.Verify(senhaDigitada, hash)`. O BCrypt extrai o salt e o custo do próprio hash, recalcula e compara. Se o e-mail não existe, ele compara com um `DummyHash`, para que a resposta demore o mesmo tempo e não revele quais e-mails têm conta; a mensagem é sempre "E-mail ou senha inválidos.".
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs`:
```csharp
var passwordOk = BCrypt.Net.BCrypt.Verify(login.Password, user?.PasswordHash ?? DummyHash);
if (user == null || !passwordOk)
{
    _attemptGuard.RegisterFailure(login.Email);
    response.Message = InvalidCredentials;
    return response;
}
```

**[Intermediária] Quais validações o backend faz no JWT recebido?**
Resposta: Emissor, audiência, assinatura (chave simétrica HMAC-SHA256) e validade, com `ClockSkew = TimeSpan.Zero`, ou seja, sem a tolerância padrão de 5 minutos. Depois, no evento `OnTokenValidated`, chama `IsSessionValid`, que confere a conta no banco. Se `Jwt:Key`, `Issuer` ou `Audience` estiverem vazios, a API nem sobe (*fail-fast*).
Evidência no código: `SistemaDeCadastro/Program.cs` (`TokenValidationParameters`, `OnTokenValidated`, `throw new InvalidOperationException("JWT Key ...")`).

**[Intermediária] O que o `IsSessionValid` faz e qual é o custo dele?**
Resposta: A cada requisição autenticada, lê o `UserId` do token, busca a conta e recusa a sessão se ela não existir, estiver inativa, ou se o papel ou a instituição do token forem diferentes dos do banco. Assim, desativar uma cuidadora ou trocar o papel vale na hora, sem esperar o token expirar. O custo é uma consulta extra ao banco por requisição autenticada, uma troca consciente de desempenho por segurança.
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs` (`IsSessionValid`); `SistemadeCadastro.Test/LoginSecurityTests.cs` (`Session_IsRevoked_WhenAccountDeactivatedDeletedOrChanged`).

**[Intermediária] Como funciona o `LoginAttemptGuard`?**
Resposta: Guarda num `IMemoryCache` um contador por e-mail (normalizado em minúsculas e sem espaços). Na 5ª senha errada, bloqueia o e-mail por 15 minutos, mesmo que a próxima senha esteja certa. Conta também e-mails inexistentes, para o bloqueio não revelar quais contas existem. Um login correto ou a redefinição de senha zeram o contador.
Evidência no código: `SistemaDeCadastro.APP/APP/LoginAttemptGuard.cs` (`MaxFailedAttempts = 5`, `LockoutDuration = 15 min`, `RegisterFailure`, `Reset`); `SistemadeCadastro.Test/LoginSecurityTests.cs` (`Login_BlocksEmail_AfterFiveWrongPasswords_EvenWithRightPassword`).

**[Intermediária] Como funciona o rate limit do login?**
Resposta: É o *rate limiter* nativo do ASP.NET Core com a policy `"login"`: janela fixa de 10 requisições por minuto por IP, sem fila; o excedente recebe HTTP 429. Ela é aplicada com `[EnableRateLimiting("login")]` em `Login`, `ForgotPassword` e `ResetPassword`. O IP é lido do primeiro valor do `X-Forwarded-For` (ou da conexão), o que tem uma fragilidade discutida em 9.4.
Evidência no código: `SistemaDeCadastro/Program.cs` (`AddRateLimiter`, `GetFixedWindowLimiter(ip, ... PermitLimit = 10 ...)`); `SistemaDeCadastro/Controller/V1/LoginAccountController.cs`.

**[Intermediária] Como o sistema calcula a próxima dose?**
Resposta: Pega "agora" no fuso de São Paulo, busca as prescrições vigentes hoje com horário definido (início antes de amanhã e fim nulo ou a partir de hoje) e monta `próxima dose = hoje + AdministrationTime`. Retira as prescrições que já têm qualquer registro hoje (dada, recusada ou cancelada) para o mesmo acolhido, calcula os minutos restantes arredondando para cima em módulo e ordena pelo menor tempo, com os atrasados primeiro. A frequência é só texto: um remédio de 3x ao dia são três prescrições com horários diferentes.
Evidência no código: `SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs` (`GetMedicineReminders`: `today.Add(item.AdministrationTime.Value)`, `Math.Ceiling`, `OrderBy(x => x.MinutesRemaining)`).

**[Intermediária] O que impede registrar a mesma dose duas vezes?**
Resposta: Antes de gravar, o `MedicationAdministrationApp.Create` procura um registro da mesma prescrição, do mesmo acolhido, com horário previsto dentro do mesmo minuto (`[hh:mm, hh:mm+1)`). Se existir, recusa com `IsBusinessExcpetion = true` e "Já existe esse medicamento cadastrado nesse horário.". Comparar o minuto, e não o valor exato, evita que dois cliques com segundos diferentes passem como doses distintas. A limitação é que é uma checagem na aplicação, sem índice único (ver 9.4).
Evidência no código: `SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs`:
```csharp
var minutoInicio = new DateTime(scheduled.Year, scheduled.Month, scheduled.Day,
    scheduled.Hour, scheduled.Minute, 0);
var minutoFim = minutoInicio.AddMinutes(1);
var jaExiste = await _medicationAdministrationRepository.FindBy(a =>
    a.MedicinePatientClinicalConditionId == medicationAdministration.MedicinePatientClinicalConditionId &&
    a.PatientId == medicationAdministration.PatientId &&
    a.ScheduledDateTime >= minutoInicio && a.ScheduledDateTime < minutoFim);
```

**[Intermediária] Por que uma dose "Não administrada" fica sem horário de administração?**
Resposta: Porque todas as regras de "dose dada" (relatório, adesão) consideram o horário administrado. Se uma recusa tivesse horário, contaria como dose dada. Por isso, no cadastro e na edição, status de não administração força `AdministeredDateTime = null`, e a regra única `MedicationStatus.WasGiven` decide "foi dada?" do mesmo jeito em todo o sistema.
Evidência no código: `SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs` (`IsNotAdministered(status) ? null : ...`); `SistemaDeCadastro.Domain/Utils/MedicationStatus.cs` (`WasGiven`).

**[Intermediária] Como o relatório diário decide o status de cada dose?**
Resposta: Para a data escolhida (padrão: hoje em São Paulo), lista **todas** as prescrições vigentes, não só o que foi registrado. Para cada uma, procura os registros do dia: se há dose dada, "Administrado"; se há registro de não administração, "Não administrado" ou "Cancelado"; se não há registro, "Atrasado" (horário já passou) ou "Pendente". A ordenação é por acolhido e depois por horário.
Evidência no código: `SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs` (`GetDailyMedicationReport`, uso de `MedicationStatus.WasGiven` e `IsNotAdministered`).

**[Intermediária] Como funciona a paginação com `Skip/Take`?**
Resposta: O repositório monta um `IQueryable` incremental (só entra no `WHERE` o filtro preenchido), conta o total com `CountAsync`, calcula `TotalPages` como arredondamento para cima de `Count / 15` e busca a página com `OrderByDescending(Id).Skip((page-1)*15).Take(15)`. Como nada vai ao banco antes do `CountAsync`/`ToListAsync`, o EF gera dois SQLs: um `COUNT(*)` e um `SELECT ... LIMIT 15 OFFSET n`.
Evidência no código: `SistemaDeCadastro.Infra/Repository/MedicineRepository.cs` (`GetMedicineByFilter`); `SistemaDeCadastro.Domain/Pageds/PagedMedicineDTO.cs` (`ItensPerPage => 15`).

**[Intermediária] O que fazem os interceptors do axios?**
Resposta: O de **requisição** lê o token do `sessionStorage` (chave `tltkn`) e acrescenta `Authorization: Bearer <token>` em toda chamada, exceto ao ViaCEP, para não vazar a credencial a terceiros. O de **resposta** trata o 401: apaga a sessão, mostra "Sua sessão expirou..." e redireciona ao login guardando a rota atual em `?redirect=`. Assim nenhuma tela precisa repetir essa lógica.
Evidência no código: `frontSistemaDeCadastro/src/api/api-service.js` (`axios.interceptors.request.use`, `axios.interceptors.response.use`).

**[Intermediária] Como funcionam os guards de rota e por que eles não são segurança?**
Resposta: O `router.beforeEach` manda ao login quem abre rota com `requiresAuth` sem token, manda para `home` quem abre rota `superAdmin` tendo `institutionId`, e manda o usuário logado que abre o login para os lembretes. Isso roda no navegador e pode ser burlado editando o `sessionStorage`, e o `loggedIn()` só verifica se existe token, não se ele é válido. A segurança real está no backend: assinatura do JWT, `IsSessionValid`, policy `SaasAdmin` e filtro de instituição.
Evidência no código: `frontSistemaDeCadastro/src/router/index.js` (`router.beforeEach`); `frontSistemaDeCadastro/src/auth.js` (`loggedIn()`).

**[Intermediária] Como a página de impressão gera o PDF?**
Resposta: A tela normal leva os filtros pela *query string* para uma rota com layout `blank` (sem menu). Essa página busca os dados, espera o Vue desenhar (`nextTick`) e chama `window.print()`; o usuário escolhe "Salvar como PDF". O CSS `@media print` esconde botões, `@page` define A4 paisagem e o `document.title` vira o nome sugerido do arquivo. Não há biblioteca de PDF no front nem no backend.
Evidência no código: `frontSistemaDeCadastro/src/views/MedicationAdministrations/daily-report-print.vue` (`const print = () => window.print()`); `frontSistemaDeCadastro/src/views/AdminOverview/print.vue`.

**[Intermediária] Explique o `ApiResponse`, o `ApiErrors.From` e o `ensureSuccessfulResponse`.**
Resposta: As Apps devolvem um envelope único com `Success`, `Message`, `ErrorMessage`, `IsBusinessExcpetion` e `Data`, e o controller responde `Ok(ret)`. Em exceção inesperada, `ApiErrors.From` gera um código de 8 caracteres, grava a exceção completa no log com esse código e devolve ao usuário só uma mensagem genérica com o código, sem nomes de tabela. No front, `ensureSuccessfulResponse` lança erro quando `success === false`, de modo que erro HTTP e "200 com falha" caem no mesmo `catch`.
Evidência no código: `SistemaDeCadastro.Domain/Models/Stage/ApiResponse.cs`; `SistemaDeCadastro.Domain/Models/Stage/ApiErrors.cs`; `frontSistemaDeCadastro/src/utils/apiResponse.js`.

**[Intermediária] Por que as tabelas associativas têm PK própria e atributos?**
Resposta: Porque os relacionamentos N:N do sistema têm dados próprios: o vínculo acolhido-condição tem data de diagnóstico; a prescrição tem dose, frequência, horário, vigência e responsável; o vínculo acolhido-funcionário tem função e período. Por isso são entidades com `id_...`, e não tabelas de junção "puras". A prescrição é uma "associação de associação": liga um medicamento à condição de um acolhido, o que justifica clinicamente cada remédio. O custo é que não há índice único no par de FKs, o que permitiu duplicatas no passado.
Evidência no código: `SistemaDeCadastro.Domain/Models/Stage/MedicinePatientClinicalCondition.cs`; `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs`; `scripts/limpeza_duplicados.sql`.

**[Intermediária] Como `Restrict` funciona na prática? Mostre uma exclusão.**
Resposta: Com `Restrict`, o MySQL recusa apagar um pai que tem filhos. Para medicamento e funcionário em uso, a App checa antes (`IsInUse`, `HasDependencies`) e responde com mensagem clara. Para o acolhido, o repositório carrega todos os dependentes e remove tudo num único `SaveChanges` dentro de transação; o EF ordena os `DELETE`s dos filhos para o pai.
Evidência no código: `SistemaDeCadastro.APP/APP/MedicineApp.cs` (`IsInUse`); `SistemaDeCadastro.Infra/Repository/EmployeeRepository.cs` (`HasDependencies`); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`DeletePatientWithDependencies`).

**[Intermediária] Como os testes simulam usuários diferentes sem gerar token?**
Resposta: O `DbContext` depende da interface `ICurrentUserServiceContext`. Nos testes, cada arquivo declara um `FakeUser` que implementa essa interface ("sou da instituição 1", "sou admin da plataforma") e cria o contexto com `UseInMemoryDatabase` e um nome único por teste. Os testes de CRUD agem num contexto e conferem num contexto novo, para provar que o dado foi gravado e não apenas alterado em memória.
Evidência no código: `SistemadeCadastro.Test/CrudSaasModulesTests.cs` (`FakeUser`, `CreateContext`, `NewDb()`); `SistemaDeCadastro.Domain/Interface/ICurrentUserServiceContext.cs` (membros padrão `UserId => null`, `Role => null`).

**[Intermediária] Como a auditoria é gravada automaticamente?**
Resposta: O `SaveChangesAsync` do contexto foi sobrescrito numa classe `partial`. Antes de salvar, percorre o *change tracker* e guarda o que mudou (valores antigos e novos); salva os dados; depois monta os registros de `log_acesso` (usuário, ação, horário de São Paulo, IP, campos alterados) e grava num segundo `SaveChanges`. Campos com `password`, `senha`, `hash`, `token` ou `secret` no nome aparecem só como "(alterado)".
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs` (`CollectPendingAudits`, `AddAuditLogs`, `DiscardAuditLogs`, `DescribeChanges`); `SistemadeCadastro.Test/AuditLogTests.cs`.

**[Intermediária] Como funciona o "esqueci minha senha" no backend?**
Resposta: `ForgotPassword` gera um código de 6 dígitos com `RandomNumberGenerator` (gerador criptográfico), guarda só o hash SHA-256 e a validade de 15 minutos (UTC), envia por SMTP e responde sempre a mesma mensagem neutra. `ResetPassword` compara o hash com `CryptographicOperations.FixedTimeEquals`, confere validade e força da senha, grava a nova senha com BCrypt e invalida o código. Com honestidade: a tela do front ainda não usa esses endpoints; hoje ela orienta procurar o administrador.
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs` (`RequestPasswordReset`, `ResetPassword`, `GenerateResetCode`, `HashCode`); `scripts/adiciona_token_reset_senha.sql`.

---

## 9.4 Perguntas difíceis

**[Difícil] Duas cuidadoras registram a mesma dose ao mesmo tempo. O sistema impede?**
Resposta: Não de forma garantida. A regra do "mesmo minuto" é do tipo "consulta e depois insere": as duas requisições podem executar o `SELECT` antes de qualquer `INSERT`, ambas não encontram nada e ambas gravam. No InnoDB, com o isolamento padrão (REPEATABLE READ), um `SELECT` comum não trava nada, então a corrida é real, embora improvável no uso (é preciso clicar quase no mesmo instante). A correção definitiva é delegar ao banco: gravar o horário previsto truncado no minuto e criar um índice único composto; a App capturaria a violação de unicidade (erro 1062 do MySQL) e devolveria a mesma mensagem de negócio.
Evidência no código: `SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs` (`jaExiste = await ...FindBy(...)` seguido de `Create`); ausência de índice em `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` e em `scripts/adiciona_indices_performance.sql`. Proposta (não implementada):
```sql
ALTER TABLE administracoes_medicamento
  ADD UNIQUE INDEX ux_adm_dose (id_medicamento_acond, id_acolhido, data_hora_prevista);
```

**[Difícil] E a prescrição duplicada (mesmo medicamento, mesmo horário)?**
Resposta: Mesmo problema: `MedicinePatientClinicalConditionApp.Create` consulta `jaProgramado` e depois insere, sem índice único. Além disso, o `Update` não repete a checagem e a regra é por vínculo acolhido+condição, então o mesmo remédio no mesmo horário em duas condições do mesmo acolhido passa. O script `limpeza_duplicados.sql` existe justamente porque duplicatas aconteceram antes das validações. A correção é um índice único `(id_acolhido_condicao, id_medicamento, horario_administracao)` e aplicar a regra também no `Update`.
Evidência no código: `SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs` (`jaProgramado`); `scripts/limpeza_duplicados.sql`.

**[Difícil] O id das contas de acesso é gerado com MAX+1. Qual o risco?**
Resposta: `GetNextAccountId` lê o maior `Id` e o maior `UserId` e soma 1. Se duas contas forem criadas exatamente ao mesmo tempo, as duas recebem o mesmo número; a PK e a chave alternativa são únicas, então a segunda inserção falha com erro genérico. Não corrompe dados, e o volume é baixo (contas são criadas por administradores), mas é uma condição de corrida. Isso existe porque `UserId` é chave alternativa e o EF não permite alterá-la depois de gravada; a solução definitiva é apontar as FKs para a PK e deixar o banco gerar o id com `AUTO_INCREMENT`.
Evidência no código: `SistemaDeCadastro.Infra/Repository/LoginAccountRepository.cs` (`GetNextAccountId`); `SistemaDeCadastro.APP/APP/LoginAccountApp.cs` (`Id = newId, UserId = newId`); `scripts/corrige_id_usuario_contas.sql`.

**[Difícil] A checagem de CPF repetido é por instituição, mas o índice é global. O que acontece?**
Resposta: A App consulta `FindPatientByCPF(cpf, institutionId)`, então só enxerga CPFs da própria instituição; o índice único do banco, porém, vale para todas. Se o mesmo idoso for cadastrado em duas ILPIs, a segunda passa pela App e é barrada pelo banco com a mensagem genérica. Há ainda o caso do CPF vazio: o front envia `''`, e dois acolhidos sem CPF violam o índice. As correções são gravar `NULL` quando vazio (o MySQL aceita vários `NULL` num índice único) e trocar o índice por `(id_instituicao, cpf)`, alinhando banco e regra de negócio.
Evidência no código: `SistemaDeCadastro.APP/APP/PatientApp.cs` (`FindPatientByCPF(patient.Cpf, institutionId.Value)`); `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`entity.HasIndex(e => e.Cpf).IsUnique()`).

**[Difícil] O cadastro do acolhido é atômico?**
Resposta: Não. O `CreatePatient` grava o acolhido, depois cada responsável, cada condição e cada medicamento, e cada `Create` do `BaseRepository` faz o próprio `SaveChanges`. Se falhar no meio, o que já foi gravado fica; o próprio comentário do método admite isso. Um caso concreto: medicamentos enviados sem nenhuma condição clínica fazem o método retornar erro depois que o acolhido e os responsáveis já foram gravados. A correção é envolver as gravações em `_patientRepository.ExecuteInTransaction(...)`, que já existe e já é usado na edição, e mover a checagem "medicamento sem condição" para antes da primeira gravação.
Evidência no código: `SistemaDeCadastro.APP/APP/PatientApp.cs` (comentário do `CreatePatient`: "o acolhido ja gravado nao e desfeito, pois nao ha transacao"); `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (`Create` com `SaveChangesAsync`).

**[Difícil] A auditoria é atômica com a operação do usuário?**
Resposta: Não, por decisão. O `SaveChangesAsync` sobrescrito grava os dados num primeiro `SaveChanges` e os logs num segundo; se o segundo falhar, o erro é descartado e a alteração do usuário permanece. A justificativa é de disponibilidade: uma falha na auditoria não pode impedir o registro de uma dose. O impacto é que pode existir alteração sem log. Quando a operação roda dentro de `ExecuteInTransaction`, os dois `SaveChanges` ficam na mesma transação de banco; fora dela, não. Se a exigência fosse "nenhuma alteração sem rastro", eu envolveria sempre os dois na mesma transação e deixaria a falha do log desfazer a operação.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs` (segundo `base.SaveChangesAsync` dentro de `try` e `DiscardAuditLogs(logs, ex)` no `catch`).

**[Difícil] Duas pessoas editam o mesmo acolhido ao mesmo tempo. Quem vence?**
Resposta: A última a salvar, sem aviso (*lost update*). Não há controle de concorrência otimista: nenhuma entidade tem `IsConcurrencyToken`/`IsRowVersion`, e o `Update` do `BaseRepository` marca a entidade inteira como `Modified`, regravando todas as colunas. Assim, a segunda gravação apaga silenciosamente a alteração da primeira. A correção é um campo de versão marcado como *concurrency token*: o EF passa a incluir `WHERE versao = @versaoLida` no `UPDATE` e lança `DbUpdateConcurrencyException`, que a App transformaria em "o registro foi alterado por outra pessoa, recarregue".
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (`_context.Entry(entity).State = EntityState.Modified`); ausência de `IsConcurrencyToken`, `IsRowVersion` e `DbUpdateConcurrencyException` em todo o backend.

**[Difícil] Quais são os riscos de vazamento de dados entre instituições?**
Resposta: O filtro global cobre as consultas LINQ, mas há pontos que exigem atenção: (1) `IgnoreQueryFilters()`, que só aparece em repositórios do back-office atrás da policy `SaasAdmin`; (2) SQL cru e `ExecuteDeleteAsync`, que só existem na manutenção global, também restrita; (3) `LoginAccount` não tem filtro global (o login precisa achar a conta pelo e-mail antes de saber a instituição), então o isolamento de contas depende de `CanManage`/`CanView` na App; (4) uma entidade nova criada sem `HasQueryFilter` nasceria sem isolamento. A mitigação é o *fail-closed*, a instituição carimbada a partir do token e os testes de isolamento; como melhoria, eu acrescentaria um teste que percorre o modelo do EF e falha se alguma entidade operacional não tiver filtro.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (lista de `HasQueryFilter`); `SistemaDeCadastro.APP/APP/LoginAccountApp.cs` (`CanManage`, `CanView`); `SistemadeCadastro.Test/InstitutionIsolationTests.cs`.

**[Difícil] O sistema é vulnerável a IDOR?**
Resposta: Para leitura e alteração do registro principal, não: o filtro faz um id de outra instituição "não existir" e as Apps respondem "não encontrado". Nas criações que recebem ids de outros registros, as Apps validam cada referência com repositórios filtrados (`ValidateReferences`, `ValidateMedicineReferences`). Há um ponto fraco real: em agendamento e pagamento, o `UserId` (quem registrou) vem do corpo da requisição, então um cliente adulterado poderia atribuir o registro a outra conta. Não vaza dados, mas compromete a autoria; a correção é usar `_currentUserService.UserId` no servidor, como já é feito com a instituição.
Evidência no código: `SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs` (`ValidateReferences`); `SistemaDeCadastro.APP/APP/AppointmentApp.cs` (`UserId = entity.UserId`); `SistemaDeCadastro.APP/APP/PaymentApp.cs` (`UserId = entity.UserId`); `frontSistemaDeCadastro/src/views/Appointments/create.vue` (envia `userId` da sessão).

**[Difícil] O logout invalida o token?**
Resposta: Só no cliente. `auth.logOut()` apaga o `sessionStorage`, mas o servidor não guarda lista de tokens revogados, então uma cópia do token continua válida até expirar (até 60 minutos). O `IsSessionValid` só revoga quando a conta é desativada, apagada ou muda de papel ou instituição. As correções possíveis são: token de vida curta (5–15 min) com *refresh token* revogável guardado no banco, ou uma coluna de "versão da sessão" na conta, incluída como claim e incrementada no logout; como o `IsSessionValid` já consulta a conta a cada requisição, essa segunda opção teria custo quase zero.
Evidência no código: `frontSistemaDeCadastro/src/auth.js` (`logOut()`: "Não chama a API"); `SistemaDeCadastro.APP/APP/AuthApp.cs` (`IsSessionValid`).

**[Difícil] O que acontece se o token vazar? E se a chave JWT vazar?**
Resposta: Um **token** vazado dá ao atacante o acesso daquele usuário, na instituição dele, até o token expirar ou a conta ser desativada; ele não consegue mudar papel nem instituição, porque a assinatura quebraria. Uma **chave** vazada é muito pior: permite forjar tokens de qualquer usuário. O `IsSessionValid` limita um pouco (o `UserId` precisa existir e papel e instituição precisam bater com o banco), mas o atacante que conhece a base pode montar um token coerente com uma conta real, inclusive de admin da plataforma. Por isso a ação mais urgente é a do checklist do capítulo 10: há uma chave não trivial versionada no `appsettings.json`; ela deve ser rotacionada e ficar só em `Jwt__Key` no Cloud Run (ou no Secret Manager).
Evidência no código: `SistemaDeCadastro/appsettings.json` (seção `Jwt`); `SistemaDeCadastro/Program.cs` (`IssuerSigningKey = new SymmetricSecurityKey(...)`); `.env.example` (comentário: sem `Jwt__Key`, usa a chave do `appsettings.json`).

**[Difícil] Um XSS poderia roubar o token?**
Resposta: Sim, em tese: o `sessionStorage` é acessível a qualquer JavaScript da página. As defesas existentes são duas camadas: o Vue escapa todo conteúdo exibido com `{{ }}` e o front não usa `v-html` nem `innerHTML`; e a CSP do `vercel.json` só permite scripts do próprio domínio (`script-src 'self'`) e conexões só com a própria origem, a API e o ViaCEP (`connect-src`), o que dificulta exfiltrar o token. A defesa mais forte seria um cookie `HttpOnly; Secure; SameSite`, que o JavaScript não lê, acompanhado de proteção anti-CSRF.
Evidência no código: `frontSistemaDeCadastro/src/auth.js` (`sessionStorage.setItem(keySession, ...)`); `frontSistemaDeCadastro/vercel.json` (`Content-Security-Policy`).

**[Difícil] O bloqueio de login e o rate limit funcionam com várias instâncias no Cloud Run?**
Resposta: Não de forma global. O `LoginAttemptGuard` usa `IMemoryCache` e o *rate limiter* guarda os contadores na memória do processo; cada instância conta separado e o estado zera quando ela reinicia. Com 3 instâncias, um atacante tem até 3 vezes mais tentativas, distribuídas pelo balanceador. O próprio comentário da classe registra a limitação. A correção é um armazenamento compartilhado: Redis (ex.: Memorystore) para os contadores, ou uma tabela de tentativas no MySQL; uma alternativa paliativa é limitar o serviço a uma instância máxima.
Evidência no código: `SistemaDeCadastro.APP/APP/LoginAttemptGuard.cs` (comentário: "cada instancia da API (Cloud Run) tem o seu"); `SistemaDeCadastro/Program.cs` (`AddMemoryCache`, `AddRateLimiter`).

**[Difícil] O IP usado no rate limit e na auditoria é confiável?**
Resposta: Não totalmente. Tanto a policy `"login"` quanto o `CurrentUserServiceContext.IpAddress` usam o **primeiro** valor do `X-Forwarded-For`, que o próprio cliente pode enviar; o proxy do Google acrescenta o IP real ao final da lista. Um atacante pode trocar esse cabeçalho a cada requisição e escapar do limite por IP (o bloqueio por e-mail continua valendo) e também gravar um IP falso na auditoria. A correção é usar `ForwardedHeadersOptions` com o número de proxies confiáveis (`ForwardLimit`) e `UseForwardedHeaders`, ou ler a lista da direita para a esquerda e usar o valor acrescentado pelo proxy confiável do Google, e não o que o cliente escreveu no início.
Evidência no código: `SistemaDeCadastro/Program.cs` (`forwarded.Split(',')[0].Trim()`); `SistemaDeCadastro/Services/CurrentUserServiceContext.cs` (`IpAddress`); ausência de `UseForwardedHeaders` no `Program.cs`.

**[Difícil] O código de redefinição de senha pode ser descoberto por força bruta?**
Resposta: É o ponto mais fraco do fluxo. São 6 dígitos (1 milhão de combinações) válidos por 15 minutos, e o `ResetPassword` não conta tentativas erradas por conta; a única proteção é o rate limit de 10 por minuto por IP, que é contornável pelo `X-Forwarded-For`. A correção é invalidar o código após poucas tentativas erradas (ex.: 5), guardando um contador junto com o hash, e aplicar também o `LoginAttemptGuard` ao reset. Atenuante: o fluxo ainda não está ligado à tela do front.
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs` (`ResetPassword`, `GenerateResetCode`: `RandomNumberGenerator.GetInt32(0, 1_000_000)`).

**[Difícil] Como o sistema lida com fuso horário? Onde isso pode quebrar?**
Resposta: As datas de medicação são guardadas como "horário de parede" de São Paulo, porque a prescrição é "08:00 local"; o "agora" vem de `DateTimeUtils.NowSaoPaulo()`, que funciona em Linux (IANA) e Windows, com *fallback* de -03:00; e as respostas saem com offset `-03:00` explícito. No container, o `Dockerfile` define `TZ=America/Sao_Paulo`, o que também faz o `DateTime.Now` usado em outros pontos (data de cadastro, último login, painel administrativo, assistente) devolver o horário de Brasília. O risco está fora desse ambiente (outro host, outro deploy, testes) e em três situações: o agendamento é enviado pelo front em UTC (`toISOString()`), o assistente recebe a data de referência em UTC e o modelo não suporta instituições em outros fusos. A correção de longo prazo é gravar em UTC, guardar o fuso da instituição e converter na borda.
Evidência no código: `SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`; `Dockerfile` (`ENV TZ=America/Sao_Paulo` e o comentário sobre `DateTime.Now`); `frontSistemaDeCadastro/src/views/Appointments/create.vue` (`new Date(...).toISOString()`).

**[Difícil] Há problemas de N+1 ou de excesso de idas ao banco?**
Resposta: Há alguns, todos aceitáveis no porte de uma ILPI, mas que eu sei apontar. O `CreatePatient` faz um `SaveChanges` (uma ida ao banco) por responsável, condição e medicamento; o `ValidateMedicineReferences` faz um `Any` por medicamento enviado; o `IsSessionValid` faz uma consulta por requisição autenticada; e o dashboard do front compõe dados chamando vários endpoints. As listagens principais, por outro lado, usam projeção e `JOIN` numa consulta só, e o painel agrega no banco. As correções seriam `AddRange` com um único `SaveChanges` (dentro da transação), validar as referências com um `Where(id in lista).Count()`, um cache curto de sessão e um endpoint próprio de dashboard.
Evidência no código: `SistemaDeCadastro.APP/APP/PatientApp.cs` (laços com `await ...Create(...)` e `ValidateMedicineReferences`); `SistemaDeCadastro.Infra/Repository/AdminOverviewRepository.cs` (agregações `CountAsync`/`SumAsync`).

**[Difícil] Qual a complexidade do cálculo dos lembretes e do relatório do dia?**
Resposta: As consultas ao banco são duas (prescrições vigentes e registros do dia), apoiadas nos índices de data. O processamento em memória, porém, é O(P × A): para cada uma das P prescrições, o código percorre a lista das A administrações do dia com `Any` (lembretes) ou `Where` (relatório); depois ordena em O(P log P). Numa ILPI com 250 prescrições e 250 registros, são cerca de 62 mil comparações, irrelevante; com milhares, valeria trocar por um `HashSet` ou `ToLookup` indexado pela chave (prescrição, acolhido), caindo para O(P + A).
Evidência no código: `SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs` (`administrationsToday.Any(...)` dentro do `Select` em `GetMedicineReminders`; `administrationsOnDay.Where(...)` em `GetDailyMedicationReport`). Proposta (não implementada):
```csharp
var registrados = administrationsToday
    .Select(a => (a.MedicinePatientClinicalConditionId, a.PatientId)).ToHashSet();
// ... if (registrados.Contains((item.MedicinePatientClinicalConditionId, item.PatientId))) return null;
```

**[Difícil] A paginação com OFFSET escala?**
Resposta: Para o porte atual, sim. O custo do `LIMIT 15 OFFSET n` cresce com `n`, porque o banco precisa percorrer as linhas puladas, e cada página faz duas consultas (o `COUNT(*)` e a página). Como a ordenação é pela PK (`ORDER BY id DESC`), o índice clusterizado ajuda. Para tabelas muito grandes, como o histórico de administrações após anos, eu usaria paginação por chave (*keyset*: `WHERE id < @ultimoId ORDER BY id DESC LIMIT 15`) e evitaria o `COUNT` exato em toda página.
Evidência no código: `SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs` (`GetMedicationAdministrationByFilter`); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`FilterPatient`).

**[Difícil] Como você escalaria o banco de dados?**
Resposta: A API é *stateless* e escala horizontalmente no Cloud Run; o gargalo é o MySQL único na Aiven. Primeiro, cuidaria das conexões: cada instância tem seu *pool*, então "instâncias × tamanho do pool" pode passar do limite de conexões do plano, e eu limitaria o máximo de instâncias e o `MaximumPoolSize`. Depois, índices guiados pelas consultas reais, cache curto para o `IsSessionValid` e réplicas de leitura para relatórios e painel. Só num volume muito maior eu partiria para separar instituições grandes em bancos próprios (*sharding* por tenant), o que o `id_instituicao` em todas as tabelas operacionais facilita.
Evidência no código: `SistemaDeCadastro/Program.cs` (`UseMySql` sem configuração de pool, ou seja, padrão do driver); `scripts/adiciona_indices_performance.sql`.

**[Difícil] Quais as limitações dos testes com EF Core InMemory? Dê exemplos concretos do projeto.**
Resposta: O InMemory não aplica chaves estrangeiras (excluir funcionário em uso não falharia), não tem transações (o `ExecuteInTransaction` simplesmente executa a ação, então o *rollback* nunca é testado), não aplica índices únicos (o problema do CPF vazio não aparece), não usa a *collation* do MySQL (o `GetByEmail` compara e-mail com igualdade exata: no MySQL a comparação ignora maiúsculas, no InMemory não) e não traduz LINQ para SQL, então uma consulta impossível de traduzir passaria no teste e quebraria em produção. Os testes provam a lógica de negócio e o isolamento; não provam o comportamento do MySQL. A evolução é rodar a mesma suíte contra MySQL em container com Testcontainers.
Evidência no código: `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`if (!_context.Database.IsRelational() ...) { await action(); return; }`); `SistemaDeCadastro.Infra/Repository/LoginAccountRepository.cs` (`x.Email == email`); `SistemadeCadastro.Test/*.cs` (`UseInMemoryDatabase`).

**[Difícil] Onde o projeto viola a Clean Architecture?**
Resposta: Em dois pontos estruturais. (1) A camada de Aplicação referencia o projeto de Infraestrutura, porque as interfaces dos repositórios estão em `Infra/Interface`; na Clean Architecture elas ficariam no núcleo e a Infra é que dependeria dele. (2) O Domínio contém o `DbContext`, as migrations e os pacotes do EF/Pomelo, ou seja, o núcleo conhece a persistência. Há ainda tipos de borda no Domínio (`ApiResponse`) e namespaces que não batem com os projetos (`ICurrentUserServiceContext` mora no Domain com namespace `APP`). A correção é mover as interfaces para o núcleo e o `DbContext` para a Infra; como a APP já depende só de interfaces, a mudança é localizada.
Evidência no código: `SistemaDeCadastro.APP/SistemaDeCadastro.APP.csproj` (`ProjectReference` para Infra); `SistemaDeCadastro.Domain/SistemaCadastroContext/`; `SistemaDeCadastro.Domain/Migrations/`; `SistemaDeCadastro.Domain/Interface/ICurrentUserServiceContext.cs`.

**[Difícil] Onde o código viola SOLID?**
Resposta: O exemplo mais claro é o `PatientApp`, com **dez dependências** no construtor (nove repositórios e o usuário logado), sinal de que acumula cadastro, edição com quatro grupos de itens e exclusão em cascata, ferindo a responsabilidade única. O `IPatientRepository` carrega o `ExecuteInTransaction`, que não tem nada de específico de acolhido e é usado por outras Apps (segregação de interfaces), e o `MaintenanceRepository` tem uma cópia privada do mesmo método (duplicação). A correção seria extrair um serviço de unidade de trabalho (`IUnitOfWork`) e dividir o `PatientApp` em casos de uso menores (cadastrar, editar, excluir).
Evidência no código: `SistemaDeCadastro.APP/APP/PatientApp.cs` (construtor); `SistemaDeCadastro.Infra/Interface/IPatientRepository.cs`; `SistemaDeCadastro.Infra/Repository/MaintenanceRepository.cs` (`private async Task ExecuteInTransaction`).

**[Difícil] Os códigos de status HTTP são consistentes?**
Resposta: Não totalmente, e eu sei descrever o padrão. Das ações dos controllers, praticamente todas retornam `Ok(...)`: são 136 `return Ok(`, 2 `Forbid()` (acesso a instituição alheia) e 1 `NotFound()` no `BloodTypeController`, que na prática não ocorre. Erro de negócio volta como 200 com `success: false`; 400, 401, 403 e 429 vêm do pipeline. Há ainda inconsistências menores: o login devolve a mensagem de erro em `Message`, e não em `ErrorMessage`, e a exclusão de administração aceita `GET`. A evolução seria mapear `IsBusinessExcpetion` e "não encontrado" para 400/404/409, mantendo o envelope.
Evidência no código: `SistemaDeCadastro/Controller/V1/` (contagem de `return Ok(`); `SistemaDeCadastro.APP/APP/AuthApp.cs` (`response.Message = InvalidCredentials`); `SistemaDeCadastro/Controller/V1/MedicationAdministrationController.cs`.

**[Difícil] As migrations estão atualizadas? Dá para recriar o banco a partir do repositório?**
Resposta: Não. Há uma única migration, de julho de 2026, que cria 19 tabelas (incluindo `doencas`, `acolhido_doenca` e `atendimentos`, que depois saíram), enquanto o modelo atual tem tabelas que ela não cria (`instituicoes`, `planos`, `assinaturas`, `pagamentos_assinatura`, `administracoes_medicamento`) e colunas novas como `id_instituicao`. A evolução foi feita por SQL manual no Aiven, e só parte dos scripts está versionada. O impacto é que um banco novo não pode ser recriado só com o repositório e o esquema real pode divergir do modelo. A correção é gerar uma migration de linha de base a partir do banco atual e, daí em diante, gerar uma migration por mudança, revisando o SQL com `dotnet ef migrations script`.
Evidência no código: `SistemaDeCadastro.Domain/Migrations/20260706224309_InitialCreateMySqlComBloodType.cs`; `scripts/` (4 arquivos); cabeçalho de `scripts/adiciona_token_reset_senha.sql`.

**[Difícil] O sistema está em conformidade com a LGPD?**
Resposta: Parcialmente, no aspecto técnico. Dados de saúde são dados pessoais sensíveis (art. 5º, II, e art. 11). O sistema já aplica salvaguardas do art. 46: controle de acesso individual, senha com BCrypt, isolamento por instituição, revogação de sessão ao desativar a conta, auditoria de alterações sem gravar senhas, HTTPS, HSTS e TLS até o banco, e erros sem detalhes internos. Faltam: registro de **leitura** de dados de saúde, permissões por necessidade de saber (qualquer colaborador vê todos os acolhidos da ILPI), exportação e anonimização para direitos do titular, política de retenção, documentos (termos, contrato controlador/operador) e o fato de os logs guardarem valores antigos e novos, inclusive observações clínicas, legíveis por qualquer usuário da instituição. A conformidade completa depende também de processos, que ficam como trabalho futuro.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs` (`DescribeChanges`, `IsSensitive`); `SistemaDeCadastro/Controller/V1/AccessLogController.cs` (`GetAccessLogsByFilter` para usuário autenticado).

**[Difícil] O que acontece com o histórico quando uma prescrição é removida?**
Resposta: As administrações daquela prescrição são **apagadas** junto, porque a FK é `Restrict` e o projeto usa exclusão física. Isso vale na exclusão da prescrição (em transação), na remoção pela edição do acolhido e na exclusão da condição clínica do acolhido (esta última sem transação). Em saúde, perder o registro de quem deu qual dose é grave. A correção é não apagar: "encerrar" a prescrição preenchendo `EndDate`, que os lembretes e o relatório já respeitam, e manter as administrações como histórico imutável.
Evidência no código: `SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs` (`Delete` com `DeleteRange(administrations)` dentro de `ExecuteInTransaction`); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`RemovePatientItems`).

**[Difícil] Como você saberia que a API caiu ou está lenta em produção?**
Resposta: Hoje, só pelos logs no console (lidos pelo Cloud Logging) e pela reclamação do usuário. Não há *health check* (`MapHealthChecks` não existe), métricas, alertas nem CI. Os erros inesperados saem pelo `ILogger` com o código de rastreio do `ApiErrors`, o que já permite correlacionar a mensagem do usuário com o log. Eu acrescentaria um endpoint `/health` que testa a conexão com o banco, alertas de taxa de 5xx e de latência no Cloud Monitoring e um pipeline que rode `dotnet test` a cada *push*.
Evidência no código: `SistemaDeCadastro/Program.cs` (`ApiErrors.Logger = ...CreateLogger("SistemaDeCadastro.Erros")`; ausência de `AddHealthChecks`/`MapHealthChecks`).

---

## 9.5 Perguntas críticas: "por que X e não Y?"

**[Crítica] Por que .NET e não Node.js, Java (Spring) ou Python (Django/FastAPI)?**
Resposta: **Escolhido:** ASP.NET Core 8 com C#. **Alternativas:** Node com Express/NestJS, Java com Spring Boot, Python com Django ou FastAPI. **Motivos reais:** tipagem estática (erros de contrato aparecem na compilação), e tudo de que o sistema precisa vem pronto na plataforma: injeção de dependência, autenticação JWT, *rate limiter*, policies de autorização, EF Core com *query filters* (a base do multi-tenant) e Swagger. Somou-se a familiaridade com C#. Spring Boot oferece um conjunto equivalente; Node e Python teriam deploy igualmente simples, mas exigiriam escolher e integrar mais bibliotecas. **Quando a alternativa seria melhor:** Node, para uma equipe só de JavaScript que queira compartilhar tipos com o front; Python, se o produto tivesse ciência de dados ou IA no centro.
Evidência no código: `SistemaDeCadastro/SistemaDeCadastro.csproj` (net8.0, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Swashbuckle.AspNetCore`); `SistemaDeCadastro/Program.cs` (`AddRateLimiter`, `AddAuthorization`).

**[Crítica] Por que Vue e não React ou Angular?**
Resposta: **Escolhido:** Vue 3.5 com Composition API e `<script setup>`. **Alternativas:** React (biblioteca de visualização, com o ecossistema escolhido à parte) e Angular (framework completo, TypeScript obrigatório, mais cerimônia). **Motivos:** templates próximos do HTML, reatividade nativa (`ref`, `computed`) sem biblioteca de estado extra, curva de aprendizado menor para um projeto individual com prazo de TCC, e a existência do Vuetify e de um template de dashboard pronto. Não é que React seja pior; a escolha foi de produtividade. **Quando a alternativa seria melhor:** React, se a equipe já o dominasse ou se houvesse um app móvel com React Native; Angular, numa equipe grande que se beneficie das convenções rígidas.
Evidência no código: `frontSistemaDeCadastro/package.json` (`"vue": "3.5.13"`, nome do pacote `"prime-dash"`, herdado do template); `frontSistemaDeCadastro/src/views/Departments/index.vue` (`ref`, `computed`, `onMounted`).

**[Crítica] Por que Vuetify e não Tailwind ou Bootstrap?**
Resposta: **Escolhido:** Vuetify 3.7 (componentes Material Design para Vue). **Alternativas:** Tailwind (classes utilitárias, sem componentes prontos) e Bootstrap (CSS e componentes genéricos, não integrados à reatividade do Vue). **Motivos:** o sistema é feito de tabelas, formulários, diálogos e etapas, e o Vuetify entrega `VDataTable`, `VForm` com `:rules`, `VDialog`, `VStepper` e `VPagination` prontos, responsivos e com tema claro/escuro. Com Tailwind eu teria de construir esses componentes; com Bootstrap, integrá-los ao Vue. **Custo:** visual "padrão Material" e um *bundle* maior. **Quando a alternativa seria melhor:** Tailwind, para um design próprio e muito customizado; Bootstrap, numa equipe que já o use em outros sistemas.
Evidência no código: `frontSistemaDeCadastro/package.json` (`"vuetify": "3.7.7"`); `frontSistemaDeCadastro/src/views/Patients/Create.vue` (`VStepper` com 4 etapas); `frontSistemaDeCadastro/src/views/Employees/index.vue` (`VPagination`).

**[Crítica] Por que MySQL e não PostgreSQL ou um banco NoSQL como MongoDB?**
Resposta: **Escolhido:** MySQL 8.4, relacional, gerenciado na Aiven. **Contra NoSQL:** o domínio é uma cadeia de relacionamentos (acolhido → condição → prescrição → administração), a integridade é crítica (uma dose não pode apontar para prescrição inexistente) e os relatórios são agregações; tudo isso é o ponto forte do relacional, com FKs, transações ACID e SQL. Num documento do MongoDB eu teria de garantir essas referências no código. **Contra PostgreSQL:** tecnicamente funcionaria igual ou melhor; ele teria até uma vantagem relevante para o SaaS, o *Row-Level Security*, que imporia o isolamento por instituição no próprio banco. A escolha do MySQL foi por familiaridade, oferta gerenciada acessível e o provedor Pomelo maduro. **Quando a alternativa seria melhor:** PostgreSQL, se eu quisesse isolamento de tenant garantido pelo banco; NoSQL, para dados sem esquema fixo ou volume massivo de eventos.
Evidência no código: `SistemaDeCadastro/Program.cs` (`ServerVersion.Parse("8.4.8-mysql")`); `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (FKs `Restrict`); `.env.example` (`*.aivencloud.com`, `SslMode=Required`).

**[Crítica] Por que Entity Framework Core e não Dapper ou ADO.NET puro?**
Resposta: **Escolhido:** EF Core 8 com LINQ. **Alternativas:** Dapper (micro-ORM: você escreve o SQL e ele só mapeia o resultado) e ADO.NET (SQL e leitura manual). **Motivo decisivo neste projeto:** dois pilares do sistema dependem do EF: o isolamento multi-instituição (`HasQueryFilter`) e a auditoria automática (`SaveChangesAsync` sobrescrito). Com Dapper, cada SQL precisaria lembrar do `WHERE id_instituicao` e cada escrita precisaria gravar o log à mão; o risco de esquecer um seria alto. O EF também gera SQL parametrizado (proteção contra SQL injection) e permite trocar de SGBD trocando o provedor. **Custo:** menos controle do SQL e sobrecarga em consultas complexas. **Quando a alternativa seria melhor:** Dapper para relatórios pesados de leitura, onde eu poderia usá-lo pontualmente ao lado do EF.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`HasQueryFilter`); `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.Audit.cs`; `SistemaDeCadastro.Infra/Repository/MaintenanceRepository.cs` (único SQL cru, com nome de tabela de lista fixa).

**[Crítica] Por que usar Repository em vez de injetar o DbContext direto nas Apps?**
Resposta: **Escolhido:** repositórios sobre o EF, com as Apps dependendo de interfaces. **Alternativa:** injetar o `DbContext` direto, já que `DbSet` é um repositório e o `DbContext` é uma unidade de trabalho. **Motivos:** concentrar consultas complexas (paginação, projeções, exclusões em cascata manual) num lugar, reaproveitar o CRUD genérico e deixar a App falando "o que" quer (`IsInUse`, `GetMedicineByFilter`). **Custo admitido:** uma camada a mais e a perda da unidade de trabalho automática (cada método salva na hora), recuperada com `ExecuteInTransaction`. O próprio projeto mostra a alternativa: o `InternalAssistantApp` recebe o `SistemaDeCadastroContext` direto e continua isolado por instituição, porque o filtro mora no contexto, não no repositório; existe até um `IInternalAssistantRepository` registrado e não usado. **Quando a alternativa seria melhor:** em sistemas pequenos ou em CQRS, onde consultas usam o contexto direto e só os comandos passam por agregados.
Evidência no código: `SistemaDeCadastro.APP/APP/InternalAssistantApp.cs` (construtor recebe `SistemaDeCadastroContext`); `SistemaDeCadastro/Program.cs` (`AddScoped<IInternalAssistantRepository, InternalAssistantRepository>()`); `SistemaDeCadastro.Infra/Repository/MedicineRepository.cs`.

**[Crítica] Por que um repositório genérico (`BaseRepository<T>`) e não só repositórios específicos?**
Resposta: **Escolhido:** um genérico com o CRUD e repositórios específicos que herdam dele. **Alternativa:** só repositórios específicos, cada um com os métodos que a entidade realmente precisa. **Motivo:** evitar escrever o mesmo CRUD para cerca de vinte entidades (DRY) e manter o comportamento uniforme. **Custo:** o genérico expõe `FindBy(Expression)`, que deixa a App montar filtros LINQ e "vaza" um pouco do jeito de consultar; e alguns métodos específicos só repassam para a base (`CreateMedicine` chama `Create`). Há também um registro genérico `IBaseRepository<>` no DI que ninguém usa e que provavelmente falharia se injetado, porque o construtor pede `DbContext` e só o tipo concreto está registrado. **Quando a alternativa seria melhor:** em domínios ricos, onde cada agregado deve expor só operações de negócio e esconder o CRUD genérico.
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (construtor `BaseRepository(DbContext context)`); `SistemaDeCadastro/Program.cs` (`AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))`).

**[Crítica] Por que JWT e não sessão no servidor com cookie?**
Resposta: **Escolhido:** JWT no cabeçalho `Authorization: Bearer`. **Alternativa:** sessão guardada no servidor, identificada por um cookie. **Motivos reais:** a API roda no Cloud Run com várias instâncias possíveis, e sessão em memória exigiria um armazenamento compartilhado (Redis); além disso, front e API estão em domínios diferentes (`vercel.app` e `run.app`), e cookies entre sites diferentes são cada vez mais bloqueados pelos navegadores. **Honestidade:** como o `IsSessionValid` já consulta a conta no banco a cada requisição, o sistema na prática é um híbrido, e o ganho de "não ir ao banco" do JWT não existe aqui; o ganho que sobra é não precisar de armazenamento de sessão e funcionar entre domínios. **Quando a alternativa seria melhor:** com front e API no mesmo domínio, uma sessão por cookie `HttpOnly` seria mais simples de revogar e mais protegida contra XSS.
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs` (`GenerateJwtToken`, `IsSessionValid`); `frontSistemaDeCadastro/src/api/urls.js` (API em `*.run.app`); `SistemaDeCadastro/appsettings.json` (origem `*.vercel.app`).

**[Crítica] Por que `sessionStorage` e não `localStorage` ou cookie `HttpOnly`?**
Resposta: **Escolhido:** `sessionStorage`, chave `tltkn`. **Contra `localStorage`:** ele persiste depois que a aba fecha; numa ILPI, o computador do posto é compartilhado, e fechar a aba encerrar a sessão é um ganho real. **Contra cookie `HttpOnly`:** seria mais seguro contra XSS, porque o JavaScript não lê o cookie, mas exigiria proteção anti-CSRF, mudanças no backend para emitir e ler cookies, e enfrentaria o problema de cookie entre domínios diferentes. **Vantagem colateral:** como o token vai no cabeçalho, o navegador não o envia sozinho a outros sites, o que elimina o CSRF. A mitigação para XSS é a CSP e o escape do Vue. **Quando a alternativa seria melhor:** com API e front no mesmo domínio, o cookie `HttpOnly; Secure; SameSite=Strict` seria a escolha.
Evidência no código: `frontSistemaDeCadastro/src/auth.js` (`sessionStorage.setItem(keySession, ...)`); `frontSistemaDeCadastro/vercel.json` (CSP).

**[Crítica] Por que BCrypt e não PBKDF2, Argon2 ou ASP.NET Identity?**
Resposta: **Escolhido:** BCrypt (BCrypt.Net-Next 4.2.0, custo padrão da biblioteca, 11). **Alternativas:** PBKDF2 (usado pelo ASP.NET Identity), Argon2id (recomendação atual principal da OWASP, resistente a ataques com GPU por consumir memória) e o ASP.NET Identity completo (usuários, senhas, bloqueio, tokens prontos). **Motivos:** BCrypt é simples de usar, embute salt e custo no hash e continua aceito pela OWASP. O Identity foi usado numa versão antiga (as migrations de 2024 criavam `AspNetUsers`), mas o modelo atual de conta é próprio, com instituição e chave alternativa, e o projeto ainda carrega o pacote do Identity no Domain sem usá-lo. **Limitação do BCrypt:** considera só os primeiros 72 bytes da senha. **Quando a alternativa seria melhor:** Argon2id num sistema novo com exigência alta; Identity, se eu quisesse 2FA, confirmação de e-mail e bloqueio persistente prontos.
Evidência no código: `SistemaDeCadastro.APP/SistemaDeCadastro.APP.csproj` (`BCrypt.Net-Next 4.2.0`); `SistemaDeCadastro.Domain/SistemaDeCadastro.Domain.csproj` (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`, não usado); `SistemaDeCadastro.APP/APP/AuthApp.cs`.

**[Crítica] Por que banco compartilhado com coluna de instituição, e não um banco ou um *schema* por instituição?**
Resposta: **Escolhido:** um banco, as mesmas tabelas, coluna `id_instituicao` e filtro global. **Alternativas:** banco por instituição (isolamento físico) e *schema* por instituição (no MySQL, *schema* e *database* são a mesma coisa, então seria praticamente a primeira). **Motivos:** custo de um banco só, nova instituição é uma linha na tabela, uma alteração de esquema vale para todos e o painel global é uma consulta só. **Custo:** o isolamento é lógico (depende do código), o backup ou restauração de um único cliente é difícil e uma instituição grande pode pesar para todas. **Quando a alternativa seria melhor:** clientes grandes, exigência contratual ou legal de separação física, ou necessidade de restaurar um cliente isoladamente; o EF suportaria isso resolvendo a *connection string* por tenant.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`HasQueryFilter`); `SistemaDeCadastro.Infra/Repository/AdminOverviewRepository.cs` (KPIs globais com uma consulta).

**[Crítica] Por que filtro global do EF e não `WHERE` manual em cada consulta?**
Resposta: **Escolhido:** `HasQueryFilter` no `DbContext`. **Alternativa:** cada repositório escrever `Where(x => x.InstitutionId == ...)`. **Motivo:** o erro mais comum em SaaS é esquecer o filtro numa consulta nova; com o filtro global, esquecer é impossível para consultas LINQ, e o isolamento vale até para quem não usa repositório, como o `InternalAssistantApp`. Some-se o *fail-closed* (`-1`). **Custo:** o filtro é "invisível" ao ler a consulta, gera `JOIN`s nas entidades filhas, e operações que não passam pelo LINQ (SQL cru) ou que usam `IgnoreQueryFilters` precisam de cuidado redobrado. **Quando a alternativa seria melhor:** praticamente nunca como substituto; um `WHERE` explícito só como reforço em consultas críticas.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (`CurrentInstitutionId`, `NoInstitution = -1`); `SistemaDeCadastro.APP/APP/InternalAssistantApp.cs`.

**[Crítica] Por que HTTP 200 com `ApiResponse` e não códigos semânticos ou `ProblemDetails`?**
Resposta: **Escolhido:** envelope único `ApiResponse` com `Success`, e o controller sempre `Ok(ret)`. **Alternativas:** 400/404/409 para erros de negócio e o padrão `ProblemDetails` (RFC 7807), que o ASP.NET já gera nativamente. **Motivo:** o front trata toda resposta do mesmo jeito, olhando `success` e mostrando `errorMessage`. **Custo:** ferramentas, logs e monitoramento enxergam um erro de negócio como sucesso, e a API foge da semântica REST. Um detalhe interessante: o front já entende o formato `ProblemDetails`, porque o `apiMessage` lê `body.title` e `body.errors`, que é o que o `[ApiController]` devolve num 400 de validação; migrar seria natural. **Quando a alternativa seria melhor:** em API pública ou consumida por terceiros, o status semântico é o esperado.
Evidência no código: `SistemaDeCadastro.Domain/Models/Stage/ApiResponse.cs`; `frontSistemaDeCadastro/src/utils/apiResponse.js` (`body?.errorMessage ?? body?.message ?? body?.title ?? validationMessages[0]`).

**[Crítica] Por que REST e não GraphQL ou gRPC?**
Resposta: **Escolhido:** API REST com JSON. **Alternativas:** GraphQL (o cliente pede exatamente os campos que quer, num único endpoint) e gRPC (contratos binários com Protocol Buffers, muito eficiente entre serviços). **Motivos:** REST é suportado nativamente pelo navegador e pelo axios, tem ferramentas simples (Swagger, Postman), cache HTTP e é o que a equipe domina. gRPC não roda direto no navegador (exige gRPC-Web e um proxy). GraphQL ajudaria o dashboard, que hoje compõe dados chamando vários endpoints, mas traria complexidade de autorização por campo e de controle de custo das consultas. **Quando a alternativa seria melhor:** GraphQL, com muitas telas montando dados de várias entidades; gRPC, na comunicação entre microsserviços.
Evidência no código: `SistemaDeCadastro/Controller/V1/` (24 controllers REST); `frontSistemaDeCadastro/src/views/dashboard/index.vue` (combina vários endpoints).

**[Crítica] Por que um monólito e não microsserviços?**
Resposta: **Escolhido:** um único serviço de API, organizado em camadas (projetos API, APP, Infra e Domain), num único container e num único banco. **Alternativa:** microsserviços (ex.: um serviço de medicação, outro de contas, outro de faturamento), cada um com seu banco e deploy. **Motivos:** uma pessoa desenvolvendo, um domínio coeso e transações que atravessam módulos (excluir um acolhido remove prescrições, administrações, agendamentos e pagamentos numa transação só); com microsserviços isso viraria uma transação distribuída (*sagas*). **Honestidade:** é um monólito organizado **por camada**, não exatamente um "monólito modular" por domínio. **Quando a alternativa seria melhor:** equipes independentes por módulo, partes com cargas muito diferentes ou necessidade de deploy separado; o primeiro passo seria modularizar por domínio dentro do monólito.
Evidência no código: `SistemaDeCadastro.sln`; `Dockerfile` (um `ENTRYPOINT`); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`DeletePatientWithDependencies` numa transação).

**[Crítica] Por que Cloud Run e não uma VM, Azure App Service ou Kubernetes?**
Resposta: **Escolhido:** Google Cloud Run, região `southamerica-east1`. **Alternativas:** VM (controle total, mas sistema operacional, atualizações e HTTPS por minha conta), Azure App Service (PaaS natural para .NET) e Kubernetes (orquestração completa, alta complexidade). **Motivos:** basta entregar um container que escute HTTP; o Cloud Run fornece HTTPS, balanceamento, escala automática e pode chegar a zero instâncias, cobrando pelo uso, o que é adequado ao porte. **Custos:** *cold start* da API .NET quando escala do zero e o estado em memória (bloqueio de login, rate limit) não ser compartilhado entre instâncias. **Quando a alternativa seria melhor:** Kubernetes com muitos serviços e equipe de operação; App Service se o resto da infraestrutura estivesse na Azure; VM para cargas constantes e previsíveis.
Evidência no código: `Dockerfile` (comentário "Porta padrão esperada pelo Google Cloud Run", `ASPNETCORE_URLS=http://+:8080`); `frontSistemaDeCadastro/src/api/urls.js` (`...southamerica-east1.run.app`).

**[Crítica] Por que publicar o front na Vercel e não servi-lo pela própria API?**
Resposta: **Escolhido:** front estático na Vercel (CDN), API no Cloud Run. **Alternativa:** a API .NET servir os arquivos do `dist` (`UseStaticFiles` com *fallback* para `index.html`), tudo no mesmo domínio. **Motivos:** deploys independentes (mudar uma tela não reinicia a API), CDN global, HTTPS automático e cabeçalhos de segurança configurados num arquivo só. **Custo:** dois domínios, o que exige CORS e dificulta usar cookie `HttpOnly`. **Quando a alternativa seria melhor:** servir pelo mesmo domínio eliminaria o CORS e permitiria sessão por cookie `SameSite=Strict`; um meio-termo seria um domínio próprio com o front em `app.` e a API em `api.` do mesmo site.
Evidência no código: `frontSistemaDeCadastro/vercel.json` (`rewrites`, `headers`); `SistemaDeCadastro/Program.cs` (policy CORS `"Frontend"`).

**[Crítica] Por que scripts SQL manuais e não migrations do EF?**
Resposta: **Escolhido, na prática:** uma migration inicial e, depois, scripts SQL revisados, com cabeçalho "por que / o que faz / antes de rodar", prévia com `SELECT` e transação. **Alternativa:** gerar uma migration a cada mudança do modelo. **Motivos reais:** o banco de produção já tinha dados, e eu queria controlar cada alteração com backup e prévia (ex.: limpeza de duplicados, correção de `id_usuario`), coisas que uma migration gerada não faz sozinha. **Custo:** o esquema não é reproduzível a partir do repositório e a migration ficou desatualizada. **A resposta madura:** os dois não são excludentes; o certo seria uma migration por mudança de esquema, revisando o SQL gerado com `dotnet ef migrations script`, e scripts só para correções de dados.
Evidência no código: `scripts/limpeza_duplicados.sql`; `scripts/corrige_id_usuario_contas.sql`; `scripts/adiciona_token_reset_senha.sql` ("NAO rodar dotnet ef database update").

**[Crítica] Por que status como texto e não `enum` ou tabela de domínio?**
Resposta: **Escolhido:** `varchar` em `administracoes_medicamento.status`, `assinaturas.status`, `pagamentos.status` e outros. **Alternativas:** `enum` no C# com restrição `CHECK` no banco, ou uma tabela de status com FK. **Motivos:** legível direto no banco e flexível. **Custo:** o banco aceita grafias diferentes; isso causou um defeito real (a busca de assinatura ativa procurava "Active" e o cadastro gravava "Ativo"). A compensação foi centralizar a interpretação numa classe única (`MedicationStatus`, com listas de variações em português e inglês) e normalizar os status de assinatura no painel. **Quando a alternativa seria melhor:** sempre que o conjunto de estados é fechado, como aqui; eu migraria para `enum` no C# convertido para texto pelo EF, mais `CHECK` no banco.
Evidência no código: `SistemaDeCadastro.Domain/Utils/MedicationStatus.cs` (`Administered`, `NotAdministered`, `WasGiven`); `SistemaDeCadastro.Infra/Repository/SubscriptionRepository.cs` (aceita `active/ativo/ativa`).

**[Crítica] Por que exclusão física (*hard delete*) e não exclusão lógica (*soft delete*)?**
Resposta: **Escolhido:** exclusão física em todo o sistema, com o rastro guardado no `log_acesso`. **Alternativa:** coluna `excluido_em` e um filtro global que esconda os excluídos (o mesmo `HasQueryFilter` usado para instituição). **Motivos:** simplicidade, e a LGPD também prevê eliminação de dados. **Custo:** perda de histórico clínico; o caso mais grave é que remover uma prescrição apaga as administrações dela. **Ponto de equilíbrio:** para dados clínicos, eu usaria exclusão lógica ou "encerramento" (prescrição com `EndDate`), mantendo o histórico, e exclusão física (ou anonimização) só por política de retenção ou pedido do titular.
Evidência no código: `SistemaDeCadastro.Infra/Repository/BaseRepository.cs` (`Delete`: `Remove` + `SaveChangesAsync`); `SistemaDeCadastro.APP/APP/MedicinePatientClinicalConditionApp.cs` (`Delete` apaga administrações).

**[Crítica] Por que `Restrict` e não `Cascade` nas chaves estrangeiras?**
Resposta: **Escolhido:** todas as FKs com `DeleteBehavior.Restrict`. **Alternativa:** `Cascade`, em que excluir o pai apaga os filhos automaticamente. **Motivos:** em dados de saúde, um `Cascade` apagaria silenciosamente prescrições e histórico de doses ao excluir um medicamento por engano; com `Restrict`, toda exclusão é consciente, a App mostra mensagem clara quando não pode apagar e, quando apaga (acolhido), remove os dependentes explicitamente numa transação e com auditoria. Também evita caminhos múltiplos de cascata, já que `administracoes_medicamento` é filha de `acolhidos` e da prescrição. **Custo:** mais código de exclusão manual. **Quando a alternativa seria melhor:** em filhos sem valor próprio, como itens de um rascunho.
Evidência no código: `SistemaDeCadastro.Domain/SistemaCadastroContext/SistemaCadastroContext.cs` (comentário: "Todas as FKs usam DeleteBehavior.Restrict"); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (`DeletePatientWithDependencies`).

**[Crítica] Por que "imprimir / salvar PDF" no navegador e não uma biblioteca de PDF no servidor?**
Resposta: **Escolhido:** páginas de impressão com layout `blank`, `window.print()` e CSS `@media print`/`@page`. **Alternativas:** bibliotecas no servidor (QuestPDF, iText) ou no front (jsPDF). **Motivos:** nenhuma dependência extra, nenhum custo de CPU no Cloud Run, o PDF sai igual à tela e não há preocupação com licença (o iText, por exemplo, tem licença AGPL ou comercial). **Custo:** depende de o usuário confirmar a janela de impressão, a formatação pode variar entre navegadores e não dá para gerar relatórios automaticamente (por exemplo, enviar o relatório do dia por e-mail toda noite). **Quando a alternativa seria melhor:** relatórios agendados, documentos com valor legal padronizado ou arquivamento automático.
Evidência no código: `frontSistemaDeCadastro/src/views/MedicationAdministrations/daily-report-print.vue` (`window.print()`, `@page { size: A4 landscape; }`); `frontSistemaDeCadastro/src/views/AdminOverview/print.vue`.

**[Crítica] Por que um assistente baseado em regras e não um modelo de linguagem (LLM)?**
Resposta: **Escolhido:** assistente que normaliza a pergunta (minúsculas, sem acento), identifica palavras-chave e executa consultas LINQ fixas. **Alternativa:** enviar a pergunta e os dados a um LLM (OpenAI, Gemini, Claude). **Motivos:** LGPD (dados de saúde de idosos não saem do servidor para terceiros), custo zero por pergunta, respostas determinísticas e auditáveis, e o isolamento por instituição garantido pelo filtro do contexto. **Custo:** só entende as perguntas previstas, e há um defeito real: `dto.PatientId != 0` é verdadeiro quando o id vem nulo, então o ramo do acolhido captura perguntas como "resumo do dia". **Quando a alternativa seria melhor:** para perguntas abertas; mesmo assim, eu usaria o LLM só para interpretar a intenção, chamando as mesmas consultas filtradas, e com contrato de tratamento de dados com o provedor.
Evidência no código: `SistemaDeCadastro.APP/APP/InternalAssistantApp.cs` (`Ask`, `else if (dto.PatientId != 0)`); `SistemaDeCadastro/Controller/V1/InternalAssistantController.cs` (comentário "baseado em regras, sem IA externa").

**[Crítica] Por que xUnit com EF InMemory e não SQLite, Testcontainers ou mocks?**
Resposta: **Escolhido:** xUnit com `UseInMemoryDatabase`, repositórios e Apps reais e um `FakeUser`. **Alternativas:** SQLite em memória (é relacional: aplica FKs e transações, mas tem outro dialeto), Testcontainers com MySQL real (o mais fiel, porém mais lento e exige Docker) e mocks (Moq), que testam se a App chamou o repositório, mas não testam as consultas. **Motivos:** velocidade (226 casos em cerca de 7 segundos), isolamento por banco com nome único, nenhuma dependência externa, e o `DbContext` real, com filtros e auditoria, é exercitado. **Custo:** não pega erros do MySQL (FKs, índices únicos, *collation*, tradução de LINQ, transação). **Quando a alternativa seria melhor:** Testcontainers para uma suíte de integração rodando no CI, complementando a atual; mocks quase não agregariam aqui, porque o risco do sistema está nas consultas.
Evidência no código: `SistemadeCadastro.Test/SistemadeCadastro.Test.csproj` (`Microsoft.EntityFrameworkCore.InMemory`); `SistemadeCadastro.Test/CrudSaasModulesTests.cs` (`CreateContext`, `FakeUser`).

**[Crítica] O AutoMapper está registrado. Por que o mapeamento é manual?**
Resposta: **Escolhido, na prática:** mapeamento manual, campo a campo (`new Medicine { Name = entity.Name, ... }`, `select new PatientListDTO { ... }`). **Alternativa:** AutoMapper com *profiles*. **Motivos:** o mapeamento manual é explícito, fácil de depurar e de revisar em segurança (fica claro que `InstitutionId` vem do token e não do DTO), e as projeções `select new DTO` são traduzidas pelo EF para SQL com só as colunas necessárias. **Honestidade:** o `AddAutoMapper` ficou de uma versão anterior; não há nenhum `Profile` nem uso de `IMapper`, então o registro e o pacote poderiam ser removidos. **Quando a alternativa seria melhor:** com dezenas de DTOs quase idênticos às entidades; mesmo assim, com `ProjectTo` para manter a projeção no banco.
Evidência no código: `SistemaDeCadastro/Program.cs` (`builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())`); ausência de `IMapper` e `: Profile` no código; `SistemaDeCadastro.APP/APP/MedicineApp.cs`.

**[Crítica] Por que DTOs e não expor as entidades direto?**
Resposta: **Escolhido:** DTOs separados por intenção (`Create*`, `Update*`, `*ListDTO`, `Details*`). **Alternativa:** receber e devolver as entidades do EF. **Motivos:** segurança (o hash da senha nunca sai; o cliente não consegue enviar `InstitutionId`, evitando *mass assignment*), contrato estável entre front e banco, ausência de referências circulares na serialização e projeção só das colunas necessárias. **Honestidade:** alguns endpoints simples ainda devolvem entidades, como `GetAllMedicines` e `GetMedicineById` (que retornam `List<Medicine>`), e em agendamento e pagamento o DTO aceita `UserId` do cliente, o que mostra que DTO sozinho não basta: é preciso decidir quais campos o servidor preenche. **Quando a alternativa seria melhor:** em protótipos internos sem dados sensíveis.
Evidência no código: `SistemaDeCadastro.Domain/DataTransferObject/`; `SistemaDeCadastro/Controller/V1/MedicineController.cs`; `SistemaDeCadastro.APP/APP/AppointmentApp.cs` (`UserId = entity.UserId`).

**[Crítica] Por que os lembretes usam *polling* de 60 segundos e não WebSocket/notificação *push*?**
Resposta: **Escolhido:** a tela de lembretes busca a lista na API a cada 60 segundos e atualiza a contagem na tela a cada 5 segundos, sem nova requisição. **Alternativas:** WebSocket (SignalR, no .NET) para o servidor avisar quando algo muda, ou notificações *push*/SMS. **Motivos:** simplicidade, funciona com a API *stateless* no Cloud Run, e um minuto de atraso é aceitável para lembretes de medicação. **Custo:** uma requisição por minuto por tela aberta, mesmo sem mudança, e nenhum aviso fora da tela; o código registra o *job* de notificação como trabalho futuro. **Quando a alternativa seria melhor:** com muitos postos abertos ou necessidade de alerta ativo (celular da cuidadora), um *job* agendado com *push* ou SignalR seria o caminho.
Evidência no código: `frontSistemaDeCadastro/src/views/PatientReminders/index.vue` (`window.setInterval(getPatientReminders, 60_000)` e `window.setInterval(..., 5_000)`).

---

## 9.6 Perguntas "pegadinha" e como lidar com calma

> **Postura:** pegadinha não é ataque, é convite para mostrar maturidade. Respire, concorde com a parte verdadeira da provocação, mostre a evidência e termine com a melhoria. Nunca responda só "sim" ou só "não".

**[Pegadinha] "Isso é Clean Architecture de verdade?"**
Resposta: "Não na forma pura, e eu chamo de arquitetura em camadas inspirada na Clean Architecture. Segui a separação em projetos, a dependência num único sentido, sem ciclos, e a programação para interfaces. Mas a Regra da Dependência não é seguida à risca: as interfaces dos repositórios estão na Infra, então a Aplicação depende da Infra, e o `DbContext` está no Domínio. Para corrigir, eu moveria as interfaces para o núcleo e o contexto para a Infra; como as Apps já dependem só de interfaces, o resto quase não muda."
Evidência no código: `SistemaDeCadastro.APP/SistemaDeCadastro.APP.csproj` (`ProjectReference` para Infra); `SistemaDeCadastro.Infra/Interface/`; `SistemaDeCadastro.Domain/SistemaCadastroContext/`.

**[Pegadinha] "Seu sistema é REST?"**
Resposta: "É uma API HTTP no estilo REST, mas não REST pura. Ela usa os verbos corretamente, troca JSON e é *stateless*, com o JWT em cada requisição. Por outro lado, as rotas têm nomes de ação, como `/Department/CreateDepartment` em vez de `POST /departments`, os filtros vão por `POST`, os erros de negócio voltam com 200 e não há hipermídia. Foi uma escolha de clareza; a evolução seria rotas por recurso e status semânticos."
Evidência no código: `SistemaDeCadastro/Controller/V1/DepartmentController.cs`; `SistemaDeCadastro/Controller/V1/MedicineController.cs` (`[HttpPost("GetMedicineByFilter")]`).

**[Pegadinha] "E se duas pessoas registrarem a mesma dose ao mesmo tempo?"**
Resposta: "Em uso normal, a segunda recebe 'Já existe esse medicamento cadastrado nesse horário.' e o lembrete some da tela da primeira. Mas, sendo honesta, a checagem é 'consulta e depois insere', sem índice único, então dois cliques praticamente simultâneos podem passar os dois. A correção é deixar o banco garantir: um índice único em prescrição, acolhido e horário previsto truncado no minuto, tratando a violação como a mesma mensagem de negócio."
Evidência no código: `SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs` (`jaExiste`); ver a pergunta difícil correspondente em 9.4.

**[Pegadinha] "O que acontece se o token vazar?"**
Resposta: "Quem tiver o token age como aquele usuário, só dentro da instituição dele, até o token expirar (no máximo 60 minutos) ou até a conta ser desativada, porque o `IsSessionValid` confere a conta a cada requisição. Ele não consegue trocar papel nem instituição, porque a assinatura quebraria. O logout não invalida o token no servidor; a melhoria é token curto com *refresh token* ou uma versão de sessão na conta. E o risco maior não é o token, é a chave de assinatura, que precisa sair do `appsettings.json` versionado."
Evidência no código: `SistemaDeCadastro.APP/APP/AuthApp.cs` (`IsSessionValid`); `frontSistemaDeCadastro/src/auth.js` (`logOut`); `SistemaDeCadastro/appsettings.json` (seção `Jwt`).

**[Pegadinha] "Seus testes provam que funciona no MySQL?"**
Resposta: "Não, e eu não afirmo isso. Os 226 testes provam a lógica de negócio, o isolamento entre instituições, a auditoria e a segurança do login, usando o `DbContext` real sobre o EF InMemory. O InMemory não aplica chaves estrangeiras, índices únicos, transações nem a *collation* do MySQL, e não traduz o LINQ para SQL. O funcionamento no MySQL foi verificado com testes manuais no ambiente publicado. O próximo passo é rodar a mesma suíte contra MySQL em container com Testcontainers, num pipeline de CI."
Evidência no código: `SistemadeCadastro.Test/SistemadeCadastro.Test.csproj` (`Microsoft.EntityFrameworkCore.InMemory`); `SistemaDeCadastro.Infra/Repository/PatientRepository.cs` (desvio para provedor não relacional).

**[Pegadinha] "O sistema tem inteligência artificial?"**
Resposta: "Não. O assistente interno é baseado em regras: reconhece palavras-chave e responde com consultas ao próprio banco, sempre filtradas pela instituição. Isso foi uma escolha consciente por causa da LGPD, já que dados de saúde não saem do servidor. Integrar um modelo de linguagem é um trabalho futuro possível, de preferência só para interpretar a pergunta."
Evidência no código: `SistemaDeCadastro.APP/APP/InternalAssistantApp.cs`; `SistemaDeCadastro/Program.cs` (a única integração HTTP externa registrada é o ViaCEP).

**[Pegadinha] "Então o sistema é 100% seguro?"**
Resposta: "Nenhum sistema é. O que posso afirmar é que as defesas principais estão no backend e foram testadas: senha com BCrypt, JWT validado e revalidado no banco, bloqueio por tentativas, isolamento por instituição com *fail-closed*, validação de ids enviados pelo cliente, CSP e erros sem detalhes internos. E conheço as fragilidades: token no `sessionStorage`, logout só no cliente, rate limit por instância e contornável pelo `X-Forwarded-For`, chave JWT versionada e código de redefinição sem limite próprio de tentativas. Cada uma tem correção mapeada."
Evidência no código: `SistemaDeCadastro/Program.cs`; `SistemaDeCadastro.APP/APP/AuthApp.cs`; `SistemadeCadastro.Test/LoginSecurityTests.cs`; `SistemadeCadastro.Test/InstitutionIsolationTests.cs`.

**[Pegadinha] "Se eu esconder o menu de administração, o usuário não chega lá, certo?"**
Resposta: "Ele não vê o menu, mas isso é só experiência de uso. O guard de rota e o `canManage` rodam no navegador e podem ser burlados editando o `sessionStorage` ou chamando a API pelo Postman. Quem impede de verdade é o backend: a policy `SaasAdmin` exige papel administrativo e token sem instituição, e a assinatura do JWT impede forjar essas claims. Quem burlar o front vê a tela vazia ou recebe 403."
Evidência no código: `frontSistemaDeCadastro/src/router/index.js` (`to.meta?.superAdmin`); `SistemaDeCadastro/Program.cs` (policy `SaasAdmin`); `SistemaDeCadastro/Controller/V1/AdminOverviewController.cs` (`[Authorize(Policy = "SaasAdmin")]`).

**[Pegadinha] "As tabelas de permissões controlam o que cada usuário pode fazer?"**
Resposta: "Não, e é importante dizer isso com clareza. As tabelas `AvailablePermission` e `UserPermission` existem, com CRUD restrito ao admin da plataforma, mas nenhuma policy, controller ou App as consulta. A autorização real é por autenticação, policy `SaasAdmin`, papel `Administrador` e instituição. Elas são a base para permissões finas por módulo, que seria uma policy consultando essas tabelas."
Evidência no código: `SistemaDeCadastro/Controller/V1/UserPermissionController.cs`; `SistemaDeCadastro/Controller/V1/AvailablePermissionController.cs`; ausência de uso dessas tabelas nas demais Apps.

**[Pegadinha] "Com a migration do repositório eu recrio o seu banco?"**
Resposta: "Não. A migration é de julho de 2026 e cria o esquema inicial; depois o banco evoluiu por scripts SQL aplicados manualmente, e nem todos estão versionados. Ela cria tabelas que já saíram e não cria tabelas como `instituicoes` e `administracoes_medicamento`. Reconheço isso como uma limitação e a correção é gerar uma migration de linha de base a partir do banco atual."
Evidência no código: `SistemaDeCadastro.Domain/Migrations/20260706224309_InitialCreateMySqlComBloodType.cs`; `scripts/`.

**[Pegadinha] "Seu sistema aguenta milhões de registros?"**
Resposta: "Do jeito que está, foi dimensionado para o porte de ILPIs: dezenas de acolhidos e centenas de doses por dia por instituição, e algumas dezenas de instituições. Para isso há paginação no banco, projeção, `AsNoTracking`, agregação no SQL e índices nas colunas de data. Para milhões, eu sei onde mexeria: o processamento em memória dos lembretes e do relatório (hoje O(P × A)), a paginação por OFFSET, a consulta por requisição do `IsSessionValid`, o limite de conexões do banco e, no extremo, a separação de instituições grandes em bancos próprios."
Evidência no código: `SistemaDeCadastro.Infra/Repository/MedicationAdministrationRepository.cs`; `scripts/adiciona_indices_performance.sql`.

**[Pegadinha] "Qual é a cobertura de testes?"**
Resposta: "Não medi. O coletor `coverlet` está instalado, mas não gerei relatório, então eu não vou chutar um número. O que posso afirmar é o escopo: 226 casos passando, cobrindo o CRUD de todos os módulos, isolamento entre instituições, segurança do login, auditoria, manutenção e validadores; e o que não é coberto: controllers e rotas HTTP, front e ponta a ponta. Medir é um comando: `dotnet test --collect:"XPlat Code Coverage"`."
Evidência no código: `SistemadeCadastro.Test/SistemadeCadastro.Test.csproj` (`coverlet.collector`); capítulo 8, seção 7.1.7.

**[Pegadinha] "O PDF é gerado pelo sistema?"**
Resposta: "O sistema gera uma página preparada para impressão, e o PDF é gerado pelo próprio navegador, na opção 'Salvar como PDF'. Não há biblioteca de PDF no servidor nem no front. A vantagem é não ter dependência nem custo de servidor e o PDF sair igual à tela; a limitação é não dar para gerar relatórios automaticamente."
Evidência no código: `frontSistemaDeCadastro/src/views/MedicationAdministrations/daily-report-print.vue`; `frontSistemaDeCadastro/src/views/AdminOverview/print.vue`.

**[Pegadinha] "Por que você não usou [tecnologia X], que é melhor?"**
Resposta: "Nenhuma tecnologia é melhor em absoluto; depende do critério. Os meus critérios foram: produtividade de uma pessoa no prazo do TCC, recursos nativos para segurança e multi-tenant, custo baixo de hospedagem e familiaridade. Com esses critérios, a escolha se justifica; e eu sei em que cenário a alternativa seria melhor." Em seguida, use a resposta correspondente da seção 9.5 (ela tem sempre "quando a alternativa seria melhor").
Evidência no código: seção 9.5 deste capítulo.

### 9.6.1 Roteiro de emergência (quando der branco)

1. **Repita a pergunta com suas palavras:** "Se eu entendi, a pergunta é se o cadastro é atômico, certo?" Isso dá tempo e evita responder outra coisa.
2. **Comece pelo que você tem certeza** e cite o arquivo, mesmo que seja só o nome da classe.
3. **Se não souber, diga como descobriria:** "Não testei esse caso; pelo código, o comportamento seria X. Para confirmar, eu escreveria um teste assim..."
4. **Feche com a melhoria.** A última frase é a que a banca lembra.

### 9.6.2 As dez fraquezas para dizer antes que perguntem

1. Cadastro do acolhido sem transação (`PatientApp.CreatePatient`).
2. Regras de unicidade só na aplicação, sem índice único (dose e prescrição duplicadas, MAX+1 nas contas).
3. Ausência de controle de concorrência otimista (última gravação vence).
4. Testes só com EF InMemory; sem testes de controllers, de front e sem CI.
5. Esquema evoluído por SQL manual; migration desatualizada.
6. Logout só no cliente; token no `sessionStorage`; chave JWT versionada.
7. Bloqueio de login e rate limit em memória por instância; IP lido de cabeçalho controlável pelo cliente.
8. Desvios da Clean Architecture (APP → Infra; `DbContext` no Domínio) e `PatientApp` com dez dependências.
9. Quase tudo responde HTTP 200; erros de negócio no corpo.
10. LGPD incompleta: sem log de leitura, sem permissões finas, sem portal do titular, exclusão física apagando histórico.

---

# 10. Revisão final: roteiro, perguntas gerais e glossário

## 10.1 Roteiro sugerido para a apresentação (10–15 minutos)

1. **Problema (1 min):** ILPIs controlam medicação e dados de idosos em papel/planilha → risco de dose esquecida ou duplicada e falta de histórico.
2. **Solução (1 min):** sistema web SaaS que centraliza acolhidos, prescrições, lembretes, registro de administração, histórico e relatórios, para várias instituições.
3. **Arquitetura (2 min):** desenho do Capítulo 1.4 (Vue/Vercel → API .NET/Cloud Run → MySQL) e as camadas do backend (Capítulo 2).
4. **Modelagem (2 min):** diagrama ER (Capítulo 3), destacando acolhido → condição clínica → medicamento programado → administração, e o isolamento por instituição.
5. **Demonstração (5 min), nesta ordem:**
   1. login como usuário da instituição;
   2. cadastrar um acolhido com responsável, condição clínica e medicamento programado (cadastro em etapas);
   3. abrir os lembretes e registrar a administração da dose;
   4. mostrar o histórico e o relatório diário → "Imprimir / Salvar PDF";
   5. (se der tempo) entrar como administrador da plataforma e mostrar o Painel Administrativo e a exportação em PDF.
6. **Segurança (1 min):** JWT, senha com BCrypt, bloqueio após tentativas de login, filtro por instituição, cabeçalhos de segurança.
7. **Qualidade (1 min):** 226 testes automatizados, incluindo CRUD de todos os módulos e isolamento entre instituições; o que eles encontraram e foi corrigido.
8. **Limitações e trabalhos futuros (1 min):** seção 10.3.

> **Antes da banca:** faça a demonstração inteira pelo menos duas vezes no ambiente publicado, com dados de exemplo já cadastrados, e tenha um plano B (vídeo gravado ou ambiente local) caso a internet falhe.

## 10.2 Perguntas gerais (que atravessam o sistema todo)

**1. Por que você escolheu esse tema?**
Porque o controle de medicação em ILPIs é crítico (erros afetam a saúde do idoso) e ainda é feito de forma manual em muitas instituições. O sistema reduz o risco de dose esquecida/duplicada e dá rastreabilidade (quem administrou, quando).

**2. Por que um sistema web e não um aplicativo instalado?**
Porque funciona em qualquer computador ou celular com navegador, sem instalação, e todas as instituições usam a mesma versão atualizada. Para um SaaS, isso simplifica distribuição e manutenção.

**3. Por que .NET no back e Vue no front?**
.NET 8 é maduro, tipado (C# pega erros em tempo de compilação), tem o Entity Framework para acesso a dados e suporte nativo a JWT, injeção de dependência e Swagger. Vue 3 tem curva de aprendizado suave, é reativo e o Vuetify entrega componentes prontos (tabelas, formulários, diálogos) com aparência profissional. Separar front e back em projetos distintos permite publicar e escalar cada um de forma independente.

**4. O que é uma API REST?**
É uma interface HTTP em que cada recurso (acolhido, medicamento…) tem rotas, e a operação é indicada pelo verbo HTTP: `GET` lê, `POST` cria, `PUT` atualiza e `DELETE` exclui. A comunicação é sem estado (*stateless*): cada requisição traz o token JWT, e o servidor não guarda sessão.

**5. O que é CRUD?**
*Create, Read, Update, Delete*: as quatro operações básicas sobre dados. No sistema, cada cadastro (acolhidos, medicamentos, funcionários etc.) implementa as quatro, do formulário Vue até o `INSERT/SELECT/UPDATE/DELETE` no MySQL (Capítulo 6).

**6. Como o sistema escala se tiver muitas instituições?**
A API é *stateless* e roda em container no Cloud Run, que sobe mais instâncias conforme a demanda. O front é estático numa CDN (Vercel). O ponto de atenção é o banco: índices (há script de índices de performance), paginação nas listagens e, no futuro, réplicas de leitura ou separação por instituição se o volume crescer muito.

**7. O que você faria diferente se começasse de novo?**
Resposta honesta e madura: (a) separar o `DbContext` e as migrations numa camada de infraestrutura pura, deixando o domínio sem dependência do EF; (b) padronizar desde o início as respostas e mensagens (`ApiResponse`) e os nomes (houve métodos com nomes herdados, como `DeleteIllness` no tipo sanguíneo); (c) escrever testes desde o primeiro módulo; (d) ter integração contínua rodando os testes a cada push.

**8. Quais foram as maiores dificuldades?**
Exemplos reais do projeto: isolamento correto entre instituições (filtro global + validação dos ids enviados pelo cliente), fuso horário (servidores costumam rodar em UTC, mas lembretes e registros precisam do horário de São Paulo: resolvido com `DateTimeUtils.NowSaoPaulo()` e com `TZ=America/Sao_Paulo` no container), evitar doses duplicadas, e manter a consistência quando um cadastro envolve várias tabelas (uso de transação).

**9. Como você garante que o sistema funciona?**
Testes automatizados (226) cobrindo CRUD de todos os módulos, isolamento entre instituições, segurança de login e validadores; build e lint do front antes de publicar; testes manuais das telas. Os testes de CRUD encontraram defeitos reais (ex.: pagamento que não era gravado, exclusão de registro inexistente que respondia "sucesso") que foram corrigidos e hoje estão cobertos.

**10. O sistema atende a LGPD?**
Dados de saúde são **dados sensíveis** (art. 11 da LGPD). O sistema aplica controle de acesso por perfil e por instituição, autenticação com senha criptografada (hash), comunicação HTTPS e registro de ações (logs de acesso). Para conformidade completa faltariam pontos como termo de consentimento, política de retenção/eliminação, relatório de acesso aos dados pelo titular e criptografia em repouso garantida pelo provedor do banco (Capítulo 4).

**11. Qual a diferença entre autenticação e autorização?**
Autenticação responde "quem é você?" (login → JWT). Autorização responde "o que você pode fazer?" (perfil, *policy* `SaasAdmin`, filtro por instituição).

**12. Se o servidor cair no meio de uma gravação do acolhido, o que acontece?**
Depende da operação, e a resposta honesta é esta:
- **Edição** e **exclusão** do acolhido rodam numa **transação** (`ExecuteInTransaction`): ou tudo é gravado, ou nada. Não fica acolhido "pela metade".
- O **cadastro** (criar acolhido + responsáveis + condições + medicamentos) ainda faz várias gravações em sequência **sem** transação: se falhar no meio, o acolhido pode ficar sem parte dos itens. É uma melhoria planejada (envolver o `CreatePatient` no mesmo `ExecuteInTransaction` que a edição já usa).

**13. Quem pode ver os dados de um acolhido?**
Somente usuários autenticados da mesma instituição (o filtro global do EF adiciona `WHERE id_instituicao = <instituição do usuário>` em toda consulta). O administrador da plataforma vê todas, porque não tem instituição vinculada.

**14. Seu sistema tem inteligência artificial?**
Não. O **assistente interno** é **baseado em regras**: ele reconhece palavras-chave da pergunta e responde consultando o próprio banco (sempre filtrado pela instituição do usuário). Não envia dados a nenhum serviço externo de IA, o que é até uma vantagem para a LGPD, porque dados de saúde não saem do sistema. Integrar um modelo de linguagem é um trabalho futuro possível (Capítulo 5 detalha o funcionamento).

**15. Qual a contribuição do trabalho?**
Um sistema funcional, publicado e testado, que digitaliza o ciclo completo da medicação em ILPIs (prescrição → lembrete → administração → histórico/relatório), com isolamento multi-instituição e um painel de gestão para o modelo SaaS.

## 10.3 Limitações conhecidas e trabalhos futuros (diga antes que perguntem)

Apontar limitações com segurança passa maturidade. Use esta lista (os detalhes técnicos estão nos capítulos 2–7):

- **Testes em banco em memória**: os testes usam EF Core InMemory, que não aplica chaves estrangeiras nem traduz LINQ para SQL. Erros que só aparecem no MySQL não são pegos → futuro: testes de integração com MySQL em container (Testcontainers).
- **Sem testes de interface (e2e)** no front → futuro: Cypress/Playwright.
- **Domínio acoplado ao EF Core** (o `DbContext` fica no projeto Domain) e a camada de aplicação referencia a infraestrutura (as interfaces dos repositórios estão em `Infra/Interface`) → desvios em relação à Clean Architecture "pura".
- **Esquema por scripts manuais**: só existe uma *migration* inicial, desatualizada; o banco evoluiu por scripts SQL → futuro: voltar a gerar *migrations* para recriar o banco do zero a partir do repositório.
- **Cadastro do acolhido sem transação** (a edição e a exclusão já usam) → futuro: envolver o `CreatePatient` em `ExecuteInTransaction`.
- **Regras de unicidade só na aplicação** (ex.: mesmo medicamento no mesmo horário) → futuro: índices únicos no banco.
- **Front sem testes automatizados** e com bibliotecas sobrando do template (Pinia, FullCalendar, video.js) → futuro: testes com Vitest e limpeza de dependências.
- **Tabelas de permissões (`AvailablePermission`/`UserPermission`) ainda não são aplicadas** na autorização; hoje valem o perfil (`UserType`), a *policy* `SaasAdmin` e a instituição.
- **Código legado sem uso** (ex.: `CareService`, `MedicinePatientIllness`, `MedicinePatientIllnessHistoric` existem só como interface/código, sem rota nem tabela).
- **Excluir um medicamento programado apaga o histórico de administrações dele** (necessário por causa das chaves estrangeiras) → futuro: "encerrar" a prescrição (data de fim) em vez de apagar, preservando o histórico.
- **LGPD**: faltam consentimento, política de retenção e portal do titular.
- **Notificações**: os lembretes aparecem na tela; não há push/SMS/WhatsApp → futuro.
- **Integração contínua**: rodar testes e build automaticamente a cada push (GitHub Actions).

## 10.4 Correções feitas durante a revisão do sistema

Se perguntarem "o sistema tem bugs?", a resposta madura é: "Fiz uma campanha de testes de CRUD em todos os módulos; ela encontrou estes problemas, que foram corrigidos e agora têm teste automatizado":

| Problema encontrado | Correção |
|---|---|
| Criar pagamento respondia sucesso sem gravar | Passou a gravar e validar se o agendamento é da instituição |
| Assinatura ativa nunca era encontrada (`await` faltando e status "Ativo" × "Active") | `await` corrigido e busca aceita "Ativo/Ativa/Active" |
| Edição de assinatura trocava a data de início para hoje | Mantém a data enviada |
| Excluir registro inexistente respondia "sucesso" | Agora responde "… não encontrado" em todos os módulos |
| Editar acolhido sem condição clínica dava erro 500 | Consulta devolve lista (vazia, se for o caso) |
| Itens removidos na edição do acolhido voltavam | Backend remove o que não veio no envio (dentro da transação); o front bloqueia o salvar se os dados não carregaram |
| Medicamento sem funcionário gravava `0` (violava a FK) | Grava `null` |
| Excluir funcionário/medicamento em uso dava erro genérico | Mensagem clara explicando o vínculo |
| Lista de vínculos acolhido–funcionário mostrava o cargo no lugar da função | Mostra a função do vínculo |
| Exportar do Painel Administrativo não funcionava | Página de impressão com "Imprimir / Salvar PDF", igual ao relatório diário |

## 10.5 Glossário rápido

| Termo | Significado em uma frase |
|---|---|
| **API** | Conjunto de rotas HTTP que o front chama para ler e gravar dados |
| **REST** | Estilo de API baseado em recursos, verbos HTTP e comunicação sem estado |
| **JSON** | Formato de texto usado para trocar dados entre front e back |
| **SPA** | *Single Page Application*: o navegador carrega o app uma vez e troca de tela sem recarregar a página |
| **Componente (Vue)** | Pedaço reutilizável de tela com HTML, lógica e estilo |
| **Reatividade** | Quando um dado muda, a tela se atualiza sozinha (`ref`, `computed`) |
| **JWT** | Token assinado que prova quem é o usuário; vai no cabeçalho `Authorization: Bearer` |
| **Hash de senha (BCrypt)** | Transformação irreversível da senha; o banco guarda o hash, nunca a senha |
| **Policy** | Regra de autorização nomeada no ASP.NET (ex.: `SaasAdmin`) |
| **Multi-tenant** | Uma instalação atendendo vários clientes (instituições) com dados isolados |
| **ORM** | Mapeia classes C# para tabelas (Entity Framework Core) |
| **Migration** | Arquivo versionado que altera o esquema do banco de forma controlada |
| **DbContext** | Classe do EF que representa a sessão com o banco e as tabelas (`DbSet`) |
| **Query filter** | Filtro que o EF aplica automaticamente em toda consulta (usado para isolar instituições) |
| **Chave primária / estrangeira** | Identificador único da linha / referência a uma linha de outra tabela |
| **Restrict / Cascade** | Ao excluir o "pai": bloqueia se houver filhos / exclui os filhos junto |
| **Normalização** | Organizar tabelas para evitar redundância e anomalias (1FN, 2FN, 3FN) |
| **Transação** | Grupo de operações que é gravado por inteiro ou desfeito por inteiro |
| **DTO** | Objeto só para transportar dados entre camadas/HTTP, separado da entidade do banco |
| **Repository** | Classe que encapsula o acesso a dados de uma entidade |
| **Injeção de dependência** | O framework entrega as dependências prontas no construtor, em vez de a classe criá-las |
| **Clean Architecture** | Organização em camadas com regras de negócio no centro e detalhes (banco, web) nas bordas |
| **SOLID** | Cinco princípios de design orientado a objetos (responsabilidade única, aberto/fechado etc.) |
| **Teste unitário / integração** | Testa uma peça isolada / testa peças funcionando juntas |
| **Docker / container** | Pacote com a aplicação e tudo que ela precisa para rodar igual em qualquer lugar |
| **Cloud Run** | Serviço do Google que roda containers e escala conforme o uso |
| **CDN** | Rede de servidores que entrega arquivos estáticos (o front) perto do usuário |
| **CORS** | Regra do navegador que define quais sites podem chamar a API |
| **CSP** | Cabeçalho que limita de onde a página pode carregar scripts e outros recursos |
| **LGPD** | Lei Geral de Proteção de Dados (Lei 13.709/2018); dados de saúde são sensíveis |

## 10.6 Checklist antes da banca (coisas para conferir no sistema publicado)

A revisão do código para este guia encontrou alguns pontos que **podem aparecer numa demonstração ao vivo**. Confira cada um antes da apresentação:

1. **Cadastrar dois acolhidos sem CPF.** O banco tem índice único na coluna de CPF e o front envia texto vazio quando o campo fica em branco: o segundo cadastro pode falhar com mensagem genérica. Na demonstração, **preencha sempre um CPF válido** (ou corrija antes: gravar `NULL` quando vazio). O mesmo vale para funcionários.
2. **Assistente interno.** Teste as perguntas prontas da tela: algumas respostas ("resumo do dia", "administrações de hoje") podem não ser alcançadas porque o front envia `patientId: null` e o código entende isso como "acolhido selecionado". Mostre na banca só as perguntas que você testou.
3. **Dashboard.** O card "Administradas hoje" conta só entre os 5 registros mais recentes; evite destacar esse número.
4. **Agendamentos.** Crie um agendamento e confira se o horário exibido é o mesmo que você digitou (o front envia em UTC).
5. **Esqueci a senha.** A tela de recuperação apenas orienta a procurar o administrador; o fluxo por e-mail existe no backend, mas não está ligado ao front. Não prometa "recuperação por e-mail" na demonstração.
6. **Segurança (fazer antes, independentemente da banca):**
   - o `appsettings.json` traz uma **chave JWT padrão** (frase de exemplo) que vale **se a variável `Jwt__Key` não estiver definida**: confirme no Cloud Run que `Jwt__Key` existe com uma chave aleatória longa; se não existir, qualquer pessoa que leia o repositório consegue forjar tokens;
   - versões antigas do `appsettings` no histórico do Git têm **senhas do banco**: troque a senha do usuário do MySQL na Aiven e atualize `DB_PASSWORD` no Cloud Run.
7. **Fuso horário.** Registre uma administração e confira se o horário aparece certo no histórico e no relatório diário (a medicação usa `NowSaoPaulo()`; as demais telas usam o relógio do container, que está em `TZ=America/Sao_Paulo`). Confira mesmo assim, principalmente nos **agendamentos**, que o front envia em UTC.
8. **Faça a demonstração completa duas vezes** com os dados que vai usar e deixe um vídeo de backup gravado.
9. **Mensagem de login.** O bloqueio após 5 senhas erradas e o limite de requisições (HTTP 429) funcionam no backend, mas a tela de login sempre mostra "Usuário e/ou senha inválidos". Se for demonstrar o bloqueio, explique que a mensagem específica não chega à tela (Capítulo 7).
10. **Erros de validação (HTTP 400).** Quando o ASP.NET recusa um campo obrigatório ausente, a maioria das telas mostra a mensagem genérica do axios ("Request failed with status code 400"). Preencha todos os campos obrigatórios na demonstração.
11. **Editar prescrição (tela de medicamentos programados).** Ao editar uma prescrição, o front chama `PatientClinicalCondition/FilterPatientClinicalCondition`, rota que não existe no backend (a correta é `GetPatientClinicalConditionByFilter`): a troca de condição clínica nessa tela falha com 404. Evite essa ação na demonstração ou corrija a rota antes.

---

# Apêndice A — Mapa completo do código

Este apêndice é um **índice de consulta**: para qualquer classe, método, rota ou tela, diz qual é a responsabilidade e onde está. Tudo foi conferido no código-fonte (backend `D:\TCC\TCC\Backend\SistemaDeCadastro2.0`, front `D:\TCC\TCC\frontSistemaDeCadastro`). Os comentários `/// <summary>` (backend) e JSDoc (front) serviram de ponto de partida, mas cada descrição foi checada contra a implementação. Quando algo é código morto, sobra de template ou não funciona como o nome sugere, isso está dito explicitamente, e a seção A.8 junta tudo numa lista só.

Convenções usadas nas tabelas:

- **Auth**: exige usuário autenticado (`[Authorize]` na classe do controller, JWT válido).
- **SaasAdmin**: exige a policy `SaasAdmin` (papel administrativo **e** token sem `institutionId`, ou seja, o administrador da plataforma). Ver A.6.
- **Público**: sem `[Authorize]` ou com `[AllowAnonymous]`.
- **RL login**: `[EnableRateLimiting("login")]`, 10 requisições por minuto por IP.
- `{id}` = parâmetro **na rota**; `?id=` = parâmetro na **query string** (tipo simples sem `[FromRoute]` num `[ApiController]` é lido da query); "corpo" = DTO em JSON no body.

## A.1 Como o código está organizado

### A.1.1 Backend (`SistemaDeCadastro2.0`, .NET 8)

A solução `SistemaDeCadastro.sln` tem **5 projetos**: API, APP, Infra, Domain e Test. Outras pastas na raiz não fazem parte da compilação.

```text
SistemaDeCadastro2.0/
├── SistemaDeCadastro.sln              # solução: SistemaDeCadastro, .Domain, .APP, .Infra, SistemadeCadastro.Test
├── Dockerfile                         # build multi-stage (sdk:8.0 → aspnet:8.0), porta 8080, TZ=America/Sao_Paulo
├── docker-compose.yml / .env.example  # execução local em contêiner; o .env traz connection string e DB_PASSWORD
├── appsettings.sanitized.json         # cópia do appsettings sem segredos (referência)
├── scripts/                           # SQL manual: índices de performance, coluna de token de reset, correção de ids, limpeza de duplicados
│
├── SistemaDeCadastro/                 # PROJETO DA API (camada de apresentação)
│   ├── Program.cs                     # composição: CORS, DbContext MySQL, DI, JWT, policy SaasAdmin, rate limit, Swagger, pipeline (A.6)
│   ├── Controller/V1/                 # 24 controllers REST; só recebem HTTP, chamam a App e devolvem Ok(...) (A.2)
│   ├── Services/CurrentUserServiceContext.cs  # lê o usuário logado (claims do JWT) do HttpContext (A.5.7)
│   ├── appsettings*.json              # Cors, Jwt (Issuer/Audience/ExpiresInMinutes=60), Email (SMTP), Logging
│   └── Properties/launchSettings.json # perfis de execução local
│
├── SistemaDeCadastro.APP/             # CAMADA DE APLICAÇÃO (regras de negócio / casos de uso) (A.3)
│   ├── APP/                           # 28 classes: *App + LoginAttemptGuard
│   └── Interface/                     # 30 interfaces I*App (duas sem implementação)
│
├── SistemaDeCadastro.Infra/           # CAMADA DE INFRAESTRUTURA (acesso a dados e serviços externos) (A.4)
│   ├── Repository/                    # BaseRepository<T> + 25 repositórios específicos sobre o EF Core
│   ├── Interface/                     # IBaseRepository<T>, I*Repository, IEmailSender, IViaCepClient
│   └── Services/                      # SmtpEmailSender + EmailSettings (e-mail do "esqueci a senha"), ViaCepClient (não usado)
│
├── SistemaDeCadastro.Domain/          # DOMÍNIO (modelo e contratos compartilhados por todas as camadas) (A.5)
│   ├── Models/Stage/                  # entidades do EF Core + ApiResponse/ApiErrors (envelope de resposta)
│   ├── DataTransferObject/            # DTOs de entrada e saída (Create*/Update*/*List/*DTO)
│   ├── Filters/                       # DTOs de filtro das buscas paginadas
│   ├── Pageds/                        # envelopes de página (itens + totais)
│   ├── Utils/                         # DateTimeUtils (fuso de São Paulo), MedicationStatus
│   ├── Validators/                    # CpfValidator, PhoneValidator, PasswordValidator, CepValidator
│   ├── Interface/ICurrentUserServiceContext.cs  # contrato do "usuário logado" (implementado no projeto da API)
│   ├── SistemaCadastroContext/        # SistemaDeCadastroContext (DbSets, Fluent API, query filters) + partial .Audit (auditoria no SaveChanges)
│   ├── Configurations/                # MedicinePatientClinicalConditionConfiguration (nunca aplicada)
│   └── Migrations/                    # migration inicial + snapshot (defasados em relação ao modelo atual)
│
├── SistemadeCadastro.Test/            # testes xUnit com EF Core InMemory (23 arquivos; TestDbContextFactory cria o contexto)
│
├── SistemaDeCadastro.Shared/          # SOBRA: só Utils/DateTimeUtils.cs, sem .csproj e fora da .sln (não compila)
├── SistemaDeCadastro.Data/            # SOBRA: só Properties/, bin/ e obj/ (projeto antigo, fora da .sln)
├── SistemaDeCadastroTeste/            # SOBRA: só bin/ e obj/ (projeto de teste antigo, fora da .sln)
└── openspec/, .codex/, .github/       # ferramentas de IA/especificação (prompts e skills "openspec"); não são código da aplicação
```

**Dependência entre projetos (`<ProjectReference>` dos `.csproj`):** API → `APP` e `Domain`; `APP` → `Infra` e `Domain`; `Infra` → `Domain`; `Test` → `APP`, `Infra` e `Domain`. A API enxerga a Infra de forma transitiva (via APP), e é assim que o `Program.cs` registra os repositórios. O `Domain` não depende de ninguém; por isso a interface `ICurrentUserServiceContext` fica no Domain (o `DbContext` precisa dela para os query filters) e a implementação fica na API (que tem acesso ao `HttpContext`).

**Fluxo de uma requisição típica:** `Controller` (recebe o DTO, chama a App) → `App` (valida, aplica regra de negócio, carimba `InstitutionId`) → `Repository` (LINQ sobre o `SistemaDeCadastroContext`) → `DbContext` (aplica o filtro global por instituição e, no `SaveChanges`, grava a auditoria em `log_acesso`) → MySQL.

### A.1.2 Front-end (`frontSistemaDeCadastro`, Vue 3)

Projeto `frontSistemaDeCadastro` (Vue 3 + Vuetify 3 + Vite), criado a partir do template de painel administrativo **prime-dash** (o `package.json` ainda se chama `"prime-dash"`, versão `2.3.0`). Abaixo, só o que é relevante dentro de `src/`; os itens marcados com **[template]** vieram do prime-dash e não carregam regra de negócio.

```text
src/
├── main.js                     # ponto de entrada: createApp(App), importa estilos, registerPlugins(app), mount('#app')
├── App.vue                     # escolhe o layout pela meta.layout da rota ('content' → default.vue, 'blank' → blank.vue)
├── auth.js                     # serviço de sessão: login, logout, leitura/gravação do usuário+token no sessionStorage ("tltkn")
├── especificacao-painel-admin.md  # especificação (em texto) do Painel Administrativo SaaS — documento, não é código
├── api/                        # camada HTTP do sistema
│   ├── urls.js                 # endereço base da API (apiHost) — fixo no código
│   ├── api-service.js          # wrapper do axios global + interceptors (Bearer token e tratamento de 401)
│   └── *-api.js (26 arquivos)  # um módulo por controller do backend (patients, medicines, appointments...)
├── router/index.js             # rotas (lazy-load), metas requiresAuth/superAdmin/layout e guard beforeEach
├── views/                      # telas (40 arquivos .vue) — ver A.7.4
├── utils/                      # funções puras do projeto (validators, medicationTime, dailyMedicationReport, apiResponse)
│   ├── kFormatter.js           # [template] não usado
│   ├── hexToRgb.js             # [template] não usado
│   └── rgbToHex.js             # [template] não usado
├── menus/
│   ├── vertical.js             # itens do menu lateral (o que de fato aparece)
│   └── horizontal.js           # itens do menu horizontal — só aparece se app-menu='horizontal' no localStorage
├── layouts/
│   ├── default.vue             # layout "content": menu (vertical/horizontal), navbar, footer, BackToTop, RouterView
│   ├── blank.vue               # layout "blank": só o RouterView (login, 404, telas de impressão)
│   └── components/             # navbar, vertical-nav, horizontal-nav, footer, utils.js — base [template], vertical-nav e footer adaptados
├── components/                 # Logo, NavUserProfileMenu (adaptados), ThemeSwitcher, BackToTop, GlobalSearch [template]
├── composable/
│   ├── useConfig.js            # [template] monta o appConfig lendo preferências do localStorage
│   └── useAppConfig.js         # [template] getters/setters reativos de tema, menu, skin; rootClasses/initLoadingTheme
├── plugins/
│   ├── axios.js                # [template] instância axios separada (alias @axios) — sem token; só usada por código morto
│   ├── vuetify/                # createVuetify: theme.js (cor primária #2065D1), defaults.js, icons.js, index.js (registerPlugins)
│   ├── i18n/                   # vue-i18n só com 'en'; messages/en.js é quase todo [template]
│   ├── iconify/                # build-icons.js (adaptado: gera icons.css só com os ícones mdi-* usados) + icons.css gerado
│   └── webfontloader.js        # [template] carrega a fonte Public Sans do Google Fonts
├── styles/                     # SCSS do template: layouts/, skins/, vuetify/ (variáveis/overrides), libs/, pages/ [template]
│   └── libs/                   # perfect-scrollbar, apex-chart, toastify (usados); calendar, quill-editor, swiper, vue-datepicker (não usados)
└── assets/images/              # logo.png (usado), imagens de auth/404 do template; avatar-6.png, logo.svg e working-desk-with-laptop.png sem uso
```

Arquivos de raiz relevantes: `appConfig.js` (título `"SGA Assistencial"`, tema `system`, menu `vertical`, skin `modern`, `isBoxLayout: true`), `vite.config.js` (aliases `@`, `@appConfig`, `@axios`, `@images`, `@styles`, `@plugins`; auto-import só de `vue` e `vue-router`; porta 5173) e `vercel.json` (rewrite SPA para `index.html` e cabeçalhos de segurança, com CSP cujo `connect-src` libera apenas a API no Cloud Run e `viacep.com.br`). Não há arquivo `.env` nem uso de `import.meta.env` em `src/`.

## A.2 Endpoints da API

São **24 controllers** em `SistemaDeCadastro/Controller/V1/`, com **134 actions** (135 combinações verbo+rota, porque o delete de administração de medicamento aceita GET e DELETE). Todos usam `[ApiController]` e `[Route("api/[controller]")]`, menos o `BloodTypeController`, que usa `api/v1/[controller]` (o único com "v1" na URL, apesar de todos estarem na pasta `V1`).

Características comuns, que valem para todas as tabelas abaixo:

- **Sempre 200.** Quase todas as actions retornam `Ok(ret)`. Sucesso ou falha de regra de negócio vem no corpo (`ApiResponse.Success`, `Message`/`ErrorMessage`), não no status HTTP. Exceções: `Forbid()` (403) em `Institution/GetInstitutionById` e `Subscription/GetActiveSubscriptionByInstitution`, `NotFound()` em `BloodType/{id}` (que na prática nunca dispara), 401 gerado pelo middleware JWT e 429 pelo rate limiter.
- **`Update/{id}` ignora o `{id}` da rota** na maioria dos controllers: a action só recebe o DTO e a App usa o `Id` do corpo. Exceções: `Medicine` (usa o da rota só se o corpo vier com `Id == 0`) e `MedicinePatientClinicalCondition` (o da rota **sempre** sobrescreve o do corpo).
- **Leituras por id** usam `?id=` (query string) em vários controllers e `{id}` (rota) em outros (`Appointment`, `Employee`, `Institution`, `LoginAccount`, `PatientClinicalCondition/GetPatientClinicalConditionByPatientId`, `Patient/GetPatientDetails`). A tabela indica caso a caso.
- **Deletes** usam sempre parâmetro de rota (`DeleteX/{idX}`).
- **Isolamento por instituição** não aparece no controller: vem dos query filters do `DbContext` (A.5.6) e das validações das Apps (A.3). Só `Institution` e `Subscription` fazem checagem extra no controller (`CanAccessInstitution`).

### A.2.1 AccessLogController — trilha de auditoria (`log_acesso`)
Classe: `[Authorize]`. App: `IAccessLogApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| POST | `api/AccessLog/GetAccessLogsByFilter` (corpo `AccessLogFilterDTO`) | Auth | `GetAccessLogsByFilter` → `GetAccessLogsByFilter` | Lista paginada de logs (filtros `UserId`, `UserEmail`, `Action`, `DateTime`; `Id` e `IpAddress` existem no DTO mas são ignorados). O filtro global de `AccessLog` restringe aos logs de usuários da instituição do logado; o admin da plataforma vê todos. É a tela "Logs" do painel admin. |
| GET | `api/AccessLog/GetAccessLogById?id=` | Auth | `GetAccessLogById` → `GetById` | Um log pelo id (ou `null`). |
| GET | `api/AccessLog/GetAllAccessLogs` | Auth | `GetAllAccessLogs` → `GetAll` | Todos os logs visíveis, sem paginação. |
| POST | `api/AccessLog/CreateAccessLog` (corpo) | SaasAdmin | `CreateAccessLog` → `Create` | Cria um log manualmente. Os logs normais são gerados automaticamente pelo `SaveChanges`. |
| PUT | `api/AccessLog/Update/{id}` (corpo; vale o `Id` do DTO) | SaasAdmin | `UpdateAccessLog` → `Update` | Altera um log. |
| DELETE | `api/AccessLog/DeleteAccessLog/{idAccessLog}` | SaasAdmin | `DeleteAccessLog` → `Delete` | Exclui um log. |

### A.2.2 AdminOverviewController — painel do administrador da plataforma
Classe: `[Authorize(Policy = "SaasAdmin")]`. App: `IAdminOverviewApp`. Todos os parâmetros vêm da **query string** (`[FromQuery]`); `period` aceita `30d`, `90d` ou `12m` (padrão `90d`).

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/AdminOverview/Kpis?period=` | SaasAdmin | `GetKpis` → `GetKpis` | Indicadores da plataforma no período (instituições, assinaturas, receita etc.; ver A.3/A.4). |
| GET | `api/AdminOverview/RevenueTrend?period=` | SaasAdmin | `GetRevenueTrend` → `GetRevenueTrend` | Série temporal da receita. |
| GET | `api/AdminOverview/SubscriptionMovement?period=` | SaasAdmin | `GetSubscriptionMovement` → `GetSubscriptionMovement` | Entradas e saídas de assinaturas no período. |
| GET | `api/AdminOverview/RevenueByPlan?period=` | SaasAdmin | `GetRevenueByPlan` → `GetRevenueByPlan` | Receita agrupada por plano. |
| GET | `api/AdminOverview/SubscriptionStatus` | SaasAdmin | `GetSubscriptionStatus` → `GetSubscriptionStatus` | Distribuição atual das assinaturas por status (sem período). |
| GET | `api/AdminOverview/Institutions?search=&status=&plan=&sort=&page=&perPage=` | SaasAdmin | `GetInstitutions` → `GetInstitutions` | Tabela paginada de instituições clientes, com busca, filtro por status e plano e ordenação. Sem `page`/`perPage`, usa página 1 com 10 itens. |
| GET | `api/AdminOverview/Plans` | SaasAdmin | `GetPlans` → `GetPlans` | Planos para o filtro do painel. |

### A.2.3 AppointmentController — agendamentos
Classe: `[Authorize]`. App: `IAppointmentApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Appointment/GetAppointmentById/{id}` | Auth | `GetAppointmentById` → `GetById` | Agendamento pelo id (`null` se for de outra instituição). |
| GET | `api/Appointment/GetAllAppointments` | Auth | `GetAllAppointments` → `GetAllAppointment` | Todos os agendamentos da instituição, em formato de listagem. |
| POST | `api/Appointment/CreateAppointment` (corpo) | Auth | `CreateAppointment` → `Create` | Cria o agendamento para um acolhido da instituição; o `InstitutionId` vem do token, não do corpo. |
| PUT | `api/Appointment/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdateAppointment` → `Update` | Atualiza e recusa trocar para acolhido de outra instituição. |
| DELETE | `api/Appointment/DeleteAppointment/{idAppointment}` | Auth | `DeleteAppointment` → `Delete` | Exclui o agendamento. |
| POST | `api/Appointment/GetPagedAppointmentByFilter` (corpo) | Auth | `GetPagedAppointmentByFilter` → `GetPagedAppointmentByFilter` | Lista paginada com filtro. |

### A.2.4 AvailablePermissionController — catálogo de permissões
Classe: `[Authorize]`. App: `IAvailablePermissionApp`. Nenhuma tela do front usa este controller (A.8).

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/AvailablePermission/GetAvailablePermissionById?id=` | Auth | `GetAvailablePermissionById` → `GetById` | Uma permissão do catálogo. |
| GET | `api/AvailablePermission/GetAllAvailablePermission` | Auth | `GetAllAvailablePermission` → `GetAll` | Catálogo inteiro. |
| POST | `api/AvailablePermission/CreateAvailablePermission` | SaasAdmin | `CreateAvailablePermission` → `Create` | Cadastra uma permissão. |
| PUT | `api/AvailablePermission/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdateAvailablePermission` → `Update` | Atualiza. |
| DELETE | `api/AvailablePermission/DeleteAvailablePermission/{idAvailablePermission}` | SaasAdmin | `DeleteAvailablePermission` → `Delete` | Remove. |

### A.2.5 BloodTypeController — tipos sanguíneos
Classe **sem** `[Authorize]` e rota `api/v1/[controller]`. App: `IBloodTypeApp`. Como o `Program.cs` não define uma *fallback policy*, estes dois endpoints são **públicos**.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/v1/BloodType` | Público | `GetAll` → `GetAllBloodIllness` | Lista de tipos sanguíneos (o nome do método da App é sobra de um "Illness" antigo). |
| GET | `api/v1/BloodType/{id:long}` | Público | `GetById` → `GetBloodTypeById` | Devolve uma **lista** com o tipo do id. Como a lista nunca é `null`, o `NotFound()` do controller nunca dispara: id inexistente devolve `[]`. |

### A.2.6 ClinicalConditionController — catálogo de condições clínicas
Classe: `[Authorize]`. App: `IClinicalConditionApp`. O catálogo é único para todas as instituições, por isso a escrita é só do admin da plataforma.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/ClinicalCondition/GetClinicalConditionById?id=` | Auth | `GetClinicalConditionById` → `GetById` | Uma condição do catálogo. |
| GET | `api/ClinicalCondition/GetAllClinicalConditions` | Auth | `GetAllClinicalConditions` → `GetAll` | Catálogo inteiro (usado nos selects do cadastro de acolhido). |
| POST | `api/ClinicalCondition/CreateClinicalCondition` | SaasAdmin | `CreateClinicalCondition` → `Create` | Cadastra uma condição. |
| PUT | `api/ClinicalCondition/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdateClinicalCondition` → `Update` | Atualiza. |
| DELETE | `api/ClinicalCondition/DeleteClinicalCondition/{idClinicalCondition}` | SaasAdmin | `DeleteClinicalCondition` → `Delete` | Remove. |
| POST | `api/ClinicalCondition/GetClinicalConditionByFilter` (corpo) | Auth | `GetClinicalConditionByFilter` → `GetClinicalConditionByFilter` | Lista paginada com filtro. |

### A.2.7 DepartmentController — setores
Classe: `[Authorize]`. App: `IDepartmentApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Department/GetDepartmentById?id=` | Auth | `GetDepartmentById` → `GetById` | Setor pelo id (`null` se de outra instituição). |
| GET | `api/Department/GetAllDepartments` | Auth | `GetAllDepartments` → `GetAll` | Setores da instituição. |
| POST | `api/Department/CreateDepartment` | Auth | `CreateDepartment` → `Create` | Cadastra (carimba a instituição do token). |
| PUT | `api/Department/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdateDepartment` → `Update` | Atualiza. |
| DELETE | `api/Department/DeleteDepartment/{idDepartment}` | Auth | `DeleteDepartment` → `Delete` | Exclui. |
| POST | `api/Department/GetDepartmentByFilter` (corpo) | Auth | `GetDepartmentByFilter` → `GetDepartmentByFilter` | Lista paginada. |

### A.2.8 EmployeeController — funcionários
Classe: `[Authorize]`. App: `IEmployeeApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Employee/GetEmployeeById/{id}` | Auth | `GetEmployeeById` → `GetById` | Funcionário pelo id. |
| GET | `api/Employee/GetAllEmployees` | Auth | `GetAllEmployees` → `GetAll` | Funcionários da instituição. |
| POST | `api/Employee/CreateEmployee` | Auth | `CreateEmployee` → `Create` | Cadastra (CPF/telefone validados na App; instituição do token). |
| PUT | `api/Employee/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdateEmployee` → `Update` | Atualiza. |
| DELETE | `api/Employee/DeleteEmployee/{idEmployee}` | Auth | `DeleteEmployee` → `Delete` | Exclui. |
| POST | `api/Employee/GetEmployeeByFilter` (corpo) | Auth | `GetEmployeeByFilter` → `GetEmployeeByFilter` | Lista paginada. |

### A.2.9 InstitutionController — instituições clientes (tenants)
Classe: `[Authorize]`. App: `IInstitutionApp`. Recebe também `IAuthorizationService` para o método auxiliar `CanAccessInstitution`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Institution/GetInstitutionById/{id}` | Auth + `CanAccessInstitution` | `GetInstitutionById` → `GetById` | Se o token tem `institutionId`, só libera a **própria** instituição; sem a claim, só libera se passar na `SaasAdmin`. Senão, **403** (`Forbid()`). |
| GET | `api/Institution/GetAllInstitutions` | SaasAdmin | `GetAllInstitutions` → `GetAll` | Todas as instituições. |
| POST | `api/Institution/CreateInstitution` | SaasAdmin | `CreateInstitution` → `Create` | Cadastra (telefone validado e gravado só com dígitos). |
| PUT | `api/Institution/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdateInstitution` → `Update` | Atualiza. |
| DELETE | `api/Institution/DeleteInstitution/{idInstitution}` | SaasAdmin | `DeleteInstitution` → `Delete` | Exclui. |

`CanAccessInstitution(ClaimsPrincipal, long, IAuthorizationService)` é `internal static` e é reutilizado pelo `SubscriptionController`. Ele aceita a claim com dois nomes (`institutionId` ou `InstitutionId`).

### A.2.10 InternalAssistantController — assistente interno
Classe: `[Authorize]`. App: `IInternalAssistantApp`. Fica no namespace com sintaxe de arquivo (*file-scoped*), diferente dos demais.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| POST | `api/InternalAssistant/Ask` (corpo `AskInternalAssistantDTO`: `PatientId?`, `Question`, `ReferenceDate?`) | Auth | `Ask` → `Ask` | Responde perguntas por **regras** (palavras-chave), sem IA externa: medicamentos atrasados, medicamentos de um acolhido, administrações de hoje e resumo do dia. Ver em A.3 o desvio causado pelo teste `PatientId != 0`. |

### A.2.11 LoginAccountController — autenticação e contas de acesso
Classe: `[Authorize]`. Recebe **duas Apps**: `IAuthApp` (login e senha) e `ILoginAccountApp` (CRUD de contas). Também injeta `IConfiguration`, que não é usado.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| POST | `api/LoginAccount/Login` (corpo `LoginRequestDTO`) | Público + RL login | `Login` → `AuthApp.Login` | Valida e-mail/senha (BCrypt, bloqueio por tentativas do `LoginAttemptGuard`) e devolve usuário + JWT em `Data`. Sempre 200; o resultado está em `Success`. |
| POST | `api/LoginAccount/ForgotPassword` (corpo `ForgotPasswordRequestDTO`) | Público + RL login | `ForgotPassword` → `AuthApp.RequestPasswordReset` | Gera o código de redefinição e envia por e-mail (SMTP). **Sem cliente no front.** |
| POST | `api/LoginAccount/ResetPassword` (corpo `ResetPasswordRequestDTO`) | Público + RL login | `ResetPassword` → `AuthApp.ResetPassword` | Troca a senha com o código recebido. **Sem cliente no front.** |
| GET | `api/LoginAccount/GetLoginAccountById/{id}` | Auth | `GetLoginAccountById` → `LoginAccountApp.GetById` | Conta sem hash de senha, se o logado puder vê-la (quem a administra ou o dono); senão `null`. |
| GET | `api/LoginAccount/GetAllLoginAccounts` | Auth | `GetAllLoginAccounts` → `LoginAccountApp.GetAll` | Admin da plataforma vê todas; admin de instituição vê as da instituição; os demais só a própria. |
| POST | `api/LoginAccount/CreateLoginAccount` | Auth (a App exige administrador) | `CreateLoginAccount` → `LoginAccountApp.Create` | Cria conta (senha forte, e-mail único, BCrypt). Admin de instituição cria sempre na própria instituição. |
| PUT | `api/LoginAccount/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdateLoginAccount` → `LoginAccountApp.Update` | Atualiza nome e e-mail; papel e status só se o logado administra a conta (o dono, pela tela de perfil, não muda o próprio papel). |
| DELETE | `api/LoginAccount/DeleteLoginAccount/{idLoginAccount}` | Auth (a App checa) | `DeleteLoginAccount` → `LoginAccountApp.Delete` | Exclui, se o logado administra a conta; senão "Conta não encontrada.". |

As três rotas públicas usam a **mesma** policy de rate limit (`login`). Como a partição é o IP, as três **compartilham** o limite de 10 requisições por minuto por IP.

### A.2.12 MaintenanceController — limpezas globais
Classe: `[Authorize(Policy = "SaasAdmin")]`. App: `IMaintenanceApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Maintenance/Summary` | SaasAdmin | `GetSummary` → `GetSummary` | Contagem de registros por tabela operacional, somando todas as instituições. |
| DELETE | `api/Maintenance/DeleteAllPatients` | SaasAdmin | `DeleteAllPatients` → `DeleteAllPatients` | Apaga **todos** os acolhidos e dependentes (responsáveis, condições, medicamentos programados, administrações, agendamentos, pagamentos) de **todas** as instituições. Irreversível. |
| DELETE | `api/Maintenance/ResetSystemData` | SaasAdmin | `ResetSystemData` → `ResetSystemData` | Zera os dados operacionais de todas as instituições (acolhidos e dependentes, funcionários, departamentos, medicamentos). Mantém contas, instituições, planos, assinaturas, cadastros de apoio e auditoria. |

### A.2.13 MedicationAdministrationController — registro de doses
Classe: `[Authorize]`. App: `IMedicationAdministrationApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/MedicationAdministration/GetMedicationAdministrationById?id=` | Auth | `GetMedicationAdministrationById` → `GetById` | Devolve **lista** com o registro (vazia se não existir ou for de outra instituição). |
| POST | `api/MedicationAdministration/CreateMedicationAdministration` (corpo) | Auth | `CreateMedicationAdministration` → `Create` | Registra a dose (dada ou não). Confere se acolhido, medicamento programado e funcionário são da instituição, completa os horários com o fuso de São Paulo e recusa duplicidade no mesmo minuto. |
| PUT | `api/MedicationAdministration/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdateMedicationAdministration` → `Update` | Atualiza após validar as referências. |
| GET **e** DELETE | `api/MedicationAdministration/DeleteMedicationAdministration/{idMedicationAdministration}` | Auth | `DeleteMedicationAdministration` → `Delete` | Exclui. Os dois verbos estão na mesma action: o comentário diz que o GET mantém o padrão antigo e o DELETE é o que o front envia. |
| POST | `api/MedicationAdministration/GetPagedMedicationAdministrationByFilter` (corpo) | Auth | `GetPagedMedicationAdministrationByFilter` → `GetMedicationAdministrationByFilter` | Histórico paginado (tela "Histórico de administrações"). |
| GET | `api/MedicationAdministration/GetMedicineReminders` | Auth | `GetMedicineReminders` → `GetMedicineReminders` | Lembretes das próximas doses dos acolhidos da instituição (tela "Lembretes" e dashboard). |
| GET | `api/MedicationAdministration/GetDailyMedicationReport?date=&patientId=` | Auth | `GetDailyMedicationReport` → `GetDailyMedicationReport` | Relatório do dia (ou da data informada): cada dose programada com o status Administrado/Atrasado/Pendente; filtro opcional por acolhido. |

Há um `GetAllMedicationAdministrations` **comentado** (linhas 38–41) que chamava `_app.GetAll()`, método que não existe mais.

### A.2.14 MedicineController — medicamentos
Classe: `[Authorize]`. App: `IMedicineApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Medicine/GetMedicineById?id=` | Auth | `GetMedicineById` → `GetMedicineId` | Devolve **lista** com o medicamento. |
| GET | `api/Medicine/GetAllMedicines` | Auth | `GetAllMedicines` → `GetAll` | Medicamentos da instituição. |
| POST | `api/Medicine/CreateMedicine` | Auth | `CreateMedicine` → `CreateMedicine` | Cadastra na instituição do token (falha se o usuário não tiver instituição). |
| PUT | `api/Medicine/Update/{id}` | Auth | `UpdateMedicine(long id, dto)` → `UpdateMedicine` | Atualiza nome, descrição, dosagem e via. **Usa o `{id}` da rota se o corpo vier com `Id == 0`**: correção de um bug em que o update respondia 200 sem salvar nada. |
| DELETE | `api/Medicine/DeleteMedicine/{idMedicine}` | Auth | `DeleteMedicine` → `DeleteMedicine(MedicineDTO)` | O controller monta um `MedicineDTO` só com o `Id` e pede a exclusão. |
| POST | `api/Medicine/GetMedicineByFilter` (corpo) | Auth | `GetMedicineByFilter` → `GetMedicineByFilter` | Lista paginada. |

### A.2.15 MedicinePatientClinicalConditionController — medicamentos programados (prescrição)
Classe: `[Authorize]`. App: `IMedicinePatientClinicalConditionApp`. A entidade liga medicamento + condição clínica do acolhido + horário.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/MedicinePatientClinicalCondition/GetById?id=` | Auth | `GetById` → `GetById` | Um medicamento programado. |
| GET | `api/MedicinePatientClinicalCondition/GetAll` | Auth | `GetAll` → `GetAll` | Todos os programados da instituição. |
| POST | `api/MedicinePatientClinicalCondition/Create` (corpo) | Auth | `Create` → `Create` | Programa um medicamento: reaproveita ou cria o medicamento e o vínculo acolhido + condição, valida as referências e recusa o mesmo medicamento no mesmo horário. |
| PUT | `api/MedicinePatientClinicalCondition/Update/{id}` | Auth | `Update(long id, dto)` → `Update` | Atualiza. O `{id}` da rota **sempre** sobrescreve o `Id` do corpo. |
| DELETE | `api/MedicinePatientClinicalCondition/Delete/{id}` | Auth | `Delete` → `Delete` | Exclui (em transação, com as administrações ligadas; ver A.3). |
| DELETE | `api/MedicinePatientClinicalCondition/DeleteAll` | SaasAdmin | `DeleteAll` → `DeleteAllScheduledMedicinesGlobal` | Limpeza **global** de todos os medicamentos programados de todas as instituições. |
| GET | `api/MedicinePatientClinicalCondition/GetByPatientClinicalConditionId?patientClinicalConditionId=` | Auth | `GetByPatientClinicalConditionId` → `GetByPatientClinicalConditionId` | Programados de uma condição clínica específica de um acolhido. |
| POST | `api/MedicinePatientClinicalCondition/GetMedicinePatientClinicalConditionByFilter` (corpo) | Auth | `GetMedicinePatientClinicalConditionByFilter` → `GetMedicinePatientClinicalConditionByFilter` | Lista paginada (tela "Medicamentos dos acolhidos"). |

### A.2.16 PatientClinicalConditionController — condições clínicas do acolhido
Classe: `[Authorize]`. App: `IPatientClinicalConditionApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/PatientClinicalCondition/GetPatientClinicalConditionById?id=` | Auth | `GetPatientClinicalConditionById` → `GetById` | Um vínculo acolhido + condição. |
| GET | `api/PatientClinicalCondition/GetPatientClinicalConditionByPatientId/{id}` | Auth | `GetPatientClinicalConditionByPatientId` → `GetPatientClinicalConditionByPatientId` | Condições do acolhido (o `{id}` é o **id do acolhido**). |
| GET | `api/PatientClinicalCondition/GetAllPatientClinicalConditions` | Auth | `GetAllPatientClinicalConditions` → `GetAll` | Todos os vínculos visíveis. |
| POST | `api/PatientClinicalCondition/CreatePatientClinicalCondition` | Auth | `CreatePatientClinicalCondition` → `Create` | Associa uma condição a um acolhido. |
| PUT | `api/PatientClinicalCondition/Update/{id}` | Auth | `UpdatePatientClinicalCondition` → `Update` | Recebe a **própria entidade** `PatientClinicalCondition` no corpo, não um DTO (único caso no projeto); vale o `Id` do corpo. |
| DELETE | `api/PatientClinicalCondition/DeletePatientClinicalCondition/{idPatientClinicalCondition}` | Auth | `DeletePatientClinicalCondition` → `Delete` | Remove a condição do acolhido. |
| POST | `api/PatientClinicalCondition/GetPatientClinicalConditionByFilter` (corpo) | Auth | `GetPatientClinicalConditionByFilter` → `GetPatientClinicalConditionByFilter` | Lista paginada. O front chama a rota com outro nome (`FilterPatientClinicalCondition`) e recebe 404 (A.7/A.8). |

### A.2.17 PatientController — acolhidos
Classe: `[Authorize]`. App: `IPatientApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Patient/GetPatientById?id=` | Auth | `GetPatientById` → `GetPatientById` | Devolve **lista** com o acolhido. |
| GET | `api/Patient/GetAllPatients` | Auth | `GetAllPatients` → `GetAllPatients` | Acolhidos da instituição. |
| GET | `api/Patient/GetByAny?patient=` | Auth | `GetPatientByAny` → `GetPatientByAny` | **Sem efeito**: chama a busca, descarta o resultado e responde 200 sem corpo. |
| POST | `api/Patient/GetPatientFilter` (corpo `DataTransferObject.PatientFilterDTO`) | Auth | `GetPatientFilter` → `FilterPatient` | O controller monta o `ApiResponse` (com `try/catch`): lista paginada em `Data`. Em erro, a mensagem vai em `Message`, não em `ErrorMessage`. |
| GET | `api/Patient/GetPatientDetails/{id}` | Auth | `DetailsPatient` → `DetailsPatient` | Detalhes completos (responsáveis, condições, medicamentos) em `Data`. Mesmo `try/catch` do anterior. |
| POST | `api/Patient/CreatePatient` (corpo `CreatePatientDTO`) | Auth | `CreatePatient` → `CreatePatient` | Cadastra o acolhido com responsáveis, condições e medicamentos programados; valida CPF (e unicidade na instituição) e telefones. |
| PUT | `api/Patient/Update/{id}` (corpo `PatientDTO`; vale o `Id` do DTO) | Auth | `Updatepatient` → `UpdatePatient` | Atualiza dados, responsáveis, condições e medicamentos. |
| DELETE | `api/Patient/DeletePatient/{idPatient}` | Auth | `DeletePatient` → `DeletePatient` | Exclui o acolhido e dependentes (agendamentos, pagamentos, condições, responsáveis). |

Há um `GetMedicinesToMinister` **comentado** (linhas 141–144).

### A.2.18 PatientEmployeeController — vínculo acolhido–funcionário
Classe: `[Authorize]`. App: `IPatientEmployeeApp`. Nenhuma tela do front usa este controller.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/PatientEmployee/GetPatientEmployeeById?id=` | Auth | `GetPatientEmployeeById` → `GetById` | Um vínculo. |
| GET | `api/PatientEmployee/GetAllPatientEmployees` | Auth | `GetAllPatientEmployees` → `GetAll` | Vínculos visíveis. |
| POST | `api/PatientEmployee/CreatePatientEmployee` | Auth | `CreatePatientEmployee` → `Create` | Vincula funcionário a acolhido. |
| PUT | `api/PatientEmployee/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdatePatientEmployee` → `Update` | Atualiza. |
| DELETE | `api/PatientEmployee/DeletePatientEmployee/{idPatientEmployee}` | Auth | `DeletePatientEmployee` → `Delete` | Remove. |
| POST | `api/PatientEmployee/GetPagedPatientEmployeeByFilter` (corpo) | Auth | `GetPagedPatientEmployeeByFilter` → `GetPagedPatientEmployeeByFilter` | Lista paginada. |

### A.2.19 PaymentController — pagamentos de agendamentos
Classe: `[Authorize]`. App: `IPaymentApp`. São pagamentos **de atendimento** (ligados a `Appointment`), não de assinatura SaaS. Nenhuma tela do front usa este controller.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Payment/GetPaymentById?id=` | Auth | `GetPaymentById` → `GetById` | Um pagamento. |
| GET | `api/Payment/GetAllPayments` | Auth | `GetAllPayments` → `GetAll` | Pagamentos visíveis. |
| POST | `api/Payment/CreatePayment` | Auth | `CreatePayment` → `Create` | Registra. |
| PUT | `api/Payment/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdatePayment` → `Update` | Atualiza. |
| DELETE | `api/Payment/DeletePayment/{idPayment}` | Auth | `DeletePayment` → `Delete` | Exclui. |

### A.2.20 PlanController — planos de assinatura
Classe: `[Authorize]`. App: `IPlanApp`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Plan/GetPlanById?id=` | Auth | `GetPlanById` → `GetById` | Plano em `ApiResponse.Data`. |
| GET | `api/Plan/GetAllPlans` | Auth | `GetAllPlans` → `GetAll` | Todos os planos. |
| POST | `api/Plan/CreatePlan` | SaasAdmin | `CreatePlan` → `Create` | Cadastra. |
| PUT | `api/Plan/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdatePlan` → `Update` | Atualiza. |
| DELETE | `api/Plan/DeletePlan/{idPlan}` | SaasAdmin | `DeletePlan` → `Delete` | Exclui. |

### A.2.21 ResponsibleController — responsáveis (familiares/contatos)
Classe: `[Authorize]`. App: `IResponsibleApp`. No front, os responsáveis são gravados pelo cadastro e edição do acolhido (`Patient/CreatePatient` e `Update`), não por este controller.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Responsible/GetResponsibleById?id=` | Auth | `GetResponsibleById` → `GetById` | Um responsável. |
| GET | `api/Responsible/GetAllResponsibles` | Auth | `GetAllResponsibles` → `GetAll` | Responsáveis visíveis. |
| POST | `api/Responsible/CreateResponsible` | Auth | `CreateResponsible` → `Create` | Cadastra. |
| PUT | `api/Responsible/Update/{id}` (vale o `Id` do DTO) | Auth | `UpdateResponsible` → `Update` | Atualiza. |
| DELETE | `api/Responsible/DeleteResponsible/{idResponsible}` | Auth | `DeleteResponsible` → `Delete` | Exclui. |

### A.2.22 SubscriptionController — assinaturas SaaS
Classe: `[Authorize]`; quase todas as actions com `SaasAdmin`. App: `ISubscriptionApp`. Injeta `IAuthorizationService`.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/Subscription/GetSubscriptionById?id=` | SaasAdmin | `GetSubscriptionById` → `GetById` | Uma assinatura. |
| GET | `api/Subscription/GetAllSubscriptions` | SaasAdmin | `GetAllSubscriptions` → `GetAll` | Todas as assinaturas. |
| POST | `api/Subscription/CreateSubscription` | SaasAdmin | `CreateSubscription` → `Create` | Cria a assinatura de uma instituição num plano. |
| PUT | `api/Subscription/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdateSubscription` → `Update` | Atualiza. |
| DELETE | `api/Subscription/DeleteSubscription/{idSubscription}` | SaasAdmin | `DeleteSubscription` → `Delete` | Exclui. |
| GET | `api/Subscription/GetActiveSubscriptionByInstitution/{institutionId}` | Auth + `CanAccessInstitution` | `GetActiveByInstitutionId` → `GetActiveByInstitutionId` | Assinatura ativa da instituição. Usuário de instituição só consulta a própria (senão **403**); o admin da plataforma consulta qualquer uma. |

### A.2.23 SubscriptionPaymentController — pagamentos de assinatura
Classe: `[Authorize(Policy = "SaasAdmin")]`. App: `ISubscriptionPaymentApp`. Nenhuma tela do front usa este controller.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/SubscriptionPayment/GetSubscriptionPaymentById?id=` | SaasAdmin | `GetSubscriptionPaymentById` → `GetById` | Um pagamento de assinatura. |
| GET | `api/SubscriptionPayment/GetAllSubscriptionsPayment` | SaasAdmin | `GetAllSubscriptionsPayment` → `GetAll` | Todos. (Repare no plural no meio do nome da rota.) |
| POST | `api/SubscriptionPayment/CreateSubscriptionPayment` | SaasAdmin | `CreateSubscriptionPayment` → `Create` | Registra. |
| PUT | `api/SubscriptionPayment/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdateSubscriptionPayment` → `Update` | Atualiza. |
| DELETE | `api/SubscriptionPayment/DeleteSubscriptionPayment/{idSubscriptionPayment}` | SaasAdmin | `DeleteSubscriptionPayment` → `Delete` | Exclui. |

### A.2.24 UserPermissionController — permissões atribuídas a usuários
Classe: `[Authorize(Policy = "SaasAdmin")]`. App: `IUserPermissionApp`. Os registros existem, mas **nenhuma regra de autorização os consulta** (ver A.3). Nenhuma tela do front usa este controller.

| Verbo | Rota completa | Autorização | Controller → App | O que faz |
|---|---|---|---|---|
| GET | `api/UserPermission/GetUserPermissionById?id=` | SaasAdmin | `GetUserPermissionById` → `GetById` | Uma atribuição. |
| GET | `api/UserPermission/GetAllUserPermission` | SaasAdmin | `GetAllUserPermission` → `GetAll` | Todas. |
| POST | `api/UserPermission/CreateUserPermission` | SaasAdmin | `CreateUserPermission` → `Create` | Atribui permissão a um usuário. |
| PUT | `api/UserPermission/Update/{id}` (vale o `Id` do DTO) | SaasAdmin | `UpdateUserPermission` → `Update` | Atualiza. |
| DELETE | `api/UserPermission/DeleteUserPermission/{idUserPermission}` | SaasAdmin | `DeleteUserPermission` → `Delete` | Remove. |

### A.2.25 Resumo de autorização por controller

| Nível | Controllers / actions |
|---|---|
| Público | `BloodType` (2 GET); `LoginAccount/Login`, `ForgotPassword`, `ResetPassword` (com rate limit) |
| SaasAdmin na classe inteira | `AdminOverview`, `Maintenance`, `SubscriptionPayment`, `UserPermission` |
| SaasAdmin só na escrita (leitura para qualquer autenticado) | `AccessLog`, `AvailablePermission`, `ClinicalCondition`, `Plan` (Create/Update/Delete) |
| SaasAdmin em quase tudo | `Institution` (menos `GetInstitutionById`), `Subscription` (menos `GetActiveSubscriptionByInstitution`) |
| SaasAdmin numa action específica | `MedicinePatientClinicalCondition/DeleteAll` |
| Qualquer autenticado (isolado pelo query filter) | `Appointment`, `Department`, `Employee`, `MedicationAdministration`, `Medicine`, `MedicinePatientClinicalCondition` (exceto `DeleteAll`), `PatientClinicalCondition`, `Patient`, `PatientEmployee`, `Payment`, `Responsible`, `InternalAssistant`, `LoginAccount` (CRUD isolado à mão na App) |

## A.3 Camada de aplicação (SistemaDeCadastro.APP)

### O que é uma "App" neste projeto

No projeto, "App" é o **serviço de aplicação** (camada de casos de uso). Ela fica entre o controller (que só recebe o HTTP e devolve `Ok(...)`) e o repositório (que fala com o EF Core/MySQL). É na App que ficam as regras de negócio: validações, conferência de que os ids enviados pelo cliente pertencem à instituição do usuário, carimbo do `InstitutionId`, hash de senha, montagem do token, ordem de exclusão de dependentes etc.

Cada App tem uma interface em `SistemaDeCadastro.APP/Interface/I<Nome>App.cs` e uma classe em `SistemaDeCadastro.APP/APP/<Nome>App.cs`. O controller recebe a **interface** pelo construtor, e o `Program.cs` liga interface e classe com `builder.Services.AddScoped<IXApp, XApp>()` (uma instância por requisição HTTP).

### Padrão comum (verificado no código)

| Aspecto | Como é de fato |
|---|---|
| Tipo de retorno | Escritas (Create/Update/Delete) devolvem `ApiResponse`, que **não é genérico**: tem `Success` (bool), `Message`, `ErrorMessage`, `IsBusinessExcpetion` (assim mesmo, com erro de grafia) e `Data` (`object`). Muitas leituras **não** usam `ApiResponse`: devolvem direto `List<T>`, `T?` ou um DTO paginado (`PagedPatientDTO`, `PagedAcesseLog` etc.). As Apps do SaaS (Plan, Institution, Subscription, SubscriptionPayment, AdminOverview, Maintenance) devolvem `ApiResponse` com o resultado em `Data` também nas leituras. |
| Tratamento de erro | Todo método de escrita tem `try/catch`; no `catch` chama `ApiErrors.From(ex)` (`SistemaDeCadastro.Domain/Models/Stage/ApiErrors.cs`). Esse método gera um código aleatório de 8 caracteres (`Guid.NewGuid().ToString("N")[..8]`), grava a exceção completa no `ILogger` "SistemaDeCadastro.Erros" (configurado no `Program.cs`; sem logger, vai para o stderr) e devolve ao cliente só a mensagem genérica "Não foi possível concluir a operação. Tente novamente mais tarde. (código XXXXXXXX)". Assim o cliente nunca vê nomes de tabela ou constraints. Em geral a mensagem vai em `ErrorMessage`; em `AuthApp` ela vai em `Message`. |
| Usuário logado | As Apps usam `ICurrentUserServiceContext` (interface em `SistemaDeCadastro.Domain/Interface/ICurrentUserServiceContext.cs`, implementação `CurrentUserServiceContext` em `SistemaDeCadastro/Services/`, no projeto da API). Ele lê do JWT: `InstitutionId` (claims `institutionId`, `InstitutionId` ou `id_instituicao`), `UserId` (claim `UserId`), `Role` (`ClaimTypes.Role`), `IsPlatformAdmin` (autenticado, sem instituição e com papel de `AdminBackoffice:Roles`, padrão "Administrador") e `IpAddress` (primeiro IP do `X-Forwarded-For` ou o IP da conexão, cortado em 45 caracteres). A interface `ICurrentUserService` / classe `CurrentUserServiceApp` da pasta APP **não é usada** (ver A.8.2). |
| Isolamento entre instituições | É feito **principalmente no DbContext**, não na App: `HasQueryFilter` em `Patient`, `Employee`, `Department`, `Appointment`, `Medicine` (pelo `InstitutionId` próprio) e em `MedicationAdministration`, `Responsible`, `PatientClinicalCondition`, `MedicinePatientClinicalCondition`, `PatientEmployee`, `Payment` e `AccessLog` (pela navegação até o acolhido, o agendamento ou o usuário). O admin da plataforma tem filtro desligado (`null`), e quem não tem instituição nem é admin recebe o id `-1` (fail-closed: não vê nada). Por isso, nas Apps, um `FindBy(x => x.Id == id)` de outra instituição simplesmente volta vazio e a resposta é "não encontrado". |
| O que a App faz por cima do filtro | (1) **Carimba** o `InstitutionId` do usuário logado ao criar (nunca usa o do DTO): `AppointmentApp`, `DepartmentApp`, `EmployeeApp`, `MedicineApp`, `PatientApp`, e o medicamento novo criado em `MedicinePatientClinicalConditionApp`. Se o token não tem instituição, recusa com "Não foi possível identificar a instituição do usuário logado.". (2) **Valida referências** vindas do cliente com `repo.Any(...)` (que também passa pelo filtro), em métodos privados `ValidateReferences`/`DepartmentIsVisible`/`ValidateMedicineReferences`. |
| Entidades sem filtro global | `LoginAccount` (isolada à mão em `LoginAccountApp`), `Institution`, `Plan`, `Subscription`, `SubscriptionPayment`, `ClinicalCondition` (catálogo único), `AvailablePermission`, `UserPermission`, `BloodType`. Para elas a proteção está no controller (`[Authorize(Policy = "SaasAdmin")]` ou `InstitutionController.CanAccessInstitution`), não na App. |
| Validadores (`SistemaDeCadastro.Domain/Validators`) | `CpfValidator`: 11 dígitos, rejeita todos iguais, recalcula os dois dígitos verificadores. `PhoneValidator`: 10 (fixo) ou 11 (celular) dígitos, DDD de uma lista válida, celular começa com 9, fixo com 2 a 5. `PasswordValidator`: mínimo 8 caracteres, com pelo menos uma letra e um número. Todos têm `Normalize` (só dígitos): CPF e telefone são gravados **sem máscara**. |
| Exclusões | Todas as FKs do modelo são `DeleteBehavior.Restrict` (comentário do `OnModelCreating`): o banco não apaga em cascata. Por isso algumas Apps apagam os filhos antes, numa transação (`_patientRepository.ExecuteInTransaction`), ou checam antes (`HasDependencies`, `IsInUse`) para dar uma mensagem clara. As que não checam devolvem o erro genérico quando há filhos. |
| Auditoria | Não é feita nas Apps: o `SaveChanges` do contexto (`SistemaCadastroContext.Audit.cs`) grava `log_acesso` automaticamente. Só as limpezas globais com `ExecuteDelete` (que pulam o `SaveChanges`) gravam o log explicitamente. |

### Registro na injeção de dependência (`SistemaDeCadastro/Program.cs`)

- **Registradas (`AddScoped`)**: `AuthApp`, `PatientApp`, `ResponsibleApp`, `BloodTypeApp`, `EmployeeApp`, `DepartmentApp`, `ClinicalConditionApp`, `PatientClinicalConditionApp`, `MedicineApp`, `MedicinePatientClinicalConditionApp`, `PatientEmployeeApp`, `LoginAccountApp`, `AvailablePermissionApp`, `UserPermissionApp`, `AccessLogApp`, `AppointmentApp`, `PaymentApp`, `SubscriptionApp`, `SubscriptionPaymentApp`, `PlanApp`, `InstitutionApp`, `MedicationAdministrationApp`, `AdminOverviewApp`, `MaintenanceApp`, `InternalAssistantApp` (25), mais `CurrentUserServiceContext` (que mora no projeto da API).
- **Singleton**: `LoginAttemptGuard` (`AddSingleton<ILoginAttemptGuard, LoginAttemptGuard>`), porque o contador de tentativas precisa sobreviver entre requisições.
- **Não registradas**: `CurrentUserServiceApp` e `MedicinePatientIllnessHistoricApp` (o repositório `IMedicinePatientIllnessHistoricRepository` também não está registrado, então nem daria para injetá-la).
- **Interfaces sem implementação**: `ICareServiceApp` e `IMedicinePatientIllnessApp`.

São 28 classes na pasta `APP/` e 30 arquivos na pasta `Interface/`.

---

### Classes da camada de aplicação (ordem alfabética)

#### AccessLogApp

**Responsabilidade**: CRUD e consulta paginada da trilha de auditoria (`log_acesso`). Os logs do dia a dia são gravados sozinhos pelo `SaveChanges` do contexto; esta App serve à tela de consulta e às operações manuais do admin.

**Dependências injetadas**: `IAccessLogRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAccessLogsByFilter(filter)` | Repassa o filtro ao repositório. | Isolamento pelo `HasQueryFilter` de `AccessLog` (via `User.InstitutionId`). | `PagedAcesseLog` |
| `GetAll()` | Devolve os logs mais recentes. | Limitado a `MaxRecentLogs = 500` (`_repo.GetRecent(500)`, ordenado por `Id` decrescente). O histórico completo só pelo filtro paginado. | `List<AccessLog>` |
| `GetById(id)` | Busca por Id. | `null` se não existir ou for de outra instituição. | `AccessLog?` |
| `Create(dto)` | Grava um log manual (usuário, ação, data/hora, IP, observação). | Nenhuma validação de conteúdo. No controller, só `SaasAdmin`. | `ApiResponse` |
| `Update(dto)` | Altera um log existente. | "Log de acesso não encontrado." se não achar. Controller: só `SaasAdmin`. | `ApiResponse` |
| `Delete(id)` | Exclui um log. | Mesmo "não encontrado". Controller: só `SaasAdmin`. | `ApiResponse` |

---

#### AdminOverviewApp

**Responsabilidade**: painel do back-office do SaaS (somente leitura). Normaliza o período e repassa as agregações ao repositório. O controller inteiro exige `SaasAdmin`.

**Dependências injetadas**: `IAdminOverviewRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetKpis(period)` | Indicadores gerais da plataforma. | `NormalizePeriod`: aceita só `30d`, `90d`, `12m` (sem espaços, minúsculas); vazio ou inválido vira `90d`. | `ApiResponse` (KPIs em `Data`) |
| `GetRevenueTrend(period)` | Série de evolução da receita. | Mesmo `NormalizePeriod`. | `ApiResponse` |
| `GetSubscriptionMovement(period)` | Entradas e saídas de assinaturas. | Mesmo `NormalizePeriod`. | `ApiResponse` |
| `GetRevenueByPlan(period)` | Receita por plano. | Mesmo `NormalizePeriod`. | `ApiResponse` |
| `GetSubscriptionStatus()` | Distribuição atual das assinaturas por status. | Sem período. | `ApiResponse` |
| `GetInstitutions(search, status, planId, sort, page, perPage)` | Lista paginada de instituições com busca, filtros e ordenação. | Padrões `page = 1` e `perPage = 10` quando nulos. | `ApiResponse` |
| `GetPlans()` | Lista de planos para os filtros do painel. | — | `ApiResponse` |

---

#### AppointmentApp

**Responsabilidade**: agendamentos dos acolhidos (consultas, exames etc.), sempre na instituição do usuário logado.

**Dependências injetadas**: `IAppointmentRepository repo`, `IPatientRepository patientRepository`, `ICurrentUserServiceContext currentUserService`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAllAppointment()` | Lista no formato de listagem. | Filtro global por instituição. | `List<AppointmentListDTO>` |
| `GetById(id)` | Busca por Id. | — | `AppointmentDTO?` |
| `Create(dto)` | Cria o agendamento. | `PatientId <= 0` → "Paciente não informado"; sem instituição no token → recusa; busca o acolhido e exige `patient.InstitutionId == institutionId` ("Paciente não encontrado para a instituição do usuário logado."). `InstitutionId` vem **sempre** do token. `UserId` e `Status` vêm do DTO, sem validação. | `ApiResponse` |
| `Update(dto)` | Atualiza acolhido, tipo, data/hora, responsável, status e observações. | "Agendamento não encontrado"; se trocar de acolhido, o novo precisa existir no filtro (`_patientRepository.Any`). Não altera `UserId` nem `InstitutionId`. Nenhuma regra de transição de status. | `ApiResponse` |
| `Delete(id)` | Exclui. | "Agendamento não encontrado."; **não** apaga pagamentos ligados antes (FK `Restrict` → erro genérico se houver pagamento). | `ApiResponse` |
| `GetPagedAppointmentByFilter(filter)` | Repassa ao repositório. | — | `PagedAppointmentDTO` |

---

#### AuthApp

**Responsabilidade**: autenticação (login com JWT), validação da sessão a cada requisição e o fluxo "esqueci minha senha" por código enviado por e-mail.

**Dependências injetadas**: `ILoginAccountRepository loginAccountRepository`, `IConfiguration configuration` (seção `Jwt`), `ILoginAttemptGuard attemptGuard`, `IEmailSender emailSender`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `Login(dto)` | Autentica por e-mail e senha. | E-mail ou senha vazios → "E-mail ou senha inválidos.". Consulta `_attemptGuard.GetRemainingLockout`: se bloqueado → "Muitas tentativas de login. Tente novamente em N minuto(s).". Senha conferida com **BCrypt** (`BCrypt.Net.BCrypt.Verify`); se o e-mail não existe, compara com um `DummyHash` fixo para gastar o mesmo tempo (evita descobrir contas pelo tempo de resposta). Falha → `RegisterFailure` e a mesma mensagem neutra. Sucesso → `Reset` das tentativas; conta inativa → "Usuário inativo." (só revelado a quem acertou a senha); grava `LastLogin = DateTime.Now`; gera o JWT. | `ApiResponse` (`Data` = `LoginResponseDTO` com `UserId`, `Email`, `Name`, `UserType`, `InstitutionId`, `Token`) |
| `RequestPasswordReset(dto)` | Passo 1 do "esqueci minha senha". | Resposta **sempre** neutra ("Se o e-mail estiver cadastrado, você receberá um código..."), exista a conta ou não. Só para conta existente **e ativa**: gera código de 6 dígitos com `RandomNumberGenerator.GetInt32(0, 1_000_000)`, guarda só o **SHA-256** em hex (`PasswordResetTokenHash`) e a validade de **15 minutos** (`PasswordResetTokenExpiresAt`, em UTC), e envia e-mail HTML pelo `IEmailSender` (SMTP). O código nunca volta ao cliente. | `ApiResponse` |
| `ResetPassword(dto)` | Passo 2: valida o código e troca a senha. | Campos vazios → "Código ou nova senha inválidos."; nova senha passa pelo `PasswordValidator`. Compara os hashes com `CryptographicOperations.FixedTimeEquals` (tempo constante), exige validade não vencida e conta ativa; senão "Código inválido ou expirado. Solicite um novo.". Grava a nova senha com BCrypt, **apaga o código** (uso único) e chama `_attemptGuard.Reset` para liberar bloqueio de login. | `ApiResponse` |
| `IsSessionValid(principal)` | Chamado pelo `OnTokenValidated` do JWT no `Program.cs`, a cada requisição autenticada. | Lê `UserId` do token, busca a conta e exige: existir, estar `Active`, `UserType` igual à claim `Role` (comparação `Ordinal`) e `InstitutionId` igual ao do token. Qualquer diferença derruba a sessão na hora (conta desativada, papel trocado, instituição trocada), sem esperar o token expirar. | `bool` |
| `GenerateJwtToken(user)` (privado) | Monta o token. | Assinatura **HMAC-SHA256** com chave simétrica `Jwt:Key`; `Issuer`/`Audience` da configuração; validade `Jwt:ExpiresInMinutes` (padrão 60; `appsettings.json` usa 60). Claims: `UserId`, `ClaimTypes.Email`, `ClaimTypes.Role` (= `UserType`) e `institutionId` (string vazia para o admin da plataforma, que não tem instituição). | `string` |

Métodos privados auxiliares: `GenerateResetCode` (6 dígitos, `"D6"`), `HashCode` (SHA-256 → hex), `BuildResetEmailBody` (HTML com saudação e validade).

Observações para a banca: (a) o hash de senha é **BCrypt** (fator padrão da biblioteca), não PBKDF2; o SHA-256 é usado só no código de redefinição. (b) A proteção de força bruta é dupla: por e-mail no `LoginAttemptGuard` e por IP no rate limiter "login" do `Program.cs` (10 requisições/minuto por IP, janela fixa, HTTP 429), aplicado com `[EnableRateLimiting("login")]` em Login, RequestPasswordReset e ResetPassword. (c) O código de redefinição **não** tem contador de tentativas próprio: só o limite por IP o protege. (d) `Login` não faz `Trim()` no e-mail, mas `RequestPasswordReset` e `ResetPassword` fazem.

---

#### AvailablePermissionApp

**Responsabilidade**: catálogo de permissões disponíveis (nome, descrição, módulo, ativa).

**Dependências injetadas**: `IAvailablePermissionRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista tudo (`GetAllReadOnly`). | Sem filtro de instituição (catálogo global). | `List<AvailablePermission>` |
| `GetById(id)` | Busca por Id. | — | `AvailablePermission?` |
| `Create(dto)` | Cadastra. | Sem validação de nome ou duplicidade. Mensagem "AvailablePermission criado com successo" (em inglês e com erro de grafia). Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = entidade) |
| `Update(dto)` | Atualiza nome, descrição, módulo e `Active`. | "AvailablePermission não encontrado". Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = entidade) |
| `Delete(id)` | Exclui. | "Permissão não encontrada.". Controller: só `SaasAdmin`. | `ApiResponse` |

---

#### BloodTypeApp

**Responsabilidade**: tabela de apoio dos tipos sanguíneos (A+, O− etc.). O `BloodTypeController` não tem `[Authorize]` e só expõe as duas leituras.

**Dependências injetadas**: `IBloodTypeRepository bloodTypeRepository`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetBloodTypeById(id)` | Devolve uma lista com o tipo do Id. | Lista vazia se não existir (por isso o `NotFound` do controller nunca acontece). | `List<BloodType>` |
| `GetAllBloodIllness()` | Lista todos os tipos (o nome diz "Illness", mas são tipos sanguíneos). | — | `ApiResponse` (`Data` = lista) |
| `CreateBloodType(dto)` | Cadastra com o `Id` e o `Name` do DTO. | Nenhuma validação. **Usado só em testes**: nenhum controller chama. | `ApiResponse` |
| `DeleteIllness(dto)` | Exclui o tipo cujo `Id` vem no DTO. | "Tipo sanguíneo não encontrado.". **Usado só em testes**. | `ApiResponse` |

---

#### ClinicalConditionApp

**Responsabilidade**: catálogo **único** (de todas as instituições) de condições clínicas (nome, descrição, tipo). Leitura para todos os usuários logados; escrita só para o admin da plataforma (policy no controller).

**Dependências injetadas**: `IClinicalConditionRepository clinicalConditionRepository`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetClinicalConditionByFilter(filter)` | Repassa ao repositório. | — | `PagedClinicalConditionDTO` |
| `GetAll()` | Lista o catálogo. | — | `List<ClinicalCondition>` |
| `GetById(id)` | Busca por Id. | — | `ClinicalCondition?` |
| `Create(dto)` | Cadastra. | Sem checagem de nome duplicado. Controller: só `SaasAdmin`. | `ApiResponse` |
| `Update(dto)` | Atualiza nome, descrição e tipo. | "Condição clínica não encontrada." (o `<summary>` ainda diz "Clinical condition not found.", que é o texto antigo). Controller: só `SaasAdmin`. | `ApiResponse` |
| `Delete(id)` | Exclui. | Não checa vínculos com acolhidos: se houver `PatientClinicalCondition` usando a condição, a FK `Restrict` gera o erro genérico. Controller: só `SaasAdmin`. | `ApiResponse` |

---

#### CurrentUserServiceApp

**Responsabilidade (pretendida)**: ler `UserId` e `InstitutionId` do token pela `IHttpContextAccessor`. Na prática é **código morto**: implementa `ICurrentUserService`, que não é injetada em nenhum lugar, e a classe não é registrada no DI. Quem faz esse papel de verdade é `CurrentUserServiceContext` (`SistemaDeCadastro/Services/CurrentUserServiceContext.cs`).

**Dependências injetadas**: `IHttpContextAccessor httpContextAccessor`.

| Membro | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `UserId` (propriedade) | Lê a claim `UserId`. | **Bug**: quando o `TryParse` dá certo, faz `return UserId;` (a própria propriedade) em vez de `userId`, o que daria recursão infinita (`StackOverflowException`). O próprio `<summary>` avisa. Como a classe não é usada, o bug nunca roda. | `long?` |
| `InstitutionId` (propriedade) | Lê a claim `institutionId`. | Correto, mas só aceita esse nome de claim (o `CurrentUserServiceContext` aceita três nomes). | `long?` |

---

#### DepartmentApp

**Responsabilidade**: setores/departamentos da instituição (usados para lotar funcionários).

**Dependências injetadas**: `IDepartmentRepository departmentRepository`, `ICurrentUserServiceContext currentUserService`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista os departamentos da instituição. | Filtro global. | `List<Department>` |
| `GetById(id)` | Busca por Id. | — | `Department?` |
| `Create(dto)` | Cria com nome e descrição. | Sem instituição no token → recusa; `InstitutionId` vem do token. Sem checagem de nome duplicado. | `ApiResponse` |
| `Update(dto)` | Atualiza nome e descrição. | "Departamento não encontrado.". | `ApiResponse` |
| `Delete(id)` | Exclui. | Não checa funcionários lotados (FK `Restrict` → erro genérico se houver). | `ApiResponse` |
| `GetDepartmentByFilter(filter)` | Repassa ao repositório. | — | `PagedDepartmentDTO` |

---

#### EmployeeApp

**Responsabilidade**: cadastro de funcionários da instituição (nome, CPF, cargo, telefone, e-mail, departamento).

**Dependências injetadas**: `IEmployeeRepository employeeRepository`, `IDepartmentRepository departmentRepository`, `ICurrentUserServiceContext currentUserService`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista os funcionários. | Filtro global. | `List<Employee>` |
| `GetById(id)` | Busca por Id. | — | `Employee?` |
| `Create(dto)` | Cadastra. | Sem instituição → recusa; `DepartmentId` **obrigatório** ("Departamento do funcionário é obrigatório."); o departamento precisa ser visível pelo filtro (`DepartmentIsVisible` → `_departmentRepository.Any`); `CpfValidator` e `PhoneValidator` quando preenchidos; grava só dígitos; `AdmissionDate = DateTime.Now` (não vem do DTO); `InstitutionId` do token. Não checa CPF duplicado. | `ApiResponse` |
| `Update(dto)` | Atualiza nome, CPF, cargo, telefone, e-mail e departamento. | "Funcionário não encontrado."; mesmo `DepartmentIsVisible` (aqui departamento nulo é **aceito**, diferente do Create); CPF e telefone validados. | `ApiResponse` |
| `Delete(id)` | Exclui. | Antes chama `_employeeRepository.HasDependencies(id)` (vínculos acolhido-funcionário, medicamentos programados em que é responsável, administrações registradas); se houver → "Não é possível excluir o funcionário: ele está vinculado a...". | `ApiResponse` |
| `GetEmployeeByFilter(filter)` | Repassa ao repositório. | — | `PagedEmployeeDTO` |

---

#### InstitutionApp

**Responsabilidade**: cadastro das instituições clientes do SaaS (os "tenants").

**Dependências injetadas**: `IInstitutionRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `Create(dto)` | Cadastra nome, CNPJ, e-mail, telefone, ativa. | `PhoneValidator` quando preenchido; telefone sem máscara; `CreatedAt = DateTime.Now`. **CNPJ não é validado** (não existe `CnpjValidator`) nem checado por duplicidade. Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = instituição) |
| `Update(dto)` | Atualiza os mesmos campos. | "Instituição não encontrada."; telefone validado. Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = instituição) |
| `Delete(id)` | Exclui. | Não checa acolhidos, contas ou assinaturas ligados (FK `Restrict` → erro genérico). Controller: só `SaasAdmin`. | `ApiResponse` |
| `GetById(id)` | Busca por Id. | `Success = true` com `Data = null` se não existir. A entidade não tem filtro global: quem impede ler outra instituição é `InstitutionController.CanAccessInstitution`. | `ApiResponse` |
| `GetAll()` | Lista todas. | Controller: só `SaasAdmin`. | `ApiResponse` |

---

#### InternalAssistantApp

**Responsabilidade**: o "assistente interno" da tela de medicação. Responde perguntas em texto sobre medicamentos atrasados, medicamentos de um acolhido, administrações do dia e resumo do dia.

**Importante para a banca**: **não há IA nem chamada HTTP**. Não existe provedor, modelo, chave de API ou configuração externa. É um classificador por **palavras-chave** (`string.Contains`) sobre o texto normalizado, seguido de consultas LINQ no banco e montagem da resposta com `StringBuilder`. Nenhum dado sai do servidor.

**Dependências injetadas**: `SistemaDeCadastroContext _context` (o DbContext direto, sem repositório). O `IInternalAssistantRepository` está registrado no `Program.cs`, mas esta App não o usa.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `Ask(dto)` | Ponto de entrada (`dto.Question`, `dto.PatientId`, `dto.ReferenceDate`). | Pergunta vazia → "Informe uma pergunta para o assistente.". Normaliza o texto (`NormalizeText`) e escolhe nesta ordem: (1) `IsDelayedMedicinesQuestion` → atrasados; (2) `dto.PatientId != 0` → medicamentos do acolhido; (3) `IsTodayAdministrationsQuestion`; (4) `IsDailySummaryQuestion`; (5) resposta padrão "Ainda não consigo responder essa pergunta...". | `ApiResponse` (`Data` = texto da resposta) |
| `AnswerDelayedMedicinesQuestion` (privado) | Lista as doses atrasadas do dia. | Data = `ReferenceDate` ou hoje. Pega as prescrições com `AdministrationTime` e vigentes (`StartDate`/`EndDate`), mantém as com horário já passado e tira as que têm administração no dia com o **mesmo acolhido e o mesmo horário** (`TimeOfDay` exato). Mostra acolhido, medicamento, dosagem, horário, minutos de atraso e responsável. | `string` |
| `AnswerPatientMedicineQuestion` (privado) | Lista os medicamentos do acolhido. | `PatientId` nulo → "Selecione um acolhido...". Junta prescrição, medicamento, condição clínica e funcionário responsável (left join). | `string` |
| `AnswerTodayAdministrationsQuestion` (privado) | Lista as administrações registradas no dia. | Filtra `AdministeredDateTime.Date == today`, ordena por horário; mostra horário previsto e administrado, status e funcionário. | `string` |
| `AnswerDailySummaryQuestion` (privado) | Resumo do dia. | Totais de programados, administrados, atrasados e agendamentos do dia, mais os 5 próximos medicamentos e os 5 primeiros agendamentos. | `string` |
| `IsDelayedMedicinesQuestion` / `IsTodayAdministrationsQuestion` / `IsDailySummaryQuestion` (privados) | Palavras-chave. | Ex.: "atrasado"; "administrados hoje"; "resumo do dia", "situacao de hoje". | `bool` |
| `IsPatientMedicineQuestion` (privado) | Palavras-chave do acolhido. | **Nunca é chamado** (`Ask` decide pelo `PatientId`); além disso uma das frases tem maiúscula e acento e nunca casaria com o texto normalizado. | `bool` |
| `NormalizeText` (privado) | Minúsculas, decomposição Unicode `FormD`, remove `NonSpacingMark` (acentos e cedilha) e recompõe em `FormC`. | — | `string` |

"Guardrails" reais: só responde aos quatro tipos de pergunta acima; as consultas passam pelos filtros globais do contexto (cada instituição só vê os próprios dados; o admin da plataforma veria todos); todas as consultas são `AsNoTracking` (só leitura).

Problemas encontrados:
- `dto.PatientId` é `long?`. Com `PatientId = null`, `null != 0` é **verdadeiro**, então o fluxo cai em "medicamentos do acolhido" e responde "Selecione um acolhido...". As respostas de "administrações de hoje" e "resumo do dia" só aparecem se o cliente mandar `PatientId = 0` explicitamente.
- Usa `DateTime.Now` (relógio do servidor; UTC no Cloud Run), enquanto `MedicationAdministrationApp` usa `DateTimeUtils.NowSaoPaulo()`. Em produção, o "atrasado" pode ficar 3 horas fora do horário local.
- Os atrasados descontam a administração só por acolhido e horário (não pelo medicamento). No resumo do dia, a contagem de atrasados nem desconta o que já foi administrado (o próprio `<summary>` avisa).

---

#### LoginAccountApp

**Responsabilidade**: contas de acesso (usuários do sistema). `LoginAccount` não tem `HasQueryFilter` (o comentário da classe explica: um filtro global faria sumir os `Include` de agendamentos, pagamentos e logs), então o isolamento entre instituições é feito **aqui**, por perfil.

**Dependências injetadas**: `ILoginAccountRepository repo`, `ICurrentUserServiceContext currentUser`.

Regras de perfil (propriedades privadas):

| Regra | Definição no código |
|---|---|
| `IsAdmin` | `Role` igual a `"Administrador"` (constante `AdminRole`, sem diferenciar maiúsculas). |
| `IsPlatformAdmin` | `_currentUser.IsPlatformAdmin` (Administrador **sem** instituição). |
| `IsInstitutionAdmin` | `IsAdmin` **e** com `InstitutionId`. |
| `IsOwnAccount(conta)` | `conta.UserId == UserId` do token. |
| `CanManage(conta)` | Admin da plataforma, ou admin de instituição e a conta é da mesma instituição. Permite mudar papel/status/senha e excluir. |
| `CanView(conta)` | `CanManage` ou a própria conta. |

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista contas conforme o perfil. | Admin da plataforma: todas; admin de instituição: as da instituição; demais: só a própria; sem `UserId`: lista vazia. Projeta em `LoginAccountDTO` (**nunca** devolve `PasswordHash`). | `List<LoginAccountDTO>` |
| `GetById(id)` | Busca uma conta. | `null` se não existir ou se `!CanView`. | `LoginAccountDTO?` |
| `Create(dto)` | Cria uma conta. | Só `IsAdmin` ("Somente administradores podem criar contas de acesso."); e-mail e senha obrigatórios; `PasswordValidator`; `Nome` obrigatório; **e-mail único** (`FindBy(l => l.Email == entity.Email)` → "Já existe uma conta com este email."). Instituição: admin de instituição cria **sempre** na própria; admin da plataforma escolhe (`InstitutionId` 0/nulo = sem instituição). Senha com **BCrypt** (`HashPassword`). `Id` e `UserId` recebem o mesmo valor de `_repo.GetNextAccountId()` (máximo entre `Id` e `UserId` + 1). Nasce `Active = true`. `UserType` vem do DTO sem validação. | `ApiResponse` (`Data` = objeto anônimo sem senha) |
| `Update(dto)` | Atualiza uma conta. | `!CanView` → "Conta não encontrada."; só altera campos enviados (nulo/vazio mantém o atual); e-mail novo precisa ser único (`Any(l => l.Email == newEmail && l.Id != existing.Id)`). `UserType`, `Active` e nova senha (com `PasswordValidator` + BCrypt) **só** se `CanManage`. O próprio usuário (tela de perfil) só muda nome e e-mail. Não deixa mudar a instituição nem o `LastLogin`. | `ApiResponse` (`Data` = `LoginAccountDTO`) |
| `Delete(id)` | Exclui. | `!CanManage` → "Conta não encontrada." (não revela que existe). | `ApiResponse` |

Observação: `IsAdmin` compara com a constante "Administrador", mas `IsPlatformAdmin` usa os papéis configuráveis de `AdminBackoffice:Roles`. Se a configuração mudar o nome do papel, as duas regras divergem.

---

#### LoginAttemptGuard

**Responsabilidade**: proteção contra força bruta **por e-mail**. É o único componente da pasta APP registrado como **singleton**, porque guarda estado entre requisições no `IMemoryCache`.

**Dependências injetadas**: `IMemoryCache cache`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetRemainingLockout(email)` | Diz quanto falta para desbloquear. | `null` se não houver registro, se não estiver bloqueado ou se o bloqueio já venceu. | `TimeSpan?` |
| `RegisterFailure(email)` | Conta uma senha errada. | Ao chegar a `MaxFailedAttempts = 5`, define `LockedUntil = agora + 15 min` (`LockoutDuration`) e zera o contador. O incremento fica dentro de `lock (attempts)`. A entrada no cache expira 15 minutos após a **última** falha. As falhas contam **também para e-mail inexistente** (o bloqueio não revela quais contas existem). | `void` |
| `Reset(email)` | Apaga falhas e bloqueio. | Chamado após login correto e após `ResetPassword`. | `void` |
| `Key(email)` (privado) | Chave do cache. | `"login-attempts:" + email.Trim().ToLowerInvariant()`: "A@x.com" e "a@x.com" contam juntos. | `string` |

Limitação (comentada no código): o estado fica **na memória de cada instância** da API. No Cloud Run, com várias instâncias ou após reinício, a contagem não é compartilhada e zera.

---

#### MaintenanceApp

**Responsabilidade**: limpezas **globais** (todas as instituições) e o resumo de quantos registros existem. São operações destrutivas e irreversíveis, exclusivas do administrador da plataforma.

**Dependências injetadas**: `IMaintenanceRepository repo`, `ICurrentUserServiceContext currentUser`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetSummary()` | Conta os registros de cada tabela operacional, somando todas as instituições. | Passa por `Run` (checagem de perfil). | `ApiResponse` (`Data` = `MaintenanceCountsDTO`) |
| `DeleteAllPatients()` | Apaga todos os acolhidos e seus dependentes. | `Run` + `_repo.DeleteAllPatients(UserId, IpAddress)`. No repositório: transação única; ordem filhos → pais (administrações, medicamentos programados, condições do acolhido, pagamentos, agendamentos, vínculos acolhido-funcionário, responsáveis, acolhidos); antes, esvazia as tabelas legadas `atendimentos` e `acolhido_doenca` se existirem; `ExecuteDeleteAsync` com `IgnoreQueryFilters()`; grava um `AccessLog` explícito com as contagens. Mensagem: "Exclusão concluída: N acolhido(s) e M registro(s) dependente(s) removido(s).". | `ApiResponse` (`Data` = contagens) |
| `ResetSystemData()` | Zera os dados operacionais. | Igual ao anterior e, depois, apaga também funcionários, departamentos e medicamentos. **Mantém** contas de acesso, instituições, planos, assinaturas e cadastros de apoio (tipos sanguíneos, condições clínicas, permissões). | `ApiResponse` |
| `Run(operation)` (privado) | Parte comum. | **Defesa em profundidade**: além do `[Authorize(Policy = "SaasAdmin")]` no controller, recusa se `!_currentUser.IsPlatformAdmin` ("Apenas o administrador da plataforma pode executar esta operação."). Em exceção, limpa `Data` e usa `ApiErrors.From`. A transação do repositório desfaz tudo se uma etapa falhar. | `ApiResponse` |

---

#### MedicationAdministrationApp

**Responsabilidade**: registro de cada dose dada (ou não dada) de um medicamento programado, além dos lembretes de próximas doses e do relatório diário.

**Dependências injetadas**: `IMedicationAdministrationRepository`, `IMedicinePatientClinicalConditionRepository`, `IPatientRepository`, `IEmployeeRepository`.

`ValidateReferences(mpccId, patientId, employeeId)` (privado): o acolhido precisa ser visível pelo filtro; o medicamento programado precisa existir **e pertencer a esse acolhido** (`m.PatientClinicalCondition.PatientId == patientId`); o funcionário, se informado, precisa ser da instituição.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetById(id)` | Lista com a administração do Id. | Lista vazia se não existir. | `List<MedicationAdministration>` |
| `GetMedicationAdministrationByFilter(filter)` | Histórico paginado. | Repassa ao repositório. | `PagedMedicationAdministrationDTO` |
| `GetMedicationAdministrationByStatus(status)` | Filtra por status. | **Código morto na App**: nenhum controller chama (só o método do repositório tem teste). | `List<MedicationAdministration>` |
| `GetMedicineReminders()` | Lembretes das próximas doses. | Cálculo no repositório. | `List<MedicineReminderDTO>` |
| `GetDailyMedicationReport(date, patientId)` | Relatório diário (opcionalmente de um acolhido). | Cálculo no repositório. | `List<DailyMedicationReportItemDTO>` |
| `Create(dto)` | Registra uma administração. | `ValidateReferences`. Relógio: `DateTimeUtils.NowSaoPaulo()` (horário de São Paulo, independente do fuso do servidor). Horário previsto: se vier vazio (`default`) ou à meia-noite, usa a data (ou hoje) + `AdministrationTime` da prescrição; sem horário na prescrição e sem data, usa agora. **Anti-duplicidade**: mesma prescrição + mesmo acolhido com `ScheduledDateTime` dentro do mesmo minuto → "Já existe esse medicamento cadastrado nesse horário." com `IsBusinessExcpetion = true`. Status padrão "Administrado". Se `MedicationStatus.IsNotAdministered(status)` (ex.: "Não administrado", "Cancelado", "Canceled"), `AdministeredDateTime = null`, para não contar como dose dada nos lembretes e no relatório; senão usa o valor do DTO ou agora. `CreatedAt = now`. | `ApiResponse` |
| `Update(dto)` | Atualiza uma administração. | "Administração de medicamento não encontrada."; `ValidateReferences`; copia os campos do DTO como vierem (inclusive `ScheduledDateTime`); mantém a regra de `AdministeredDateTime = null` para dose não administrada. **Não** checa duplicidade nem usa o horário de São Paulo. | `ApiResponse` |
| `Delete(id)` | Exclui. | "Administração de medicamento não encontrada." (o filtro de instituição garante que só acha as da própria instituição). | `ApiResponse` |

Não existe máquina de estados: o status é texto livre escolhido pelo usuário. A única regra derivada dele é zerar `AdministeredDateTime`.

---

#### MedicineApp

**Responsabilidade**: catálogo de medicamentos **da instituição** (nome, descrição, dosagem, via de administração).

**Dependências injetadas**: `IMedicineRepository medicineRepository`, `ICurrentUserServiceContext currentUserService`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista os medicamentos da instituição. | Filtro global. | `List<Medicine>` |
| `GetMedicineId(id)` | Lista com o medicamento do Id. | Lista vazia se não existir. | `List<Medicine>` |
| `GetMedicineByAnyValorString(texto)` | Chama a busca por texto e **descarta o resultado** (`Task` sem valor). | **Não está na interface** `IMedicineApp` e ninguém chama: código morto. | `Task` |
| `CreateMedicine(dto)` | Cadastra. | Sem instituição → recusa; `InstitutionId` do token; `Description` nula vira `""`. Sem checagem de nome duplicado (a deduplicação por nome só existe em `MedicinePatientClinicalConditionApp.Create`). | `ApiResponse` |
| `UpdateMedicine(dto)` | Atualiza nome, descrição, dosagem e via. | "Medicamento não encontrado.". | `ApiResponse` |
| `DeleteMedicine(dto)` | Exclui pelo `Id` do DTO. | "Medicamento não encontrado."; se `IsInUse` (existe prescrição usando) → "Não é possível excluir o medicamento: ele está programado para um ou mais acolhidos.". | `ApiResponse` |
| `GetMedicineByFilter(filter)` | Repassa ao repositório. | — | `PagedMedicineDTO` |

---

#### MedicinePatientClinicalConditionApp

**Responsabilidade**: o "medicamento programado" (prescrição), ou seja, um medicamento ligado a uma condição clínica de um acolhido, com dosagem, frequência, horário, responsável e período de vigência. É a App com a regra de criação mais longa.

**Dependências injetadas**: `IMedicinePatientClinicalConditionRepository repo`, `IPatientRepository`, `IMedicineRepository`, `IClinicalConditionRepository`, `IPatientClinicalConditionRepository`, `IEmployeeRepository`, `IMedicationAdministrationRepository`, `ICurrentUserServiceContext`.

`ValidateReferences(medicineId, pccId, employeeId)` (privado): cada id diferente de 0 precisa existir no filtro da instituição (medicamento, condição do acolhido, funcionário responsável). Id 0 = "não informado" (será criado).

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista as prescrições da instituição. | Filtro global (via acolhido). | `List<MedicinePatientClinicalCondition>` |
| `GetById(id)` | Busca por Id. | — | `MedicinePatientClinicalCondition?` |
| `Create(dto)` | Cria a prescrição, criando ou reaproveitando o que faltar. | **Valida tudo antes de gravar**: `ValidateReferences`; se vai criar o vínculo (`PatientClinicalConditionDTO.Id == 0`), o acolhido precisa ser da instituição; usuário que **não** é admin da plataforma não pode criar condição nova no catálogo: precisa existir uma com o mesmo nome ("Condição clínica não cadastrada. Peça ao administrador da plataforma para cadastrá-la."). Depois: (1) medicamento: usa o Id ou reaproveita um da instituição com o **mesmo nome** (sem diferenciar maiúsculas, com `Trim`); senão cria com o `InstitutionId` do token; (2) condição: usa o Id ou reaproveita pelo nome; senão cria (só o admin da plataforma chega aqui); (3) vínculo acolhido + condição: reaproveita se já existir, senão cria com `DiagnosisDate = DateTime.Now`; (4) **anti-duplicidade**: mesmo vínculo + mesmo medicamento + mesmo `AdministrationTime` → "Já existe esse medicamento cadastrado nesse horário." (`IsBusinessExcpetion = true`). Sem transação: se falhar no meio, o que já foi criado fica. | `ApiResponse` (`Data` = Id da prescrição) |
| `Update(dto)` | Atualiza todos os campos. | "Medicamento programado não encontrado."; `ValidateReferences`. **Não** checa duplicidade de horário (diferente do Create). | `ApiResponse` |
| `Delete(id)` | Exclui a prescrição. | "Medicamento programado não encontrado."; na **mesma transação** (`_patientRepository.ExecuteInTransaction`) apaga antes as administrações dela (FK `Restrict`) e depois a prescrição. | `ApiResponse` |
| `DeleteAllScheduledMedicinesGlobal()` | Limpeza global de todas as prescrições e administrações de todas as instituições. | Controller com `SaasAdmin` e, de novo na App, `!IsPlatformAdmin` → recusa. Em transação: `DeleteAllGlobal` das administrações, depois das prescrições, e `LogGlobalCleanup` grava o log (o `ExecuteDelete` não passa pela auditoria automática). | `ApiResponse` (`Data` = `{ programadosRemovidos, administracoesRemovidas }`) |
| `GetByPatientClinicalConditionId(pccId)` | Prescrições de um vínculo. | Repassa ao repositório. | `List<MedicinePatientClinicalCondition>` |
| `GetMedicinePatientClinicalConditionByFilter(filter)` | Repassa ao repositório. | — | `PagedMedicinePatientClinicalConditionDTO` |

Detalhe: na etapa 2.1, `entity.ClinicalConditionDTO.Name` é lido sem `?.`. Se o admin da plataforma mandar `ClinicalConditionDTO` nulo, ocorre `NullReferenceException` e a resposta é o erro genérico.

---

#### MedicinePatientIllnessHistoricApp

**Responsabilidade (pretendida)**: histórico de "medicamento por doença do acolhido", resto do modelo antigo (antes de "condição clínica"). **Não está registrada no DI**, nenhum controller a usa e seu repositório (`IMedicinePatientIllnessHistoricRepository`) também não está registrado: é código morto.

**Dependências injetadas**: `IMedicinePatientIllnessHistoricRepository`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetMedicinePatientIllnessHistoricById(id)` | Lista com o registro do Id. | — | `List<MedicinePatientIllnessHistoric>` |
| `CreateMedicinePatientIllnessHistoric(dto)` | Cria com `Id` e `IdMedicinePatientIllness`. | **Bug**: nunca marca `Success = true`, mesmo gravando. | `ApiResponse` |
| `UpdateMedicinePatientIllnessHistoric(dto)` | Atualiza `IdMedicinePatientIllness`. | **Bugs**: não marca `Success = true`; Id inexistente gera `NullReferenceException` (tratada pelo catch). | `ApiResponse` |

---

#### PatientApp

**Responsabilidade**: o acolhido (paciente) e a "ficha" dele. Cadastro e edição em uma única chamada que também mexe em responsáveis, condições clínicas e medicamentos programados, além da exclusão completa com dependentes.

**Dependências injetadas**: `IPatientRepository`, `IResponsibleRepository`, `IPatientEmployeeRepository`, `IPatientClinicalConditionRepository`, `IAppointmentRepository`, `IPaymentRepository`, `IMedicinePatientClinicalConditionRepository`, `IMedicineRepository`, `ICurrentUserServiceContext`, `IEmployeeRepository`. Observação: `_appointmentRepository` e `_paymentRepository` são atribuídos no construtor mas **nunca usados** (a exclusão de agendamentos e pagamentos é feita dentro de `DeletePatientWithDependencies` no repositório), e `_patientEmployeeRepository` também não é usado em nenhum método.

`ValidateMedicineReferences(itens)` (privado): para cada medicamento programado enviado, o `MedicineId` (se ≠ 0) e o `ResponsibleEmployeeId` (se > 0) precisam ser da instituição.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAllPatients()` | Lista os acolhidos. | Filtro global. | `List<Patient>` |
| `GetPatientById(id)` | Lista com o acolhido do Id. | — | `List<Patient>` |
| `FilterPatient(filter)` | Paginação/filtro. | Repassa ao repositório. | `PagedPatientDTO` |
| `DetailsPatient(id)` | Ficha completa. | Repassa ao repositório. | `DetailsPatientDTO?` |
| `CreatePatient(dto)` | Cadastra o acolhido e os dependentes. | Sem instituição → recusa. CPF (se vier): `CpfValidator`, normaliza e é **único por instituição** (`FindPatientByCPF(cpf, institutionId)` → "CPF já é atribuido a outro paciente"). Telefones dos responsáveis com `PhoneValidator` **antes** de gravar qualquer coisa; `ValidateMedicineReferences`. Exige `dto.Id == 0` ("Id inválido para criação de paciente."). Grava o acolhido (`CreatedAt = DateTime.Now`, `InstitutionId` do token), depois os responsáveis, as condições (guardando um mapa `ClinicalConditionId → id do vínculo`) e os medicamentos: o medicamento vai para a condição correspondente ou, se não houver, para a **primeira** criada; sem nenhuma condição → "Não é possível cadastrar medicamento sem uma condição clínica associada.". **Sem transação**: nesse erro, o acolhido e os responsáveis já gravados ficam no banco. | `ApiResponse` |
| `UpdatePatient(dto)` | Edita o acolhido e sincroniza os dependentes. | "Paciente não encontrado." (`GetByIdWithRelations`). Valida telefones e referências **antes**. Só altera campos preenchidos (nome, tipo sanguíneo ≠ 0, nascimento, gênero, CPF validado, observações). **Não** checa CPF duplicado na edição. Sincronização: o front manda as listas completas; o que está no banco e não veio é **removido** (lista `null` = não mexe no grupo). Medicamento sem Id que coincide com um existente (mesmo `MedicineId` e `AdministrationTime`) é tratado como o existente (evita duplicar). Recusa remover uma condição que ainda tem medicamentos mantidos ("Remova os medicamentos programados da condição clínica antes de removê-la."); recusa Id de medicamento que não é do acolhido; exige ao menos uma condição se houver medicamentos. `ResponsibleEmployeeId` 0/vazio vira `null`. Tudo dentro de `_patientRepository.ExecuteInTransaction`, terminando com `RemovePatientItems` (que apaga também as administrações dos medicamentos removidos). | `ApiResponse` |
| `DeletePatient(id)` | Exclui o acolhido e tudo o que depende dele. | Busca primeiro pelo filtro ("Acolhido não encontrado."), assim nada é apagado se for de outra instituição. `DeletePatientWithDependencies` apaga em uma transação: administrações, prescrições, condições, pagamentos, agendamentos, vínculos com funcionários, responsáveis e o acolhido. | `ApiResponse` |
| `GetPatientByAny(texto)` | Chama a busca por texto e **descarta o resultado**. | O endpoint `GetPatientByAny` do controller existe e chama, mas não devolve dados: funcionalmente inútil. | `Task` |

---

#### PatientClinicalConditionApp

**Responsabilidade**: vínculo entre um acolhido e uma condição clínica do catálogo (data do diagnóstico, observações).

**Dependências injetadas**: `IPatientClinicalConditionRepository repo`, `IPatientRepository patientRepo`, `IMedicinePatientClinicalConditionRepository medicineRepo`, `IMedicationAdministrationRepository medicationAdministrationRepo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetPatientClinicalConditionByPatientId(id)` | Condições de um acolhido. | Repassa ao repositório. | `List<PatientClinicalConditionDTO>` |
| `GetAll()` | Lista os vínculos. | Filtro via acolhido. | `List<PatientClinicalCondition>` |
| `GetById(id)` | Busca por Id. | — | `PatientClinicalCondition?` |
| `Create(dto)` | Cria o vínculo. | `PatientId <= 0` → "Id do acolhido inválido."; acolhido precisa ser da instituição. `ClinicalConditionId` **não** é validado (se não existir, a FK falha → erro genérico). Não impede vínculo duplicado. | `ApiResponse` |
| `Update(entity)` | Atualiza. | Recebe a **entidade** (não um DTO), mas carrega o registro pelo filtro e copia só os campos, em vez de gravar a entidade recebida. "Condição clínica do acolhido não encontrada."; se trocar de acolhido, o novo precisa ser da instituição. | `ApiResponse` |
| `Delete(id)` | Exclui o vínculo. | Apaga antes as administrações e as prescrições do vínculo (ordem por causa das FKs `Restrict`) e depois o vínculo. **Sem transação** (diferente de `MedicinePatientClinicalConditionApp.Delete`). | `ApiResponse` |
| `GetPatientClinicalConditionByFilter(filter)` | Repassa ao repositório. | — | `PagedPatientClinicalConditionDTO` |

---

#### PatientEmployeeApp

**Responsabilidade**: vínculo de um funcionário responsável por um acolhido (função, início, fim).

**Dependências injetadas**: `IPatientEmployeeRepository repo`, `IPatientRepository patientRepository`, `IEmployeeRepository employeeRepository`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetPagedPatientEmployeeByFilter(filter)` | Repassa ao repositório. | — | `PagedPatientEmployeeDTO` |
| `GetAll()` | Lista os vínculos. | Filtro via acolhido. | `List<PatientEmployee>` |
| `GetById(id)` | Busca por Id. | — | `PatientEmployee?` |
| `Create(dto)` | Cria o vínculo. | `ValidateReferences`: acolhido e funcionário precisam ser da instituição. Não valida `StartDate <= EndDate` nem duplicidade. | `ApiResponse` |
| `Update(dto)` | Atualiza. | "Vínculo não encontrado."; mesma `ValidateReferences`. | `ApiResponse` |
| `Delete(id)` | Exclui. | "Vínculo entre acolhido e funcionário não encontrado.". | `ApiResponse` |

---

#### PaymentApp

**Responsabilidade**: pagamentos ligados a um agendamento (valor, forma, data, status, id de transação externa). Não confundir com `SubscriptionPaymentApp` (pagamento da assinatura do SaaS).

**Dependências injetadas**: `IPaymentRepository repo`, `IAppointmentRepository appointmentRepository`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista os pagamentos. | Filtro via `Appointment.InstitutionId`. | `List<Payment>` |
| `GetById(id)` | Busca por Id. | — | `Payment?` |
| `Create(dto)` | Grava o pagamento. | O agendamento precisa ser da instituição (`_appointmentRepository.Any`). `UserId` vem do DTO (não do token). Sem validação de valor ou status. Nenhuma integração com gateway: `ExternalTransactionId` é só um campo. | `ApiResponse` (`Data` = pagamento) |
| `Update(dto)` | Atualiza. | "Pagamento não encontrado."; se trocar o agendamento, o novo precisa ser da instituição. | `ApiResponse` |
| `Delete(id)` | Exclui. | "Pagamento não encontrado.". | `ApiResponse` |

---

#### PlanApp

**Responsabilidade**: planos de assinatura do SaaS (nome, descrição, preço mensal, limites de acolhidos e de usuários, ativo).

**Dependências injetadas**: `IPlanRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `Create(dto)` | Cadastra. | Sem validação de preço ou limites. Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = plano) |
| `Update(dto)` | Atualiza todos os campos. | "Plano não encontrado.". Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = plano) |
| `Delete(id)` | Exclui. | Não checa assinaturas que usam o plano (FK `Restrict` → erro genérico). Controller: só `SaasAdmin`. | `ApiResponse` |
| `GetById(id)` | Busca por Id. | `Data = null` com `Success = true` se não existir. | `ApiResponse` |
| `GetAll()` | Lista. | — | `ApiResponse` |

Os campos `MaxPatients` e `MaxUsers` **não são aplicados** em nenhuma App: `PatientApp.CreatePatient` e `LoginAccountApp.Create` não consultam o plano nem a assinatura.

---

#### ResponsibleApp

**Responsabilidade**: responsáveis (familiares/contatos) de um acolhido, fora da tela da ficha (que usa `PatientApp`).

**Dependências injetadas**: `IResponsibleRepository responsibleRepository`, `IPatientRepository patientRepository`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista. | Filtro via acolhido. | `List<Responsible>` |
| `GetById(id)` | Busca por Id. | — | `Responsible?` |
| `Create(dto)` | Cadastra. | `PhoneValidator` (se preenchido) e normaliza; acolhido precisa ser da instituição ("Acolhido não encontrado para a instituição do usuário logado."). | `ApiResponse` |
| `Update(dto)` | Atualiza. | Telefone validado; "Responsável não encontrado."; se trocar de acolhido, o novo precisa ser da instituição. Diferente de `PatientApp.UpdatePatient`, aqui **sobrescreve todos os campos** (campo vazio grava vazio). | `ApiResponse` |
| `Delete(id)` | Exclui. | "Responsável não encontrado.". | `ApiResponse` |

---

#### SubscriptionApp

**Responsabilidade**: assinatura de uma instituição em um plano.

**Dependências injetadas**: `ISubscriptionRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetActiveByInstitutionId(institutionId)` | Assinatura ativa da instituição. | Repassa ao repositório. Quem impede consultar outra instituição é o controller (`CanAccessInstitution`). | `ApiResponse` |
| `Create(dto)` | Cria a assinatura. | `StartDate = DateTime.Now`, `EndDate = null`, `Status = "Ativo"` fixo. **Não** valida se instituição e plano existem (a FK falharia → erro genérico) nem impede uma segunda assinatura ativa para a mesma instituição. Mensagem errada: "Pagamento de assinatura criado com sucesso.". Controller: só `SaasAdmin`. | `ApiResponse` (`Data` = assinatura) |
| `Update(dto)` | Atualiza instituição, plano, fim, status, id externo. | Mantém `StartDate` se vier `default`. Status é texto livre (sem regras de transição). Mensagens copiadas de pagamento ("Pagamento não encontrado.", "Pagamento atualizado com sucesso."). Controller: só `SaasAdmin`. | `ApiResponse` |
| `Delete(id)` | Exclui. | Mensagens de "Pagamento". Não checa pagamentos da assinatura. Controller: só `SaasAdmin`. | `ApiResponse` |
| `GetById(id)` | Busca por Id. | Controller: só `SaasAdmin`. | `ApiResponse` |
| `GetAll()` | Lista. | Controller: só `SaasAdmin`. | `ApiResponse` |

---

#### SubscriptionPaymentApp

**Responsabilidade**: pagamentos das assinaturas (valor, forma, status, data, id externo, observações). O controller inteiro exige `SaasAdmin`.

**Dependências injetadas**: `ISubscriptionPaymentRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `Create(dto)` | Registra o pagamento. | Sem validação de `SubscriptionId`, valor ou status; nenhuma integração com gateway (`ExternalPaymentId` é só um campo). | `ApiResponse` (`Data` = pagamento) |
| `Update(dto)` | Atualiza todos os campos. | "Pagamento não encontrado.". | `ApiResponse` |
| `Delete(id)` | Exclui. | "Pagamento não encontrado.". | `ApiResponse` |
| `GetById(id)` | Busca por Id. | `Data = null` se não existir. | `ApiResponse` |
| `GetAll()` | Lista. | — | `ApiResponse` |

---

#### UserPermissionApp

**Responsabilidade**: concessão de permissões (`AvailablePermission`) a usuários. O controller inteiro exige `SaasAdmin`. As permissões **não são consultadas** por nenhuma regra de autorização: a autorização real usa só o papel (`Role`) e a policy `SaasAdmin`.

**Dependências injetadas**: `IUserPermissionRepository repo`.

| Método | O que faz | Regras/validações importantes | Retorno |
|---|---|---|---|
| `GetAll()` | Lista. | — | `List<UserPermission>` |
| `GetById(id)` | Busca por Id. | — | `UserPermission?` |
| `Create(dto)` | Concede. | `Id`, `UserId`, `PermissionId` e `GrantedAt` vêm do DTO (inclusive o `Id`). Sem checagem de duplicidade. | `ApiResponse` |
| `Update(dto)` | Atualiza. | "Permissão do usuário não encontrada.". No `catch`, depois de preencher o erro, refaz um `FindBy` cujo resultado não é usado (consulta inútil). | `ApiResponse` |
| `Delete(id)` | Exclui. | "Permissão do usuário não encontrada.". | `ApiResponse` |

---

## A.4 Repositórios

A camada `SistemaDeCadastro.Infra` tem **1 repositório genérico** (`BaseRepository<T>`) e **25 repositórios específicos** (pasta `Infra/Repository`), cada um com sua interface em `Infra/Interface`. Todos recebem o `SistemaDeCadastroContext` por injeção de dependência e são registrados como `AddScoped` em `SistemaDeCadastro/Program.cs` (uma instância por requisição HTTP, a mesma do `DbContext`). Os repositórios **não fazem controle de instituição manualmente**: quem isola os dados de cada instituição são os filtros globais (`HasQueryFilter`) do contexto (ver A.5.6). Só quatro pontos furam o filtro de propósito com `IgnoreQueryFilters()`: `AdminOverviewRepository`, `MaintenanceRepository` e os dois `DeleteAllGlobal()`.

### A.4.1 BaseRepository / IBaseRepository

Arquivos: `SistemaDeCadastro.Infra/Interface/IBaseRepository.cs` e `SistemaDeCadastro.Infra/Repository/BaseRepository.cs`. Restrição genérica: `where T : class`. O construtor recebe `DbContext` (o tipo base) e lança `ArgumentNullException` se vier nulo. Todos os métodos usam `_context.Set<T>()`, portanto **os filtros globais de `T` são aplicados automaticamente** em toda leitura.

| Método | Assinatura | Chamada EF Core | Chama `SaveChanges`? | Tracking | Observações |
|---|---|---|---|---|---|
| `Create` | `Task Create(T entity)` | `Set<T>().AddAsync(entity)` | Sim, `SaveChangesAsync()` na hora | Entidade passa a ser rastreada (`Added` → `Unchanged`) | O id gerado pelo banco fica na própria entidade. Lança `ArgumentNullException` se `entity` for nulo. |
| `FindBy` | `Task<List<T>> FindBy(Expression<Func<T,bool>>)` | `Set<T>().Where(expr).ToListAsync()` | Não | **Com tracking** | É o "GetById" de fato usado pela maioria das Apps (`FindBy(x => x.Id == id).FirstOrDefault()`), porque a entidade volta rastreada e pode ser alterada e salva. |
| `GetAll` | `Task<List<T>> GetAll()` | `Set<T>().ToListAsync()` | Não | Com tracking | **Usado só em testes** (nenhuma App chama `repo.GetAll()`; as Apps usam `GetAllReadOnly`). |
| `GetAllReadOnly` | `Task<List<T>> GetAllReadOnly()` | `Set<T>().AsNoTracking().ToListAsync()` | Não | **Sem tracking** | Listagens de tela/combos: o EF não guarda cópia de cada linha no ChangeTracker (menos memória/CPU). |
| `Any` | `Task<bool> Any(Expression<Func<T,bool>>)` | `Set<T>().AnyAsync(pred)` | Não | — (gera `SELECT EXISTS`) | Muito usado para validar FKs antes de gravar (ex.: `_patientRepository.Any(p => p.Id == entity.PatientId)`). Como o filtro global se aplica, um id de outra instituição responde `false`. |
| `Delete` | `Task Delete(T entity)` | `Set<T>().Remove(entity)` | Sim | — | Exclusão física (não há soft delete no sistema). |
| `DeleteRange` | `Task DeleteRange(IEnumerable<T>)` | `Set<T>().RemoveRange(entities)` | Sim, um único `SaveChanges` | — | Usado por `PatientClinicalConditionApp` e `MedicinePatientClinicalConditionApp` para apagar dependentes. O parâmetro chama `entity` na interface e `entities` na classe. |
| `Update` | `Task Update(T entity)` | `_context.Entry(entity).State = EntityState.Modified` | Sim | Força `Modified` | Marca **todas** as colunas como alteradas (o `UPDATE` grava todas, não só as que mudaram). Funciona para entidade rastreada (padrão `FindBy` → alterar → `Update`) e para entidade desanexada. |

Consequências importantes para a banca:

- Cada `Create`/`Update`/`Delete` é **um `SaveChanges` próprio** (portanto uma transação própria do banco). Para várias gravações atômicas, o sistema usa `PatientRepository.ExecuteInTransaction` (ver Patient).
- Todo `SaveChanges` passa pelo override de auditoria do contexto (A.5.6), então cada chamada a esses métodos, feita por usuário logado, gera registro em `log_acesso`.
- Em `Program.cs` existe `AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))`, mas **ninguém injeta `IBaseRepository<T>` diretamente**. Além disso, o construtor pede `DbContext`, e `AddDbContext<SistemaDeCadastroContext>` registra apenas o tipo concreto; se alguém injetasse `IBaseRepository<T>`, a resolução falharia. É um registro sem uso.

### A.4.2 Repositórios específicos

Visão geral (classe base, interface e quem consome):

| Repositório | Herda de | Interface herda `IBaseRepository`? | Consumido por (App) |
|---|---|---|---|
| `AccessLogRepository` | `BaseRepository<AccessLog>` | Sim | `AccessLogApp` |
| `AdminOverviewRepository` | `BaseRepository<Institution>` | **Não** (herança inútil) | `AdminOverviewApp` |
| `AppointmentRepository` | `BaseRepository<Appointment>` | Sim | `AppointmentApp`, `PatientApp`, `PaymentApp` (`Any`) |
| `AvailablePermissionRepository` | `BaseRepository<AvailablePermission>` | Sim | `AvailablePermissionApp` |
| `BloodTypeRepository` | `BaseRepository<BloodType>` | Sim | `BloodTypeApp` |
| `ClinicalConditionRepository` | `BaseRepository<ClinicalCondition>` | Sim | `ClinicalConditionApp`, `MedicinePatientClinicalConditionApp` |
| `DepartmentRepository` | `BaseRepository<Department>` | Sim | `DepartmentApp`, `EmployeeApp` (`Any`) |
| `EmployeeRepository` | `BaseRepository<Employee>` | Sim | `EmployeeApp`, `PatientApp`, `PatientEmployeeApp`, `MedicationAdministrationApp`, `MedicinePatientClinicalConditionApp` |
| `InstitutionRepository` | `BaseRepository<Institution>` | Sim | `InstitutionApp` |
| `InternalAssistantRepository` | `BaseRepository<Patient>` | **Interface vazia** | **Ninguém** (o `InternalAssistantApp` usa o `DbContext` direto) |
| `LoginAccountRepository` | `BaseRepository<LoginAccount>` | Sim | `LoginAccountApp`, `AuthApp` |
| `MaintenanceRepository` | **nenhuma** (usa o contexto direto) | Não | `MaintenanceApp` |
| `MedicationAdministrationRepository` | `BaseRepository<MedicationAdministration>` | Sim | `MedicationAdministrationApp`, `MedicinePatientClinicalConditionApp`, `PatientClinicalConditionApp` |
| `MedicinePatientClinicalConditionRepository` | `BaseRepository<MedicinePatientClinicalCondition>` | Sim | `MedicinePatientClinicalConditionApp`, `MedicationAdministrationApp`, `PatientApp`, `PatientClinicalConditionApp` |
| `MedicinePatientIllnessHistoricRepository` | `BaseRepository<MedicinePatientIllnessHistoric>` | Sim | **Ninguém em execução** (não registrado no DI; ver A.8.3) |
| `MedicineRepository` | `BaseRepository<Medicine>` | Sim | `MedicineApp`, `PatientApp`, `MedicinePatientClinicalConditionApp` |
| `PatientClinicalConditionRepository` | `BaseRepository<PatientClinicalCondition>` | Sim | `PatientClinicalConditionApp`, `PatientApp`, `MedicinePatientClinicalConditionApp` |
| `PatientEmployeeRepository` | `BaseRepository<PatientEmployee>` | Sim | `PatientEmployeeApp` |
| `PatientRepository` | `BaseRepository<Patient>` | Sim | `PatientApp` e várias outras Apps (`Any`, `ExecuteInTransaction`) |
| `PaymentRepository` | `BaseRepository<Payment>` | Sim | `PaymentApp` |
| `PlanRepository` | `BaseRepository<Plan>` | Sim | `PlanApp` |
| `ResponsibleRepository` | `BaseRepository<Responsible>` | Sim | `ResponsibleApp`, `PatientApp` |
| `SubscriptionPaymentRepository` | `BaseRepository<SubscriptionPayment>` | Sim | `SubscriptionPaymentApp` |
| `SubscriptionRepository` | `BaseRepository<Subscription>` | Sim | `SubscriptionApp` |
| `UserPermissionRepository` | `BaseRepository<UserPermission>` | Sim | `UserPermissionApp` |

**Padrão comum dos métodos `...ByFilter` (paginação):** todos seguem a mesma receita: `page = filter.Page <= 0 ? 1 : filter.Page`; monta uma query LINQ (join + projeção para um `...ListDTO`); aplica cada filtro só se ele veio preenchido; faz `CountAsync()` (total), calcula `TotalPages` com divisão arredondando para cima (`Count % ItensPerPage > 0 ? Count/ItensPerPage + 1 : Count/ItensPerPage`), e busca a página com `OrderByDescending(Id).Skip((page-1)*15).Take(15)`. Filtros de texto usam `ToLower().Contains(...)` (exceto onde indicado); filtros de data usam a janela do **dia inteiro** (`>= data.Date` e `< data.Date + 1 dia`); filtros de horário usam **janela de 1 minuto**. O contrato do resultado está em A.5.3.

#### AccessLogRepository (`IAccessLogRepository`)

| Método extra | Consulta executada | Por que existe / quem chama |
|---|---|---|
| `GetById(long id)` | `AccessLogs.FindAsync(id)` (o `Find` também respeita o filtro global) | **Não usado** (o `AccessLogApp` usa `FindBy`). |
| `GetByUserId(long userId)` | `Where(UserId == userId)`, sem ordenação/paginação | **Não usado** (o `GetByUserId` chamado no `AuthApp` é o do `LoginAccountRepository`). |
| `GetRecent(int max)` | `AsNoTracking().OrderByDescending(Id).Take(max)` | `AccessLogApp.GetAll()` com `MaxRecentLogs = 500`: evita devolver a tabela de auditoria inteira. |
| `GetAccessLogsByFilter(AccessLogFilterDTO)` | Join `AccessLogs` × `LoginAccounts` por `UserId` (inner join), projeta `AccessLogListDTO` (nome, e-mail e tipo do usuário); filtros: `UserId` exato, `UserEmail` e `Action` com `ToLower().Contains`, `DateTime` = dia inteiro; ordena por `Id` desc, 15/página | `AccessLogApp` → tela de logs. Restrito à instituição pelo filtro `x.User.InstitutionId`. Campos `Id` e `IpAddress` do filtro **não são usados**. |

#### AdminOverviewRepository (`IAdminOverviewRepository`) — painel do administrador da plataforma

Herda `BaseRepository<Institution>`, mas a interface não expõe os métodos base (herança sem efeito prático). Todas as consultas usam `AsNoTracking`; `Patients` e `MedicationAdministrations` usam `IgnoreQueryFilters()` para enxergar todas as instituições (as tabelas de SaaS — `Subscriptions`, `SubscriptionPayments`, `Plans`, `Institutions` — não têm filtro global). Constantes: `OnTimeToleranceMinutes = 60`; listas de status equivalentes `ActiveStatuses = {active, ativo, ativa}`, `TrialStatuses = {trial}`, `PastDueStatuses = {past_due, pastdue, inadimplente, overdue, atrasado}`, `CancelingStatuses = {canceling, cancelando, cancelado, canceled, cancelled, encerrado, encerrada}`, `PaidStatuses = {paid, pago, aprovado, approved}`; `NotAdministeredStatuses = MedicationStatus.NotAdministered`.

| Método | Consulta executada | Quem chama |
|---|---|---|
| `GetKpis(string period)` | Período via `GetPeriodRange` ("30d", "12m", qualquer outro = 90 dias) e período anterior de mesmo tamanho. (1) Faturamento: `SumAsync(Amount)` de `SubscriptionPayments` com status pago e `PaymentDate` na janela (atual e anterior). (2) Novas assinaturas: `CountAsync(StartDate na janela)` atual e anterior. (3) Canceladas: `EndDate` na janela. (4) Instituições ativas: assinaturas com status ativo e `EndDate == null || EndDate > now`, `Select(InstitutionId).Distinct().CountAsync()`; idem para trial. (5) Total de idosos: `Patients.IgnoreQueryFilters().CountAsync()`; média por instituição = total / ativas. (6) Doses do mês corrente: administrações com `AdministeredDateTime` no mês e status não "não administrado"; no prazo = `AdministeredDateTime <= ScheduledDateTime + 60 min` (contagens feitas no banco). (7) Adesão média = média de `GetAdherenceByInstitution()`. (8) Cuidadores ativos: `EmployeeId` distintos com dose nos últimos 30 dias. `NetChange = novas − canceladas`; `ChangePct` = variação % com 1 casa (null se anterior = 0). | `AdminOverviewApp` → `AdminOverviewController` |
| `GetRevenueTrend(string period)` | Ignora `period`. Busca pagamentos pagos desde o 1º dia de 11 meses atrás; agrupa **em memória** por ano/mês, gerando 12 pontos (`"Abr/26"` via `MonthLabel`), meses sem pagamento = 0. | idem |
| `GetSubscriptionMovement(string period)` | Assinaturas com `StartDate >= início` ou `EndDate >= início`; em memória, para cada mês do período até o mês atual conta novas (`StartDate`) e canceladas (`EndDate`). | idem |
| `GetRevenueByPlan(string period)` | Pagamentos pagos no período `GroupBy(p.Subscription.PlanId)` com `Sum(Amount)` (no banco); contas por plano = instituições distintas com assinatura ativa (em memória); junta com `Plans`; percentual sobre o total; omite planos com valor 0 **e** 0 contas; ordena por valor desc. | idem |
| `GetSubscriptionStatus()` | Traz todos os `Status` e agrupa em memória por `NormalizeStatus` (códigos `active`, `trial`, `past_due`, `canceling`; outros em minúsculas; vazio = `unknown`); ordena por contagem desc. | idem |
| `GetInstitutions(search, status, planId, sort, page, perPage)` | Carrega instituições, todas as assinaturas (com nome e preço do plano), contagem de idosos por instituição (`IgnoreQueryFilters`, `GroupBy InstitutionId`) e adesão. Para cada instituição pega a assinatura de **maior `StartDate`** (qualquer status); monta `AdminInstitutionRowDTO` (plano, status normalizado, `MonthlyRevenue` = preço do plano, `Residents`, `AdherencePct`, `RenewsAt` = `EndDate` em `yyyy-MM-dd`). Filtra (nome contém, status normalizado igual, plano), ordena (`ApplySort`: `revenue_asc`, `name_asc`, `name_desc`, `residents_desc`, `adherence_desc`, padrão = receita desc) e pagina **em memória** (`perPage <= 0` → 10; `page` limitada entre 1 e `TotalPages`, mínimo 1 página). | idem |
| `GetPlans()` | `Plans.Where(Active).OrderBy(MonthlyPrice)` → `AdminPlanOptionDTO` | idem (combo de filtro) |
| `GetAdherenceByInstitution()` (privado) | `MedicationAdministrations.IgnoreQueryFilters().GroupBy(m.Patient.InstitutionId)` com `Count()` total e `Count(no prazo e não "não administrado")`; % com 1 casa. Feito no banco (uma linha por instituição). | `GetKpis`, `GetInstitutions` |

Pontos de atenção: usa `DateTime.Now` do servidor (no Cloud Run, UTC), enquanto o resto do sistema usa `DateTimeUtils.NowSaoPaulo()`; "no prazo" aceita qualquer dose dada **antes** do horário previsto; uma instituição cuja assinatura mais recente está cancelada continua mostrando `MonthlyRevenue` igual ao preço do plano; `Where(p => p.InstitutionId != null)` é sempre verdadeiro porque `Patient.InstitutionId` é `long` (não anulável).

#### AppointmentRepository (`IAppointmentRepository`)

| Método extra | Consulta executada | Por que existe / quem chama |
|---|---|---|
| `GetAllAppointment()` | Projeção direta para `AppointmentListDTO` com `a.Patient.Name`; sem ordenação/paginação | `AppointmentApp` → `AppointmentController` |
| `GetById(long id)` | `Where(Id == id)` + projeção para `AppointmentDTO` (nome do acolhido) + `FirstOrDefaultAsync` | `AppointmentApp.GetById` |
| `GetPagedAppointmentByFilter(AppointmentFilterDTO)` | Join `Appointments` × `Patients`; **projeta para o próprio `AppointmentFilterDTO`** (o filtro é reaproveitado como item da lista); filtros: nome do acolhido, tipo, responsável, status, observações (`ToLower().Contains`), `PatientId` exato, dia do `DateTime`; 15/página | `AppointmentApp` (tela de agendamentos). `UserId` e `Id` do filtro não são usados. |
| `GetWithPatientAndUser(long id)` | `Include(Patient).Include(User).FirstOrDefaultAsync` | **Não usado** |
| `GetByPatientId(long patientId)` | `Where(PatientId == patientId)` | **Não usado** |

#### AvailablePermissionRepository (`IAvailablePermissionRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** (a App usa `FindBy`). Tabela sem filtro global (catálogo comum). |

#### BloodTypeRepository (`IBloodTypeRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetBloodTypeById(long id)` | `FindBy(Id == id)` → lista com 0 ou 1 item | `BloodTypeApp` (busca e exclusão) |
| `FindAll()` | `GetAllReadOnly()` | `BloodTypeApp` (listagem) |
| `CreateBooldType(BloodType)` (sic) | `Create` e devolve a entidade com id | `BloodTypeApp.CreateBloodType` |
| `DeleteBloodtype(BloodType id)` | `Delete` (o parâmetro chama `id`, mas é a entidade) | `BloodTypeApp` |

Tabela `blood_types`, sem filtro por instituição.

#### ClinicalConditionRepository (`IClinicalConditionRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** (a App usa `FindBy`). |
| `GetClinicalConditionByFilter(ClinicalConditionFilterDTO)` | Projeção para `ClinicalConditionListDTO`; filtros por nome, descrição e tipo com `Contains` **sem `ToLower`** (a sensibilidade a maiúsculas fica por conta da collation do MySQL); 15/página | `ClinicalConditionApp`. Catálogo global (sem filtro de instituição). `Id` do filtro não é usado. |

#### DepartmentRepository (`IDepartmentRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetDepartmentByFilter(DepartmentFilterDTO)` | Projeção `DepartmentListDTO`; filtros nome/descrição (`ToLower().Contains`); 15/página | `DepartmentApp` |

#### EmployeeRepository (`IEmployeeRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetByDepartmentId(long)` | `Where(DepartmentId == id)` | **Usado só em testes** (`EmployeeRepositoryTests`) |
| `GetEmployeeByFilter(EmployeeFilterDTO)` | **Inner join** `Employees` × `Departments` (funcionário sem departamento não aparece, embora `DepartmentId` seja anulável); filtros nome, CPF, cargo, telefone, e-mail (`ToLower().Contains`), `DepartmentId` exato, dia da admissão; 15/página | `EmployeeApp` |
| `HasDependencies(long employeeId)` | Três `AnyAsync` em sequência (curto-circuito com `||`): `PatientEmployees.EmployeeId`, `MedicinePatientClinicalConditions.ResponsibleEmployeeId`, `MedicationAdministrations.EmployeeId` | `EmployeeApp.Delete`: como as FKs são `Restrict`, impede a exclusão com mensagem de negócio em vez de erro do MySQL. |

#### InstitutionRepository (`IInstitutionRepository`)

Sem métodos próprios; `InstitutionApp` usa só os métodos do `BaseRepository`. Tabela `instituicoes` sem filtro global.

#### InternalAssistantRepository (`IInternalAssistantRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetMedicationAdministrationContext(long patientId, DateTime referenceDate)` | `AsNoTracking`; join `MedicationAdministrations` × `Patients` × `MedicinePatientClinicalConditions` × `Medicines` (inner) e left join `Employees` ("Não informado" se vazio); `Where(PatientId == id && ScheduledDateTime` no dia`)`; projeta `MedicationAdministrationContextDTO`; `OrderBy(ScheduledDateTime)` | **Não usado.** O método nem está declarado na interface `IInternalAssistantRepository`, que é **vazia**. O repositório é registrado no DI, mas nenhuma classe o injeta: o `InternalAssistantApp` recebe o `SistemaDeCadastroContext` e faz as próprias consultas. |

#### LoginAccountRepository (`ILoginAccountRepository`)

Tabela `contas_login`, **sem filtro global** (a restrição por instituição é feita no `LoginAccountApp`).

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetByUserId(long userId)` | `FirstOrDefaultAsync(UserId == userId)` | `AuthApp.IsSessionValid`: confere se a conta do token ainda existe, está `Active` e se `UserType` e `InstitutionId` da conta continuam iguais aos do token (papel/instituição alterados invalidam a sessão) |
| `GetByEmail(string email)` | `FirstOrDefaultAsync(Email == email)` (exato, todas as instituições) | `AuthApp`: login, "esqueci minha senha" e redefinição |
| `GetNextAccountId()` | `MaxAsync(Id)` e `MaxAsync(UserId)` (nulos → 0), devolve o maior + 1 | `LoginAccountApp.Create`: grava `Id` e `UserId` com o mesmo valor já no insert, porque `UserId` é chave alternativa e o EF não permite alterá-la depois. Observação: duas criações simultâneas podem calcular o mesmo número (a segunda falharia na PK/chave alternativa). |

#### MaintenanceRepository (`IMaintenanceRepository`) — limpezas globais

Não herda `BaseRepository`. Todas as consultas usam `IgnoreQueryFilters()` (alcance: todas as instituições); o acesso é restrito pela policy `SaasAdmin` no controller e por `IsPlatformAdmin` no `MaintenanceApp`.

| Método | O que executa | Quem chama |
|---|---|---|
| `GetSummary()` | 11 `CountAsync` (um por tabela): acolhidos, responsáveis, condições do acolhido, medicamentos programados, administrações, agendamentos, pagamentos, vínculos acolhido-funcionário, funcionários, departamentos, medicamentos → `MaintenanceCountsDTO` | `MaintenanceApp` → `MaintenanceController` |
| `DeleteAllPatients(long? userId, string? ip)` | Em transação: `DeletePatientsAndDependents` e `LogCleanup("Excluiu todos os acolhidos (limpeza global)")` | idem |
| `ResetSystemData(long? userId, string? ip)` | Em transação: `DeletePatientsAndDependents`, depois `Employees`, `Departments`, `Medicines`; `LogCleanup("Zerou os dados do sistema (limpeza global)")`. **Não apaga** contas de login, logs, instituições, planos, assinaturas, catálogo de condições clínicas, tipos sanguíneos nem permissões. | idem |
| `DeletePatientsAndDependents` (privado) | Ordem filhos → pais (todas as FKs são `Restrict`): tabelas legadas `atendimentos` e `acolhido_doenca` (se existirem), administrações, medicamentos programados, condições do acolhido, pagamentos, agendamentos, vínculos, responsáveis, acolhidos. Preenche as contagens removidas. | — |
| `DeleteLegacyTableIfExists(table)` (privado) | Só em banco relacional: `SqlQueryRaw<int>` em `information_schema.tables` (nome parametrizado `{0}`) e, se existir, `ExecuteSqlRawAsync("DELETE FROM `tabela`")`. O nome vem de uma lista fixa, nunca do usuário. | — |
| `DeleteAll<T>(DbSet<T>)` (privado) | Relacional: `IgnoreQueryFilters().ExecuteDeleteAsync()` (um único `DELETE`, devolve linhas afetadas). Em memória (testes): carrega, `RemoveRange`, `SaveChanges`. | — |
| `LogCleanup` (privado) | Se houver `userId`, adiciona `AccessLog` manual (data `NowSaoPaulo`, IP, observação com todas as contagens) e salva. Necessário porque `ExecuteDelete` **não passa** pela auditoria automática do `SaveChanges`. | — |
| `ExecuteInTransaction` (privado) | Igual ao do `PatientRepository`: sem transação no provedor em memória ou se já houver uma aberta; senão `BeginTransactionAsync` + `CommitAsync` (rollback automático pelo `await using` em caso de exceção). | — |

#### MedicationAdministrationRepository (`IMedicationAdministrationRepository`)

Filtro global: `x.Patient.InstitutionId == CurrentInstitutionId` (pela instituição do acolhido).

| Método extra | Consulta executada | Por que existe / quem chama |
|---|---|---|
| `GetById(long ind)` | `FindBy(Id == ind)` → lista 0/1 (rastreada) | `MedicationAdministrationApp` (consulta, edição e exclusão) |
| `GetMedicationAdministrationByStatus(string status)` | `FindBy(Status == status)` (comparação exata) | Chamado só por `MedicationAdministrationApp.GetMedicationAdministrationByStatus`, que **nenhum controller expõe** (inalcançável pela API). |
| `DeleteAllGlobal()` | `IgnoreQueryFilters().ExecuteDeleteAsync()` → nº de linhas | `MedicinePatientClinicalConditionApp` (limpeza global de medicamentos, admin da plataforma), antes de apagar os programados (FK). |
| `GetMedicationAdministrationByFilter(MedicationAdministrationFilterDTO)` | Inner join `Patients`; **left join** `Employees` (dose sem funcionário não some), left join `MedicinePatientClinicalConditions` e `Medicines`; `where medicineId == null || mpcc.MedicineId == medicineId`; projeta `MedicationAdministrationDTO` (inclui `AdministrationTime` planejado). Filtros: `Id`, `Status` (**igualdade exata**), `PatientId`, `EmployeeId`, `ScheduledDateTime` e `AdministeredDateTime` (janela de 1 min), `Observations` (**igualdade exata**). 15/página. **Pós-processamento em memória:** `NextDoseDateTime = ToSaoPauloOffset(hoje + AdministrationTime)` e, se `ScheduledDateTime` veio com hora 00:00 (registros antigos), substitui pela data + horário planejado. | `MedicationAdministrationApp` → tela de histórico de medicação. `MedicinePatientClinicalConditionId` do filtro não é usado. |
| `GetMedicineReminders()` | `now = NowSaoPaulo()`. (1) Administrações de hoje (`ScheduledDateTime` **ou** `AdministeredDateTime` entre hoje e amanhã, por intervalo para usar índice), só `MedicinePatientClinicalConditionId` + `PatientId`. (2) Programados com `AdministrationTime != null`, `StartDate == null || StartDate < amanhã`, `EndDate == null || EndDate >= hoje` (EndDate nulo = uso contínuo), join medicamento/condição/acolhido, left join responsável ("Não informado"). (3) Em memória: descarta quem já tem **qualquer** registro hoje (dada, não administrada ou cancelada); `MinutesRemaining` arredondado sempre para cima em módulo (`Math.Ceiling`); `AlertText` via `BuildAlertText` ("Administrar agora", "Em 2h 05min", "Atrasado há 10 min"); `NextDoseDateTime` com offset `-03:00`. Ordena por `MinutesRemaining` (atrasados primeiro). | `MedicationAdministrationApp` → tela "Próximos medicamentos" |
| `GetDailyMedicationReport(DateTime? referenceDate, long? patientId)` | Dia = `referenceDate` ou hoje (São Paulo). Carrega as administrações do dia (mesmo critério de intervalo) e os programados vigentes no dia (filtro opcional por acolhido). Em memória, para cada programado: se há registro com `MedicationStatus.WasGiven` → "Administrado" (com `AdministeredDateTime` em offset São Paulo); senão, se há registro com `IsNotAdministered` → "Cancelado" (status começa com "Cancel") ou "Não administrado"; senão "Atrasado" (horário previsto < agora) ou "Pendente". Ordena por nome do acolhido e horário. | `MedicationAdministrationApp` → `GET api/MedicationAdministration/GetDailyMedicationReport` |

Observação: há um comentário registrando que o antigo `Delete` deste repositório chamava a si mesmo (`this.Delete`) e causava `StackOverflow`; hoje o `Delete` vem do `BaseRepository`.

#### MedicinePatientClinicalConditionRepository (`IMedicinePatientClinicalConditionRepository`) — medicamentos programados

Filtro global: `x.PatientClinicalCondition.Patient.InstitutionId == CurrentInstitutionId`.

| Método extra | Consulta | Uso |
|---|---|---|
| `DeleteAllGlobal()` | `IgnoreQueryFilters().ExecuteDeleteAsync()` | `MedicinePatientClinicalConditionApp` (limpeza global, depois das administrações) |
| `LogGlobalCleanup(userId, ip, scheduled, administrations)` | Adiciona `AccessLog` manual ("Excluiu todos os medicamentos programados (limpeza global)", data `NowSaoPaulo`) e salva | idem: o `ExecuteDelete` não gera auditoria automática |
| `GetById(long id)` | `Include(Medicine)`, `Include(ResponsibleEmployee)`, `Include(PatientClinicalCondition).ThenInclude(Patient)` e `.ThenInclude(ClinicalCondition)`; `FirstOrDefaultAsync` | `MedicationAdministrationApp`: quando a dose chega sem horário previsto, deriva hoje + `AdministrationTime` |
| `GetByPatientClinicalConditionId(long)` | `Where(PatientClinicalConditionId == id)` + Includes de medicamento, responsável e acolhido | `MedicinePatientClinicalConditionApp` → `GET .../GetByPatientClinicalConditionId` |
| `GetMedicinePatientClinicalConditionByFilter(filter)` | Inner joins com `Medicines`, `PatientClinicalConditions`, `Patients`, `ClinicalConditions` e **left join** `Employees`; projeta `MedicinePatientClinicalConditionListDTO`; filtros: ids de acolhido, medicamento, condição do acolhido e responsável; nomes do medicamento, condição e responsável (`ToLower().Contains`, com `IsNullOrWhiteSpace`); `AdministrationTime` (janela de 1 min); 15/página | `MedicinePatientClinicalConditionApp`. `Id`, `StartDate` e `EndDate` do filtro não são usados. |

#### MedicinePatientIllnessHistoricRepository (`IMedicinePatientIllnessHistoricRepository`) — legado

| Método extra | Consulta | Uso |
|---|---|---|
| `CreateMedicinePatientIllnessHistoric` | `Create` | Só por `MedicinePatientIllnessHistoricApp`, que **não é registrado no DI** |
| `UpdateMedicinePatientIllnessHistoric` | `Update` | idem |
| `GetMedicinePatientIllnessHistoricById(long)` | `FindBy(Id == id)` | idem |

O repositório também **não é registrado** em `Program.cs`, e a entidade `MedicinePatientIllnessHistoric` não está no modelo do EF (sem `DbSet` e sem navegação a partir de entidades mapeadas): se fosse executado, `Set<T>()` falharia. Código morto completo.

#### MedicineRepository (`IMedicineRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetMedicineById(long ind)` | `FindBy(Id == ind)` → lista 0/1 | `MedicineApp` (busca, edição, exclusão) |
| `GetMedicineByAnyValorString(string)` | `Any(Name == medicine)`, mas **descarta o resultado** (retorna `Task` sem valor) | Chamado por `MedicineApp.GetMedicineByAnyValorString`, que não está na interface `IMedicineApp` nem em controller: **sem efeito e inalcançável**. |
| `CreateMedicine` / `UpdateMedicine` / `DeleteMedicine` | Atalhos para `Create`/`Update`/`Delete` | `MedicineApp` |
| `GetMedicineByFilter(MedicineFilterDTO)` | Projeção `MedicineListDTO`; filtros `Id` exato, nome, descrição, dosagem, via (`ToLower().Contains`); 15/página | `MedicineApp`. `Frequency` do filtro não é usado. |
| `IsInUse(long medicineId)` | `MedicinePatientClinicalConditions.AnyAsync(MedicineId == id)` | `MedicineApp.Delete`: bloqueia exclusão de medicamento prescrito (FK `Restrict`) |

#### PatientClinicalConditionRepository (`IPatientClinicalConditionRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetPatientClinicalConditionByPatientId(long id)` | `Include(ClinicalCondition)` (redundante com a projeção), `Where(PatientId == id)`, projeta `PatientClinicalConditionDTO` com o nome da condição | `PatientClinicalConditionApp` → `GET .../GetPatientClinicalConditionByPatientId/{id}` (o parâmetro é o id do **acolhido**) |
| `GetWithPatientConditionAndMedicines(long id)` | `Include(Patient)`, `Include(ClinicalCondition)`, `Include(Medicines).ThenInclude(Medicine)` | **Usado só em testes** |
| `GetPatientClinicalConditionByFilter(filter)` | Join com `ClinicalConditions` e `Patients`; filtros `Id`, `PatientId`, `ClinicalConditionId`, nomes (`ToLower().Contains`), dia do diagnóstico; 15/página | `PatientClinicalConditionApp` |

#### PatientEmployeeRepository (`IPatientEmployeeRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetByPatientId(long)` | `Where(PatientId == id)` | **Não usado** |
| `GetPagedPatientEmployeeByFilter(filter)` | Join `Patients` e `Employees`; `ResponsibilityFunction` = a do vínculo ou, se vazia, o cargo (`Position`) do funcionário; filtros ids e nomes (`Contains` **sem `ToLower`**), função, dia de início e dia de fim; 15/página | `PatientEmployeeApp` |

#### PatientRepository (`IPatientRepository`) — o mais complexo

Filtro global: `x.InstitutionId == CurrentInstitutionId`.

| Método extra | Consulta executada | Por que existe / quem chama |
|---|---|---|
| `DetailsPatient(long id)` | **Uma** consulta `AsNoTracking` com left joins de `Patients` → `Responsibles`, `PatientClinicalConditions`, `Appointments`, `BloodTypes`, `ClinicalConditions`, `MedicinePatientClinicalConditions`, `Medicines`, `where pa.Id == id`, projetando um `DetailsPatientDTO` por linha (produto cartesiano). Valores ausentes viram textos padrão ("tipo sanguíneo não informado", "condição clínica não informada", "medicamento não informado"…, `AdministrationRoute` vira `"a"`) e id 0. Em memória: pega `Patient`/`BloodType` da 1ª linha e, para cada lista, `SelectMany` → descarta id 0 → `GroupBy(Id)` → `First()` (remove duplicados). **Segunda consulta** preenche `ScheduledMedicines` (`PatientScheduledMedicineDTO`, cada prescrição com o próprio id, horário, frequência, responsável via left join), ordenada por `mpcc.Id`. Retorna `null` se não achar; exceções são relançadas como `Exception("Erro ao buscar detalhes do paciente. Detalhes: ...")`. | `PatientApp` → ficha do acolhido e tela de edição. `Illnesses` e `CareService` do DTO **nunca são preenchidos** (ficam `null`). A lista `Medicines` é deduplicada pelo id do **medicamento**, então o mesmo remédio prescrito duas vezes aparece uma vez (por isso existe `ScheduledMedicines`). |
| `FilterPatient(PatientFilterDTO)` | `Patients.AsNoTracking()`; se `ClinicalConditionIds` tiver itens, `Where(p.PatientClinicalConditions.Any(c => ids.Contains(c.ClinicalConditionId)))` (subconsulta `EXISTS`); `PatientId` exato; projeta `PatientListDTO` (id, nome, nascimento, sexo, CPF); `Where(Id != 0)` (redundante); 15/página | `PatientApp` → listagem de acolhidos. Os demais campos do `PatientFilterDTO` (`ResponsibleName`, `Medicine`, `Dosage`, `Time`…) **não são usados**. |
| `FindPatientByCPF(string cpf, long institutionId)` | `FindBy(Cpf == cpf && InstitutionId == institutionId).FirstOrDefault()`. Assinatura estranha: `Task<Patient>?` (o `Task` é que é anulável). | `PatientApp.Create`: impede CPF repetido na mesma instituição. |
| `GetPatientById(long id)` | `FindBy(Id == id)` → lista 0/1 | `PatientApp` (`GET` por id) e `AppointmentApp` |
| `GetByIdWithRelations(long id)` | `Include(Responsibles)`, `Include(PatientClinicalConditions).ThenInclude(Medicines)`; rastreado | `PatientApp.UpdatePatient`: carrega só o que a edição altera (o comentário explica que incluir agendamentos multiplicava linhas sem uso). |
| `ExecuteInTransaction(Func<Task> action)` | Se o provedor não é relacional (testes em memória) **ou** já existe transação aberta, só executa `action` (participa da transação existente); senão `BeginTransactionAsync`, `action()`, `CommitAsync`; o `await using` faz rollback se houver exceção. | `PatientApp.UpdatePatient` e duas operações do `MedicinePatientClinicalConditionApp` (inclui a limpeza global). |
| `DeletePatientWithDependencies(Patient)` | Dentro de `ExecuteInTransaction`: carrega condições do acolhido, programados dessas condições, administrações (`PatientId == id` **ou** do programado), agendamentos, pagamentos desses agendamentos, vínculos e responsáveis; faz `RemoveRange` de tudo e `Remove(patient)`; **um único `SaveChanges`** (o EF ordena filhos antes dos pais e a auditoria registra tudo). | `PatientApp.DeletePatient`. Não trata as tabelas legadas (`atendimentos`), que só o `MaintenanceRepository` limpa. |
| `RemovePatientItems(responsibles, conditions, medicines)` | Se tudo vazio, retorna. Senão carrega as administrações dos medicamentos removidos e faz `RemoveRange` de administrações, medicamentos programados, condições e responsáveis; um `SaveChanges`. | `PatientApp.UpdatePatient` (itens que o usuário tirou na edição), dentro da transação. |
| `CreatePatient` | Atalho para `Create` | `PatientApp.Create` |
| `UpdatePatient` / `DeletePatient` | Atalhos para `Update`/`Delete` | **Não usados** (o `PatientApp` chama `Update` do base e `DeletePatientWithDependencies`; os métodos `PatientApp.UpdatePatient/DeletePatient` são outros, da App). |
| `GetPatientByAny(string)` | `Any(Name == patient)`, **descarta o resultado** | Chamado por `PatientApp.GetPatientByAny` e exposto em `PatientController.GetPatientByAny`: endpoint que não devolve nada útil. |

#### PaymentRepository (`IPaymentRepository`)

Filtro global: `x.Appointment.InstitutionId == CurrentInstitutionId`.

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetWithAppointmentAndUser(long id)` | `Include(Appointment).Include(User)` | **Não usado** |
| `GetByAppointmentId(long)` | `Where(AppointmentId == id)` | **Não usado** |

O `PaymentApp` usa apenas os métodos do base.

#### PlanRepository, SubscriptionPaymentRepository (`IPlanRepository`, `ISubscriptionPaymentRepository`)

Sem métodos próprios; `PlanApp` e `SubscriptionPaymentApp` usam o base. Tabelas `planos` e `pagamentos_assinatura` sem filtro global.

#### ResponsibleRepository (`IResponsibleRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetByPatientId(long)` | `Where(PatientId == id)` | **Não usado** |

#### SubscriptionRepository (`ISubscriptionRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetByIdWithPlanAndInstitution(long id)` | `Set<Subscription>().Include(Plan).Include(Institution).FirstOrDefaultAsync` | **Não usado** |
| `GetActiveByInstitutionId(long institutionId)` | `Include(Plan)`, `Where(InstitutionId == id && {"active","ativo","ativa"}.Contains(Status.ToLower()))`, `OrderByDescending(StartDate)`, `FirstOrDefaultAsync` | `SubscriptionApp` → `GET .../GetActiveByInstitutionId` (o `SubscriptionApp.Create` grava status "Ativo"). |

Ambos declaram retorno `Task<Subscription>` (não anulável), mas podem devolver `null`.

#### UserPermissionRepository (`IUserPermissionRepository`)

| Método extra | Consulta | Uso |
|---|---|---|
| `GetById(long id)` | `FirstOrDefaultAsync(Id == id)` | **Não usado** |
| `GetByUserId(long userId)` | `Where(UserId == userId)` | **Não usado** |

Tabela `usuarios_permissoes` sem filtro global.

### A.4.3 Serviços de infraestrutura

| Serviço | O que faz | Configuração | Tratamento de erro |
|---|---|---|---|
| `IEmailSender` / `SmtpEmailSender` (`Infra/Services/SmtpEmailSender.cs`) | `SendAsync(toEmail, subject, htmlBody, ct)` monta um `MailMessage` (HTML, remetente `FromAddress`/`FromName`) e envia com `System.Net.Mail.SmtpClient` (`EnableSsl = UseSsl`, `DeliveryMethod = Network`); só define credenciais se `Username` não for vazio. Usado pelo `AuthApp` no "esqueci minha senha" (envio do código). | Registrado como `AddScoped<IEmailSender, SmtpEmailSender>`. Recebe `EmailSettings` (singleton). | Nunca lança para o chamador: se `!IsConfigured` escreve no stderr `[EMAIL] SMTP nao configurado...` e retorna `false`; qualquer exceção no envio é capturada, escrita no stderr (`[EMAIL] Falha ao enviar e-mail`) e retorna `false`. |
| `EmailSettings` (`Infra/Services/EmailSettings.cs`) | POCO de configuração. Propriedades e padrões: `SmtpHost` (""), `SmtpPort` (587), `UseSsl` (true), `Username` (""), `Password` (""), `FromAddress` (""), `FromName` ("Sistema de Gestão Assistencial"). `IsConfigured` = `SmtpHost` e `FromAddress` preenchidos. | Lida da seção `"Email"` do `appsettings.json` (`GetSection("Email").Get<EmailSettings>()`, ou instância vazia). A senha é sobrescrita pela variável de ambiente `SMTP_PASSWORD` se existir (mesmo padrão do `DB_PASSWORD`). No `appsettings.json` atual, host `smtp.gmail.com`, porta 587, `Username`/`FromAddress` vazios (logo, sem envio até configurar). | — |
| `IViaCepClient` / `ViaCepClient` (`Infra/Services/ViaCepClient.cs`) | `GetAddressByCepAsync(cep, ct)`: valida com `CepValidator.IsValid` (se inválido, `ViaCepLookupResult.InvalidCep()` sem chamar a API), normaliza para 8 dígitos e faz `GetFromJsonAsync<ViaCepAddressDTO>("ws/{cep}/json/")`. Resposta nula ou `erro: true` → `NotFound()`; senão `Success(address)`. | Typed client: `AddHttpClient<IViaCepClient, ViaCepClient>` com `BaseAddress = https://viacep.com.br/` e `Timeout = 5 s`. A constante `HttpClientName = "ViaCep"` não é usada. | Timeout (`OperationCanceledException` quando o cancelamento **não** veio do chamador) → `Unavailable()`; `HttpRequestException` (rede/HTTP) → `Unavailable()`. Cancelamento pedido pelo chamador propaga. JSON malformado (`JsonException`) **não** é tratado. **Importante:** nenhum App ou controller injeta `IViaCepClient` — está registrado, mas não é usado pela API (ver A.8.3). |

## A.5 Domínio

### A.5.1 Entidades (Models/Stage)

Arquivos em `SistemaDeCadastro.Domain/Models/Stage`. Não existe soft delete: todas as exclusões são físicas, e os campos `Active` são apenas dados (nenhum filtro global os usa).

| Entidade (tabela) | Para que serve | Propriedades-chave |
|---|---|---|
| `Patient` (`acolhidos`) | Acolhido/idoso atendido pela instituição. | `Id`; `InstitutionId` (**long, obrigatório**, FK `Institution`); `BloodTypeId?` (FK `BloodType`); `Cpf` (índice único global); `CreatedAt`; navegações `Responsibles`, `PatientClinicalConditions`, `PatientEmployees`, `Appointments`, `CareServices`. |
| `Responsible` (`responsaveis`) | Familiar/contato do acolhido. | `PatientId` (FK); `Name`, `Phone`, `Relationship`, `Address`. Sem `InstitutionId` (isolado via `Patient`). |
| `Employee` (`funcionarios`) | Funcionário/cuidador. | `InstitutionId?`; `DepartmentId?` (FK `Department`); `Cpf` (único global); `AdmissionDate`; `PatientEmployees`. |
| `Department` (`departamentos`) | Setor da instituição. | `InstitutionId?`; `Employees`. |
| `ClinicalCondition` (`condicoesclinicas`) | Catálogo **global** de condições clínicas. | `Name`, `Description`, `Type`; sem `InstitutionId`. |
| `PatientClinicalCondition` (`acolhido_condicaoclinica`) | Condição clínica de um acolhido. | `PatientId`, `ClinicalConditionId` (FKs); `DiagnosisDate?`; `Medicines` (programados). |
| `Medicine` (`medicamentos`) | Medicamento cadastrado pela instituição. | `InstitutionId?`; `Name`, `Dosage`, `Description`, `AdministrationRoute`; `PatientClinicalConditionMedicines`. |
| `MedicinePatientClinicalCondition` (`medicamento_acolhido_condicaoclinica`) | Medicamento **programado** (prescrição) para a condição de um acolhido. | `MedicineId`, `PatientClinicalConditionId` (FKs); `ResponsibleEmployeeId?` (FK `Employee`); `PrescribedDosage`, `Frequency`; `AdministrationTime` (`TimeSpan?`, coluna `time`); `StartDate?`/`EndDate?` (vigência; `EndDate` nulo = contínuo). Tem atributos `[Column]` que repetem o mapeamento Fluent. |
| `MedicationAdministration` (`administracoes_medicamento`) | Registro de cada dose (dada, não dada, cancelada). | `MedicinePatientClinicalConditionId`, `PatientId` (FKs obrigatórias); `EmployeeId?`; `ScheduledDateTime`; `AdministeredDateTime?`; `Status` (texto livre, até 30, obrigatório); `CreatedAt`. |
| `PatientEmployee` (`acolhido_funcionario`) | Vínculo acolhido × funcionário responsável. | `PatientId`, `EmployeeId`; `ResponsibilityFunction`; `StartDate?`/`EndDate?`. |
| `BloodType` (`blood_types`) | Catálogo global de tipos sanguíneos. | `Name`; `Patients`. |
| `Appointment` (`agendamentos`) | Agendamento de um acolhido. | `PatientId`; `UserId` (FK para `LoginAccount.UserId`); `InstitutionId?`; `AppointmentType`, `DateTime`, `Responsible` (texto), `Status`; `Payments`, `CareServices`. |
| `Payment` (`pagamentos`) | Pagamento de um agendamento. | `AppointmentId`; `UserId` (→ `LoginAccount.UserId`); `TotalAmount` (decimal 10,2); `ExternalTransactionId` (índice único); `Status`. |
| `LoginAccount` (`contas_login`) | Conta de acesso (usuário). | `Id` e `UserId` (chave alternativa, referenciada por logs, agendamentos, pagamentos e permissões); `Email` (único); `PasswordHash`; `UserType` (papel); `InstitutionId?` (null = admin da plataforma); `Active` (default true); `PasswordResetTokenHash?`/`PasswordResetTokenExpiresAt?` (só o hash do código); `LastLogin?`. |
| `AvailablePermission` (`permissoes_disponiveis`) | Catálogo de permissões. | `Name`, `Module`, `Active` (default true). |
| `UserPermission` (`usuarios_permissoes`) | Permissão concedida a uma conta. | `UserId` (→ `LoginAccount.UserId`), `PermissionId`; `GrantedAt`. |
| `AccessLog` (`log_acesso`) | Trilha de auditoria. | `UserId` (→ `LoginAccount.UserId`); `Action` (até 255); `DateTime`; `IpAddress` (até 45); `Observation` (text). |
| `Institution` (`instituicoes`) | Cliente (tenant) do SaaS. | `Cnpj` (único); `Active`; `CreatedAt`; `Subscriptions`. |
| `Plan` (`planos`) | Plano de assinatura. | `MonthlyPrice` (decimal 10,2); `MaxPatients`; `MaxUsers`; `Active`. |
| `Subscription` (`assinaturas`) | Liga instituição a plano. | `InstitutionId`, `PlanId`; `StartDate`; `EndDate?`; `Status` (texto livre: "Ativo", "trial"…); `ExternalSubscriptionId?`; `SubscriptionPayments`. |
| `SubscriptionPayment` (`pagamentos_assinatura`) | Pagamento de uma assinatura. | `SubscriptionId`; `Amount` (decimal 10,2); `Status`; `PaymentDate?`; `ExternalPaymentId`. |
| `CareService` | Atendimento (legado). | `AppointmentId`, `PatientId`, `UserId`, `InstitutionId?`. **Sem `DbSet`, sem configuração Fluent e sem controller**; continua referenciada por navegações (`Appointment`, `Patient`, `LoginAccount`). |
| `MedicinePatientIllness` | Prescrição por "doença" (modelo antigo). | `IdPatient`, `IdIllness`, `IdMedicine`, `Dosage`, `Time`. **Fora do modelo do EF** (legado). |
| `MedicinePatientIllnessHistoric` | Histórico do modelo antigo. | `IdMedicinePatientIllness`, `LastTime?`. **Fora do modelo do EF** (legado). |

`ApiResponse` e `ApiErrors` também estão em `Models/Stage`, mas não são entidades: ver A.5.5.

### A.5.2 DTOs por módulo

Pasta `SistemaDeCadastro.Domain/DataTransferObject` (97 arquivos, 109 tipos públicos: 108 classes e 1 enum). O projeto **não tem perfis do AutoMapper** (há `AddAutoMapper` em `Program.cs`, mas nenhum `CreateMap`): o mapeamento DTO ↔ entidade é manual nas Apps e nas projeções LINQ. Não há anotações de validação (`[Required]` etc.); a validação é feita nas Apps. Só os DTOs do painel admin e do ViaCEP têm `[JsonPropertyName]`.

**Autenticação / Contas**

| DTO | O que carrega |
|---|---|
| `LoginRequestDTO` | `Email`, `Password` (entrada do login). |
| `LoginResponseDTO` | `UserId`, `Email`, `Name`, `InstitutionId?`, `UserType`, `Token` (devolvido no `Data` do login). |
| `ForgotPasswordRequestDTO` | `Email`. |
| `ResetPasswordRequestDTO` | `Email`, `Code`, `NewPassword`. |
| `CreateLoginAccountDTO` | `Nome` (em português, diferente do resto), `Email`, `Password`, `UserType`, `InstitutionId?`, `Active` (padrão true). |
| `UpdateLoginAccountDTO` | Todos opcionais: `Id`, `Name`, `UserId`, `Email`, `Password`, `UserType`, `LastLogin`, `Active`. |
| `LoginAccountDTO` | Visão sem senha: `Id`, `UserId`, `Name`, `Email`, `UserType`, `InstitutionId`, `LastLogin`, `Active` (usado no `LoginAccountApp`). |
| `LoginAccountListDTO` | `Id`, `UserId`, `Email`, `UserType`, `LastLogin`, `Active` — **não usado**. |

**Pacientes (acolhidos)**

| DTO | O que carrega |
|---|---|
| `CreatePatientDTO` (arquivo `CreatepatientDTO.cs`) | Dados do acolhido + listas aninhadas `Responsibles` (`CreateResponsibleDTO`), `ClinicalConditions` (`CreatePatientClinicalConditionDTO`), `ScheduledMedicines` (`CreatePatientMedicineDTO`): cadastro completo numa requisição. `Phone`/`Document` não existem na entidade. |
| `PatientDTO` | Edição: campos opcionais + listas `Responsibles` (`UpdateResponsibleDTO`), `ClinicalConditions` (`UpdatePatientClinicalConditionDTO`), `ScheduledMedicines` (`UpdatePatientMedicineDTO`). Também usado como cabeçalho da ficha. |
| `DetailsPatientDTO` | Ficha: `Patient`, `BloodType`, `Responsibles`, `ClinicalConditions`, `Medicines`, `ScheduledMedicines`, `Appointments`; `Illnesses` e `CareService` existem mas nunca são preenchidos. |
| `PatientListDTO` | Item da listagem paginada (só `Id`, `Name`, `BirthDate`, `Gender`, `Cpf` são preenchidos; os outros 11 dos 16 campos ficam vazios). |
| `PatientScheduledMedicineDTO` | Prescrição completa com id (medicamento, condição, dosagem, frequência, horário, responsável, vigência). |
| `PatientFilterDTO` (namespace `DataTransferObject`) | Filtro da listagem: `ClinicalConditionIds`, `PatientId`, `Page` (outros campos ignorados). |
| `PatientCreateDTO`, `PagePatientDTO` | **Não usados**. |
| `CreatePatientMedicineDTO`, `UpdatePatientMedicineDTO` | Itens de prescrição dentro do cadastro/edição (id, medicamento, condição, dosagem, frequência, horário, responsável, vigência). |

**Responsáveis**: `CreateResponsibleDTO` (`PatientId`, `Name`, `Phone`, `Relationship`, `Address`), `UpdateResponsibleDTO` (+`Id`), `ResponsibleListDTO` (+`PatientName`, usado na ficha).

**Medicamentos / Prescrições**

| DTO | O que carrega |
|---|---|
| `CreateMedicineDTO` / `UpdateMedicineDTO` | `Name`, `Dosage`, `Description?`, `AdministrationRoute` (+`Id`). |
| `MedicineDTO` | Medicamento + `StartDate`/`EndDate` (vigência da prescrição na ficha); também usado aninhado em `CreateMedicinePatientClinicalConditionDTO`. |
| `MedicineListDTO` | Item paginado (o campo `Frequency` (int?) nunca é preenchido). |
| `CreateMedicinePatientClinicalConditionDTO` | Criação de programado que aceita objetos aninhados `MedicineDTO`, `ClinicalConditionDTO`, `PatientClinicalConditionDTO` (o App pode criar medicamento/condição na hora) + dosagem, frequência, `AdministrationTime` (obrigatório), `StartDate`, `EndDate?`. |
| `UpdateMedicinePatientClinicalConditionDTO` | Atualização do programado por ids. |
| `MedicinePatientClinicalConditionListDTO` | Item paginado (todos os campos anuláveis). |
| `MedicineReminderDTO` | Lembrete: acolhido, medicamento, dosagem, frequência, horário, `NextDoseDateTime` (`DateTimeOffset`), `MinutesRemaining`, `AlertText`, responsável. |

**Administração de medicamentos**: `CreateMedicationAdministrationDTO` / `UpdateMedicationAdministrationDTO` (ids do programado, acolhido e funcionário, horários previsto/administrado, `Status`, `Observations`, `CreatedAt`); `MedicationAdministrationDTO` (item do histórico com nomes, `AdministrationTime` e `NextDoseDateTime`); `DailyMedicationReportItemDTO` (linha do relatório do dia com status calculado e horários em `DateTimeOffset`); `MedicationAdministrationContextDTO` (só usado pelo `InternalAssistantRepository`, que não é usado).

**Condições clínicas**: `CreateClinicalConditionDTO`/`UpdateClinicalConditionDTO`/`ClinicalConditionDTO`/`ClinicalConditionListDTO` (`Name`, `Description`, `Type`); `CreatePatientClinicalConditionDTO`/`UpdatePatientClinicalConditionDTO` (`PatientId`, `ClinicalConditionId`, `DiagnosisDate?`, `Observations`); `PatientClinicalConditionDTO` (com nome da condição); `PatientClinicalConditionListDTO` (item paginado). Tipo sanguíneo: `BloodTypeDTO` (usado também no create/delete); `CreateBloodTypeDTO` **não usado**.

**Funcionários / Departamentos / Vínculos**: `CreateEmployeeDTO`/`UpdateEmployeeDTO` (nome, CPF, cargo, telefone, e-mail, admissão, `DepartmentId?`); `EmployeeListDTO` (+`DepartmentName`); `CreateDepartmentDTO`/`UpdateDepartmentDTO`/`DepartmentListDTO`; `CreatePatientEmployeeDTO` (curiosamente com `Id`)/`UpdatePatientEmployeeDTO`/`PatientEmployeeListDTO`.

**Agendamentos e pagamentos de agendamento**: `CreateAppointmentDTO`/`UpdateAppointmentDTO`; `AppointmentDTO` e `AppointmentListDTO` (idênticos: id, acolhido, usuário, tipo, data, responsável, status, `Institution` como `long`, observações); `CreatePaymentDTO`/`UpdatePaymentDTO`; `PaymentListDTO` (só referenciado por `PagedPaymentDTO`, que não é usado).

**SaaS: Instituições / Planos / Assinaturas / Pagamentos**: `CreateInstitutionDTO`/`UpdateInstitutionDTO` (nome, CNPJ, e-mail, telefone, `Active`); `CreatePlanDTO`/`UpdatePlanDTO` (preço, limites, `Active`); `CreateSubscriptionDTO` (`InstitutionId`, `PlanId`, `Status`, `ExternalSubscriptionId?`; sem datas, o App define); `UpdateSubscriptionDTO` (+datas); `CreateSubscriptionPaymentDTO`/`UpdateSubscriptionPaymentDTO`.

**Admin overview / Manutenção**: `AdminOverviewKpisDTO` com sub-DTOs `AdminRevenueKpiDTO` (`value`, `prev`, `change_pct`), `AdminActiveSubscriptionsKpiDTO` (`value`, `net_change`, `trials`), `AdminNewSubscriptionsKpiDTO`, `AdminManagedResidentsKpiDTO` (`avg_per_institution`), `AdminDosesKpiDTO` (`on_time_pct`) — JSON em snake_case via `[JsonPropertyName]`; `AdminRevenueTrendPointDTO`, `AdminSubscriptionMovementPointDTO`, `AdminRevenueByPlanDTO`, `AdminSubscriptionStatusDTO` (gráficos); `AdminInstitutionsPageDTO` (`items`, `page`, `perPage`, `totalPages`, `count`), `AdminInstitutionRowDTO`, `AdminPlanOptionDTO`; `MaintenanceCountsDTO` (11 contadores por tabela, usado tanto para o resumo quanto para "quanto foi apagado").

**Assistente interno**: `AskInternalAssistantDTO` (`PatientId?`, `Question`, `ReferenceDate?`); `InternalAssistantAnswerDTO` (`Answer`) **não usado**.

**ViaCEP**: `ViaCepAddressDTO` (`cep`, `logradouro`, `complemento`, `bairro`, `localidade`, `uf`, `ibge`, `ddd`, `erro`); `ViaCepLookupResult` (`Status` do enum `ViaCepStatus { Success, InvalidCep, NotFound, Unavailable }`, `Address?`, `IsSuccess`, fábricas estáticas). Ambos só usados pelo `ViaCepClient` (não usado).

**Logs**: `AccessLogListDTO` (log + nome/e-mail/tipo do usuário); `CreateAccessLogDTO`/`UpdateAccessLogDTO` (CRUD manual de logs pelo `AccessLogApp`).

**Permissões**: `CreateAvailablePermissionDTO`/`UpdateAvailablePermissionDTO` (`Name`, `Description`, `Module`, `Active`=true); `CreateUserPermissionDTO`/`UpdateUserPermissionDTO` (`UserId`, `PermissionId`, `GrantedAt`). **Não usados:** `AvailablePermissionListDTO`, `UserPermissionDTO`, `UserPermissionListDTO`.

**Legado (doenças, atendimentos) — todos sem uso real:** `IllnessDTO` (só como propriedade nunca preenchida de `DetailsPatientDTO`), `IllnessListDTO`, `CreateIllnessDTO`, `UpdateIllnessDTO`, `CreatePatientIllnessDTO`, `UpdatePatientIllnessDTO`, `PatientIllnessListDTO`, `MedicinePatientIllnessDTO` e `MedicinePatientHistoricDTO` (só na interface `IMedicinePatientIllnessApp`, sem implementação), `MedicinePatientIllnessHistoricDTO` (só no App não registrado), `CareServiceListDTO` (só em `DetailsPatientDTO`/`PagedCareServiceDTO`), `CreateCareServiceDTO`/`UpdateCareServiceDTO` (só na interface `ICareServiceApp`, sem implementação).

### A.5.3 Filters e Pageds (contrato de paginação)

**Contrato de entrada:** todo filtro paginado tem `public int Page { get; set; } = 1`; o repositório trata `Page <= 0` como 1. Não existe parâmetro de tamanho de página: é fixo.

**Contrato de saída (todos os 16 `Paged*`):**

| Propriedade | Significado |
|---|---|
| `Count` | Total de registros que atendem ao filtro (antes de paginar). |
| `Page` | Página devolvida. |
| `TotalPages` | `ceil(Count / ItensPerPage)` (0 quando não há registros). |
| `ItensPerPage` | Somente leitura, **sempre 15** (`get => 15`). |
| Lista (nome varia) | `AccessLogs`, `Appointments`, `ClinicalConditions`, `Departments`, `Employees`, `MedicationAdministration` (singular), `Medicines`, `MedicinePatientClinicalConditions`, `PatientClinicalConditions`, `Patients`, `PatientEmployees`, `Payments`, `Responsibles`, `CareServices`, `Illnesses`, `PatientIllnesses`. |

Exceção: o painel admin usa outro contrato (`AdminInstitutionsPageDTO`: `items`, `page`, `perPage` variável com padrão 10, `totalPages` mínimo 1, `count`).

**Filters (`SistemaDeCadastro.Domain/Filters`)** — campos e uso real:

| Filter | Campos | Campos efetivamente usados no repositório |
|---|---|---|
| `AccessLogFilterDTO` | `Id`, `UserId?`, `UserEmail`, `Action`, `DateTime?`, `IpAddress`, `Page` | `UserId`, `UserEmail`, `Action`, `DateTime` |
| `AppointmentFilterDTO` | `Id`, `PatientId?`, `PatientName?`, `UserId?`, `AppointmentType?`, `DateTime?`, `Responsible?`, `Observations?`, `Status?`, `Page` | todos menos `Id`/`UserId`; **também é o tipo dos itens** de `PagedAppointmentDTO` |
| `ClinicalConditionFilterDTO` | `Id`, `Name?`, `Description?`, `Type?`, `Page` | `Name`, `Description`, `Type` |
| `DepartmentFilterDTO` | `Id?`, `Name?`, `Description?`, `Page` | `Name`, `Description` |
| `EmployeeFilterDTO` | `Id?`, `Name?`, `Cpf?`, `Position?`, `AdmissionDate?`, `Phone?`, `Email?`, `DepartmentId?`, `Page` | todos menos `Id` |
| `MedicationAdministrationFilterDTO` | `Id?`, `MedicinePatientClinicalConditionId?`, `PatientId?`, `EmployeeId?`, `ScheduledDateTime?`, `AdministeredDateTime?`, `Status?`, `Observations?`, `MedicineId?`, `Page` | todos menos `MedicinePatientClinicalConditionId` |
| `MedicineFilterDTO` | `Id?`, `Name?`, `Dosage?`, `Frequency?`, `Description?`, `AdministrationRoute?`, `Page` | todos menos `Frequency` |
| `MedicinePatientClinicalConditionFilterDTO` | `Id`, `PatientId?`, `MedicineId?`, `MedicineName?`, `PatientClinicalConditionId?`, `ClinicalConditionName?`, `ResponsibleEmployeeId?`, `ResponsibleEmployeeName?`, `AdministrationTime?`, `StartDate?`, `EndDate?`, `Page` | todos menos `Id`, `StartDate`, `EndDate` |
| `PatientClinicalConditionFilterDTO` | `Id?`, `PatientId?`, `PatientName`, `ClinicalConditionId?`, `ClinicalConditionName`, `DiagnosisDate?`, `Page` | todos |
| `PatientEmployeeFilterDTO` | `Id?`, `PatientId?`, `PatientName?`, `EmployeeId?`, `EmployeeName?`, `ResponsibilityFunction?`, `StartDate?`, `EndDate?`, `Page` | todos menos `Id` |
| `PatientFilterDTO` (namespace `Filters`) | `Id`, `Name`, `BirthDate`, `Phone`, `Document`, `Gender`, `Cpf`, `Observations`, `BloodTypeId?`, `ResponsableName`, `DocumentResponsable` (sem `Page`) | **Não usado** (o filtro de acolhidos usado é o homônimo em `DataTransferObject`) |
| `AvailablePermissionFilterDTO`, `CareServiceFilterDTO`, `LoginAccountFilterDTO`, `PaymentFilterDTO`, `ResponsibleFilterDTO`, `UserPermissionFilterDTO` | (campos da respectiva entidade + `Page`) | **Não usados** (`CareServiceFilterDTO` aparece só na interface `ICareServiceApp`) |

**Pageds não usados:** `PagedCareServiceDTO` (só em `ICareServiceApp`), `PagedIllnessDTO`, `PagedPatientIllnessDTO`, `PagedPaymentDTO`, `PagedResponsibleDTO`. O nome `PagedAcesseLog` (sic) foge do padrão `Paged...DTO`.

### A.5.4 Utils e Validators

**`SistemaDeCadastro.Domain/Utils/DateTimeUtils.cs`** (classe estática, a que é usada):

| Membro | Regra |
|---|---|
| `SaoPauloTimeZone` (privado, `static readonly`) | Resolvido uma vez por `ResolveSaoPauloTimeZone()`: tenta `"America/Sao_Paulo"` (IANA, Linux/containers) e `"E. South America Standard Time"` (Windows), ignorando `TimeZoneNotFoundException`/`InvalidTimeZoneException`; se nenhum existir, cria fuso fixo `-03:00` ("Horario de Brasilia"), justificável porque o Brasil não tem horário de verão desde 2019. |
| `ConvertWallClockToUtc(DateTime)` | Força `Kind = Unspecified` e converte de horário de São Paulo para UTC. **Não usado** fora do arquivo. |
| `ConvertUtcToWallClock(DateTime)` | Força `Kind = Utc` e converte para horário de São Paulo. Usado internamente por `NowSaoPaulo`. |
| `NowSaoPaulo()` | `ConvertUtcToWallClock(DateTime.UtcNow)` com `Kind = Unspecified`: "agora" em São Paulo independentemente do fuso do servidor (Cloud Run roda em UTC). Usado em `MedicationAdministrationRepository`, `MedicationAdministrationApp`, `MaintenanceRepository`, `MedicinePatientClinicalConditionRepository` e na auditoria. |
| `GetSaoPauloOffset(DateTime)` | `SaoPauloTimeZone.GetUtcOffset(...)` (hoje -03:00). Usado por `ToSaoPauloOffset`. |
| `ToSaoPauloOffset(DateTime)` | `new DateTimeOffset(wallClock, offset)` → serializa como `2026-10-14T14:41:00-03:00`, para o front calcular o instante certo. Usado em lembretes, histórico e relatório do dia. |

**`SistemaDeCadastro.Shared/Utils/DateTimeUtils.cs`**: cópia antiga e reduzida (namespace `SistemaDeCadastro.Shared.Utils`) com apenas `ConvertWallClockToUtc` e `ConvertUtcToWallClock`, e `FindSystemTimeZoneById("America/Sao_Paulo")` **sem fallback** (quebraria no Windows sem o id IANA). A pasta `SistemaDeCadastro.Shared` **não tem `.csproj`, não está no `.sln` e não é referenciada** por nenhum arquivo: nem é compilada. É duplicação morta.

**`MedicationStatus`** (`Domain/Utils/MedicationStatus.cs`) — regra única de "a dose foi dada?":

| Membro | Regra exata |
|---|---|
| `Administered` | `"Administrado", "Administrada", "Realizado", "Realizada", "Ministrado", "Ministrada", "Administered"` |
| `NotAdministered` | `"Não administrado", "Nao administrado", "Não administrada", "Nao administrada", "Cancelado", "Cancelada", "NotAdministered", "Not administered", "Canceled", "Cancelled"` |
| `IsAdministered(status)` | Não vazio e igual (após `Trim`, ignorando maiúsculas) a algum de `Administered`. Usado só por `WasGiven`. |
| `IsNotAdministered(status)` | Idem para `NotAdministered`. Usado no relatório do dia e no `MedicationAdministrationApp`. |
| `WasGiven(status, administeredDateTime)` | `!IsNotAdministered(status) && (administeredDateTime != null || IsAdministered(status))`. Usado no relatório do dia. |

Observação: o `AdminOverviewRepository` usa `NotAdministeredStatuses.Contains(m.Status)` dentro da consulta SQL, ou seja, comparação exata (sem `Trim`), sujeita à collation do MySQL.

**Validators** (`Domain/Validators`, todos estáticos, todos com `Normalize` que remove tudo que não é dígito e devolve `""` para nulo/branco):

| Validator | `IsValid` — regra exata | Mensagem (`MensagemInvalido`) | Quem usa |
|---|---|---|---|
| `CpfValidator` | 11 dígitos; rejeita todos iguais; recalcula os 2 dígitos verificadores (módulo 11: pesos 10→2 para o 1º e 11→2 para o 2º; resto < 2 → 0, senão 11 − resto). | "CPF inválido." | `PatientApp`, `EmployeeApp` |
| `CepValidator` | 8 dígitos e não pode ser `00000000`. | "CEP inválido." | Só `ViaCepClient` (que não é usado) |
| `PhoneValidator` | 10 ou 11 dígitos; DDD (2 primeiros) deve estar na lista Anatel (11–19, 21, 22, 24, 27, 28, 31–35, 37, 38, 41–49, 51, 53–55, 61–69, 71, 73–75, 77, 79, 81–89, 91–99); com 11 dígitos o 3º dígito deve ser `9` (celular); com 10, o 3º deve estar entre `2` e `5` (fixo). | "Telefone inválido." | `PatientApp`, `EmployeeApp`, `ResponsibleApp`, `InstitutionApp` |
| `PasswordValidator` | Não nula/vazia, `Length >= MinLength (8)`, pelo menos uma letra (`char.IsLetter`) e um dígito (`char.IsDigit`). Sem exigência de maiúscula ou símbolo. | "A senha deve ter pelo menos 8 caracteres, com letras e números." | `AuthApp` (redefinição), `LoginAccountApp` |

### A.5.5 ApiResponse e ApiErrors

**`ApiResponse`** é o envelope padrão de quase todas as operações de escrita (e de várias leituras):

| Propriedade | Uso |
|---|---|
| `Success` (bool) | Resultado da operação. |
| `Message` (string) | Mensagem de sucesso (ex.: "... cadastrado com sucesso"). Em `PatientController` também recebe o erro genérico. |
| `ErrorMessage` (string) | Mensagem de erro de negócio ("Log de acesso não encontrado.") ou a mensagem genérica com código vinda de `ApiErrors.From`. |
| `IsBusinessExcpetion` (bool, nome com erro de digitação) | Marca erro de regra de negócio; só é definido como `true` em 2 lugares (`MedicationAdministrationApp`, medicamento já registrado no horário; `MedicinePatientClinicalConditionApp`). |
| `Data` (object) | Carga útil (entidade, DTO, lista, token). |

Contrato HTTP: os controllers devolvem quase sempre `Ok(ret)` (136 ocorrências de `return Ok(`, contra 2 `Forbid` e 1 `NotFound`), então **o front deve olhar `success`**, não o status HTTP, para saber se deu certo (o JSON sai em camelCase pelo padrão do ASP.NET Core).

**`ApiErrors`** (estático):
- `GenericMessage = "Não foi possível concluir a operação. Tente novamente mais tarde."`
- `Logger` (`ILogger?`): definido em `Program.cs` com a categoria `"SistemaDeCadastro.Erros"`.
- `From(Exception ex)`: gera código de 8 caracteres (`Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()`), registra a exceção completa com `LogError(ex, "Erro inesperado (código {ErrorCode})", code)` (ou, sem logger, no stderr com data UTC) e devolve `"{GenericMessage} (código {code})"`. Objetivo: não vazar para o cliente nomes de tabelas/colunas/constraints e permitir que o suporte ache o erro no log do Cloud Run pelo código. Usado em 28 arquivos (Apps e `PatientController`).

### A.5.6 SistemaCadastroContext

Arquivos: `Domain/SistemaCadastroContext/SistemaCadastroContext.cs` e `SistemaCadastroContext.Audit.cs` (classe `partial SistemaDeCadastroContext`). Banco: MySQL 8.4 via Pomelo (`UseMySql(..., ServerVersion.Parse("8.4.8-mysql"))`, em `Program.cs`).

**Construtores:** vazio (ferramentas do EF; sem usuário → filtro fechado) e `(DbContextOptions<SistemaDeCadastroContext>, ICurrentUserServiceContext)`.

**DbSets (21):** `Patients`, `Responsibles`, `Employees`, `Departments`, `MedicationAdministrations`, `ClinicalConditions`, `PatientClinicalConditions`, `BloodTypes`, `Medicines`, `MedicinePatientClinicalConditions`, `PatientEmployees`, `LoginAccounts`, `AvailablePermissions`, `UserPermissions`, `AccessLogs`, `Appointments`, `Payments`, `Institutions`, `Plans`, `Subscriptions`, `SubscriptionPayments`. Sem `DbSet`: `CareService` (por convenção do EF Core, entra no modelo assim mesmo, por ser alcançável pelas navegações `Appointment.CareServices`, `Patient.CareServices` e `LoginAccount.CareServices`, porém sem configuração: nome de tabela por convenção e sem filtro), `MedicinePatientIllness` e `MedicinePatientIllnessHistoric` (fora do modelo).

**Filtros globais (multi-instituição).** A base é a propriedade:

```csharp
private const long NoInstitution = -1;
private long? CurrentInstitutionId =>
    _currentUserService == null ? NoInstitution
    : _currentUserService.IsPlatformAdmin ? null
    : _currentUserService.InstitutionId ?? NoInstitution;
```

Ou seja: sem serviço de usuário → `-1` (nenhuma instituição tem esse id, então nada volta: *fail-closed*); admin da plataforma → `null` (filtro desligado); usuário comum → sua instituição, ou `-1` se o token não trouxer instituição. Como o filtro referencia uma propriedade da instância do contexto, o EF avalia o valor a cada consulta (por requisição). Todos têm a forma `CurrentInstitutionId == null || <caminho>.InstitutionId == CurrentInstitutionId`:

| Entidade | Caminho do filtro |
|---|---|
| `Patient`, `Employee`, `Department`, `Appointment`, `Medicine` | `x.InstitutionId` (próprio) |
| `MedicationAdministration` | `x.Patient.InstitutionId` |
| `Responsible`, `PatientClinicalCondition`, `PatientEmployee` | `x.Patient.InstitutionId` |
| `MedicinePatientClinicalCondition` | `x.PatientClinicalCondition.Patient.InstitutionId` |
| `Payment` | `x.Appointment.InstitutionId` |
| `AccessLog` | `x.User.InstitutionId` (cada instituição vê só os logs dos próprios usuários) |

**Sem filtro:** `ClinicalCondition`, `BloodType` (catálogos globais), `LoginAccount` (restrição no `LoginAccountApp`), `AvailablePermission`, `UserPermission`, `Institution`, `Plan`, `Subscription`, `SubscriptionPayment`. Não há filtro de soft delete. Consequência: registros com `InstitutionId` nulo (`Employee`, `Department`, `Appointment`, `Medicine` permitem nulo) ficam invisíveis para todos, exceto o admin da plataforma; logs de usuários sem instituição também.

**Destaques do Fluent API:**
- Nomes de tabelas e colunas em português/snake_case (`acolhidos.id_acolhido`, `administracoes_medicamento.data_hora_prevista`, `contas_login.senha_hash`, `log_acesso.ip_acesso` etc.); `HasKey(Id)` + `ValueGeneratedOnAdd()` em todas.
- **Todas** as FKs com `DeleteBehavior.Restrict`: o banco não apaga em cascata, por isso existem `DeletePatientWithDependencies`, `HasDependencies`, `IsInUse` e a ordem filho → pai no `MaintenanceRepository`.
- `LoginAccount`: `HasAlternateKey(UserId)`; `UserPermission`, `AccessLog`, `Appointment` e `Payment` apontam para ela com `HasPrincipalKey(e => e.UserId)` (FK para `UserId`, não para `Id`).
- Índices únicos: `Patient.Cpf` e `Employee.Cpf` (**globais**, embora o `PatientApp` só verifique CPF repetido dentro da instituição: CPF já usado em outra instituição esbarra no índice e vira erro genérico), `Institution.Cnpj`, `LoginAccount.Email`, `Payment.ExternalTransactionId`.
- Tipos de coluna: `date` (nascimento, admissão, diagnóstico, vigência das prescrições e vínculos), `datetime` (horários de dose, cadastro, logs, assinaturas), `time` (`horario_administracao`), `text` (observações, descrições, endereço), `decimal(10,2)` (valores).
- `HasDefaultValue(true)` em `LoginAccount.Active` e `AvailablePermission.Active`. Atenção (comportamento conhecido do EF Core): em `bool` com default no banco, gravar `false` num insert faz o EF omitir a coluna, e o banco grava `true`.
- Comprimentos: `Status` 30; `Action` 255; `IpAddress` 45; nomes até 150; `PrescribedDosage`/`Frequency` 100 (obrigatórios).
- **Sem `HasData` (seed)**, sem conversões de valor (`HasConversion`) e `OnModelCreatingPartial` sem implementação.

**`Configurations/MedicinePatientClinicalConditionConfiguration.cs`:** `IEntityTypeConfiguration<MedicinePatientClinicalCondition>` que definiria `AdministrationTime` como `time` e converteria `StartDate`/`EndDate` de São Paulo para UTC com coluna `timestamp with time zone`. **Não é aplicada** (não há `ApplyConfiguration`/`ApplyConfigurationsFromAssembly`) e estaria errada se fosse: `timestamp with time zone` é tipo do PostgreSQL, não do MySQL; usa `FindSystemTimeZoneById("America/Sao_Paulo")` sem fallback; e aplica um `ValueConverter<DateTime, DateTime>` a `StartDate`, que é `DateTime?`.

**Auditoria (`SistemaCadastroContext.Audit.cs`).** Sobrescreve `SaveChanges(bool)` e `SaveChangesAsync(bool, CancellationToken)` com o mesmo fluxo:
1. `CollectPendingAudits`: se não houver `UserId` do usuário logado (ex.: o próprio login, que atualiza `LastLogin`) ou se `acceptAllChangesOnSuccess == false`, não audita. Senão faz `DetectChanges()` e percorre `ChangeTracker.Entries()`, **ignorando `AccessLog`** (evita log do log) e entidades sem chave. Guarda `Added` (identidade), `Modified` (chave + diferenças) e `Deleted` (chave + identidade) **antes** do save (depois os valores originais se perdem).
2. Executa o `SaveChanges` real (o resultado retornado é o desse save).
3. Se houver pendências, `AddAuditLogs` cria um `AccessLog` por entidade com `UserId` e `IpAddress` do `ICurrentUserServiceContext`, `DateTime = DateTimeUtils.NowSaoPaulo()`, `Action = "{Criou|Alterou|Excluiu} {rótulo} #{chave}"` (truncado em 255) e `Observation` (truncado em 4000) e grava num **segundo `SaveChanges`**.
4. Se o segundo save falhar, `DiscardAuditLogs` desanexa os logs (`Detached`) e escreve `[Auditoria] Falha ao gravar log_acesso` no console: a alteração do usuário continua salva.

Detalhes: rótulos em português pelo dicionário `AuditEntityNames` (20 entidades, ex.: `Patient` → "Acolhido", `MedicinePatientClinicalCondition` → "Medicamento programado"); `DescribeIdentity` usa a primeira propriedade chamada `Name`, `Nome` ou `Email`; `DescribeChanges` lista `Campo: antigo → novo; ...` só das propriedades realmente alteradas ("Nenhum valor alterado." se nenhuma); campos cujo nome contém `password`, `senha`, `hash`, `token` ou `secret` aparecem só como `(alterado)`; `FormatValue` formata em pt-BR (nulo/vazio → "(vazio)", bool → "Sim"/"Não", data `dd/MM/yyyy` com `HH:mm` quando há hora, `TimeSpan` `hh:mm`, textos truncados em 200). A tabela de destino é `log_acesso`. A auditoria **não** preenche automaticamente `CreatedAt` nem `InstitutionId` das entidades: isso é feito nas Apps (ex.: `PatientApp`, `DepartmentApp`, `MedicineApp`). Operações com `ExecuteDeleteAsync` não passam pelo `SaveChanges`, por isso `MaintenanceRepository` e `MedicinePatientClinicalConditionRepository` gravam o log manualmente.

### A.5.7 CurrentUserServiceContext (contexto do usuário logado)

**Interface** `SistemaDeCadastro.Domain/Interface/ICurrentUserServiceContext.cs` (namespace `SistemaDeCadastro.APP.Interface`, embora esteja no projeto Domain):

| Membro | Implementação padrão na interface |
|---|---|
| `long? InstitutionId { get; }` | (abstrato) |
| `long? UserId` | `=> null` (para não quebrar fakes de teste) |
| `string? IpAddress` | `=> null` |
| `string? Role` | `=> null` |
| `bool IsPlatformAdmin` | `!InstitutionId.HasValue && Role == "Administrador"` (ignorando maiúsculas) |

**Implementação** `SistemaDeCadastro/Services/CurrentUserServiceContext.cs` (no projeto da API, mas com namespace `SistemaDeCadastro.APP.APP`), registrada como `AddScoped`. Recebe `IHttpContextAccessor` e `IConfiguration` e lê tudo de `HttpContext.User` (claims do JWT já validado):

| Propriedade | Como obtém |
|---|---|
| `InstitutionId` | Primeira claim encontrada entre `"institutionId"`, `"InstitutionId"` e `"id_instituicao"`; `long.TryParse` (falha → `null`). O token gerado pelo `AuthApp` emite `"institutionId"`; para admin sem instituição, o valor vem vazio e vira `null`. |
| `UserId` | Claim `"UserId"` (= `LoginAccount.UserId`), `TryParse`. |
| `Role` | Claim `ClaimTypes.Role` (= `LoginAccount.UserType`); branco → `null`. |
| `IsPlatformAdmin` | Sobrescreve a regra da interface: usuário autenticado **e** sem `InstitutionId` **e** `user.IsInRole(r)` para algum papel de `AdminBackoffice:Roles` (configuração; se vazio, `["Administrador"]`). Mesmo critério da policy `SaasAdmin`. |
| `IpAddress` | Primeiro item de `X-Forwarded-For` (atrás do Cloud Run) ou `Connection.RemoteIpAddress` (IPv4 mapeado em IPv6 é convertido para IPv4); truncado em 45 caracteres (tamanho da coluna `ip_acesso`). Como o primeiro item do cabeçalho pode ser enviado pelo próprio cliente, o IP auditado não é prova forte de origem. |

É esse objeto que o `SistemaDeCadastroContext` consulta para os filtros (`IsPlatformAdmin`, `InstitutionId`) e para a auditoria (`UserId`, `IpAddress`), e que as Apps usam para preencher `InstitutionId` nos cadastros.

## A.6 `Program.cs` linha a linha (agrupado)

`SistemaDeCadastro/Program.cs` (388 linhas) usa *top-level statements* do .NET 8. Tem duas metades: **registro de serviços** (`builder.Services...`, linhas 19–355) e **pipeline de middlewares** (`app.Use...`, linhas 357–388). Qualquer configuração obrigatória ausente (connection string, senha do banco, `Jwt:Key`/`Issuer`/`Audience`) lança `InvalidOperationException` **na subida**: a API não inicia mal configurada (*fail fast*).

### A.6.1 Registro de serviços

| Linhas | Bloco | O que faz e por quê |
|---|---|---|
| 19 | `WebApplication.CreateBuilder(args)` | Cria o host e lê `appsettings.json`, `appsettings.{Ambiente}.json` e variáveis de ambiente (nomes com `__` viram seções, ex.: `Cors__AllowedOrigins__0`, `Jwt__Key`). |
| 23–44 | **CORS** | Lê `Cors:AllowedOrigins` (array), descarta vazios, faz `Trim` e tira a `/` final. Se ficar vazio, só escreve um aviso no console. Registra a policy `"Frontend"`: `WithOrigins(allowedOrigins)` + `AllowAnyMethod()` + `AllowAnyHeader()`. Sem `AllowCredentials`, porque o token vai no cabeçalho `Authorization`, não em cookie. Em produção, a origem é o front na Vercel. |
| 47–72 | **Connection string** | Lê `ConnectionStrings:DefaultConnection`; se vazia, lança exceção. Se a string **não** contém `password=`/`pwd=`, exige a variável `DB_PASSWORD` e concatena `password=...;`. Assim a senha do banco nunca precisa estar no `appsettings` versionado (no `appsettings.json`, a connection string é `""`). |
| 77–93 | **DbContext** | `AddDbContext<SistemaDeCadastroContext>` com `UseMySql(connectionString, ServerVersion.Parse("8.4.8-mysql"))` (provider **Pomelo**). A versão é fixa, então o EF não precisa abrir conexão na subida para detectá-la. `LogTo(Console.WriteLine, LogLevel.Information)` só em `Development`, para não gerar uma linha de log por SQL no Cloud Run. Registro *scoped*: um contexto por requisição. |
| 96 | `AddHttpContextAccessor()` | Permite ao `CurrentUserServiceContext` ler as claims do usuário fora do controller (A.5.7). |
| 97 | `AddMemoryCache()` | Cache em memória usado pelo `LoginAttemptGuard` para guardar o contador de falhas por e-mail. |
| 98 | `AddSingleton<ILoginAttemptGuard, LoginAttemptGuard>()` | **Singleton**: o contador de tentativas precisa sobreviver entre requisições. Fica na memória de cada instância (não é compartilhado entre réplicas do Cloud Run). |
| 103–110 | **E-mail (SMTP)** | Faz o bind da seção `Email` em `EmailSettings` (host, porta, SSL, usuário, remetente). A senha pode vir de `SMTP_PASSWORD`. Registra `EmailSettings` como singleton e `IEmailSender → SmtpEmailSender` como *scoped*. Sem SMTP configurado o sistema funciona; só o e-mail de "esqueci a senha" não sai. |
| 114–133 | **Rate limiting** | `AddRateLimiter` com `RejectionStatusCode = 429`. Policy `"login"`: a partição é o IP de origem, que vem do primeiro valor de `X-Forwarded-For` (atrás do proxy do Cloud Run) ou, se não houver, de `RemoteIpAddress`. Janela fixa de **10 requisições por minuto**, `QueueLimit = 0` (sem fila: o excedente recebe 429 na hora). Complementa o bloqueio por e-mail do `LoginAttemptGuard`. |
| 137–162 | **DI das Apps** | 25 `AddScoped<IXApp, XApp>()`, mais `AddScoped<ICurrentUserServiceContext, CurrentUserServiceContext>()` (linha 161). `CurrentUserServiceApp` e `MedicinePatientIllnessHistoricApp` **não** são registradas (código morto, A.8). |
| 165–188 | **DI dos repositórios** | 24 `AddScoped<IXRepository, XRepository>()`. `IMedicinePatientIllnessHistoricRepository` não é registrado. `IInternalAssistantRepository` é registrado, mas ninguém o injeta. |
| 191–194 | `AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))` | Registro genérico aberto. **Ninguém injeta `IBaseRepository<T>`**: os repositórios específicos herdam de `BaseRepository<T>` diretamente. Além disso, o construtor do `BaseRepository` pede `DbContext`, tipo não registrado (só `SistemaDeCadastroContext` está), então resolver esse serviço falharia. |
| 197–202 | `AddHttpClient<IViaCepClient, ViaCepClient>` | *Typed client* com `BaseAddress = https://viacep.com.br/` e timeout de 5 s. **Nunca injetado** em App ou controller (código morto). |
| 205 | `AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies())` | Varre os assemblies procurando *profiles* do AutoMapper. **Não existe nenhum `Profile`/`CreateMap` nem uso de `IMapper`** no código: o mapeamento entidade↔DTO é todo manual (sobra). |
| 208 | `AddControllers()` | Habilita os controllers MVC (os 24 de `Controller/V1`). |
| 212–231 | **Leitura do JWT** | Lê `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`; qualquer um vazio lança exceção. (`Jwt:ExpiresInMinutes` é lido pelo `AuthApp` ao **emitir** o token, não aqui.) |
| 234–282 | **Autenticação JWT Bearer** | Esquema padrão `JwtBearer`. `RequireHttpsMetadata = false` (o TLS termina no Cloud Run). `SaveToken = true`. Valida emissor, audiência, assinatura (`SymmetricSecurityKey` com os bytes UTF-8 da chave, HMAC) e validade, com **`ClockSkew = TimeSpan.Zero`** (o padrão do .NET seria 5 minutos de tolerância). Eventos: `OnAuthenticationFailed` e `OnChallenge` só escrevem no console. **`OnTokenValidated`** chama `IAuthApp.IsSessionValid(principal)`, que busca a conta no banco pela claim `UserId` e rejeita (`context.Fail`) se a conta não existe, está inativa, ou se o papel (`ClaimTypes.Role`) ou o `institutionId` do token diferem dos atuais. Na prática, um token emitido antes de a conta ser desativada ou ter o papel trocado deixa de valer na hora, ao custo de **uma consulta ao banco por requisição autenticada**. |
| 287–294 | **Papéis administrativos** | Lê `AdminBackoffice:Roles` (array); se ausente, usa `{"Administrador"}`. O `appsettings.json` atual não define a seção, então vale o padrão. |
| 297–319 | **Policy `SaasAdmin`** | `RequireAssertion`: (1) autenticado; (2) `IsInRole` em algum dos papéis administrativos; (3) **sem** claim `institutionId`/`InstitutionId`. Ou seja, administrador **de instituição** não passa: só o administrador da plataforma, que não tem instituição. É a base do isolamento do back-office. |
| 322–355 | **Swagger** | `AddEndpointsApiExplorer` + `AddSwaggerGen` com o documento `"v1"` ("SistemaDeCadastro API") e o esquema de segurança `Bearer` (HTTP, `bearer`, formato JWT) aplicado globalmente, para testar endpoints protegidos colando o token. |

### A.6.2 Pós-build

| Linhas | Bloco | O que faz |
|---|---|---|
| 357 | `builder.Build()` | Fecha o contêiner de DI e cria o `app`. |
| 361–363 | `ApiErrors.Logger = ...CreateLogger("SistemaDeCadastro.Erros")` | Injeta, num campo **estático**, o logger usado por `ApiErrors.From(ex)`. Assim os erros inesperados capturados nas Apps saem como log estruturado (com stack trace), enquanto o cliente recebe só a mensagem genérica com código de 8 caracteres (A.5.5). |

### A.6.3 Pipeline de middlewares (a ordem importa)

| Ordem | Linha | Middleware | Papel |
|---|---|---|---|
| 1 | 368–372 | `UseSwagger()` + `UseSwaggerUI()` | **Só em Development** (o Dockerfile define `ASPNETCORE_ENVIRONMENT=Production`, então em produção não há Swagger). |
| 2 | 374 | `UseHttpsRedirection()` | Redireciona HTTP→HTTPS quando há porta HTTPS conhecida. No contêiner só existe `http://+:8080`, e o HTTPS é feito pelo Cloud Run na frente; ali o middleware não tem para onde redirecionar. |
| 3 | 376 | `UseRouting()` | Escolhe o endpoint (controller/action) pela URL. Precisa vir antes de CORS, autenticação e autorização, para elas saberem qual endpoint e quais atributos (`[Authorize]`, `[EnableRateLimiting]`) se aplicam. |
| 4 | 378 | `UseCors("Frontend")` | Responde ao *preflight* `OPTIONS` e adiciona os cabeçalhos CORS só para as origens permitidas. Vem antes da autenticação para o *preflight* (que não leva token) não levar 401. |
| 5 | 380 | `UseAuthentication()` | Lê `Authorization: Bearer <token>`, valida o JWT (e roda o `OnTokenValidated` → `IsSessionValid`) e preenche `HttpContext.User`. |
| 6 | 382 | `UseAuthorization()` | Aplica `[Authorize]`, `[AllowAnonymous]` e a policy `SaasAdmin` do endpoint escolhido: 401 se não autenticado, 403 se autenticado sem permissão. |
| 7 | 384 | `UseRateLimiter()` | Aplica a policy `"login"` aos endpoints marcados com `[EnableRateLimiting("login")]` (Login, ForgotPassword, ResetPassword). Está depois da autorização, mas esses três são `[AllowAnonymous]`, então a requisição sempre chega até ele. |
| 8 | 386 | `MapControllers()` | Mapeia as rotas por atributo dos controllers. |
| 9 | 388 | `app.Run()` | Sobe o servidor Kestrel (porta 8080 no contêiner). |

**O que não existe no pipeline** (vale saber se a banca perguntar): não há middleware global de exceções (`UseExceptionHandler`); os erros são tratados com `try/catch` em cada App. Não há `UseHsts`, nem *fallback policy* de autorização (por isso o `BloodTypeController` fica público), nem `UseStaticFiles`: o front é servido à parte, pela Vercel.

## A.7 Front-end

### A.7.1 Rotas (`src/router/index.js`)

O router usa `createWebHistory()` (URLs sem `#`), `scrollBehavior` que rola suavemente ao topo e **todas** as telas importadas sob demanda (`() => import(...)`), o que gera um chunk JS por tela no build. São 35 entradas: 1 redirect + 34 rotas nomeadas. Todos os arquivos referenciados existem.

| Path | name | Arquivo da view | meta |
|---|---|---|---|
| `/` | — | (redirect para `/login`) | — |
| `/home` | `home` | `views/Home/index.vue` | requiresAuth, layout `content` |
| `/dashboard` | `dashboard` | `views/dashboard/index.vue` | requiresAuth, `content` |
| `/patient-reminders` | `patient-reminders` | `views/PatientReminders/index.vue` | requiresAuth, `content` |
| `/patient-medicines` | `patient-medicines` | `views/PatientMedicines/index.vue` | requiresAuth, `content` |
| `/patient-medicines/edit/:id` | `patient-medicines-edit` | `views/PatientMedicines/edit.vue` | requiresAuth, `content` |
| `/patient-medicines/new` | `patient-medicines-new` | `views/PatientMedicines/create.vue` | requiresAuth, `content` |
| `/patients` | `patients` | `views/Patients/index.vue` | requiresAuth, `content` |
| `/patients-new` | `patients-new` | `views/Patients/Create.vue` | requiresAuth, `content` |
| `/patients/details/:id` | `patient-details` | `views/Patients/details.vue` | requiresAuth, `content` |
| `/patients/update/:id` | `patient-update` | `views/Patients/update.vue` | requiresAuth, `content` |
| `/medicamentos` | `medicamentos` | `views/Medicine/index.vue` | requiresAuth, `content` |
| `/condicoes-clinicas` | `condicoes-clinicas` | `views/ClinicalConditions/index.vue` | requiresAuth, `content` |
| `/departamentos` | `departamentos` | `views/Departments/index.vue` | requiresAuth, `content` |
| `/employees` | `employees` | `views/Employees/index.vue` | requiresAuth, `content` |
| `/employees-new` | `employees-new` | `views/Employees/create.vue` | requiresAuth, `content` |
| `/employees/details/:id` | `employees-details` | `views/Employees/details.vue` | requiresAuth, `content` |
| `/employees/update/:id` | `employees-update` | `views/Employees/update.vue` | requiresAuth, `content` |
| `/administered-medicines-history` | `administered-medicines-history` | `views/MedicationAdministrations/history.vue` | requiresAuth, `content` |
| `/daily-medication-report` | `daily-medication-report` | `views/MedicationAdministrations/daily-report.vue` | requiresAuth, `content` |
| `/daily-medication-report/print` | `daily-medication-report-print` | `views/MedicationAdministrations/daily-report-print.vue` | requiresAuth, layout **`blank`** |
| `/appointments` | `appointments` | `views/Appointments/index.vue` | requiresAuth, `content` |
| `/appointments/new` | `appointments-new` | `views/Appointments/create.vue` | requiresAuth, `content` |
| `/appointments/update/:id` | `appointments-update` | `views/Appointments/update.vue` | requiresAuth, `content` |
| `/internal-agent` | `internal-agent` | `views/InternalAgent/index.vue` | requiresAuth, `content` |
| `/admin/overview` | `admin-overview` | `views/AdminOverview/index.vue` | requiresAuth, **superAdmin**, `content` |
| `/admin/overview/print` | `admin-overview-print` | `views/AdminOverview/print.vue` | requiresAuth, **superAdmin**, **`blank`** |
| `/admin/accounts` | `admin-accounts` | `views/AdminAccounts/index.vue` | requiresAuth, **superAdmin**, `content` |
| `/admin/accounts/new` | `admin-account-new` | `views/AdminAccounts/Create.vue` | requiresAuth, **superAdmin**, `content` |
| `/admin/maintenance` | `admin-maintenance` | `views/AdminMaintenance/index.vue` | requiresAuth, **superAdmin**, `content` |
| `/admin/logs` | `admin-logs` | `views/AdminLogs/index.vue` | requiresAuth, **superAdmin**, `content` |
| `/profile` | `profile` | `views/Profile/index.vue` | requiresAuth, `content` |
| `/login` | `login` | `views/Login.vue` | layout `blank` (pública) |
| `/forgot-password` | `forgot-password` | `views/ForgotPassword.vue` | layout `blank` (pública) |
| `/:pathMatch(.*)*` | `NotFound` | `views/NotFound.vue` | layout `blank` (pública, captura qualquer caminho desconhecido) |

Observações sobre os nomes: os paths misturam inglês e português (`/medicamentos`, `/condicoes-clinicas`, `/departamentos`) e há dois estilos para "novo" (`/patients-new` e `/employees-new` com hífen; `/appointments/new` e `/patient-medicines/new` com barra).

**Como a meta `layout` é usada.** Não é o router que aplica o layout: `App.vue` tem o computed `resolveLayoutVariant`, que devolve `layouts/default.vue` quando `meta.layout === 'content'`, `layouts/blank.vue` quando é `'blank'` e `false` (nada renderizado) em qualquer outro caso. Os dois layouts usam `<RouterView>` com `:key="route.fullPath"`, o que força remontar o componente a cada mudança de URL (inclusive só de query).

**Guard `router.beforeEach(to => ...)`**: executa, na ordem:

1. `const isLoggedIn = auth.loggedIn()`. `loggedIn()` relê o sessionStorage (chave `tltkn`) e devolve `true` se o objeto salvo tem `token`. **Não decodifica o JWT nem confere a expiração (`exp`)**: um token vencido ainda conta como "logado" para o guard. A expiração só é tratada depois, quando o backend responde 401 e o interceptor de resposta (A.7.2) limpa a sessão.
2. Se `to.meta.requiresAuth` e não está logado: `return { name: 'login', query: { redirect: to.fullPath } }`. O `Login.vue` lê `route.query.redirect` e, após o login, faz `router.push(redirect)`; sem `redirect`, vai para `/patient-reminders`.
3. Se `to.meta.superAdmin`: lê `auth.getUserStorage()` e considera administrador da plataforma quem tem usuário salvo **e** `institutionId === null || institutionId === undefined`. Caso contrário, `return { name: 'home' }`. O front **não** olha o `userType` aqui; quem bloqueia de verdade é a policy `SaasAdmin` do backend (`Program.cs`), que exige papel administrativo **e** ausência da claim `institutionId`. A checagem do front é só de navegação, já que o sessionStorage pode ser editado pelo usuário.
4. Se está logado e `to.name === 'login'`: `return { name: 'patient-reminders' }` (quem já tem sessão não vê o login).
5. Senão, `return true`.

O comentário acima do guard menciona "login/registro", mas não existe rota de registro.

**Outros hooks:**
- `router.onError((error, to) => ...)`: se a mensagem casa com a regex de falha de import dinâmico (`Failed to fetch dynamically imported module|Importing a module script failed|error loading dynamically imported module`), que acontece quando uma aba antiga tenta buscar um chunk de um build anterior depois de um novo deploy, grava `sessionStorage['chunk-reload-attempted'] = '1'` e faz `window.location.href = to.fullPath`. Faz isso uma vez só, para não entrar em loop. Outros erros são ignorados.
- `router.afterEach(() => sessionStorage.removeItem('chunk-reload-attempted'))`: libera um novo reload num deploy futuro.

### A.7.2 Cliente HTTP e autenticação

**Ordem de carregamento.** `main.js` → `plugins/vuetify/index.js` (`registerPlugins`) → `router` → `auth.js` → `api/login-accounts-api.js` → `api/api-service.js`. Os interceptors do axios são registrados nesse import, antes de qualquer tela abrir. Existe um import circular (`router` → `auth` → `login-accounts-api` → `api-service` → `router`). Ele funciona porque o `api-service` só usa o `router` dentro do interceptor, já em tempo de execução.

#### `src/api/urls.js`

| Export | O que é |
|---|---|
| `config.apiHost` | Endereço base da API, **fixo no código**: `https://sistemadecadastro2-0-git-110409574501.southamerica-east1.run.app/api` (Google Cloud Run). A linha com `https://localhost:7176/api` está comentada. Não existe variável de ambiente: para apontar para o backend local é preciso trocar o comentário. |

#### `src/api/api-service.js`

| Item | O que faz |
|---|---|
| Interceptor de **requisição** (`axios.interceptors.request.use`, no axios **global**) | Se a URL contém `viacep`, devolve a config sem mexer. Senão, lê `sessionStorage.getItem("tltkn")`, faz `JSON.parse` e, se houver `user.token`, define `config.headers.Authorization = 'Bearer <token>'`. Se o JSON estiver corrompido, só registra `console.error`. |
| Interceptor de **resposta** | Sucesso passa direto. No erro, se `error.response.status === 401` e a rota atual não é `login`: remove `tltkn`, mostra `toast.info('Sua sessão expirou. Faça login novamente para continuar.')` e faz `router.push({ name: 'login', query: { redirect: rotaAtual } })` (sem `redirect` quando a rota é `/`). Em todos os casos o erro segue com `Promise.reject(error)`, para a tela tratar no `catch`. Não há tratamento específico para 403. |
| `get(url)` | `axios.get(apiHost + url)`. |
| `getFullUrl(url)` | `axios.get(url)` sem prefixo (pensado para o ViaCEP). **Nunca é chamado.** |
| `getHostedService(url)` | `axios.get(hostserviceApi + url)`. **`hostserviceApi` não está declarado**, então a chamada lançaria `ReferenceError`. Nunca é chamado (sobra de outro projeto). |
| `put(url, json)` | `axios.put(apiHost + url, json)`. |
| `deletar(url)` (exportado como `apiService.delete`) | `axios.delete(apiHost + url)`. |
| `post(url, json, isWebhookApi = false)` | `axios.post(base + url, json)`. Com `isWebhookApi = true` usaria `apiWebhook`, que **também não está declarado**. Nenhuma chamada passa `true`. |
| `getFile(url)` / `postFile(url, data)` | GET/POST com `responseType: 'blob'` (download). **Nunca são chamados.** |
| `export const apiService` | `{ get, getFullUrl, put, post, getFile, delete, postFile, getHostedService }`. |

Todas as funções de `src/api/*-api.js` passam por esse `apiService`, ou seja, pelo **axios global** com os interceptors acima.

#### `src/plugins/axios.js` (alias `@axios`)

Cria `axiosIns = axios.create({})`, uma instância **separada** e vazia, sem `baseURL`. Ela **não** passa pelos interceptors do `api-service` (que ficam no axios global), então não envia token nem trata 401. O único lugar que a importa é `layouts/components/navbar/NavSearchBar.vue` (`axios.get('global-search', ...)`), componente do template que não é usado. Na prática, o arquivo é código morto.

#### `src/auth.js` (export default, objeto singleton)

Chave de sessão: `const keySession = "tltkn"`, gravada no **sessionStorage**. A sessão vale só para a aba atual: some ao fechar a aba e não é compartilhada entre abas. O objeto salvo segue o formato `defaultUser`: `{ id, token, email, avatarUrl, name, userId, userType, institutionId, menus: [], recebedores: [], idsPerfil: [] }`.

| Função | O que faz | Usada por |
|---|---|---|
| `_user` | Cópia em memória do usuário (começa como `defaultUser`). | Interna; `Profile` sobrescreve após salvar. |
| `loggedIn()` | Relê o storage, atualiza `_user` e devolve `Boolean(token)`. Não valida expiração. | `router` (guard). |
| `logIn(email, password)` | Chama `loginAccountsApi.login({ email, password })` (**POST `/LoginAccount/Login`**). Se o corpo é vazio ou `success === false`, devolve `{ isOk:false, message: errorMessage‖message‖'Falha ao autenticar usuário.' }`. Usa `responseBody.data ?? responseBody`, aceita `token` ou `accessToken` (sem token → `'Token não retornado pela API.'`). Monta `_user` aceitando vários nomes de campo (`id ?? loginAccountId ?? idLoginAccount ?? loginAccount.id`, `idsProfile‖idsPerfil`, `avatar‖avatarUrl`), chama `saveUserStorage` e devolve `{ isOk:true, isAuthorized:true, data }`. Em exceção, não lança: devolve `isOk:false`. | `Login.vue`. |
| `logOut()` | Remove `tltkn` e zera `_user`. **Não chama a API** (não há logout no servidor; o JWT continua válido até expirar). | `NavUserProfileMenu.vue`. |
| `returnMenusAuthorized()` | Devolve `getUserStorage().menus`. Sem sessão, daria erro (`null.menus`). | **Ninguém.** |
| `getUser()` | Se não está logado, `{ isOk:false }`. Senão, `{ isOk:true, data: usuário do storage }`. Não consulta a API. | `Profile/index.vue`. |
| `resetPassword(email)` / `changePassword(email, code)` / `createAccount(email, password)` | Stubs: sempre devolvem `{ isOk: true }` sem chamar a API. | **Ninguém.** |
| `saveUserStorage(user)` | `sessionStorage.setItem('tltkn', JSON.stringify(user))`. | `logIn`, `Profile`. |
| `getUserStorage()` | `JSON.parse` do storage, ou `null` se não houver sessão ou o JSON estiver inválido. | Guard, vertical-nav, NavUserProfileMenu, AdminAccounts, Appointments (pega `userId`), ClinicalConditions (`canManage`), Profile. |

O backend (`LoginResponseDTO`) devolve só `UserId, Email, Name, InstitutionId, UserType, Token`. Por isso `id`, `menus`, `idsPerfil`, `avatarUrl` e `recebedores` ficam sempre `null`/vazios. Esse suporte a vários nomes de campo é defensivo, uma herança do template. O `NavUserProfileMenu` cai no fallback das iniciais porque `avatarUrl` nunca vem preenchido.

### A.7.3 Arquivos de API (`src/api/*.js`)

Convenção: `getAll`/`getById`/`create`/`update`/`remove`/`filter`, todas `async` e devolvendo a resposta do axios inteira (as telas extraem `response.data.data ?? response.data`). Os caminhos abaixo são relativos a `apiHost` (`…/api`). **{id}** indica parâmetro de rota e **?id=** indica query string. A coluna "Uso" diz se alguma view ou componente importa a função; "Backend" indica divergência com `Controller/V1/*.cs` (✔ = rota e verbo conferem).

| Arquivo | Função | Verbo + endpoint | Uso | Backend |
|---|---|---|---|---|
| `access-logs-api.js` | `getAll` | GET `/AccessLog/GetAllAccessLogs` | não | ✔ |
| | `getById(id)` | GET `/AccessLog/GetAccessLogById/{id}` | não | ✘ backend espera `?id=` |
| | `create(model)` | POST `/AccessLog/CreateAccessLog` | não | ✔ (SaasAdmin) |
| | `update(model)` | POST `/AccessLog/UpdateAccessLog` | não | ✘ backend é PUT `Update/{id}` |
| | `remove(id)` | DELETE `/AccessLog/DeleteAccessLog/{id}` | não | ✔ |
| | `filter(f)` | POST `/AccessLog/GetAccessLogsByFilter` | AdminLogs | ✔ |
| `admin-overview-api.js` | `getKpis(period)` | GET `/AdminOverview/Kpis?period=` | AdminOverview, print | ✔ |
| | `getRevenueTrend(period)` | GET `/AdminOverview/RevenueTrend?period=` | idem | ✔ |
| | `getSubscriptionMovement(period)` | GET `/AdminOverview/SubscriptionMovement?period=` | idem | ✔ |
| | `getRevenueByPlan(period)` | GET `/AdminOverview/RevenueByPlan?period=` | idem | ✔ |
| | `getSubscriptionStatus()` | GET `/AdminOverview/SubscriptionStatus` | idem | ✔ |
| | `getInstitutions({search,status,plan,sort='revenue_desc',page=1,perPage=10})` | GET `/AdminOverview/Institutions?search=&status=&plan=&sort=&page=&perPage=` (só inclui os filtros preenchidos; `page`/`perPage` sempre) | idem | ✔ |
| | `getPlans()` | GET `/AdminOverview/Plans` | AdminOverview | ✔ |
| | `SUBSCRIPTION_STATUS_META` (const) | — mapa `active/trial/past_due/canceling` → rótulo, cor, ícone | AdminOverview, print | — |
| | `formatRenewalText(row)` | — texto "renova / vencido em / trial até / encerra" + data | AdminOverview, print | — |
| `appointments-api.js` | `getAll` | GET `/Appointment/GetAllAppointments` | dashboard | ✔ |
| | `getById(id)` | GET `/Appointment/GetAppointmentById/{id}` | Appointments/update | ✔ |
| | `create(m)` | POST `/Appointment/CreateAppointment` | Appointments/create | ✔ |
| | `update(id, m)` | PUT `/Appointment/Update/{id}` | Appointments/index, update | ✔ |
| | `remove(id)` | DELETE `/Appointment/DeleteAppointment/{id}` | Appointments/index | ✔ |
| | `filter(f)` | POST `/Appointment/GetPagedAppointmentByFilter` | Appointments/index | ✔ |
| `available-permissions-api.js` | `getAll` | GET `/AvailablePermission/GetAllAvailablePermissions` | não | ✘ backend é `GetAllAvailablePermission` (singular) |
| | `getById(id)` | GET `/AvailablePermission/GetAvailablePermissionById/{id}` | não | ✘ backend `?id=` |
| | `create(m)` | POST `/AvailablePermission/CreateAvailablePermission` | não | ✔ |
| | `update(m)` | POST `/AvailablePermission/UpdateAvailablePermission` | não | ✘ PUT `Update/{id}` |
| | `remove(id)` | DELETE `/AvailablePermission/DeleteAvailablePermission/{id}` | não | ✔ |
| `blood-types-api.js` | `getAll` | GET `/v1/BloodType` | Patients/Create, update | ✔ (controller em `api/v1/[controller]`, sem `[Authorize]`) |
| | `getById(id)` | GET `/v1/BloodType/{id}` | não | ✔ |
| | `create(m)` | POST `/BloodType/CreateBloodType` | não | ✘ não existe (controller só tem GET) |
| | `update(m)` | POST `/BloodType/UpdateBloodType` | não | ✘ não existe |
| | `remove(id)` | DELETE `/BloodType/DeleteBloodType/{id}` | não | ✘ não existe |
| `clinical-conditions-api.js` | `getAll` | GET `/ClinicalCondition/GetAllClinicalConditions` | ClinicalConditions, Patients/*, PatientMedicines/create | ✔ |
| | `getById(id)` | GET `/ClinicalCondition/GetClinicalConditionById?id=` | não | ✔ |
| | `create(m)` | POST `/ClinicalCondition/CreateClinicalCondition` | ClinicalConditions | ✔ (SaasAdmin) |
| | `update(id, m)` | PUT `/ClinicalCondition/Update/{id}` | ClinicalConditions | ✔ (SaasAdmin) |
| | `remove(id)` | DELETE `/ClinicalCondition/DeleteClinicalCondition/{id}` | ClinicalConditions | ✔ (SaasAdmin) |
| | `filter(f)` | POST `/ClinicalCondition/GetClinicalConditionByFilter` | não | ✔ |
| `departments-api.js` | `getAll` | GET `/Department/GetAllDepartments` | Departments, Employees/create, update | ✔ |
| | `getById(id)` | GET `/Department/GetDepartmentById/{id}` | não | ✘ backend `?id=` |
| | `create(m)` | POST `/Department/CreateDepartment` | Departments | ✔ |
| | `update(id, m)` | PUT `/Department/Update/{id}` | Departments | ✔ |
| | `remove(id)` | DELETE `/Department/DeleteDepartment/{id}` | Departments | ✔ |
| | `filter(f)` | POST `/Department/FilterDepartment` | não | ✘ backend é `GetDepartmentByFilter` |
| `employees-api.js` | `getAll` | GET `/Employee/GetAllEmployees` | Appointments/*, PatientMedicines/*, Patients/Create, update | ✔ |
| | `getById(id)` | GET `/Employee/GetEmployeeById/{id}` | Employees/details, update | ✔ |
| | `create(m)` | POST `/Employee/CreateEmployee` | Employees/create | ✔ |
| | `update(id, m)` | PUT `/Employee/Update/{id}` | Employees/update | ✔ |
| | `remove(id)` | DELETE `/Employee/DeleteEmployee/{id}` | não | ✔ |
| | `filter(f)` | POST `/Employee/GetEmployeeByFilter` | Employees/index | ✔ |
| `illnesses-api.js` | `getAll`, `getById(id)`, `create`, `update(m)`, `remove(id)`, `filter` | GET `/Illness/GetAllIllnesses`, GET `/Illness/GetIllnessById/{id}`, POST `/Illness/CreateIllness`, POST `/Illness/UpdateIllness`, DELETE `/Illness/DeleteIllness/{id}`, POST `/Illness/FilterIllness` | não | ✘ **não existe `IllnessController`** no backend atual |
| `institutions-api.js` | `getAll` | GET `/Institution/GetAllInstitutions` | AdminAccounts index/Create | ✔ (SaasAdmin) |
| | `getById(id)` | GET `/Institution/GetInstitutionById/{id}` | AdminAccounts, Profile | ✔ |
| | `create(m)` | POST `/Institution/CreateInstitution` | não | ✔ |
| | `update(m)` | POST `/Institution/UpdateInstitution` | não | ✘ PUT `Update/{id}` |
| | `remove(id)` | DELETE `/Institution/DeleteInstitution/{id}` | não | ✔ |
| `internal-assistant-api.js` | `ask(model)` | POST `/InternalAssistant/Ask` | InternalAgent | ✔ |
| `login-accounts-api.js` | `getAll` | GET `/LoginAccount/GetAllLoginAccounts` | AdminAccounts | ✔ |
| | `getById(id)` | GET `/LoginAccount/GetLoginAccountById/{id}` | Profile | ✔ |
| | `create(m)` | POST `/LoginAccount/CreateLoginAccount` | AdminAccounts/Create | ✔ |
| | `update(id, m)` | PUT `/LoginAccount/Update/{id}` | AdminAccounts, Profile | ✔ |
| | `remove(id)` | DELETE `/LoginAccount/DeleteLoginAccount/{id}` | AdminAccounts | ✔ |
| | `login(m)` | POST `/LoginAccount/Login` | `auth.js` | ✔ (`[AllowAnonymous]`) |
| `maintenance-api.js` | `getSummary` | GET `/Maintenance/Summary` | AdminMaintenance | ✔ (SaasAdmin) |
| | `deleteAllPatients` | DELETE `/Maintenance/DeleteAllPatients` | AdminMaintenance | ✔ |
| | `resetSystemData` | DELETE `/Maintenance/ResetSystemData` | AdminMaintenance | ✔ |
| `medication-administrations-api.js` | `getAll` | GET `/MedicationAdministration/GetAllMedicationAdministrations` | não | ✘ endpoint **comentado** no backend |
| | `getById(id)` | GET `/MedicationAdministration/GetMedicationAdministrationById/{id}` | não | ✘ backend `?id=` |
| | `create(m)` | POST `/MedicationAdministration/CreateMedicationAdministration` | PatientMedicines/index | ✔ |
| | `update(id, m)` | POST `/MedicationAdministration/UpdateMedicationAdministration/{id}` | não | ✘ PUT `Update/{id}` |
| | `remove(id)` | DELETE `/MedicationAdministration/DeleteMedicationAdministration/{id}` | não | ✔ |
| | `filter(f)` | POST `/MedicationAdministration/GetPagedMedicationAdministrationByFilter` | history, dashboard | ✔ |
| | `getMedicineReminders()` | GET `/MedicationAdministration/GetMedicineReminders` | PatientReminders, dashboard | ✔ |
| | `getDailyMedicationReport({date, patientId})` | GET `/MedicationAdministration/GetDailyMedicationReport?date=YYYY-MM-DD&patientId=` (só os preenchidos) | daily-report, daily-report-print | ✔ |
| `medicine-patient-clinical-conditions-api.js` | `getAll` | GET `/MedicinePatientClinicalCondition/GetAll` | não | ✔ |
| | `getById(id)` | GET `/MedicinePatientClinicalCondition/GetById?id=` | PatientMedicines/edit | ✔ |
| | `create(m)` | POST `/MedicinePatientClinicalCondition/Create` | PatientMedicines/create | ✔ |
| | `update(id, m)` | PUT `/MedicinePatientClinicalCondition/Update/{id}` | PatientMedicines/edit | ✔ |
| | `remove(id)` | DELETE `/MedicinePatientClinicalCondition/Delete/{id}` | PatientMedicines/index | ✔ |
| | `filter(f)` | POST `/MedicinePatientClinicalCondition/GetMedicinePatientClinicalConditionByFilter` | PatientMedicines/index | ✔ |
| | `deleteAll()` | DELETE `/MedicinePatientClinicalCondition/DeleteAll` | AdminMaintenance | ✔ (SaasAdmin) |
| `medicines-api.js` | `getAll` | GET `/Medicine/GetAllMedicines` | Medicine, history, PatientMedicines/*, Patients/Create, update | ✔ |
| | `getById(id)` | GET `/Medicine/GetMedicineById?id=` | não | ✔ |
| | `create(m)` | POST `/Medicine/CreateMedicine` | Medicine | ✔ |
| | `update(id, m)` | PUT `/Medicine/Update/{id}` | Medicine | ✔ |
| | `remove(id)` | DELETE `/Medicine/DeleteMedicine/{id}` | Medicine | ✔ |
| | `filter(f)` | POST `/Medicine/GetMedicineByFilter` | não | ✔ |
| `patient-clinical-conditions-api.js` | `getAll` | GET `/PatientClinicalCondition/GetAllPatientClinicalConditions` | não | ✔ |
| | `getById(id)` | GET `/PatientClinicalCondition/GetPatientClinicalConditionById/{id}` | não | ✘ backend `?id=` |
| | `create(m)` | POST `/PatientClinicalCondition/CreatePatientClinicalCondition` | não | ✔ |
| | `update(id)` | POST `/PatientClinicalCondition/UpdatePatientClinicalCondition/{id}` (sem corpo) | não | ✘ PUT `Update/{id}` |
| | `remove(id)` | DELETE `/PatientClinicalCondition/DeletePatientClinicalCondition/{id}` | não | ✔ |
| | `filter(f)` | POST `/PatientClinicalCondition/FilterPatientClinicalCondition` | **PatientMedicines/edit** | ✘ **backend é `GetPatientClinicalConditionByFilter`, ver A.8.4** |
| | `getByPatientId(patientId)` | GET `/PatientClinicalCondition/GetPatientClinicalConditionByPatientId/{patientId}` | Patients/update | ✔ |
| `patient-employees-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)`, `filter` | GET `/PatientEmployee/GetAllPatientEmployees`, GET `/PatientEmployee/GetPatientEmployeeById/{id}`, POST `/PatientEmployee/CreatePatientEmployee`, POST `/PatientEmployee/UpdatePatientEmployee/{id}`, DELETE `/PatientEmployee/DeletePatientEmployee/{id}`, POST `/PatientEmployee/FilterPatientEmployee` | não | ✘ getById (`?id=`), update (PUT), filter (`GetPagedPatientEmployeeByFilter`) |
| `patient-illnesses-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)`, `filter` | `/PatientIllness/GetAllPatientIllnesses`, `.../GetPatientIllnessById/{id}`, `.../CreatePatientIllness`, `.../UpdatePatientIllness/{id}`, `.../DeletePatientIllness/{id}`, `.../FilterPatientIllness` | não | ✘ **não existe `PatientIllnessController`** no backend atual |
| `patients-api.js` | `getAll` | GET `/Patient/GetAllPatients` | Patients/index, Appointments/*, PatientMedicines/*, history, daily-report, InternalAgent, dashboard | ✔ |
| | `getById(id)` | GET `/Patient/GetPatientById?id=` | não | ✔ |
| | `create(m)` | POST `/Patient/CreatePatient` | Patients/Create | ✔ |
| | `update(id, m)` | PUT `/Patient/Update/{id}` | Patients/update | ✔ |
| | `remove(id)` | DELETE `/Patient/DeletePatient/{id}` | não | ✔ |
| | `filter(f)` | POST `/Patient/GetPatientFilter` | Patients/index | ✔ |
| | `getPatientDetails(id)` | GET `/Patient/GetPatientDetails/{id}` | Patients/details, update | ✔ |
| `payments-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)`, `filter` | GET `/Payment/GetAllPayments`, GET `/Payment/GetPaymentById/{id}`, POST `/Payment/CreatePayment`, POST `/Payment/UpdatePayment/{id}`, DELETE `/Payment/DeletePayment/{id}`, POST `/Payment/FilterPayment` | não | ✘ getById (`?id=`), update (PUT), filter (não existe) |
| `plans-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)` | GET `/Plan/GetAllPlans`, GET `/Plan/GetPlanById/{id}`, POST `/Plan/CreatePlan`, POST `/Plan/UpdatePlan/{id}`, DELETE `/Plan/DeletePlan/{id}` | não | ✘ getById (`?id=`), update (PUT) |
| `responsibles-api.js` | `getAll`, `getById(id)`, `create`, `update(id, m)`, `remove(id)` | GET `/Responsible/GetAllResponsibles`, GET `/Responsible/GetResponsibleById/{id}`, POST `/Responsible/CreateResponsible`, PUT `/Responsible/Update/{id}`, DELETE `/Responsible/DeleteResponsible/{id}` | não | ✘ só getById (`?id=`) |
| `subscription-payments-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)` | GET `/SubscriptionPayment/GetAllSubscriptionPayments`, GET `.../GetSubscriptionPaymentById/{id}`, POST `.../CreateSubscriptionPayment`, POST `.../UpdateSubscriptionPayment/{id}`, DELETE `.../DeleteSubscriptionPayment/{id}` | não | ✘ getAll (backend `GetAllSubscriptionsPayment`), getById, update |
| `subscriptions-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)`, `getActiveByInstitution(institutionId)` | GET `/Subscription/GetAllSubscriptions`, GET `.../GetSubscriptionById/{id}`, POST `.../CreateSubscription`, POST `.../UpdateSubscription/{id}`, DELETE `.../DeleteSubscription/{id}`, GET `.../GetActiveSubscriptionByInstitution/{institutionId}` | não | ✘ getById, update. `simulatePaymentApproved/Refused` estão comentadas. |
| `user-permissions-api.js` | `getAll`, `getById(id)`, `create`, `update(id)`, `remove(id)` | GET `/UserPermission/GetAllUserPermissions`, GET `.../GetUserPermissionById/{id}`, POST `.../CreateUserPermission`, POST `.../UpdateUserPermission/{id}`, DELETE `.../DeleteUserPermission/{id}` | não | ✘ getAll (backend `GetAllUserPermission`), getById, update |

Totais: **26 arquivos de API**, **147 funções** de endpoint (sem contar os 2 helpers de `admin-overview-api.js`). **61 são usadas** pelas telas (ou por `auth.js`) e **86 nunca são importadas**. Dez arquivos inteiros não têm nenhum uso: `available-permissions`, `illnesses`, `patient-employees`, `patient-illnesses`, `payments`, `plans`, `responsibles`, `subscription-payments`, `subscriptions` e `user-permissions`. Endpoints do backend sem função correspondente no front incluem `Patient/GetByAny`, `LoginAccount/ForgotPassword`, `LoginAccount/ResetPassword` e `MedicinePatientClinicalCondition/GetByPatientClinicalConditionId`.

### A.7.4 Views (`src/views/**`)

São 40 arquivos `.vue`. Padrões que se repetem: helpers locais `getData`/`getResponseData` (`response.data.data ?? response.data`) e `extractList`/`getList`, que aceitam array puro, `$values` (serialização .NET), `items` ou chaves específicas; avisos com `vue3-toastify`; e `ensureSuccessfulResponse` de `utils/apiResponse.js` para tratar HTTP 200 com `success:false`.

| Arquivo da view | O que a tela faz | Funções de API usadas |
|---|---|---|
| `Login.vue` | Campos **E-mail** e **Senha** (com botão de mostrar/ocultar e `autocomplete="current-password"`), validação Vuetify e alerta de erro quando `isAuthorized` é falso. Chama `auth.logIn` e redireciona para `route.query.redirect` ou `/patient-reminders`. Usa `Logo` e o estilo `styles/pages/auth`. **Não tem link para "Esqueci a senha".** | `loginAccountsApi.login` (via `auth.logIn`) |
| `ForgotPassword.vue` | Campo **E-mail**. O `submit` só valida e mostra `toast.info('Para redefinir sua senha, entre em contato com o administrador da instituição.')`. **Não chama API.** Só é acessível digitando a URL `/forgot-password` (nenhuma tela linka para ela). | — |
| `NotFound.vue` | Imagem 404 do template, texto "Página não encontrada." e botão "Ir para a página inicial" (`to="/"`, que redireciona para o login e daí para os lembretes). | — |
| `Home/index.vue` | Tela de boas-vindas ("Bem-vindo ao Sistema de Gestão Assistencial"), com botões "Abrir dashboard" e "Ver próximos medicamentos" e 3 cards de módulo (Pacientes, Administração, Medicamentos) que navegam por nome de rota. Conteúdo estático. | — |
| `dashboard/index.vue` | "Dashboard Assistencial" com botão **Atualizar dados**. Mostra 5 cards (Pacientes ativos, Programadas hoje, Atrasadas, Administradas hoje, Agendamentos hoje) e 3 tabelas: Próximos medicamentos (5 mais urgentes, status Atrasado/Próximo ≤60 min/Programado calculado com `minutesUntilDose`), Últimas administrações (5) e Próximos agendamentos (5 futuros não cancelados), além de "Atalhos rápidos". Carrega tudo com `Promise.allSettled`. Limitação: o card "Administradas hoje" conta só entre os 5 registros da primeira página do filtro (`perPage: 5`), então nunca passa de 5. | `patientsApi.getAll`, `appointmentsApi.getAll`, `medicationAdministrationsApi.getMedicineReminders`, `medicationAdministrationsApi.filter` |
| `PatientReminders/index.vue` | Painel "Próximos medicamentos": tabela (Acolhido, Medicamento, Frequência, Horário, Próxima dose, Responsável, Tempo restante) com chip colorido pelo tempo restante (`minutesUntilDose` + `formatRemaining`). Botões **Atualizar** e **Tela cheia** (`requestFullscreen`, para deixar num monitor). Recarrega da API a cada **60 s** (`setInterval`) e atualiza o relógio local a cada **5 s**, limpando os timers no unmount. É a tela inicial depois do login. | `medicationAdministrationsApi.getMedicineReminders` |
| `PatientMedicines/index.vue` | "Administração de medicamentos" (dentro de um `VStepper` de passo único). Filtros **Paciente** e **Medicamento** e botões Novo e Pesquisar. Tabela paginada no servidor (Id clicável → edição, Paciente, Remédio, Condição, Dosagem, Frequência, Horário, Responsável, Ações). Ações: botão **Registrar administração**, que abre um diálogo com dados somente leitura da prescrição e os campos **Status** (`Administrado`, `Não administrado`, `Atrasado`, `Cancelado`), **Data/hora administrada** (padrão: agora) e **Observações**, e envia `scheduledDateTime` = dia escolhido + horário planejado; e menu ⚙ com **Detalhes** (→ edição) e **Apagar** (diálogo de confirmação). Também carrega `employeesApi.getAll`, mas a lista não aparece em nenhum filtro do template. Não lê `route.query.patientId` (ver A.8.4). | `medicinePatientClinicalConditionsApi.filter`, `.remove`, `medicationAdministrationsApi.create`, `medicinesApi.getAll`, `patientsApi.getAll`, `employeesApi.getAll` |
| `PatientMedicines/create.vue` | Formulário de prescrição: **Acolhido**, **Condição clínica** (do catálogo), **Medicamento** (com botão "+" que abre o diálogo "novo medicamento", com Nome, Dosagem, Via e Descrição, adicionado só localmente e enviado junto no `submit` como `medicineDTO`), **Responsável pela administração**, **Dosagem prescrita**, **Frequência**, **Horário** (`type="time"`), **Data inicial/final** (regra: final ≥ inicial) e **Observações**. Ao salvar, vai para `patient-reminders`. Não lê `route.query.patientId`. | `patientsApi.getAll`, `medicinesApi.getAll`, `employeesApi.getAll`, `clinicalConditionsApi.getAll`, `medicinePatientClinicalConditionsApi.create` |
| `PatientMedicines/edit.vue` | Edita a prescrição `:id` com os campos Acolhido, Condição clínica (lista das condições **do acolhido**, recarregada ao trocar o acolhido), Medicamento, Responsável, Dosagem, Frequência, Horário, Datas e Observações. Se a condição atual não vier na lista, ela é inserida à mão para continuar selecionada. Salva com PUT e volta para a lista. | `medicinePatientClinicalConditionsApi.getById`, `.update`, `patientClinicalConditionsApi.filter` (**rota inexistente no backend**), `medicinesApi.getAll`, `employeesApi.getAll`, `patientsApi.getAll` |
| `Patients/index.vue` | Lista de acolhidos com botão Novo. Filtros **Nome** (autocomplete de acolhidos, guarda `patientId`), **CPF**, **Condição Clínica** e **Sexo**, e botões Pesquisar/Limpar. Tabela paginada no servidor (Id, Nome, Data de nascimento, Sexo, Ações) com menu **Detalhes** e **Medicamentos** (→ `patient-medicines?patientId=`). A função `openEdit` existe mas não está no template, e não há ação de excluir. | `patientsApi.filter`, `patientsApi.getAll`, `clinicalConditionsApi.getAll` |
| `Patients/Create.vue` | Cadastro em **stepper de 4 etapas** (avança só se a etapa for válida): 1) Dados do acolhido (Nome completo, Data de nascimento, Sexo, CPF com `cpfRules`, Tipo sanguíneo, Observações); 2) Responsáveis (lista dinâmica com Nome, Telefone com `phoneRules`, Parentesco, Endereço, e adicionar/remover); 3) Condições clínicas (Condição, Data do diagnóstico, Observações → tabela local); 4) Medicamentos programados (Medicamento, Condição relacionada, Funcionário responsável, Dosagem, Frequência, Horário, Datas, Observações → tabela local). Um único `patientsApi.create` envia tudo aninhado (`responsibles`, `clinicalConditions`, `scheduledMedicines`). `phone` do acolhido vai vazio (o DTO ainda declara o campo). Datas dos medicamentos são enviadas em "horário de parede" (`T00:00:00` / `T23:59:59`). | `bloodTypesApi.getAll`, `clinicalConditionsApi.getAll`, `medicinesApi.getAll`, `employeesApi.getAll`, `patientsApi.create` |
| `Patients/update.vue` | Mesmo stepper de 4 etapas, preenchido a partir de `getPatientDetails` + `getByPatientId`, mas aqui **avança sem validar**. A etapa 1 tem campo **Telefone** do acolhido (o cadastro não tem). Envia `patientsApi.update(id, payload)` com ids dos itens existentes (0 = novo). Cancelar volta para os detalhes. | `bloodTypesApi.getAll`, `clinicalConditionsApi.getAll`, `medicinesApi.getAll`, `employeesApi.getAll`, `patientsApi.getPatientDetails`, `patientClinicalConditionsApi.getByPatientId`, `patientsApi.update` |
| `Patients/details.vue` | Cabeçalho com nome, CPF formatado e botões Voltar e Editar. 4 cards: Idade, Tipo sanguíneo, nº de condições e nº de medicamentos. Abas: **Dados gerais** (campos somente leitura), **Responsáveis**, **Saúde** (condições clínicas), **Medicamentos** (com botão para `patient-medicines-new?patientId=`) e **Agendamentos**. Também guarda `illnesses` e define `illnessHeaders`, mas nenhuma aba mostra doenças. | `patientsApi.getPatientDetails` |
| `Patients/ResposibleDetails.vue` | **Arquivo vazio (0 linhas)**, sem rota e sem import (o nome ainda tem o erro de digitação "Resposible"). | — |
| `Medicine/index.vue` | Catálogo de medicamentos com busca **client-side** ("Pesquisar medicamento", filtro por `computed`). Tabela (ID, Nome, Dosagem, Via de administração, Descrição, Ações). Diálogo de cadastro/edição com Nome, Dosagem, **Via** (Oral, Sublingual, Intravenosa, Intramuscular, Subcutânea, Tópica, Inalatória, Retal) e Descrição, mais diálogo de exclusão. | `medicinesApi.getAll`, `.create`, `.update`, `.remove` |
| `ClinicalConditions/index.vue` | Catálogo de condições clínicas (busca client-side, tabela com ID, Nome, Tipo e Descrição). Diálogo de cadastro/edição (Nome, Tipo, Descrição) e diálogo de exclusão. A coluna Ações e os botões só aparecem se `canManage` = usuário **sem `institutionId` e `userType` 'administrador'**, que é a mesma regra da policy SaasAdmin, porque o catálogo é compartilhado entre instituições. | `clinicalConditionsApi.getAll`, `.create`, `.update`, `.remove` |
| `Departments/index.vue` | Departamentos: busca client-side, tabela (ID, Nome, Descrição, Ações), diálogo de cadastro/edição (Nome, Descrição) e diálogo de exclusão. | `departmentsApi.getAll`, `.create`, `.update`, `.remove` |
| `Employees/index.vue` | Funcionários: filtros **Nome**, **CPF** e **Telefone** (busca no servidor), botão Novo, tabela paginada (Id, Nome, Telefone formatado, Cargo, Ações) com **Detalhes** e **Editar**. Sem exclusão. | `employeesApi.filter` |
| `Employees/create.vue` | Formulário: Nome completo, Cargo, CPF (`cpfRules`), Telefone (`phoneRules`), E-mail (opcional, regex), Data de admissão e Departamento (select). | `departmentsApi.getAll`, `employeesApi.create` |
| `Employees/details.vue` | Ficha somente leitura do funcionário (CPF e telefone formatados) com botões Voltar e Editar. Se o carregamento falhar, volta para a lista. | `employeesApi.getById` |
| `Employees/update.vue` | Mesmo formulário do cadastro, preenchido a partir do `:id`. | `departmentsApi.getAll`, `employeesApi.getById`, `employeesApi.update` |
| `Appointments/index.vue` | Agendamentos: filtros **Paciente**, **Funcionário**, **Status** (Pendente, Confirmado, Realizado, Cancelado) e **Data inicial/final**, busca paginada no servidor. Tabela (Id, Paciente, Funcionário, Observações, Data/Hora, Status com chip, Ações): **Editar**, **Cancelar** (reenvia o item com `status: 'Cancelado'` via PUT, sem excluir) e **Excluir** (diálogo). | `appointmentsApi.filter`, `.update`, `.remove`, `patientsApi.getAll`, `employeesApi.getAll` |
| `Appointments/create.vue` | Formulário: Paciente, Funcionário responsável (o valor salvo é o **nome**, `item-value="name"`, não o id), Data e hora (`datetime-local`, enviada em ISO/UTC), Tipo de agendamento, Status e Observações. Inclui `userId` da sessão. | `patientsApi.getAll`, `employeesApi.getAll`, `appointmentsApi.create` |
| `Appointments/update.vue` | Mesmo formulário, carregado com `getById`. Converte a data para o formato do `datetime-local` compensando o fuso. | `patientsApi.getAll`, `employeesApi.getAll`, `appointmentsApi.getById`, `appointmentsApi.update` |
| `MedicationAdministrations/history.vue` | Histórico de administrações com filtros **Paciente**, **Medicamento** e **Status** e paginação no servidor. Tabela: Id, Paciente, Medicamento, Dosagem, Horário previsto, Horário administrado, Próxima medicação (`nextDoseDateTime` ou o horário planejado), Status, Funcionário e Observações. | `medicationAdministrationsApi.filter`, `medicinesApi.getAll`, `patientsApi.getAll` |
| `MedicationAdministrations/daily-report.vue` | Relatório do dia (planejado × administrado): filtros **Data** (padrão hoje, por `getToday`) e **Acolhido**, que recarregam automaticamente (`watch`). Mostra chips de resumo (Administrados, Atrasados, Pendentes e Não administrados) e um bloco por acolhido (`groupByPatient`) com horário, medicamento, dose, responsável, status e hora administrada. O botão **Gerar PDF** navega para a rota de impressão com `?date=&patientId=`. | `medicationAdministrationsApi.getDailyMedicationReport`, `patientsApi.getAll` |
| `MedicationAdministrations/daily-report-print.vue` | Versão para impressão (layout `blank`): lê `date`/`patientId` da query, carrega o relatório, troca `document.title` para `relatorio-medicamentos-<data>[-<acolhido>]` (nome sugerido do PDF) e, sem erro, chama `window.print()` automaticamente. Tem botões Imprimir e Voltar e restaura o título no `afterprint`/unmount. | `medicationAdministrationsApi.getDailyMedicationReport` |
| `InternalAgent/index.vue` | Chat do "Assistente Interno": seletor opcional **Paciente**, campo **Digite sua pergunta**, 4 perguntas rápidas ("Quais medicamentos estão atrasados hoje?", "Quais medicamentos estão vinculados a este paciente?", "Quais administrações foram feitas hoje?", "Resumo do dia.") e botão para limpar a conversa. Envia `{ patientId, question, referenceDate: agora }` e mostra `body.data` como resposta (ou mensagem amigável no toast). | `internalAssistantApi.ask`, `patientsApi.getAll` |
| `Profile/index.vue` | "Meu perfil": mostra nome, e-mail, tipo de usuário e nome da instituição. Permite editar **Nome completo** e **E-mail**. Carrega a conta por `getById(user.userId)`, só libera salvar depois disso e reenvia o model inteiro no PUT, inclusive o campo `password` que veio da API. Atualiza a sessão (`auth.saveUserStorage`). | `loginAccountsApi.getById`, `loginAccountsApi.update`, `institutionsApi.getById` |
| `AdminAccounts/index.vue` | Contas de acesso: busca client-side "Pesquisar usuário" e botão Novo. Tabela (ID, Usuário, Tipo de usuário, Instituição, Ações). Diálogo de edição (Nome completo, E-mail, Tipo `Administrador`/`Colaborador` em combobox, Instituição, Nova senha opcional) e diálogo de exclusão. Instituição "0" aparece como "Administração geral". Redefine localmente `apiMessage`/`ensureSuccessfulResponse` em vez de importar `utils/apiResponse`. | `loginAccountsApi.getAll`, `.update`, `.remove`, `institutionsApi.getAll`, `.getById` |
| `AdminAccounts/Create.vue` | Nova conta: Nome completo, E-mail, Tipo de usuário, Instituição (admin da plataforma escolhe qualquer uma ou "Administração geral"; usuário de instituição fica preso à própria), Senha e Confirmar senha. | `institutionsApi.getAll`, `.getById`, `loginAccountsApi.create` |
| `AdminLogs/index.vue` | Logs de auditoria: filtros **E-mail do usuário**, **Ação** e **Data**, paginação no servidor. Tabela (Data e hora sem conversão de fuso, Usuário, Perfil, Ação com chip colorido, IP, Detalhes resumidos) e diálogo de detalhes do log. | `accessLogsApi.filter` |
| `AdminMaintenance/index.vue` | Manutenção (limpeza global): contadores por tabela (todas as instituições) e 3 ações descritas com o que **apaga** e o que **mantém**: apagar todos os medicamentos programados, apagar todos os acolhidos (palavra `APAGAR` nas duas) e zerar o sistema (palavra `ZERAR`). O botão do diálogo de confirmação só habilita quando a palavra é digitada. | `maintenanceApi.getSummary`, `.deleteAllPatients`, `.resetSystemData`, `medicinePatientClinicalConditionsApi.deleteAll` |
| `AdminOverview/index.vue` | Painel administrativo SaaS: seletor de **período** (`30d`, `90d` padrão, `12m`), indicador "atualizado há N min" (relógio por `setInterval`, limpo no unmount), botão atualizar e botão **exportar** (→ rota print com período e filtros). Mostra 8 cards de KPI (Faturamento do período, Assinaturas ativas, Novas assinaturas, Idosos gerenciados, Doses administradas no mês, Instituições em trial, Adesão média, Cuidadores ativos), os 4 gráficos e a tabela de instituições (filhos abaixo). | `adminOverviewApi.getKpis`, `getRevenueTrend`, `getSubscriptionMovement`, `getRevenueByPlan`, `getSubscriptionStatus`, `getInstitutions`, `getPlans` |
| `AdminOverview/RevenueTrendChart.vue` | Componente (props `data`, `loading`, `error`; evento `retry`): gráfico ApexCharts de **área** com o faturamento mensal em R$. | — (recebe dados do pai) |
| `AdminOverview/SubscriptionMovementChart.vue` | Gráfico de **barras** comparando novas assinaturas × cancelamentos por mês. | — |
| `AdminOverview/RevenueByPlanChart.vue` | Gráfico de **barras horizontais** com faturamento e participação % por plano. | — |
| `AdminOverview/SubscriptionStatusChart.vue` | Gráfico de **rosca** com a distribuição por situação (usa `useTheme` para as cores). | — |
| `AdminOverview/InstitutionsTable.vue` | Tabela (Instituição, Plano, Faturamento mensal, Idosos, Adesão com barra verde ≥95%/amarela ≥90%/vermelha, Situação, Renovação) com filtros **Buscar por nome**, **Situação** e **Plano**. Emite `search`/`pageChange`/`retry` e o pai consulta a API. O clique na linha (`onRowClick`) **só faz `console.log` do id**, sem abrir tela. | — |
| `AdminOverview/print.vue` | Versão para impressão (layout `blank`): seções Indicadores, Faturamento por mês, Novas × cancelamentos, Faturamento por plano, Situação das assinaturas (em tabelas HTML, sem ApexCharts) e Instituições, buscando **todas** as páginas com `perPage: 100`. Imprime automaticamente se não houver erro. | `adminOverviewApi.getKpis`, `getRevenueTrend`, `getSubscriptionMovement`, `getRevenueByPlan`, `getSubscriptionStatus`, `getInstitutions` |

Cobertura: 34 rotas apontam para 34 arquivos. Os outros 6 arquivos são os 5 componentes-filho de `AdminOverview` (importados por `index.vue`, por isso não precisam de rota) e o vazio `Patients/ResposibleDetails.vue`, que é a única view sem rota e sem uso.

### A.7.5 Utils, composables, menus, layouts e componentes do projeto

#### `src/utils/*`

| Arquivo | Export | O que faz | Usado em |
|---|---|---|---|
| `apiResponse.js` | `ensureSuccessfulResponse(response, fallback)` | Lança `Error` se o corpo tem `success === false`, `isOk === false` ou `succeeded === false` (o backend pode responder HTTP 200 com `ApiResponse` de falha). A mensagem vem do helper interno `apiMessage`, que tenta `errorMessage` → `message` → `title` → 1ª mensagem de `errors` (formato ASP.NET) → `fallback`. | 15 views (CRUDs, Patients, PatientMedicines, Appointments, Profile, AdminMaintenance) |
| `validators.js` | `onlyDigits` | Remove tudo o que não é dígito. | interno |
| | `isValidCpf` / `formatCpf` | CPF: 11 dígitos, rejeita sequência repetida e confere os 2 dígitos verificadores (módulo 11). Máscara `000.000.000-00`. | `cpfRules`; `formatCpf` em Patients index/details/update e Employees index/details/update |
| | `isValidCep` / `formatCep` / `cepRules` | CEP: 8 dígitos, diferente de `00000000`. Máscara `00000-000`. | **nenhum** (nenhum formulário tem CEP) |
| | `isValidPhone` / `formatPhone` | Telefone: 10 dígitos (fixo, assinante começando de 2 a 5) ou 11 (celular, começando com 9), com DDD na lista Anatel (`VALID_AREA_CODES`). Máscara `(00) 00000-0000` ou `(00) 0000-0000`. | `phoneRules`; `formatPhone` em details/update/Employees index |
| | `cpfRules({required})` / `phoneRules({required})` | Arrays de regras para `:rules` do Vuetify, com as mesmas mensagens do backend ("CPF inválido.", "Telefone inválido.", "Campo obrigatório"). | Patients/Create, update; Employees/create, update |
| `medicationTime.js` | `minutesUntilDose(item, nowMs)` | Minutos até `nextDoseDateTime`, calculados ao vivo: arredonda para cima, 0 no primeiro minuto ("Agora") e negativo se atrasado. Sem data válida, usa `minutesRemaining` do backend ou `null`. | PatientReminders, dashboard |
| | `formatRemaining(min)` | "Em 1h 30min", "Agora", "Atrasado 15 min" ou "Não informado" (usa o `formatDuration` interno). | PatientReminders |
| `dailyMedicationReport.js` | `getToday` | Data local `YYYY-MM-DD` (evita o deslocamento do `toISOString` em UTC). | daily-report, print |
| | `formatDate` | `YYYY-MM-DD` → `DD/MM/YYYY` sem passar por `Date`. | só `daily-report-print` |
| | `formatTime(value, fallback)` | ISO → `HH:mm` local; se inválido, usa os 5 primeiros caracteres do fallback. | daily-report, print |
| | `NOT_GIVEN_STATUSES` | `['Não administrado', 'Cancelado']`. | interno (`getStatusColor`, `summarizeByStatus`) |
| | `getStatusColor` | Administrado = success, Atrasado = error, não dado = warning, outro = secondary. | daily-report, print |
| | `getReportList` | Extrai a lista do relatório (`data.data`, array, `$values` ou `items`). | daily-report, print |
| | `summarizeByStatus` | Conta Administrado/Atrasado/Pendente/NaoAdministrado. | daily-report, print |
| | `groupByPatient` | Agrupa por `patientId` mantendo a ordem. | daily-report, print |
| `kFormatter.js` | `kFormatter` | [template] 1500 → "1.5k". | **nenhum** |
| `hexToRgb.js` | `hexToRgb` | [template] "#0033FF" → "0,51,255". | **nenhum** |
| `rgbToHex.js` | `rgbToHex` | [template] inverso do anterior. | **nenhum** |

`src/layouts/components/utils.js` (template) exporta `isAnyChildActive`, `isNavLinkActive` e `isGroupActive`, usados pelos componentes de navegação para destacar o item ativo. Como nenhum item de menu tem `children`, a lógica de grupos nunca é exercitada.

#### `src/composable/*` (template)

| Arquivo | O que faz |
|---|---|
| `useConfig.js` | `config(c)`: monta o `appConfig` sobrescrevendo com o localStorage (`app-theme`, `app-menu`, `app-menu-mini`, `app-semi-dark`, `app-skins`, `app-navbar-fixed`). |
| `useAppConfig.js` | Computeds com get/set que persistem no localStorage (`navigationMenu`, `theme`, `skins`, `isNavbarFixed`, `isVerticalMenuMini`, `isSemiDark`, `isBoxLayout`, `isRtl`). `initLoadingTheme()` sincroniza o tema do Vuetify com a preferência do sistema e grava `loader-bg`/`loader-color` (usados por `public/theme-loader.js`). `rootClasses()` gera as classes de layout, menu e skin do `<VApp>`. `_handleSkinChanges()` **nunca é chamado**. |

#### `src/menus/vertical.js` e `horizontal.js`

| Menu | Itens (rota) | Quem vê |
|---|---|---|
| `vertical.js` — título "Menus" | Inicio (`home`), Dashboard, Próximos medicamentos (`patient-reminders`), Administração de medicamentos (`patient-medicines`), Agendamentos, Paciente (`patients`), Medicamentos, Condições clínicas, Departamentos, Funcionários, Histórico de medicação, Relatório do dia, Assistente Interno | Todos os logados |
| `vertical.js` — título "Administração" | Painel Administrativo (`admin-overview`), Contas de acesso (`admin-accounts`), Manutenção de dados (`admin-maintenance`), Logs de auditoria (`admin-logs`) | Só o admin da plataforma: o `computed visibleVerticalItems` em `layouts/components/vertical-nav/index.vue` remove o heading "Administração" e todo item cujo `to.name` começa com `admin-` quando o usuário tem `institutionId`. O JSDoc fala só de "admin-overview e admin-accounts", mas o código esconde os quatro. O cálculo usa o sessionStorage, que não é reativo. |
| `horizontal.js` | Ínicio (com acento errado), Dashboard, Próximos medicamentos, Administração de medicamentos, Agendamentos, Pacientes, Funcionários, Medicamentos, Condições clínicas, Histórico de medicação, Relatório do dia, Assistente Interno | Só aparece se `appConfig.navigationMenu` for `'horizontal'`. O padrão é `'vertical'` e nenhuma tela permite trocar (só editando `app-menu` no localStorage). Também não tem Departamentos nem a seção de Administração, e não passa pelo filtro de permissão. Na prática é uma sobra do template. Em telas `mdAndDown`, `default.vue` sempre usa o menu vertical. |

Os rótulos passam por `t(item.name)` (`useLocale` do Vuetify ligado ao vue-i18n). Como as chaves em português não existem em `en.js`, o i18n devolve a própria chave.

#### `src/layouts`

| Arquivo | Papel |
|---|---|
| `default.vue` (layout `content`) | Monta `VerticalNav` (ou `HorizontalNav`), `BackToTop`, `Navbar`, `VMain` > `VContainer` (box layout) > `RouterView` e `Footer`. Menus, navbar e footer têm `d-print-none`. |
| `blank.vue` (layout `blank`) | Só `RouterView`. Usado em login, esqueci a senha, 404 e nas duas telas de impressão. |
| `components/navbar/index.vue` | Adaptado: botão do drawer em telas pequenas, `ThemeSwitcher` e `NavUserProfileMenu`. **Não inclui** a busca global. |
| `components/navbar/NavSearchBar.vue` | [template] busca global (Ctrl+K) que chama `axios.get('global-search')` pela instância `@axios`. **Não é importado por ninguém.** |
| `components/vertical-nav/*` | Base do template. `index.vue` foi adaptado com o filtro de permissão e o Logo. |
| `components/horizontal-nav/*` | [template], sem adaptação. |
| `components/footer/index.vue` | Adaptado: só o crédito de autoria "© 2026". |

#### `src/components`

| Componente | Origem | O que faz |
|---|---|---|
| `NavUserProfileMenu.vue` | Projeto (adaptado) | Avatar com a inicial do nome/e-mail (foto só se houver `avatarUrl`, que o backend não manda) e menu com nome/e-mail, **Meu perfil** (`/profile`) e **Sair** (`auth.logOut()` + `/login`). |
| `Logo.vue` | Projeto (adaptado) | Mostra `assets/images/logo.png` recortado por CSS; prop `size` (padrão 90). Usado na navbar, no vertical-nav, no Login e no ForgotPassword. |
| `ThemeSwitcher.vue` | Template | Menu System/Light/Dark que grava o tema por `useAppConfig().theme`. |
| `BackToTop.vue` | Template | Botão flutuante que aparece com `scrollY > 200` e rola ao topo. |
| `GlobalSearch.vue` | Template | Diálogo de busca com atalho Ctrl/⌘+K. Só é usado por `NavSearchBar.vue`, que não é usado, então é código morto. |

#### `src/especificacao-painel-admin.md`

Documento de especificação (191 linhas) da tela "Visão geral" do console administrativo SaaS para ILPIs, escrito como contexto para um gerador de código. Define objetivo, escopo (inclui faturamento, assinaturas ativas, novas × canceladas, faturamento por plano, idosos gerenciados, doses e adesão; exclui MRR/ARR, ARPA, valor de inadimplência e churn de receita), layout e regras de cálculo. Serviu de base para `views/AdminOverview/*` e para o `AdminOverviewController` do backend. Não é importado pelo código. A sidebar com grupos *Gestão/Produto/Sistema* descrita nele não foi implementada.

## A.8 Código morto e sobras de template

Esta seção junta, numa lista só, tudo o que existe no código mas **não roda**, **não tem efeito** ou **não funciona como o nome sugere**, para a banca não pegar ninguém de surpresa. Cada item foi conferido com busca no código (imports, chamadas, registros no DI e rotas). Uma regra útil para a defesa: o código morto não compromete as funcionalidades entregues. Ele vem de três fontes: o **modelo antigo** do sistema (doenças, atendimentos, "Illness/CareService"), o **template prime-dash** do front e **preparações** que ficaram sem uso (ViaCEP, permissões por usuário).

### A.8.0 Os achados mais importantes (ler primeiro)

Estes itens são comportamentos reais que a banca pode notar usando o sistema, não só código parado:

| # | Achado | Onde | Efeito prático |
|---|---|---|---|
| 1 | O front chama `POST /PatientClinicalCondition/FilterPatientClinicalCondition`, mas a rota do backend é `GetPatientClinicalConditionByFilter`. | `src/api/patient-clinical-conditions-api.js` (`filter`), usado por `views/PatientMedicines/edit.vue` | 404 → toast "Erro ao carregar condições clínicas do acolhido."; não dá para trocar a condição clínica ao editar uma prescrição. |
| 2 | `InternalAssistantApp.Ask` testa `dto.PatientId != 0` com `PatientId` do tipo `long?`. O front manda `null` quando nenhum acolhido é selecionado, e `null != 0` é verdadeiro em C#. | `SistemaDeCadastro.APP/APP/InternalAssistantApp.cs` (linha 54) + `views/InternalAgent/index.vue` | Sem acolhido selecionado, só a pergunta de "atrasados" (testada antes) funciona. "Administrações de hoje" e "resumo do dia" caem em "Selecione um acolhido..." e nunca são alcançadas pelo front. |
| 3 | `GET api/Patient/GetByAny` chama a busca e descarta o resultado. | `PatientController.GetPatientByAny`, `PatientApp.GetPatientByAny`, `PatientRepository.GetPatientByAny` | Sempre 200 sem corpo. |
| 4 | "Esqueci a senha" existe no backend (`ForgotPassword`/`ResetPassword`, com e-mail SMTP), mas a tela do front só mostra um aviso e nenhuma tela linka para ela. | `views/ForgotPassword.vue`, `LoginAccountController` | Recurso de backend sem interface. |
| 5 | `UserPermission`/`AvailablePermission` têm CRUD completo, mas nenhuma regra de autorização os consulta. A autorização real usa só o papel (`UserType`) e a presença de `institutionId` no token. | `UserPermissionApp`, `AvailablePermissionApp` | Tabelas e endpoints preparatórios, sem efeito no acesso. |
| 6 | `MaxPatients`/`MaxUsers` dos planos não são aplicados em lugar nenhum. | `Plan`, `PatientApp`, `LoginAccountApp` | O limite do plano é só informativo. |
| 7 | O guard do front verifica só a **existência** do token, não a validade. | `src/router/index.js` | O token expirado só é descoberto no primeiro 401 da API, e aí o interceptor faz logout. |
| 8 | O painel admin e o assistente usam `DateTime.Now`, e o resto do sistema usa `DateTimeUtils.NowSaoPaulo()`. | `AdminOverviewRepository`, `InternalAssistantApp` | Se o processo rodar em UTC, os horários divergem em 3 horas. O Dockerfile define `TZ=America/Sao_Paulo`, o que mitiga no contêiner. |

### A.8.1 Solução, `Program.cs` e controllers

**Pastas e projetos fora da compilação**
- `SistemaDeCadastro.Shared/`: só `Utils/DateTimeUtils.cs`, sem `.csproj` e fora da `.sln`. É uma cópia reduzida da versão do Domain e nunca compila.
- `SistemaDeCadastro.Data/` (só `Properties/`, `bin/`, `obj/`) e `SistemaDeCadastroTeste/` (só `bin/`, `obj/`): restos de projetos antigos, fora da `.sln`.
- `openspec/`, `.codex/`, `.github/prompts` e `.github/skills`: arquivos de ferramentas de IA/especificação, não são código da aplicação.
- `SistemaDeCadastro.Domain/Migrations/`: uma única migration (`InitialCreateMySqlComBloodType`) e um snapshot que ainda descrevem `Illness`, `PatientIllness` e `CareService`. Algumas mudanças posteriores (índices de performance, coluna do token de redefinição de senha, correção de ids) estão em scripts SQL manuais na pasta `scripts/`.

**Registros no `Program.cs` sem uso**
- `AddAutoMapper(...)` (linha 205): não existe nenhum `Profile`, `CreateMap` ou `IMapper` no código. O pacote `AutoMapper.Extensions.Microsoft.DependencyInjection` está em 4 `.csproj` à toa.
- `AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))` (linhas 191–194): ninguém injeta, e o construtor pede `DbContext`, tipo que não está registrado.
- `AddHttpClient<IViaCepClient, ViaCepClient>` (linhas 197–202): nunca injetado.
- `AddScoped<IInternalAssistantRepository, InternalAssistantRepository>` (linha 186): nunca injetado (o `InternalAssistantApp` usa o `DbContext` direto).

**Pacotes NuGet sem uso nos projetos de produção**
- `Microsoft.EntityFrameworkCore.SqlServer` e `Microsoft.Data.SqlClient` (o banco é MySQL via Pomelo; não há `UseSqlServer`).
- `SQLitePCLRaw.core` (sem SQLite).
- `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` e `coverlet.collector` dentro de API, APP, Infra e Domain (deveriam estar só no projeto de teste).
- `Microsoft.AspNetCore.Identity` 2.2.0 (Infra) e `Microsoft.Extensions.Identity.Stores`/`AspNetCore.Identity.EntityFrameworkCore`: só aparecem em dois `using Microsoft.AspNetCore.Identity;` sobrando (`IResponsibleApp.cs`, `DataTransferObject/PatientFilterDTO.cs`). O hash de senha é BCrypt (`BCrypt.Net-Next`), não Identity.

**Controllers**
- `LoginAccountController`: injeta `IConfiguration` (`_configuration`) e nunca usa.
- `MedicationAdministrationController`, linhas 38–41: endpoint `GetAllMedicationAdministrations` comentado (chamava `_app.GetAll()`, que não existe mais).
- `PatientController`, linhas 141–144: endpoint `GetMedicinesToMinister` comentado (método que não existe mais na App).
- `PatientController.GetPatientByAny`: sem efeito (achado 3).
- `BloodTypeController.GetById`: o `if (item == null) return NotFound();` nunca dispara, porque a App devolve lista. É também o único controller com `api/v1/...` e sem `[Authorize]`.
- `Update/{id}`: dos 20 controllers que têm essa rota, 18 ignoram o `{id}` (a action nem recebe o parâmetro; vale o `Id` do corpo). Só `Medicine` e `MedicinePatientClinicalCondition` usam o da rota.
- `MedicationAdministrationController.DeleteMedicationAdministration` aceita também **GET**, um GET com efeito colateral, que foge da semântica HTTP. Foi mantido por compatibilidade.

**Endpoints sem nenhum cliente no front** (o backend expõe, nenhuma tela chama): controllers inteiros `AvailablePermission`, `PatientEmployee`, `Payment`, `Plan`, `Responsible`, `Subscription`, `SubscriptionPayment` e `UserPermission`; e as actions `LoginAccount/ForgotPassword`, `LoginAccount/ResetPassword` e `Patient/GetByAny`. Os detalhes de quais funções do front existem mas não são chamadas estão em A.8.4.

### A.8.2 Camada de aplicação (`SistemaDeCadastro.APP`)

Verificado por busca em `SistemaDeCadastro/Controller`, `SistemaDeCadastro.APP` e `SistemaDeCadastro/Program.cs` (e nos projetos de teste, para separar o que é "usado só em testes").

**Classes que nunca são instanciadas**
- `SistemaDeCadastro.APP/APP/CurrentUserServiceApp.cs`: implementa `ICurrentUserService`, não está registrada no DI e nada a injeta. O getter de `UserId` tem recursão infinita (`return UserId;`). O papel real é de `SistemaDeCadastro/Services/CurrentUserServiceContext.cs`.
- `SistemaDeCadastro.APP/APP/MedicinePatientIllnessHistoricApp.cs`: não registrada no DI, sem controller, e o repositório dela (`IMedicinePatientIllnessHistoricRepository`) também não está registrado. Os métodos de Create e Update nunca marcam `Success = true`.

**Interfaces sem implementação ou sem uso**
- `SistemaDeCadastro.APP/Interface/ICareServiceApp.cs`: nenhuma classe implementa (resto do modelo antigo de "atendimentos").
- `SistemaDeCadastro.APP/Interface/IMedicinePatientIllnessApp.cs`: nenhuma classe implementa (modelo antigo de "doença do acolhido").
- `SistemaDeCadastro.APP/Interface/IMedicinePatientIllnessHistoricApp.cs`: tem implementação, mas ela não está registrada (acima).
- `SistemaDeCadastro.APP/Interface/ICurrentUserService.cs`: só implementada por `CurrentUserServiceApp`, nunca injetada.

**Métodos públicos sem chamador em produção**
- `BloodTypeApp.CreateBloodType` e `BloodTypeApp.DeleteIllness` (`SistemaDeCadastro.APP/APP/BloodTypeApp.cs`): usados só em testes (`SistemadeCadastro.Test/CrudPatientModulesTests.cs`); o `BloodTypeController` só expõe as leituras.
- `MedicationAdministrationApp.GetMedicationAdministrationByStatus` (`SistemaDeCadastro.APP/APP/MedicationAdministrationApp.cs`): nenhum controller chama; só o método homônimo do repositório tem teste (`MedicationAdministrationRepositoryTests.cs`).
- `MedicineApp.GetMedicineByAnyValorString` (`SistemaDeCadastro.APP/APP/MedicineApp.cs`): fora da interface `IMedicineApp`, sem chamador e descarta o resultado.
- `PatientApp.GetPatientByAny` (`SistemaDeCadastro.APP/APP/PatientApp.cs`): é chamado pelo controller, mas devolve `Task` sem valor e descarta o resultado do repositório: funcionalmente morto.

**Membros privados ou dependências sem uso**
- `InternalAssistantApp.IsPatientMedicineQuestion` (`SistemaDeCadastro.APP/APP/InternalAssistantApp.cs`): nunca chamado.
- `PatientApp`: os campos `_appointmentRepository`, `_paymentRepository` e `_patientEmployeeRepository` são injetados e nunca usados.
- `IInternalAssistantRepository` / `InternalAssistantRepository`: registrados no `Program.cs`, mas `InternalAssistantApp` usa o `SistemaDeCadastroContext` direto.
- Endpoints comentados que apontavam para métodos que não existem mais nas Apps: `MedicationAdministrationController` (`_app.GetAll()`, linha 41) e `PatientController` (`GetMedicinesToMinister`, linhas 141–144).

### A.8.3 Infraestrutura e domínio (`SistemaDeCadastro.Infra`, `SistemaDeCadastro.Domain`)

Verificado com grep em `SistemaDeCadastro.APP`, `SistemaDeCadastro` (API) e `SistemaDeCadastro.Infra` (excluindo `obj/`, `bin/`, `Migrations` e `.claude/worktrees`).

**Repositórios e serviços inteiros**
- `SistemaDeCadastro.Infra/Repository/MedicinePatientIllnessHistoricRepository.cs` + `Interface/IMedicinePatientIllnessHistoricRepository.cs`: não registrados no DI; só o `MedicinePatientIllnessHistoricApp` (também não registrado) os referencia; a entidade nem está no modelo do EF.
- `SistemaDeCadastro.Infra/Repository/InternalAssistantRepository.cs` + `Interface/IInternalAssistantRepository.cs` (interface vazia): registrado no DI, nunca injetado; `GetMedicationAdministrationContext` não está na interface e nunca é chamado. Arrasta `MedicationAdministrationContextDTO`.
- `SistemaDeCadastro.Infra/Services/ViaCepClient.cs` + `Interface/IViaCepClient.cs`: registrado com `AddHttpClient`, nunca injetado em App/controller. Arrasta `ViaCepAddressDTO`, `ViaCepLookupResult`/`ViaCepStatus` e, na prática, `Domain/Validators/CepValidator.cs` (único usuário) e a constante `ViaCepClient.HttpClientName`.
- Registro genérico `AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>))` em `SistemaDeCadastro/Program.cs`: ninguém injeta `IBaseRepository<T>` (e o construtor pede `DbContext`, tipo não registrado).

**Métodos de repositório não usados**
- `BaseRepository.GetAll()` — usado só em testes.
- `AccessLogRepository.GetById`, `AccessLogRepository.GetByUserId`.
- `AppointmentRepository.GetWithPatientAndUser`, `AppointmentRepository.GetByPatientId`.
- `AvailablePermissionRepository.GetById`, `ClinicalConditionRepository.GetById`, `DepartmentRepository.GetById`, `EmployeeRepository.GetById`, `LoginAccountRepository.GetById`, `PatientClinicalConditionRepository.GetById`, `PatientEmployeeRepository.GetById`, `PaymentRepository.GetById`, `ResponsibleRepository.GetById`, `UserPermissionRepository.GetById` (as Apps usam `FindBy`).
- `EmployeeRepository.GetByDepartmentId` e `PatientClinicalConditionRepository.GetWithPatientConditionAndMedicines` — usados só em testes.
- `PatientEmployeeRepository.GetByPatientId`, `ResponsibleRepository.GetByPatientId`, `UserPermissionRepository.GetByUserId`.
- `PaymentRepository.GetWithAppointmentAndUser`, `PaymentRepository.GetByAppointmentId`.
- `SubscriptionRepository.GetByIdWithPlanAndInstitution`.
- `PatientRepository.UpdatePatient`, `PatientRepository.DeletePatient` (atalhos do repositório nunca chamados).
- `MedicationAdministrationRepository.GetMedicationAdministrationByStatus`: chamado só por um método do App que nenhum controller expõe.
- Métodos sem efeito (descartam o resultado de `Any`): `PatientRepository.GetPatientByAny` (exposto no endpoint `PatientController.GetPatientByAny`, que não retorna dado útil) e `MedicineRepository.GetMedicineByAnyValorString` (chamado por um método do `MedicineApp` fora da interface e de qualquer controller).
- Herança sem uso: `AdminOverviewRepository : BaseRepository<Institution>` e `InternalAssistantRepository : BaseRepository<Patient>` (as interfaces não expõem os métodos base).

**Entidades sem uso / legado**
- `Domain/Models/Stage/CareService.cs`: sem `DbSet`, sem Fluent, sem controller/App implementado (só a interface `APP/Interface/ICareServiceApp.cs`, sem implementação); continua no modelo do EF por causa das navegações `CareServices` em `Appointment`, `Patient` e `LoginAccount`.
- `Domain/Models/Stage/MedicinePatientIllness.cs` e `MedicinePatientIllnessHistoric.cs`: fora do modelo do EF; `APP/Interface/IMedicinePatientIllnessApp.cs` não tem implementação.
- A migration/snapshot existentes (`Migrations/...InitialCreateMySqlComBloodType`) ainda descrevem `Illness` (`doencas`), `PatientIllness` (`acolhido_doenca`) e `CareService` (`atendimentos`), classes que não existem mais (Illness/PatientIllness) ou não são mais mapeadas: o snapshot está defasado em relação ao modelo atual.

**DTOs não usados (`Domain/DataTransferObject`)**
- `AvailablePermissionListDTO`, `UserPermissionDTO`, `UserPermissionListDTO`, `LoginAccountListDTO`, `CreateBloodTypeDTO`, `PatientCreateDTO`, `PagePatientDTO`, `InternalAssistantAnswerDTO`.
- Legado de doenças/atendimentos: `IllnessDTO`, `IllnessListDTO`, `CreateIllnessDTO`, `UpdateIllnessDTO`, `CreatePatientIllnessDTO`, `UpdatePatientIllnessDTO`, `PatientIllnessListDTO`, `MedicinePatientIllnessDTO`, `MedicinePatientHistoricDTO`, `MedicinePatientIllnessHistoricDTO`, `CareServiceListDTO`, `CreateCareServiceDTO`, `UpdateCareServiceDTO`.
- `PaymentListDTO` (só referenciado por `PagedPaymentDTO`, que não é usado); `MedicationAdministrationContextDTO`, `ViaCepAddressDTO`, `ViaCepLookupResult` (só pelos serviços mortos acima).
- Propriedades nunca preenchidas: `DetailsPatientDTO.Illnesses` e `DetailsPatientDTO.CareService`; `MedicineListDTO.Frequency`; 11 dos 16 campos de `PatientListDTO`.

**Filters e Pageds não usados**
- `Domain/Filters/PatientFilterDTO.cs` (o usado é o homônimo em `DataTransferObject`), `AvailablePermissionFilterDTO`, `CareServiceFilterDTO`, `LoginAccountFilterDTO`, `PaymentFilterDTO`, `ResponsibleFilterDTO`, `UserPermissionFilterDTO`.
- `Domain/Pageds/PagedCareServiceDTO.cs`, `PagedIllnessDTO.cs`, `PagedPatientIllnessDTO.cs`, `PagedPaymentDTO.cs`, `PagedResponsibleDTO.cs`.
- Campos de filtro ignorados pelos repositórios: `AccessLogFilterDTO.Id/IpAddress`, `AppointmentFilterDTO.Id/UserId`, `ClinicalConditionFilterDTO.Id`, `DepartmentFilterDTO.Id`, `EmployeeFilterDTO.Id`, `MedicineFilterDTO.Frequency`, `MedicationAdministrationFilterDTO.MedicinePatientClinicalConditionId`, `MedicinePatientClinicalConditionFilterDTO.Id/StartDate/EndDate`, `PatientEmployeeFilterDTO.Id`, e todos os campos de `DataTransferObject/PatientFilterDTO` exceto `ClinicalConditionIds`, `PatientId` e `Page`.

**Utils e configuração duplicados/sem efeito**
- `SistemaDeCadastro.Shared/Utils/DateTimeUtils.cs`: cópia reduzida de `Domain/Utils/DateTimeUtils.cs`, sem `.csproj`, fora do `.sln`, sem nenhuma referência (nem compila).
- `Domain/Utils/DateTimeUtils.ConvertWallClockToUtc` (não usado); `MedicationStatus.IsAdministered` e `MedicationStatus.Administered` só são usados internamente por `WasGiven`.
- `Domain/Configurations/MedicinePatientClinicalConditionConfiguration.cs`: nunca aplicada (e incompatível com MySQL).
- `OnModelCreatingPartial` declarado e sem implementação.

### A.8.4 Front-end (`frontSistemaDeCadastro`)

Tudo abaixo foi conferido com `grep` em `src/` (imports e chamadas).

**Bug real (função usada que aponta para rota inexistente)**
- `src/api/patient-clinical-conditions-api.js` → `filter` faz POST em `/PatientClinicalCondition/FilterPatientClinicalCondition`, mas o backend expõe `[HttpPost("GetPatientClinicalConditionByFilter")]` (`PatientClinicalConditionController.cs`). Quem chama é `views/PatientMedicines/edit.vue` (`loadPatientConditions`): a requisição recebe 404, cai no `catch`, mostra o toast "Erro ao carregar condições clínicas do acolhido." e a lista fica só com a condição atual, que é inserida à mão. Na prática não dá para trocar a condição clínica ao editar uma prescrição.

**Funcionalidades incompletas ou parâmetros ignorados**
- `views/Patients/index.vue` → `openMedicines` navega para `patient-medicines?patientId=…`, e `views/Patients/details.vue` para `patient-medicines-new?patientId=…`. Nem `PatientMedicines/index.vue` nem `create.vue` leem `route.query`, então o acolhido não vem pré-filtrado nem pré-selecionado.
- `views/ForgotPassword.vue` não chama a API (só mostra um aviso) e nenhuma tela linka para ela. Os endpoints `LoginAccount/ForgotPassword` e `ResetPassword` do backend não têm cliente no front.
- `auth.js` → `resetPassword`, `changePassword` e `createAccount` são stubs que sempre devolvem `{ isOk: true }`, e `returnMenusAuthorized` também não é usado (nenhuma dessas é chamada).
- `views/AdminOverview/InstitutionsTable.vue` → `onRowClick` só faz `console.log`.
- `views/Patients/details.vue` → `illnesses`/`illnessHeaders` são carregados e definidos, mas nunca exibidos.
- `views/Patients/index.vue` → `openEdit` está definida e não é usada no template.
- `views/PatientMedicines/index.vue` → `getListEmployees` carrega funcionários que nenhum controle usa.
- O guard só checa a existência do token, não sua expiração. O front confia no 401 do backend.

**Arquivos vazios e views fora do router**
- `src/views/Patients/ResposibleDetails.vue`: 0 linhas, sem rota, sem import.
- Não há rota apontando para arquivo inexistente.

**Funções de API nunca importadas (86 de 147)**
- Arquivos inteiros sem uso: `available-permissions-api.js`, `illnesses-api.js`, `patient-illnesses-api.js` (os controllers `Illness`/`PatientIllness` só existem num worktree antigo do backend, não em `Controller/V1`), `patient-employees-api.js`, `payments-api.js`, `plans-api.js`, `responsibles-api.js`, `subscription-payments-api.js`, `subscriptions-api.js` e `user-permissions-api.js`.
- Funções avulsas sem uso: `accessLogsApi.getAll/getById/create/update/remove`; `bloodTypesApi.getById/create/update/remove` (as três últimas para rotas que não existem); `clinicalConditionsApi.getById/filter`; `departmentsApi.getById/filter`; `employeesApi.remove`; `institutionsApi.create/update/remove`; `medicationAdministrationsApi.getAll/getById/update/remove` (`getAll` aponta para endpoint comentado no backend); `medicinePatientClinicalConditionsApi.getAll`; `medicinesApi.getById/filter`; `patientClinicalConditionsApi.getAll/getById/create/update/remove`; `patientsApi.getById/remove`.
- Várias dessas funções sem uso também divergem do backend (verbo POST onde o backend tem PUT `Update/{id}`, `{id}` na rota onde o backend espera `?id=`, nomes no plural/singular diferentes). A tabela da A.7.3 lista caso a caso. Não quebram nada hoje porque ninguém as chama.
- Endpoints `subscriptionsApi.simulatePaymentApproved/Refused` estão comentados.

**`api-service.js` e HTTP**
- `getFullUrl`, `getFile`, `postFile` e `getHostedService` nunca são chamados. `getHostedService` e o ramo `isWebhookApi` de `post` usam variáveis não declaradas (`hostserviceApi`, `apiWebhook`).
- A exceção para `viacep` no interceptor, a CSP liberando `viacep.com.br` em `vercel.json` e `cepRules`/`isValidCep`/`formatCep` em `validators.js` são preparação para busca de CEP que não existe em nenhum formulário.
- `src/plugins/axios.js` (alias `@axios`) só é importado por `NavSearchBar.vue`, que também não é usado.

**Utils sem uso**
- `src/utils/kFormatter.js`, `src/utils/hexToRgb.js` e `src/utils/rgbToHex.js` (template), com zero imports.
- `src/utils/validators.js`: `isValidCep`, `formatCep` e `cepRules` sem uso. `onlyDigits` e `isValidCpf`/`isValidPhone` são usadas só internamente.
- `src/composable/useAppConfig.js` → `_handleSkinChanges` nunca é chamado.
- Lógica de *ver se a resposta deu erro* duplicada: `AdminAccounts/index.vue` e `AdminAccounts/Create.vue` reimplementam `apiMessage`/`ensureSuccessfulResponse` em vez de importar `utils/apiResponse.js`. Quase todas as views repetem também os helpers `getData`/`extractList`.

**Componentes e layouts do template sem uso**
- `src/layouts/components/navbar/NavSearchBar.vue` e `src/components/GlobalSearch.vue`.
- `src/menus/horizontal.js` e `src/layouts/components/horizontal-nav/*` só rodam com `app-menu = 'horizontal'` no localStorage, opção que nenhuma tela oferece.
- Atributos do template que o login nunca preenche: `menus`, `idsPerfil`, `recebedores`, `avatarUrl` e `id`, em `defaultUser` (`auth.js`).

**i18n**
- `src/plugins/i18n/messages/en.js` (168 linhas) contém chaves do menu de demonstração do template ("CRM", "Analytics", "Tiptap Editor", "Map - Leaflet", "Login v2", ...) que nenhuma tela usa. Só o bloco `$vuetify` (textos internos dos componentes, em inglês) tem efeito, então textos como "Items per page:" aparecem em inglês onde o rodapé padrão do `VDataTable` não foi escondido. `appConfig.defaultLocale` comenta `en | fr | ar`, mas os idiomas fr/ar foram removidos.

**Estilos sem uso** (`src/styles/libs/`)
- `calendar.scss` (FullCalendar), `quill-editor.scss`, `swiper.scss` e `vue-datepicker.scss` não são importados em lugar nenhum. Usados de fato: `_perfect-scrollbar.scss` (via `styles/index.scss`), `apex-chart.scss` (nos 4 gráficos) e `toastify.scss` (em PatientReminders e daily-report).
- `vite.config.js` ainda declara `swiper-container`/`swiper-slide` como custom elements.

**Imagens sem uso** (`src/assets/images/`)
- `avatars/avatar-6.png`, `logo.svg` e `pages/working-desk-with-laptop.png`.

**Dependências npm declaradas e nunca importadas em `src/`**
- `@fullcalendar/*` (6 pacotes), `@tiptap/*` (3), `@vueup/vue-quill`, `@videojs-player/vue`, `video.js`, `leaflet` (+ `@types/leaflet`), `swiper`, `@yeger/vue-masonry-wall`, `cleave.js`, `prismjs`, `vue-prism-component`, `sortablejs`, `chart.js`, `vue-chartjs`, `axios-mock-adapter`, `@vueuse/integrations`, `@vuepic/vue-datepicker` (citado só no SCSS não usado) e `@mdi/font` (os ícones vêm do `icons.css` gerado pelo iconify).
- `pinia` é registrado (`app.use(createPinia())` em `plugins/vuetify/index.js`), mas não existe nenhuma store (`defineStore` não aparece em `src/`).
- Dependências de fato usadas: `vue`, `vue-router`, `vuetify`, `axios`, `vue3-toastify`, `apexcharts` + `vue3-apexcharts` (painel admin), `vue3-perfect-scrollbar`, `@vueuse/core`, `vue-i18n`, `webfontloader` e `sass`. (`roboto-fontface` também não é importado: o `_variables.scss` só cita `roboto` como nome de fonte na pilha `font-family`.)
- O próprio `package.json` mantém `"name": "prime-dash"`.
