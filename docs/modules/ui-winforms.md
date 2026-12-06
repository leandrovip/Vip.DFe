# UI WinForms — Vip.DFe.Demo

> Fonte de verdade: `src/Vip.DFe.Demo`. Itens incertos marcados como **Hipótese a validar**.

## Papel

Aplicação de demonstração/operação manual da biblioteca. Não faz parte do pacote NuGet. É um **projeto legado MSBuild** (`.csproj` não-SDK, WinExe) para **.NET Framework 4.8**, com `packages.config`.

> Nota: a Demo **não** é executada com `dotnet run` — o projeto é .NET Framework legado e exige `nuget restore .\src\Vip.DFe.sln` + `msbuild .\src\Vip.DFe.sln` (ver `README.md` na raiz e `docs/conventions/build-and-validation.md`). O antigo `src/README.md` foi removido.

## Arquivos centrais

| Arquivo | Responsabilidade |
|---|---|
| `Program.cs` | Entry point (`Application.Run(new frmPrincipal())`) |
| `frmPrincipal.cs` / `frmPrincipal.Designer.cs` / `frmPrincipal.resx` | Form principal (~1634 linhas em `frmPrincipal.cs`): montagem de NFe, operação NFeService, SAT, DANFE, configuração |
| `Data/JsonRepository.cs` | Persistência genérica JSON (ver `docs/modules/persistence.md`) |
| `Data/ConfiguracaoService.cs` | Carrega/salva `configuracao.json` |
| `Models/Configuracao.cs` | Configuração persistida (versão, ambiente, estado, emitente, destinatário, transporte, certificado, arquivos) |
| `Models/CertificadoDigital.cs`, `Models/Item.cs` | Modelos de apoio da UI (item de nota, certificado) |
| `Models/ItemTributavelDemo.cs` | Adaptador de `Item` para o `Vip.Fiscal` (`IEntidadeProduto`) com percentuais de demonstração (ICMS, PIS/COFINS, IBS/CBS) |
| `Services/TributacaoDemoService.cs` | Calcula a tributação de um item com `Vip.Fiscal` (`TributacaoProduto`/`TributacaoService`) e devolve `ResultadoTributacaoDemo` |
| `Services/ResultadoTributacaoDemo.cs` | DTO com o item, a entidade fiscal, o resultado consolidado e os resultados de IBS UF/município e CBS |
| `Helpers/CertificadoHelper.cs` | Seleção/tratamento de certificado digital (repositório Windows/arquivo) |
| `Helpers/ControlExtensions.cs`, `Helpers/EnumHelper.cs`, `Extensions/*` | Suporte a UI (bindings, combobox por enum, máscaras) |
| `Enums/FuncaoServico.cs` | Enum usado no form para selecionar a função a executar |
| `Services/NFeServiceFactory.cs` | `NFeServiceFactory.Criar(Configuracao)`: monta o `NFeService` (configurações, certificado, arquivos e `Webservices.Configurar()`). Usado pelo `frmPrincipal.ObterServico()` e pelo serviço da Distribuição |
| `frmDistribuicaoDFe.cs` / `.Designer.cs` / `.resx` | Tela de Distribuição DF-e e Manifestação do Destinatário (ver abaixo) |
| `Services/DistribuicaoDemoService.cs` | Lógica da tela de Distribuição: chamadas à lib, laço por último NSU, janela de 1 hora, merge dos documentos e persistência do estado |
| `Services/ResultadoConsultaDistribuicao.cs` | Resumo de uma rodada de consultas (quantidade de consultas e documentos, cStat/xMotivo, interrompida, deve aguardar) |
| `Models/EstadoDistribuicao.cs`, `Models/DocumentoDistribuidoLinha.cs` | Estado persistido por CNPJ/ambiente e linha do grid de documentos recebidos |

## Operação típica na UI

