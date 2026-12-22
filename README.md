# Blood Hub — Sistema de Gestão de Doações de Sangue

Aplicação de console desenvolvida em **C# / .NET 10** sobre banco relacional **MySQL 8.4** em contêiner Docker. O acesso a dados é implementado com **ADO.NET puro** (`MySqlConnector`), sem a utilização de ORMs (como Entity Framework) ou micro-ORMs (como Dapper), atendendo aos requisitos acadêmicos da disciplina.

---

## 1. O Projeto e o Relacionamento entre Entidades

O sistema simula o controle sanitário de um hemocentro: gerencia o cadastro de **Doadores** e registra as **Doações** de sangue realizadas ao longo do tempo.

### Justificativa Funcional do Relacionamento (1:N)
O relacionamento entre `Doador` (1) e `Doacao` (N) possui justificativa clínica e sanitária real:
* A decisão de aceitar uma nova doação depende obrigatoriamente do **histórico de doações passadas** do doador.
* O sistema avalia se o intervalo mínimo de descanso sanitário foi respeitado e se o teto de doações por ano não foi excedido.
* Sem a associação direta entre a doação e o registro histórico do doador, o sistema seria incapaz de aplicar as regras de triagem do Ministério da Saúde.

### Regra de Integridade Referencial e Inativação
O histórico de doações possui valor médico-legal e sanitário inestimável para a rastreabilidade do sangue:
* A chave estrangeira `fk_doacoes_doador` é configurada com **`ON DELETE RESTRICT`**.
* O banco e a aplicação **bloqueiam a exclusão física** de qualquer doador que possua doações vinculadas.
* Quando a exclusão é bloqueada pelo banco, o sistema oferece a alternativa de **inativar o doador** (`ativo = false`), mantendo a integridade do histórico clínico.

---

## 2. Regras de Negócio e Elegibilidade Sanitária

A triagem clínica de novas doações avalia critérios obrigatórios do Ministério da Saúde:
1. **Status Cadastral:** O doador deve estar ativo no sistema.
2. **Faixa Etária Permitida:** Idade entre **16 e 69 anos** na data da doação.
3. **Peso Mínimo:** Peso na triagem de no mínimo **50,0 kg**.
4. **Intervalo Mínimo entre Doações Realizadas:**
   - **Homens:** mínimo de **60 dias** desde a última doação realizada.
   - **Mulheres:** mínimo de **90 dias** desde a última doação realizada.
5. **Limite Anual de Doações (últimos 365 dias):**
   - **Homens:** máximo de **4 doações** no período de 12 meses.
   - **Mulheres:** máximo de **3 doações** no período de 12 meses.
6. **Doações Recusadas:** Doações que não passaram na triagem podem ser registradas com o status `"Recusada"` e o respectivo motivo, mas **não contam** para o cálculo de intervalo nem para o limite anual.

---

## 3. Arquitetura MVC com Camada de Serviços e Combate ao Domínio Anêmico

O projeto adota uma arquitetura em camadas estritamente desacopladas por contratos e interfaces, eliminando o anti-padrão de **Domínio Anêmico** (*Anemic Domain Model*) e garantindo que os Controladores **nunca acessem Repositórios diretamente**:

```
src/BloodHub/
├── Modelos/          Doador, Doacao, ResultadoElegibilidade, ResumoPorTipoSanguineo, DoacoesPorMes
├── Data/             ConnectionFactory, DatabaseSettings
├── Repositorios/     IDoadorRepositorio / DoadorRepositorio
│                     IDoacaoRepositorio / DoacaoRepositorio
│                     IRelatorioRepositorio / RelatorioRepositorio
├── Servicos/         IDoadorService / DoadorService
│                     IDoacaoService / DoacaoService
│                     IRelatorioService / RelatorioService
│                     IElegibilidadeService / ElegibilidadeService
├── Controladores/    DoadorController, DoacaoController, RelatorioController
├── Telas/            LeitorConsole, TelaDoador, TelaDoacao, TelaRelatorios, MenuPrincipal
├── Validacao/        Validadores, TradutorErroBanco
└── Program.cs
```

### Fluxo Unidirecional de Chamadas

A aplicação opera seguindo rigorosamente a cadeia de responsabilidades:

$$\text{View (Telas)} \longrightarrow \text{Controller} \longrightarrow \text{Service} \longrightarrow \text{Repository} \longrightarrow \text{Banco de Dados (MySQL / ADO.NET)}$$

