# Pontos de atenção para a banca

Trechos do código que fogem do esperado e que um avaliador atento pode notar. Foram apontados
durante a leitura linha a linha feita para a branch `estudo/comentarios-linha-a-linha`. A ideia
não é corrigir tudo antes da defesa, e sim **saber que existem e ter uma resposta pronta**.

A lista veio da leitura automática do código; os itens marcados com (conferido) foram verificados
à parte. Antes de afirmar qualquer um deles para a banca, abra o arquivo e confirme.

## Backend

### Segurança e rotas
- `BloodTypeController` não tem `[Authorize]`: os endpoints de tipo sanguíneo são públicos. É também
  o único com rota `api/v1/...`. (conferido)
- `MedicationAdministrationController.DeleteMedicationAdministration` aceita `GET` além de `DELETE`
  na mesma rota: um `GET` apaga dados. (conferido)
- Em quase todos os `PUT Update/{id}`, o `{id}` da URL não é lido; vale o Id enviado no corpo.
  Exceções: `MedicineController` (usa o da rota só se o do corpo vier 0) e
  `MedicinePatientClinicalConditionController` (o da rota sempre prevalece).
- Os controllers recebem `IConfiguration` no construtor, mas nenhum método o usa.

### Regras de negócio
- `PatientApp.CreatePatient` não usa transação: se faltar condição clínica para um medicamento, o
  acolhido e os responsáveis já gravados permanecem. `UpdatePatient` usa transação.
- `PatientApp.UpdatePatient` não verifica CPF duplicado.
- `PatientClinicalConditionApp.Delete` apaga doses, medicamentos e o vínculo em gravações separadas,
  sem transação.
- `MedicinePatientIllnessHistoricApp`: `Create` e `Update` nunca marcam `Success = true`.
- `SubscriptionApp`: a variável se chama `payment` e as mensagens falam em "Pagamento", mas o objeto
  é uma assinatura.
- `InternalAssistantApp` (assistente interno): responde por palavras-chave, sem IA. `dto.PatientId != 0`
  também é verdadeiro quando o id vem nulo; a contagem de "atrasados" não desconta doses já
  administradas; "Agendamentos de hoje" mostra no máximo 5.

### Código sem uso
- `CurrentUserServiceApp` não é usado nem registrado; o `get` de `UserId` chama a própria
  propriedade (recursão sem fim, se fosse executado). As classes usam `ICurrentUserServiceContext`.
- `ICareServiceApp` e `IMedicinePatientIllnessApp` não têm implementação.
- `CareService`, `MedicinePatientIllness` e `MedicinePatientIllnessHistoric` não têm `DbSet` nem
  mapeamento no contexto.
- `MedicinePatientClinicalConditionConfiguration` não é aplicada e pede um tipo de coluna do PostgreSQL.
- Vários DTOs, filtros e objetos de página não são usados (por exemplo `PatientCreateDTO`,
  `PagePatientDTO`, `LoginAccountListDTO`). Há dois `PatientFilterDTO`, em pastas diferentes.
- Há `using` sem uso em vários arquivos (`Azure`, `Newtonsoft.Json.Linq`, `System.Net`...).

### Campos que existem mas são ignorados
- `Phone` e `Document` do acolhido não são gravados.
- `AdmissionDate` do `CreateEmployeeDTO` é trocada pela data atual.
- `Status` do `CreateSubscriptionDTO` vira sempre "Ativo".
- `Illnesses` e `CareService` do `DetailsPatientDTO` ficam nulos.
- Em `AdminOverviewRepository.GetRevenueTrend`, o parâmetro `period` não é usado (a série é sempre
  de 12 meses).
- O nome `IsBusinessExcpetion` está grafado assim no código (erro de digitação em `Exception`).

## Frontend

### Erro que quebra o build hoje
- `src/views/AdminLogs/index.vue` tem uma barra `/` solta numa linha do `<script>` (resto de um
  comentário apagado), no commit `95764f1`. O build de produção falha por causa dela. (conferido)

### Comportamentos
- `api-service.js`: `getHostedService` e o ramo `isWebhookApi` usam variáveis não declaradas.
- `auth.js`: `resetPassword`, `changePassword` e `createAccount` devolvem sucesso sem chamar a API.
- `ForgotPassword.vue` não chama nenhuma API; só mostra um aviso.
- CPF e telefone são enviados como estão no campo, com máscara; quem remove a máscara é o backend.
- `Employees/details.vue`: a data de admissão pode aparecer com um dia a menos, porque
  `new Date('aaaa-mm-dd')` é lido como meia-noite UTC.
- Dashboard: "Administradas hoje" conta só entre os registros da página pedida (5 por página);
  "Agendamentos hoje" inclui cancelados.
- Tabela de instituições do painel administrativo: a paginação é do servidor, mas clicar no
  cabeçalho ordena apenas as 10 linhas da página exibida.
- Telas em etapas (cadastro e edição de acolhido): a validação só alcança os campos das etapas que
  já foram abertas.
- `Profile/index.vue`: a senha devolvida pela API é copiada para o formulário e reenviada no `PUT`.
- A seção "Administração" some do menu para quem não é administrador da plataforma, mas isso é só
  visual; quem bloqueia de fato é a guarda de rota e, no backend, a policy `SaasAdmin`.

### Código sem uso
- `NavSearchBar.vue` não é importado em lugar nenhum; `GlobalSearch.vue` só é usado por ele.
- Em algumas telas há funções e variáveis que o template não usa (`openEdit` em `Patients/index.vue`,
  `roleLabel` em `Profile/index.vue`, `periodicity` em `PatientMedicines/index.vue`).
- `:deep(...)` aparece em blocos `<style>` que não são `scoped` (`Login.vue`, `PatientReminders`).
