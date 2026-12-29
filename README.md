# AgentsLaboratory (AgentLab)

Laboratório de estudos do **Microsoft Agent Framework** em .NET: um menu de console com amostras progressivas de agentes e workflows, do agente básico com DevUI até orquestração multiagente no Azure AI Foundry. Projeto pessoal de aprendizado — os conceitos daqui alimentam a Eva e a arquitetura de agentes do SalesRepresentative.

## Amostras

### Capítulo 1 — Feature Planning Copilot

| Opção | Amostra | O que demonstra |
|---|---|---|
| 1 | Feature Planning Copilot | Agente básico com instruções e DevUI |
| 2 | Feature Planning with Memory | Memória de contexto do projeto entre interações |
| 3 | Feature Planning with Tools | Tool calling com ferramentas locais tipadas |
| 4 | Feature Planning with MCP (GitHub) | Ferramentas via Model Context Protocol (servidor MCP do GitHub) |

### Capítulo 2 — Feature Design Team (Workflows)

| Opção | Amostra | O que demonstra |
|---|---|---|
| 5 | Feature Design Team (Mock Skeleton) | Esqueleto do workflow com mocks, sem custo de modelo |
| 6 | Feature Design Team (Full AI Workflow) | Product Manager → Architect → QA Engineer → Feature Card com agentes reais |
| 7 | Patterns Workflow | Padrões de orquestração: sequential, sequential-chain-only, concurrent, handoffs e group chat |

## Estrutura

```
AgentsLaboratory/
├── Program.cs                  # Menu de amostras + configuração (user secrets)
├── Agents/
│   ├── PlanningCopilot/        # Agente básico + DevUI
│   ├── PlanningCopilotWithMemory/
│   ├── PlanningWithTools/
│   ├── PlanningWithMCP/        # Cliente MCP (GitHub)
│   ├── AgentInstructions.cs
│   └── FeatureTools.cs
├── Workflows/
│   ├── CreateNewFeature/       # Feature Design Team (PM, Architect, QA, FeatureCard)
│   └── Patterns/               # Padrões de workflow no Azure AI Foundry
├── Configs/AIConfig.cs         # Endpoint, chave e modelo (sem segredo no código)
└── Helper/                     # ConfigurationHelper e DevUIHelper
```

## Pré-requisitos

- .NET SDK compatível com o projeto (`net11.0`)
- Recurso Azure OpenAI com um modelo implantado (ex.: `gpt-4.1-mini`)
- Para a opção 7: projeto no **Azure AI Foundry** e Azure CLI logado (`az login`) — a autenticação é por identidade (`AzureCliCredential`), sem chave
- Para a opção 4: Node.js (o servidor MCP do GitHub roda via `npx`) e um token do GitHub

## Configuração

Segredos ficam em **user secrets**, fora do repositório. Botão direito no projeto → *Manage User Secrets*, ou pelo terminal:

```powershell
dotnet user-secrets init
dotnet user-secrets set "AIConfig:Endpoint" "https://SEU-RECURSO.openai.azure.com/"
dotnet user-secrets set "AIConfig:APIKey" "sua-chave"
dotnet user-secrets set "AIConfig:DeploymentName" "gpt-4.1-mini"
```

Variáveis de ambiente (perfil de execução no Visual Studio ou terminal):

```powershell
$env:FOUNDRY_PROJECT_ENDPOINT = "https://SEU-RECURSO.services.ai.azure.com/api/projects/SEU-PROJETO"
$env:FOUNDRY_MODEL = "gpt-4.1-mini"
$env:GITHUB_PERSONAL_ACCESS_TOKEN = "seu-token"   # só para a opção 4
```

> Nunca commite chave ou token. `launchSettings.json` entra no Git: endpoint e nome de modelo podem ficar nele, segredo não.

## Como rodar

```powershell
dotnet run --project AgentsLaboratory.csproj
```

Escolha a amostra pelo número no menu; `q` sai. Comece pela opção 5 (mocks, sem custo) para ver o desenho do workflow, depois suba para as amostras com modelo real.

## Conceitos estudados

- Agente como contrato: instruções claras, ferramentas tipadas com descrição, resultado estruturado
- Memória e janela de contexto controladas pela aplicação, não pelo modelo
- MCP como fronteira de ferramentas: servidor confiável, menor privilégio, confirmação humana antes de ação com efeito externo (ex.: criar issue)
- Workflows determinísticos onde a regra é conhecida; agente onde há julgamento e linguagem
- Padrões de orquestração e quando usar cada um: ordem fixa (sequential), cadeia enxuta (chain-only), ângulos independentes (concurrent), especialista certo na hora certa (handoffs), debate com critério de parada (group chat)
- Autenticação por identidade no Foundry, sem chave no código

## Stack

.NET · Microsoft Agent Framework (`Microsoft.Agents.AI`, Workflows e Generators) · Azure OpenAI · Azure AI Foundry · Model Context Protocol · DevUI
