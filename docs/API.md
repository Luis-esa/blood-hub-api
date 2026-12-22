# Documentação Técnica — BloodHub API

Documentação completa dos endpoints REST da **BloodHub API** (ASP.NET Core `.NET 10`, Entity Framework Core + MySQL, Onion Architecture).

- **URL base (desenvolvimento):** `http://localhost:5002`
- **Swagger UI:** `http://localhost:5002/swagger` (disponível no ambiente `Development`)
- **Formato de troca de dados:** `application/json` (propriedades em *camelCase*)
- **Formato de datas:** ISO 8601 (ex.: `1995-04-20` ou `2026-12-22T00:00:00`)

> **Nota (Windows/PowerShell):** os exemplos `curl` usam sintaxe Bash/Linux (`\`). No PowerShell, execute em linha única usando `curl.exe`. Em rotas com `{id:int}`, valores não numéricos retornam `404 Not Found` pelo roteamento do ASP.NET Core.

---

## Formato padrão de erros (`ProblemDetails`)

Todas as respostas de erro são retornadas com `Content-Type: application/problem+json` no formato RFC 7807:

```json
{
  "title": "Erro de validação",
  "status": 400,
  "detail": "Dados inválidos.",
  "instance": "/api/doadores",
  "errors": [
    "CPF inválido. Informe 11 dígitos válidos, com ou sem pontuação."
  ]
}
```

> O campo `errors` é incluído quando há lista de erros de validação (`400 Bad Request`).

### Códigos HTTP utilizados

| Código | Significado |
|---|---|
| `200 OK` | Consulta, atualização ou avaliação executada com sucesso. |
| `201 Created` | Recurso criado com sucesso (retorna cabeçalho `Location`). |
| `204 No Content` | Operação concluída sem corpo de resposta (inativação/exclusão). |
| `400 Bad Request` | Erro de validação de entrada, regra de domínio ou erro de persistência. |
| `404 Not Found` | Recurso não encontrado para o ID informado. |
| `409 Conflict` | Conflito de integridade (ex.: CPF duplicado ou exclusão de doador com doações). |
| `500 Internal Server Error` | Erro interno inesperado. |

---

## Modelos de Dados (Resumo)

### `DoadorRequest`

| Campo | Tipo | Obrigatório | Regras / Observações |
|---|---|---|---|
| `nome` | `string` | Sim | Não vazio, máx. 120 caracteres. |
| `cpf` | `string` | Sim | 11 dígitos válidos (aceita com ou sem pontuação; armazenado normalizado apenas com dígitos). |
| `dataNascimento` | `string (date)` | Sim | Não pode ser futura; ano ≥ `1000`. |
| `tipoSanguineo` | `string` | Sim | Valores válidos: `A`, `B`, `AB` ou `O`. |
| `fatorRh` | `string` | Sim | Valores válidos: `+` ou `-`. |
| `sexo` | `string` | Sim | Valores válidos: `M` ou `F`. |
| `peso` | `decimal` | Sim | Maior que `0` e até `999.99`. |
| `telefone` | `string \| null` | Não | Máx. 20 caracteres. |
| `email` | `string \| null` | Não | E-mail válido, máx. 150 caracteres. |
| `endereco` | `string \| null` | Não | Máx. 255 caracteres. |
| `ativo` | `boolean` | Não | Padrão: `true`. |

### `DoadorResponse`

```json
{
  "id": 1,
  "nome": "Maria Silva",
  "cpf": "52998224725",
  "dataNascimento": "1995-04-20T00:00:00",
  "tipoSanguineo": "O",
  "fatorRh": "+",
  "sexo": "F",
  "peso": 62.5,
  "telefone": "(51) 99999-0000",
  "email": "maria@exemplo.com",
  "endereco": "Rua das Flores, 100",
  "ativo": true,
  "criadoEm": "2026-12-22T19:00:00",
  "atualizadoEm": "2026-12-22T19:00:00"
}
```

### `DoacaoRequest`

| Campo | Tipo | Obrigatório | Regras / Observações |
|---|---|---|---|
| `doadorId` | `int` | Sim | ID de um doador existente (`> 0`). No cadastro, o doador deve estar ativo. |
| `dataDoacao` | `string (date)` | Sim | Não pode ser futura. |
| `pesoKg` | `decimal` | Sim | Maior que `0` e até `999.99`. |
| `volumeMl` | `int` | Sim | Entre `0` e `1000`. Se `status` = `Realizada`, deve ser `> 0`. |
| `status` | `string \| null` | Não | `Realizada` ou `Recusada`. Padrão: `Realizada`. |
| `motivoRecusa` | `string \| null` | Condicional | Obrigatório quando `status` = `Recusada`. Máx. 255 caracteres. |
| `localColeta` | `string \| null` | Não | Padrão: `Hemocentro Central`. Máx. 120 caracteres. |
| `observacao` | `string \| null` | Não | Máx. 500 caracteres. |

### `DoacaoResponse`

```json
{
  "id": 10,
  "doadorId": 1,
  "dataDoacao": "2026-12-20T00:00:00",
  "pesoKg": 62.5,
  "volumeMl": 450,
  "status": "Realizada",
  "motivoRecusa": null,
  "localColeta": "Hemocentro Central",
  "observacao": "Coleta sem intercorrências.",
  "criadoEm": "2026-12-20T14:30:00",
  "doador": {
    "id": 1,
    "nome": "Maria Silva",
    "cpf": "52998224725",
    "tipoSanguineo": "O",
    "fatorRh": "+",
    "sexo": "F"
  }
}
```

---

## 1. Doadores (`/api/doadores`)

### 1.1. Cadastrar doador

- **Método e rota:** `POST /api/doadores`
- **Descrição:** Cadastra um novo doador validando CPF, dados obrigatórios e unicidade do CPF.
- **Corpo da requisição:** `DoadorRequest`
- **Resposta:** `DoadorResponse` (cabeçalho `Location` apontando para `/api/doadores/{id}`)
- **Códigos HTTP:** `201 Created`, `400 Bad Request`, `409 Conflict`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"Dados inválidos."` com lista em `errors` (ex.: `"O nome é obrigatório."`, `"CPF inválido. Informe 11 dígitos válidos, com ou sem pontuação."`, `"A data de nascimento não pode ser futura."`, `"Tipo sanguíneo inválido. Use A, B, AB ou O."`, `"Fator Rh inválido. Use + ou -."`, `"Sexo inválido. Use M ou F."`, `"O peso deve ser maior que zero e caber no limite de armazenamento."`, `"E-mail inválido ou maior que 150 caracteres."`).
  - `409`: `"Já existe um doador cadastrado com o CPF {cpf}."` ou `"Já existe um doador cadastrado com este CPF."`

**Exemplo cURL:**

```bash
curl -X POST "http://localhost:5002/api/doadores" \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "Maria Silva",
    "cpf": "52998224725",
    "dataNascimento": "1995-04-20",
    "tipoSanguineo": "O",
    "fatorRh": "+",
    "sexo": "F",
    "peso": 62.5,
    "telefone": "(51) 99999-0000",
    "email": "maria@exemplo.com",
    "endereco": "Rua das Flores, 100",
    "ativo": true
  }'
```

---

### 1.2. Listar doadores

- **Método e rota:** `GET /api/doadores`
- **Descrição:** Lista doadores cadastrados, permitindo filtrar por status (`ativo`), `cpf` exato ou trecho do `nome`. Quando `cpf` é informado, a busca é feita diretamente pelo CPF normalizado e tem precedência sobre os demais filtros; quando `nome` é informado, o filtro `ativo` também é aplicado se fornecido.
- **Parâmetros de query (todos opcionais):**
  - `ativo` (`bool`): `true` para apenas ativos, `false` para apenas inativos.
  - `cpf` (`string`): CPF com ou sem pontuação.
  - `nome` (`string`): trecho do nome (busca parcial).
- **Resposta:** `List<DoadorResponse>` (array JSON; retorna `[]` se nenhum registro atender ao filtro).
- **Códigos HTTP:** `200 OK`, `500 Internal Server Error`
- **Possíveis erros:**
  - `500`: `"Ocorreu um erro inesperado."`

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/doadores?ativo=true&nome=Maria" \
  -H "Accept: application/json"
```

---

### 1.3. Listar doadores aptos hoje

- **Método e rota:** `GET /api/doadores/aptos-hoje`
- **Descrição:** Retorna todos os doadores **ativos** que atendem às regras de elegibilidade para doar na data atual (idade 16–69 anos, peso ≥ 50 kg, intervalo mínimo desde a última doação realizada: 60 dias H / 90 dias M, e limite anual nos últimos 365 dias: 4 H / 3 M).
- **Parâmetros de entrada:** nenhum.
- **Resposta:** `List<DoadorResponse>`
- **Códigos HTTP:** `200 OK`, `500 Internal Server Error`
- **Possíveis erros:**
  - `500`: `"Ocorreu um erro inesperado."`

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/doadores/aptos-hoje" \
  -H "Accept: application/json"
```

---

### 1.4. Buscar doador por ID

- **Método e rota:** `GET /api/doadores/{id}`
- **Descrição:** Retorna os dados completos de um doador específico.
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador do doador (`> 0`).
- **Resposta:** `DoadorResponse`
- **Códigos HTTP:** `200 OK`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O ID do doador deve ser um número positivo."`
  - `404`: `"Doador com ID {id} não encontrado."`

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/doadores/1" \
  -H "Accept: application/json"
```

---

### 1.5. Atualizar doador

- **Método e rota:** `PUT /api/doadores/{id}`
- **Descrição:** Atualiza os dados cadastrais de um doador existente, preservando `criadoEm` e validando todas as regras de cadastro e unicidade do CPF.
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador do doador (`> 0`).
- **Corpo da requisição:** `DoadorRequest`
- **Resposta:** `DoadorResponse`
- **Códigos HTTP:** `200 OK`, `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O ID do doador deve ser um número positivo."` ou `"Dados inválidos."` (com detalhes em `errors`).
  - `404`: `"Doador com ID {id} não encontrado."`
  - `409`: `"Já existe outro doador cadastrado com o CPF {cpf}."`

**Exemplo cURL:**

```bash
curl -X PUT "http://localhost:5002/api/doadores/1" \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "Maria Silva Santos",
    "cpf": "52998224725",
    "dataNascimento": "1995-04-20",
    "tipoSanguineo": "O",
    "fatorRh": "+",
    "sexo": "F",
    "peso": 64.0,
    "telefone": "(51) 98888-0000",
    "email": "maria.santos@exemplo.com",
    "endereco": "Av. Brasil, 250",
    "ativo": true
  }'
```

---

### 1.6. Inativar doador

- **Método e rota:** `PATCH /api/doadores/{id}/inativar`
- **Descrição:** Marca o doador como inativo (`ativo = false`), preservando seu histórico de doações. Alternativa recomendada quando o doador possui doações vinculadas e não pode ser excluído.
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador do doador (`> 0`).
- **Resposta:** sem corpo.
- **Códigos HTTP:** `204 No Content`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O ID do doador deve ser um número positivo."`
  - `404`: `"Doador com ID {id} não encontrado."`

**Exemplo cURL:**

```bash
curl -X PATCH "http://localhost:5002/api/doadores/1/inativar"
```

---

### 1.7. Excluir doador

- **Método e rota:** `DELETE /api/doadores/{id}`
- **Descrição:** Remove permanentemente um doador do banco de dados. Doadores com doações registradas não podem ser excluídos (`ON DELETE RESTRICT`).
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador do doador (`> 0`).
- **Resposta:** sem corpo.
- **Códigos HTTP:** `204 No Content`, `400 Bad Request`, `404 Not Found`, `409 Conflict`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O ID do doador deve ser um número positivo."`
  - `404`: `"Doador com ID {id} não encontrado."`
  - `409`: `"Não é possível excluir este doador pois ele possui doações registradas. Considere inativá-lo."`

**Exemplo cURL:**

```bash
curl -X DELETE "http://localhost:5002/api/doadores/1"
```

---

## 2. Doações (`/api/doacoes`)

### 2.1. Registrar doação

- **Método e rota:** `POST /api/doacoes`
- **Descrição:** Registra uma nova doação (realizada ou recusada) para um doador existente e ativo.
- **Corpo da requisição:** `DoacaoRequest`
- **Resposta:** `DoacaoResponse` (inclui resumo do `doador` e cabeçalho `Location` apontando para `/api/doacoes/{id}`).
- **Códigos HTTP:** `201 Created`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"Dados inválidos."` (ex.: `"O ID do doador informado é inválido."`, `"A data da doação não pode ser uma data futura."`, `"O peso registrado na triagem deve ser maior que zero e válido."`, `"O volume coletado deve estar entre 0 e 1000 mL."`, `"O status da doação deve ser 'Realizada' ou 'Recusada'."`, `"O volume coletado para doações realizadas deve ser maior que zero."`, `"O motivo da recusa é obrigatório quando o status for 'Recusada'."`).
  - `400`: `"Não é permitido registrar doações para um doador inativo."`
  - `404`: `"Doador com ID {doadorId} não encontrado."`

**Exemplo cURL:**

```bash
curl -X POST "http://localhost:5002/api/doacoes" \
  -H "Content-Type: application/json" \
  -d '{
    "doadorId": 1,
    "dataDoacao": "2026-12-20",
    "pesoKg": 62.5,
    "volumeMl": 450,
    "status": "Realizada",
    "motivoRecusa": null,
    "localColeta": "Hemocentro Central",
    "observacao": "Coleta sem intercorrências."
  }'
