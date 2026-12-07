# Visão Geral da Solução — Vip.DFe

> Código-fonte é a fonte de verdade. Documentação inicial; itens incertos marcados como **Hipótese a validar**.

## Objetivo

Biblioteca .NET para emissão e gestão de Documentos Fiscais Eletrônicos (DFe) brasileiros:

- **NFe / NFCe** — montagem, assinatura, envio/consulta/cancelamento via webservices SEFAZ e geração de DANFE (o DANFE suporta somente NFe modelo 55; NFCe lança `NotSupportedException` em `DanfeViewModelCreator`).
- **CFe-SAT** — comunicação com o SAT (DLL nativa) para emissão/cancelamento de cupons e gestão do equipamento.

## Stack

| Item | Valor |
|---|---|
| Solução | `src/Vip.DFe.sln` (VS 2022) |
| Biblioteca | `Vip.DFe` — `netstandard2.0`, `LangVersion latest`, versão csproj `1.0.21`, MIT |
| Demo | `Vip.DFe.Demo` — WinForms .NET Framework 4.8 (projeto MSBuild legado, `packages.config`) |
| Testes | `Vip.DFe.Tests` — xUnit `net6.0` |
| Publicação | NuGet (`Vip.DFe`), manual via GitHub Actions no mirror (`.github/workflows/nuget.yml`, Trusted Publishing); CI no Gitea (`.gitea/workflows/ci.yml`) |
| Idiomas | Mensagens de erro/validação em PT-BR |

## Projetos

| Projeto | Tipo | Papel |
|---|---|---|
| `src/Vip.DFe` | Class library (netstandard2.0) | Toda a lógica fiscal: domínio, serviços, serialização XML, criptografia, comunicação, DANFE |
| `src/Vip.DFe.Demo` | WinForms (.NET Framework 4.8) | Aplicação de demonstração operacional da biblioteca |
| `src/Vip.DFe.Tests` | xUnit (net6.0) | Testes de unidade (cobertura mínima — ver abaixo) |

## Resumo da arquitetura da biblioteca

A lib `Vip.DFe` é organizada em uma pasta por camada (o nome da camada não entra no namespace; as subpastas, sim) com as seguintes responsabilidades:

| Pasta | Responsabilidade |
|---|---|
| `Domain` | Modelos fiscais: NFe, SAT (CFe), DANFE (ViewModels/Blocos/Elementos) e enums compartilhados |
| `Services` | Orquestradores (`NFeService`, `CFeService`, `DanfeService`, `DanfeEventoService`), servs SEFAZ (SOAP) e configuração |
| `Core` | Infraestrutura de núcleo: atributos, `DFeSerializer`, assinatura (`SigningManager`), `DFeDocument<T>`, cliente WCF, `ChaveDFe`, certificado |
| `Infra` | Suporte: exceções (`VipException`/`Guard`), gráficos (Gfx/Fonte), interops nativos, Writer |
| `schemas/` (raiz) | XSDs NFe/NFCe 4.00, eventos 1.00 e XMLDSig usados na validação |

Ponto de entrada da API: os 4 orquestradores de `Services` (ver `docs/modules/api.md`).

## Como navegar

1. **Entender a API pública** → `docs/modules/api.md`.
2. **Entender o domínio** → `docs/modules/domain-model.md` e código em `Domain/`.
3. **Entender orquestração/fluxos** → `docs/modules/application-services.md` e `docs/flows/main-business-flows.md`.
4. **Integrações externas (SEFAZ/SAT/PDF)** → `docs/flows/integration-flows.md`.
5. **Convenções de código** → `docs/conventions/naming-and-patterns.md`.
6. **Compilar/validar** → `docs/conventions/build-and-validation.md`.
7. **Operar com a Demo** → `docs/modules/ui-winforms.md`.

## Fatos confirmados no código

- **Versão publicada diverge da versão do csproj**: o csproj marca `1.0.21`, mas o workflow `nuget.yml` publica `1.2.<run_number>` (série `1.1.x` até `1.1.46` veio do antigo GitHub Actions) (e `-beta` opcional no pacote). A versão real no NuGet é a do workflow.
- **`Infra/Notification`**: está excluído do csproj (`Compile Remove`/`EmbeddedResource Remove`/`None Remove`) e a pasta não existe em disco — resíduo de configuração a limpar.
- **Assinatura com SHA-1 explícito**: `NFe.Assinar` e `NFeEvento` chamam `AssinarDocumento(..., SignDigest.SHA1)` (`NFe.cs:~100`, `NFeEvento.cs:~63`); `SigningManager` também usa `SignDigest.SHA1` como default.
- **Cobertura de testes mínima**: apenas 4 arquivos de teste (ChaveDFe, DigitoVerificador, NFeConfig, DanfeViewModelCreator).
- **DANFE**: somente NFe modelo 55; NFCe lança `NotSupportedException` (`DanfeViewModelCreator.cs:~125`).

## Hipóteses a validar

- **Vip.Pdf / PDFClown**: `Vip.Pdf` (NuGet, MIT do projeto) empacota `org.pdfclown`; origem/licença do PDFClown embutido a confirmar.
- **Cobertura de endpoints SEFAZ**: `NFeEnderecoCollection.cs` cobre os 27 estados + SVAN/SVRS/SVC (homologação e produção), mas a efetividade operacional de cada endpoint precisa ser validada em ambiente real.
- **Adequação do SHA-1** à legislação/SEFAZ atual (o código usa SHA-1 por padrão; `SignDigest` tem outras opções).