1. **View (`Telas/`):** Camada de apresentação e interface de usuário pura (Console). Responsável exclusivamente por I/O: renderização de menus, captura tolerante a falhas com `LeitorConsole` e exibição de tabelas formatadas. **Não contém lógica de negócio, não instancia repositórios e não executa comandos SQL.**
2. **Controller (`Controladores/`):** Orquestra o fluxo de interação MVC. Captura as entradas da View, invoca a camada de Serviços correspondente, trata exceções (`ValidationException`, `MySqlException`, exceções gerais) e despacha os resultados para exibição na View. **Nenhum Controller acessa Repositórios diretamente nem utiliza `Console` diretamente.**
3. **Service (`Servicos/`):** Camada intermediária de serviços de aplicação e domínio. Centraliza a orquestração de regras de negócio, coordenação entre múltiplas entidades (ex: verificação de elegibilidade clínica cruzando doador e histórico), validação de unicidade no banco de dados e comunicação com os Repositórios.
4. **Repository (`Repositorios/`):** Camada de persistência e acesso a dados exclusivamente via **ADO.NET puro** (`MySqlCommand`, `MySqlDataReader`). Garante queries parametrizadas contra SQL Injection, mapeamento relacional-objeto manual e transações seguras com `await using`.
5. **Model (`Modelos/`):** Entidades ricas com comportamento e encapsulamento de suas próprias invariantes, superando o anti-padrão de Domínio Anêmico.

---

## 4. Matriz de Decisão Arquitetural: Onde Implementar Cada Regra de Negócio

Conforme os princípios de Orientação a Objetos e Arquitetura de Software discutidos em aula, a distribuição das regras segue a seguinte diretriz fundamental:
* **Entidades (`Modelos/`):** Devem conter todas as regras e comportamentos que dependem **exclusivamente do estado interno** da própria entidade (invariantes, validações de formato, cálculos derivados e mudanças de estado). Isso evita o modelo anêmico.
* **Serviços (`Servicos/`):** Devem implementar regras que demandam **coordenação entre múltiplas entidades**, avaliação de coleções históricas ou **acesso externo** (como consultas ao banco de dados para checagem de duplicidade).

| Regra de Negócio | Onde foi Implementada | Justificativa Arquitetural (Conceito Teórico) |
| :--- | :---: | :--- |
| **Validação Cadastral do Doador**<br>*(Nome obrigatório/limite 120 caracteres, formato de CPF válido, data de nascimento não-futura e $\ge 01/01/1000$, tipo sanguíneo A/B/AB/O, fator Rh +/-, sexo M/F, peso positivo e limites de texto)* | Entidade<br>`Doador.ValidarParaCadastro()` | **Integridade intrínseca da entidade:** A validação depende exclusivamente dos atributos internos do próprio doador. Manter essa lógica na entidade combate o Domínio Anêmico e impede que o objeto exista em estado inconsistente. |
| **Cálculo Preciso de Idade**<br>*(Cálculo exato em anos completos com compensação para anos bissextos)* | Entidade<br>`Doador.CalcularIdade(DateTime referencia)` | **Comportamento derivado do estado interno:** Depende unicamente da `DataNascimento` do doador e da data de referência. Enriquece o domínio do doador com comportamento relevante. |
| **Verificação de Status Ativo**<br>*(Verificação se o cadastro do doador está apto a operar)* | Entidade<br>`Doador.EstaAtivo()` | **Encapsulamento de estado:** Expõe método expressivo de domínio em vez de depender da leitura direta de flags booleanas por agentes externos. |
| **Normalização dos Dados da Doação**<br>*(Trim e defaults para LocalColeta, Status, MotivoRecusa e Observacao)* | Entidade<br>`Doacao.NormalizarDados()` | **Auto-sanitização do modelo:** Operação que altera apenas o estado interno da doação antes de qualquer validação ou persistência. |
| **Validação da Doação**<br>*(DoadorId positivo, data não-futura, peso $> 0$, volume entre 0 e 1000 mL, status válido e motivo de recusa obrigatório quando recusada)* | Entidade<br>`Doacao.Validar()` | **Invariantes do objeto:** A consistência do registro de doação pertence à própria entidade, protegendo suas restrições fundamentais de domínio. |
| **Identificação de Status da Doação**<br>*(Predicados `EhRealizada()` e `EhRecusada()`)* | Entidade<br>`Doacao.EhRealizada()`<br>`Doacao.EhRecusada()` | **Linguagem Ubíqua e Expressividade:** Substitui comparações com strings primitivas (`Status == "Realizada"`) por métodos de intenção clara na entidade. |
| **Triagem Clínica e Elegibilidade Sanitária**<br>*(Idade entre 16 e 69 anos, peso mínimo de 50 kg, intervalo 60d para homens e 90d para mulheres, teto de 4 doações/ano para homens e 3 para mulheres, desconsiderando recusadas)* | Serviço<br>`ElegibilidadeService.Verificar()` | **Serviço de Domínio (*Domain Service*):** A regra depende da relação temporal entre um `Doador` e uma coleção histórica de múltiplas instâncias de `Doacao`. Nenhuma das entidades isoladas possui essa visão macro, demandando um serviço especialista. |
| **Garantia de Unicidade de CPF**<br>*(Bloqueio de duplicidade de CPF no cadastro e atualização)* | Serviço<br>`DoadorService.CadastrarAsync()`<br>`DoadorService.AtualizarAsync()` | **Dependência de persistência externa:** Para saber se um CPF já existe, é indispensável consultar o banco de dados. Entidades de domínio não devem conter dependências de I/O ou banco. |
| **Orquestração do Registro de Doação**<br>*(Normalização, validação, verificação de existência e status ativo do doador no banco e persistência)* | Serviço<br>`DoacaoService.RegistrarAsync()` | **Serviço de Aplicação:** Orquestra o ciclo de vida completo da transação, acionando as validações das entidades e múltiplos repositórios (`IDoadorRepositorio` e `IDoacaoRepositorio`). |
| **Listagem de Doadores Aptos Hoje**<br>*(Varredura dos doadores ativos, consulta do histórico de cada um e avaliação de elegibilidade sanitária)* | Serviço<br>`DoacaoService.ListarDoadoresAptosHojeAsync()` | **Orquestração entre Serviços e Repositórios:** Coordena a busca de doadores ativos, busca seus históricos e submete cada par ao `IElegibilidadeService`. |
| **Relatórios e Agregações Estatísticas**<br>*(Total por tipo sanguíneo e doações por mês com GROUP BY)* | Serviço<br>`RelatorioService.ObterTotalPorTipoSanguineoAsync()`<br>`RelatorioService.ObterDoacoesPorMesAsync()` | **Desacoplamento analítico:** Fornece à camada de controle uma interface de serviço estável para consultas analíticas sem acoplamento direto com o repositório SQL. |