```

---

### 2.2. Avaliar elegibilidade

- **Método e rota:** `POST /api/doacoes/avaliar-elegibilidade`
- **Descrição:** Avalia se um doador está apto a doar em uma determinada data e com um determinado peso na triagem, considerando status ativo, idade (16–69 anos), peso mínimo (50 kg), intervalo mínimo (60 dias H / 90 dias M) e limite anual (4 H / 3 M nos últimos 365 dias). Não persiste registros no banco.
- **Corpo da requisição (`AvaliarElegibilidadeRequest`):**

| Campo | Tipo | Obrigatório | Descrição |
|---|---|---|---|
| `doadorId` | `int` | Sim | ID do doador (`> 0`). |
| `dataDoacao` | `string (date)` | Sim | Data pretendida para a doação. |
| `pesoKg` | `decimal` | Sim | Peso aferido na triagem (kg). |

- **Resposta (`ResultadoElegibilidadeResponse`):**

```json
{
  "apto": false,
  "motivosRecusa": [
    "Intervalo mínimo entre doações não atingido. Aguarde mais 35 dia(s)."
  ]
}
```

- **Códigos HTTP:** `200 OK`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O ID do doador deve ser um número positivo."` ou `"Informe uma data de nascimento válida, que não seja futura."` (erro de domínio).
  - `404`: `"Doador com ID {doadorId} não encontrado."`