1. Carregar/editar configuração (persistida em `configuracao.json`).
2. Selecionar certificado digital.
3. Montar NFe (emitente, destinatário, itens, pagamentos) — a tributação de cada item é **calculada** pelo `Vip.Fiscal` (`TributacaoDemoService`) e o formulário preenche as classes de imposto da própria lib (`NFeDetImposto`, `IbsCbs`, `NFeIbsCbsTot`).
4. Executar funções da biblioteca: autorização, consulta, cancelamento, CCe, inutilização, status; operações SAT; geração de DANFE/evento.
5. Visualizar XMLs de envio/retorno (via `FastColoredTextBox`).
6. Testar os modelos de DANFE na aba **DANFE** (ver abaixo).

## Aba DANFE e tipo de impressão

- **Tipo Impressão NF-e** (grupo *Informações do Documento*, ao lado de *Versão QR Code*): `tpImp` da NF-e modelo 55 emitida pela Demo — 1 Retrato, 2 Paisagem ou 6 DANFE Simplificado Tipo 2 (a lib gera o QR Code v3 ao assinar). A NFC-e continua com `tpImp = 4`. Persistido em `Configuracao.NFeTipoImpressao`.
- **Aba DANFE** (última aba do form principal):
  - *Origem do XML*: arquivo XML (botão `...`) ou o conteúdo da aba XML em Ações.
  - *DANFE A4 (NF-e)*: "Usar leiaute anterior (pré NT 2026.010)" (`DanfeViewModel.UsarLeiauteAnterior`), botões "Gerar DANFE A4" (`DanfeService`) e "Gerar DANFE Evento" (`DanfeEventoService`).
  - *DANFE em Bobina (NFC-e / Simplificado Tipo 2)*: largura 80/58 mm, posição do QR Code, via do estabelecimento, detalhe dos itens, mensagem do protocolo e logotipo JPEG opcional; botão "Gerar DANFE Bobina" (`DanfeBobinaService`). NF-e modelo 55 sem `tpImp = 6` gera `VipException`, exibida em mensagem de aviso.
  - As opções ficam em `Configuracao` (propriedades `Danfe*`) e o PDF é salvo no diretório dos arquivos (`danfe*.pdf`, `danfe-evento*.pdf`, `danfe-bobina*.pdf`).
- As funções "10 - Gerar DANFE" e "11 - Gerar DANFE Evento" da aba Ações usam as mesmas rotinas (`GerarDanfe`/`GerarDanfeEvento` em `frmPrincipal.cs`), lendo o XML da aba XML ou do campo Parâmetro.
- **QRCoder**: o projeto da lib usa `PackageReference`, que não é copiado para a Demo (packages.config); por isso a Demo referencia `QRCoder` 1.6.0 (`lib\net40`) no próprio `packages.config`/`.csproj`.

## Distribuição DF-e e Manifestação do Destinatário

- **Abertura**: botão "Distribuição DF-e / Manifestação..." na aba **Ações**, ao lado de "Executar". Ele exige certificado e CNPJ do emitente, salva a configuração e abre `frmDistribuicaoDFe` (modal). O construtor recebe a `Configuracao`, não o form principal.
- **Tela** (redimensionável, mínimo 1000x640):
  - *Consulta*: CNPJ/CPF do interessado (padrão: CNPJ do emitente), ambiente (somente leitura), último NSU (editável; 0 recomeça, limitado pela SEFAZ aos últimos 90 dias), maior NSU e o modo da consulta: **Último NSU** (`DistribuicaoDFePorUltimoNsu`), **NSU específico** (`DistribuicaoDFePorNsu`) ou **Chave de acesso** (`DistribuicaoDFePorChave`). Botões [Consultar], [Consultar até o fim] e [Parar]. Uma faixa mostra "Consulta liberada" ou "Próxima consulta permitida: dd/MM HH:mm", e o cStat/xMotivo da última resposta.
  - *Grid*: documentos recebidos (NSU sem zeros à esquerda, tipo, emitente, CNPJ/CPF, chave, emissão, valor, situação e última manifestação). A coluna Situação usa cor: laranja para resumo aguardando manifestação, verde para XML completo, vermelho para cancelada/denegada/erro; eventos ficam em cinza.
  - *Manifestação do destinatário*: [Ciência], [Confirmar operação], [Desconhecer] e [Operação não realizada] (`ManifestarDestinatario`), habilitados só para resumo ou NF-e completa com chave. A justificativa (15 a 255 caracteres) é obrigatória em Operação não realizada e opcional em Desconhecer; a tela valida antes de enviar e pede confirmação nas manifestações conclusivas. [Salvar XML...] grava o XML original da linha (sem formatação, preservando a assinatura) e [Abrir pasta Recebidos] abre `Arquivos.ObterCaminhoRecebido` (seleciona o arquivo quando a lib o gravou).
  - *Abas XML*: Documento (XML da linha selecionada), Envio, Retorno, SOAP e Erro.