---

## 5. Como Rodar a Aplicação

### Pré-requisitos
* [Docker Desktop](https://docs.docker.com/get-started/get-docker/) instalado e em execução.
* [.NET 10 SDK](https://dotnet.microsoft.com/) (fixado via `global.json` para execução local/testes).

### Execução via Docker (Recomendado)
Para subir o banco MySQL 8.4 e iniciar a aplicação no terminal:

```powershell
docker compose run --rm --build app
```

Para encerrar os contêineres preservando os dados gravados no volume:
```powershell
docker compose down
```

Para reiniciar o banco descartando o volume e recriando do zero com os dados iniciais:
```powershell
docker compose down -v
```

---

## 6. Carga Inicial e Cenários para Demonstração

O banco é inicializado automaticamente na primeira criação do volume pelo script `db/migrations/005_seed_data.sql`, cobrindo todos os cenários para teste da banca avaliadora:

| ID | Doador | Sexo / Tipo | Histórico | Situação no Sistema |
| :-: | :--- | :-: | :--- | :--- |
| **1** | Carlos Eduardo Silva | M / O+ | Doou há > 140 dias | **Apto a doar hoje** (intervalo > 60d respeitado). |
| **2** | Mariana Souza Santos | F / A+ | Doou há 20 dias | **Reprovada por intervalo** (mulheres exigem 90d). |
| **3** | Juliana Costa Ferreira | F / B+ | 3 doações nos últimos 365d | **Reprovada por limite anual** (máximo 3 doações/ano). |
| **4** | Roberto Alves Lima | M / AB- | 1 doação realizada e 1 recusada | **Apto a doar** (a doação recusada não consome intervalo). |
| **5** | Fernanda Ribeiro Gomes | F / O- | 1 doação passada / **Inativa** | **Reprova nova doação** e **bloqueia exclusão física** por integridade referencial. |

### Consultas Analíticas (`GROUP BY`):
No submenu **Relatórios e Estatísticas**, estão disponíveis:
* **Total por tipo sanguíneo (`GROUP BY`):** consolida bolsas coletadas e volume em mL por tipo/fator Rh (`O+`, `A+`, `B+`, `AB-`, `O-`).
* **Doações realizadas por mês (`GROUP BY`):** consolida coletas por Ano e Mês no histórico.

---

## 7. Divisão de Tarefas da Equipe

| Integrante | Responsabilidade | Principais Entregáveis |
| :--- | :--- | :--- |
| **Membro 1: Entidades com Comportamento** | Eliminação do Domínio Anêmico e métodos de domínio | `Doador` (`CalcularIdade`, `EstaAtivo`, `ValidarParaCadastro`), `Doacao` (`EhRealizada`, `EhRecusada`, `NormalizarDados`, `Validar`) e atualização de `ElegibilidadeService`. |
| **Membro 2: Camada de Serviços** | Contratos e implementação dos serviços intermediários | `IDoadorService` / `DoadorService`, `IDoacaoService` / `DoacaoService`, `IRelatorioService` / `RelatorioService`. |
| **Membro 3: Controladores e Views** | Desacoplamento MVC puro e views exclusivas de I/O | `TelaDoacao` (View pura sem dependência de repositórios/serviços), `DoacaoController`, `DoadorController`, `RelatorioController` e roteador `MenuPrincipal`. |
| **Membro 4: Documentação e Qualidade** | Documentação teórica, matriz de decisão e validação | `README.md` com árvore de arquitetura, fluxo de chamadas, matriz detalhada de regras de negócio, testes de compilação limpa (.NET 10). |
#   b l o o d - h u b - a p i  
 