**Exemplo cURL:**

```bash
curl -X POST "http://localhost:5002/api/doacoes/avaliar-elegibilidade" \
  -H "Content-Type: application/json" \
  -d '{
    "doadorId": 1,
    "dataDoacao": "2026-12-22",
    "pesoKg": 62.5
  }'
```

---

### 2.3. Listar doações

- **Método e rota:** `GET /api/doacoes`
- **Descrição:** Lista doações com resumo dos dados do doador, ordenadas da mais recente para a mais antiga. Permite filtrar por doador e/ou período.
- **Parâmetros de query (todos opcionais):**
  - `doadorId` (`int`): filtra doações de um doador específico (`> 0`).
  - `dataInicio` (`string`, date): data inicial do período (inclusive).
  - `dataFim` (`string`, date): data final do período (inclusive).
- **Resposta:** `List<DoacaoResponse>`
- **Códigos HTTP:** `200 OK`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"A data inicial não pode ser superior à data final."` ou `"O ID do doador deve ser positivo."`
  - `404`: `"Doador com ID {doadorId} não encontrado."` (quando `doadorId` é informado e não existe).

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/doacoes?doadorId=1&dataInicio=2026-01-01&dataFim=2026-12-31" \
  -H "Accept: application/json"
```

---

### 2.4. Buscar doação por ID