- **Comportamento**:
  - As chamadas rodam em `Task.Run`, com um `NFeService` novo por operação (`NFeServiceFactory`). A tela fica bloqueada durante a chamada, porque a lib altera o `ServicePointManager` global; só [Parar] continua ativo no laço. O form não fecha com chamada em andamento.
  - "Consultar até o fim" repete a consulta por último NSU enquanto `PossuiMaisDocumentos`, com pausa de 1 s entre as voltas e limite de 200 voltas. [Parar] interrompe depois da volta em andamento.
  - Janela de 1 hora (NT 2014.002): quando a resposta tem `DeveAguardar` (137, 656 ou último NSU igual ao maior), a Demo grava `ProximaConsultaPermitida = agora + 1 h` e recusa nova consulta por último NSU até lá. Um timer de 30 s atualiza a faixa e os botões. As consultas por NSU e por chave continuam liberadas, exceto após 656.
  - Merge por chave: a NF-e completa substitui o resumo da mesma chave e mantém a manifestação já feita; um resumo que chega depois não rebaixa a NF-e completa. Eventos são únicos por chave, tipo e sequencial; cancelamento (110111/110112) marca a NF-e como cancelada e as manifestações do próprio destinatário (2102xx) preenchem a coluna Manifestação.
  - Rejeições (cStat diferente de 137/138, como 656) e o 137 aparecem em mensagem informativa com o xMotivo. `VipException`, `ArgumentException` e `InvalidOperationException` aparecem em mensagem de aviso; os demais erros vão para a aba Erro, como no `frmPrincipal`.
- **Estado persistido**: `distribuicao-{cnpj}-{hom|prod}.json` no diretório do executável (via `JsonRepository<T>`), um arquivo por CNPJ/CPF e ambiente, porque a sequência de NSU é separada. Guarda último NSU, maior NSU, data da última consulta, próxima consulta permitida, último cStat/xMotivo e até 500 documentos (os de NSU mais alto), com o XML de cada um.
- Os XMLs completos (procNFe/procEventoNFe) são gravados pela própria lib em `{Diretorio}\{CNPJ}\NFe\Recebidos\yyyyMM` quando "Salvar arquivos" está ligado; a Demo não grava esses arquivos.

## Observações

- **Schemas**: o csproj copia `schemas\*.xsd` do repositório para `bin\<config>\schemas` a cada build (pasta padrão do campo "Diretório de Schemas"). Se o `configuracao.json` apontar para outra pasta, ela precisa ter os XSD atualizados.
- **`Vip.Fiscal` apenas para cálculo**: a Demo calcula valores com `Vip.Fiscal` e preenche `NFeDetImposto` (ICMS/PIS/COFINS), `IbsCbs` por item e `NFeTotal.IbsCbsTot` com os modelos da lib (`frmPrincipal.cs:~941` monta `new NFeTotal {IcmsTot = icmsTot, IbsCbsTot = GerarIbsCbsTotal(tributacoes)}`). O refactor foi concluído no commit `13e783b` (plano em `docs/superpowers/plans/2026-08-01-vip-fiscal-demo-refactor.md`); guia de consumo do pacote em `docs/GUIA-CONSUMO-VIP-FISCAL.md`.
- **Valores provisórios**: `CClassTrib = "000001"` e `Cst = "000"` do IBS/CBS são placeholders de demonstração (`frmPrincipal.cs:~1384`); não use em produção sem classificação fiscal validada.
- **Sem testes automatizados** para a UI.
- **Não é referência de arquitetura de produção**: é exemplo operacional; padrões (componente com `Configuracoes`/`Documentos`/eventos) vêm da biblioteca, não da Demo.