- **Método e rota:** `GET /api/doacoes/{id}`
- **Descrição:** Retorna os dados de uma doação específica, incluindo o resumo do doador.
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador da doação (`> 0`).
- **Resposta:** `DoacaoResponse`
- **Códigos HTTP:** `200 OK`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O identificador da doação deve ser positivo."`
  - `404`: `"Doação com ID {id} não encontrada."`

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/doacoes/10" \
  -H "Accept: application/json"
```

---

### 2.5. Atualizar doação

- **Método e rota:** `PUT /api/doacoes/{id}`
- **Descrição:** Atualiza os dados de uma doação existente, preservando `criadoEm`.
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador da doação (`> 0`).
- **Corpo da requisição:** `DoacaoRequest`
- **Resposta:** `DoacaoResponse`
- **Códigos HTTP:** `200 OK`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O identificador da doação deve ser positivo."` ou `"Dados inválidos."` (com detalhes em `errors`).
  - `404`: `"Doação com ID {id} não encontrada para atualização."` ou `"Doador com ID {doadorId} não encontrado."`

**Exemplo cURL:**

```bash
curl -X PUT "http://localhost:5002/api/doacoes/10" \
  -H "Content-Type: application/json" \
  -d '{
    "doadorId": 1,
    "dataDoacao": "2026-12-20",
    "pesoKg": 63.0,
    "volumeMl": 470,
    "status": "Realizada",
    "motivoRecusa": null,
    "localColeta": "Hemocentro Central",
    "observacao": "Volume ajustado após conferência."
  }'
```

---

### 2.6. Excluir doação

- **Método e rota:** `DELETE /api/doacoes/{id}`
- **Descrição:** Remove permanentemente uma doação do banco de dados.
- **Parâmetros de rota:**
  - `id` (`int`, obrigatório): identificador da doação (`> 0`).
- **Resposta:** sem corpo.
- **Códigos HTTP:** `204 No Content`, `400 Bad Request`, `404 Not Found`, `500 Internal Server Error`
- **Possíveis erros:**
  - `400`: `"O identificador da doação deve ser positivo."`
  - `404`: `"Doação com ID {id} não encontrada para exclusão."`

**Exemplo cURL:**

```bash
curl -X DELETE "http://localhost:5002/api/doacoes/10"
```

---

## 3. Relatórios (`/api/relatorios`)

### 3.1. Total de doações por tipo sanguíneo

- **Método e rota:** `GET /api/relatorios/total-por-tipo-sanguineo`
- **Descrição:** Agrupa todas as doações com status `Realizada` por tipo sanguíneo + fator Rh, retornando a quantidade total de doações e o volume total coletado em mL, ordenados por maior quantidade de doações e tipo sanguíneo.
- **Parâmetros de entrada:** nenhum.
- **Resposta (`List<ResumoPorTipoSanguineoDto>`):**

```json
[
  {
    "tipoSanguineo": "O+",
    "totalDoacoes": 12,
    "volumeTotalMl": 5400
  },
  {
    "tipoSanguineo": "A-",
    "totalDoacoes": 4,
    "volumeTotalMl": 1800
  }
]
```

- **Códigos HTTP:** `200 OK`, `500 Internal Server Error`
- **Possíveis erros:**
  - `500`: `"Ocorreu um erro inesperado."`

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/relatorios/total-por-tipo-sanguineo" \
  -H "Accept: application/json"
```

---

### 3.2. Total de doações por mês

- **Método e rota:** `GET /api/relatorios/doacoes-por-mes`
- **Descrição:** Agrupa todas as doações com status `Realizada` por ano e mês, retornando a quantidade total de doações e o volume total coletado em mL, ordenados do período mais recente para o mais antigo.
- **Parâmetros de entrada:** nenhum.
- **Resposta (`List<DoacoesPorMesDto>`):**

```json
[
  {
    "ano": 2026,
    "mes": 12,
    "totalDoacoes": 8,
    "volumeTotalMl": 3600
  },
  {
    "ano": 2026,
    "mes": 11,
    "totalDoacoes": 5,
    "volumeTotalMl": 2250
  }
]
```

- **Códigos HTTP:** `200 OK`, `500 Internal Server Error`
- **Possíveis erros:**
  - `500`: `"Ocorreu um erro inesperado."`

**Exemplo cURL:**

```bash
curl -X GET "http://localhost:5002/api/relatorios/doacoes-por-mes" \
  -H "Accept: application/json"
```
