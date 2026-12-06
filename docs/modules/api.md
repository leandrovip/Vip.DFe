# API Pública

> Fonte de verdade: assemblies/código de `src/Vip.DFe` e contratos em `docs/architecture/projects-map.md`.

## Forma de distribuição

- **Não há Web API HTTP.** Não existe projeto de API REST/ASP.NET Core no repositório.
- A API pública é a **biblioteca NuGet `Vip.DFe`** (`netstandard2.0`), consumida por aplicações .NET Framework / .NET Core / .NET 5+.
- A `Vip.DFe.Demo` (WinForms) é o cliente de referência.

## Superfície principal

| Componente | Namespace | Papel |
|---|---|---|
| `NFeService` | `Vip.DFe.NFe` | Operações NFe/NFCe |
| `CFeService` | `Vip.DFe.SAT` | Operações CFe-SAT |
| `DanfeService` | `Vip.DFe.Danfe` | Geração de DANFE (PDF) |
| `DanfeEventoService` | `Vip.DFe.Danfe` | DANFE de evento (cancelamento/CCe) |
| `DanfeBobinaService` | `Vip.DFe.Danfe` | DANFE NFC-e e DANFE Simplificado Tipo 2 em PDF bobina (80/58 mm) |
| `DFeDocument<T>` / `DFeSignDocument<T>` / `DFeCollection` | `Vip.DFe.Document` | Base para modelos: load/save/serialize/assinatura |
| `NFeConfig`, `SatConfig`, `SatArquivos` | `Vip.DFe.NFe.Configuration` / `Vip.DFe.SAT.Configuration` | Configuração dos serviços |
| `DFeSerializer<T>` | `Vip.DFe.Serializer` | Serialização XML por atributos |
| `ChaveDFe`, `DigitoVerificador`, `CertificadoDigital` | `Vip.DFe` | Utilitários de chave/certificado |
| `VipComponent` | `Vip.DFe.Controls` | Base de componentes com `Configuracoes`/`Documentos`/eventos |
| Enums | `Vip.DFe.Shared.Enum`, `Vip.DFe.NFe.Enum`, `Vip.DFe.SAT.Enum`, `Vip.DFe.Enum` | Tipos de domínio/config |

## Métodos de entrada típicos

### NFe/NFCe (`NFeService`)

| Operação | Método | Saída |
|---|---|---|
| Autorização síncrona | `Autorizacao()` | `NFeAutorizacaoResposta` |
| Autorização em lote | `AutorizacaoLote(int/string loteId)` | `NFeAutorizacaoResposta` |
| Consulta por recibo | `ConsultaAutorizacao(string recibo)` | `NFeRetAutorizacaoResposta` |
| Consulta por chave | `Consultar(string chave)` | `NFeConsultaProtocoloResposta` |
| Status do serviço | `ConsultaSituacaoServico()` | `NFeStatusServicoResposta` |
| Cancelamento | `Cancelar(cnpj, chave, protocolo, seq, justificativa)` | `NFeRecepcaoEventoResposta` |
| Cancelamento por substituição | `CancelarSubstituicao(...)` | `NFeRecepcaoEventoResposta` |
| Carta de correção | `CartaCorrecao(cnpj, chave, seq, correcao)` | `NFeRecepcaoEventoResposta` |
| Inutilização | `Inutilizar(cnpj, justificativa, modelo, serie, ini, fim)` | `NFeInutilizacaoResposta` |
| Distribuição DF-e por último NSU | `DistribuicaoDFePorUltimoNsu(cnpjCpf, ultimoNsu)` | `NFeDistribuicaoDFeResposta` |
| Distribuição DF-e por NSU | `DistribuicaoDFePorNsu(cnpjCpf, nsu)` | `NFeDistribuicaoDFeResposta` |
| Distribuição DF-e por chave | `DistribuicaoDFePorChave(cnpjCpf, chave)` | `NFeDistribuicaoDFeResposta` |
| Manifestação do destinatário | `ManifestarDestinatario(cnpjCpf, chave, NFeTipoManifestacao tipo, justificativa = null, sequencialEvento = 1)` | `NFeRecepcaoEventoResposta` |
| Assinatura/validação | `Assinar(cert)`, `Validar()` | void |

#### Distribuição DF-e e Manifestação do Destinatário

> Guia de uso e boas práticas para não cair no consumo indevido (656): [`GUIA-DISTRIBUICAO-DFE.md`](../GUIA-DISTRIBUICAO-DFE.md).

- **Endpoint:** Ambiente Nacional (autorizadora `AN`), independente da UF configurada, da contingência e do modelo (`NFeConfigWebService.ObterUrlAmbienteNacional`). `cUFAutor` é enviado com `Webservices.UF` e omitido quando a UF for AN/EX/SU.
- **`cnpjCpf` vazio** usa `Configuracoes.CNPJ`; `ultimoNsu` vazio equivale a `"0"`. NSU numérico com até 15 dígitos (zero-preenchido na mensagem).
- **Retorno:** `NFeDistribuicaoDFeResposta.Resultado` (cabeçalho `retDistDFeInt`: `CStat`, `Motivo`, `DhResp`, `UltNSU`, `MaxNSU`) e `Documentos` (`NFeDocumentoDistribuido`: `Nsu`, `Schema`, `Tipo`, `Xml`, `Chave`, `TipoEvento`, `SequencialEvento`, `Erro`, e `ObterResumoNFe()`, `ObterNFe()`, `ObterResumoEvento()`, `ObterEvento()`). O tipo é decidido pelo prefixo do `schema` do `docZip` (`resNFe`, `procNFe`, `resEvento`, `procEventoNFe`); falha ao descompactar um `docZip` preenche `Erro` no item, sem lançar exceção. `TipoEvento` é texto, para nunca falhar com evento desconhecido; `ObterEvento()` lança `VipException` quando o tipo não existe em `NFeTipoEvento`.
- **Regras da NT 2014.002 (a lib não bloqueia nem repete chamadas):** até 50 documentos por consulta (continue de `UltNSU` enquanto `PossuiMaisDocumentos`: cStat 138 e `UltNSU` < `MaxNSU`); com cStat 137, 656 ou `UltNSU` = `MaxNSU`, aguardar 1 hora (`DeveAguardar`, `ProximaConsultaPermitida` = `DhResp` + 1 h; repetir a consulta dentro da janela reinicia o bloqueio); até 20 consultas/hora por NSU/chave; NSU zero ou muito antigo retorna só os últimos 90 dias. **Persistir o `UltNSU` é responsabilidade de quem consome a lib.**
- **Manifestação:** `NFeTipoManifestacao` = `ConfirmacaoOperacao` (210200), `CienciaOperacao` (210210), `DesconhecimentoOperacao` (210220), `OperacaoNaoRealizada` (210240). `cOrgao` = 91. Justificativa (15 a 255 caracteres) obrigatória em `OperacaoNaoRealizada`, opcional em `DesconhecimentoOperacao` e ignorada nos demais; sequencial de 1 a 99. Os `descEvento` não levam acento ("Confirmacao da Operacao", "Ciencia da Operacao", "Desconhecimento da Operacao", "Operacao nao Realizada").
- **Schemas:** `distDFeInt_v1.01.xsd` e `envConfRecebto_v1.00.xsd` (com os includes) precisam estar em `Arquivos.DiretorioSchemas`; o pacote NuGet não leva os XSD, quem consome deve distribuí-los.
- **Validado em homologação (2026-12-06):** consulta por último NSU com SOAP 1.2 e envelope wrapped (retorno 137), na URL `hom1.nfe.fazenda.gov.br` (as `hom.nfe…` foram desligadas em 23/05/2022). **Hipótese a validar:** envio da manifestação ao AN e a adaptação alfanumérica do schema de manifestação.

### SAT (`CFeService`)

`AtivarSAT`, `AssociarAssinatura`, `EnviarDadosVenda`, `CancelarUltimaVenda`, `ConsultarSAT`, `ConsultarStatusOperacional`, `ConsultarNumeroSessao`, `ConsultarUltimaSessaoFiscal`, `TesteFimAFim`, `ExtrairLogs`, `ComunicarCertificadoIcpBrasil`, `ConfigurarInterfaceDeRede`, `AtualizarSoftwareSAT`, `BloquearSAT`, `DesbloquearSAT`, `TrocarCodigoDeAtivacao`, `Ativar`, `Desativar` — retornos em `Vip.DFe.SAT.Response`.

### DANFE

```text
DanfeViewModelCreator.CriarDeArquivoXml(string caminho | Stream) / CriarDeStringXml(string) / CreateFromXml(NFeProc)
  → new DanfeService(viewModel) → Gerar() → Salvar(path/stream)/ObterPdfBytes(stream)

DanfeEventoViewModel.CriarDeArquivoXml/CriarDoConteudoXml
  → new DanfeEventoService(viewModel) → Gerar() → Salvar(...)
```

`DanfeViewModelCreator` (`Vip.DFe.Danfe.Modelo`, classe estática):

| Método | Entrada | Observação |
|---|---|---|
| `CriarDeArquivoXml(string caminho)` | caminho de arquivo XML | Raiz `nfeProc` ou `NFe` |
| `CriarDeArquivoXml(Stream stream)` | stream com o XML | Sobrecarga existente **somente no creator** (`DanfeViewModel.CriarDeArquivoXml` só aceita `string path`) |
| `CriarDeStringXml(string str)` | conteúdo XML | Equivale a `DanfeViewModel.CriarDoConteudoXml(xml)`; raiz diferente de `nfeProc`/`NFe` gera `System.Exception` com a mensagem "Documento raiz '...' não suportado para geração da DANFE." (coberto em `DanfeViewModelCreatorTests`) |
| `CreateFromXml(NFeProc procNfe)` | objeto já carregado | Usa `ProtNFe.InfProt`; a sobrecarga que recebe `NFe` é `internal` |

- **`DanfeViewModel.ModoEspelho`**: `true` quando o XML não traz protocolo (`NFe` sem `protNFe`). Nesse modo `ProtocoloAutorizacao`, `CodigoStatusReposta` e `DescricaoStatusReposta` ficam nulos e o `DanfeService` imprime "DANFE SEM VALOR FISCAL" / "SEM AUTORIZAÇÃO DE USO" (pré-visualização).
- **Leiaute (NT 2026.010)**: o `DanfeService` gera por padrão o leiaute da NT 2026.010 (IBS/CBS/IS, CRT no emitente, tabela de itens com bases/alíquotas/valores por tributo), em retrato ou paisagem (`DanfeViewModel.Orientacao`, paisagem só com `tpImp=2`; no paisagem o canhoto fica na borda direita). **`DanfeViewModel.UsarLeiauteAnterior = true`** (definir antes de `new DanfeService(...)`) gera o leiaute antigo, sem os tributos da RTC — saída temporária de transição, pode ser removida em versão futura. No leiaute novo, os quadros de local de retirada/entrega só aparecem quando há dados e o de cálculo do ISSQN só quando há valor de ISSQN (`vServ`/`vBC`/`vISS` > 0) — o domínio sempre instancia esses grupos; no anterior, as regras antigas foram mantidas. Limitação e hipótese a validar sobre `gRed` e campos por item: ver `docs/notas-tecnicas.md` (NT 2026.010).
- **Somente modelo 55**: `ide.Modelo != NFeModelo.NFe` lança `NotSupportedException` ("Somente o mod==55 está implementado."); `tpEmis` fora de Normal/SVC-AN/SVC-RS também lança `NotSupportedException`. Para NFC-e use o `DanfeBobinaService`.

### DANFE em bobina (`DanfeBobinaService`)

DANFE NFC-e (modelo 65, Manual de Padrões do DANFE NFC-e v6.0) e DANFE Simplificado Tipo 2 (NF-e modelo 55 com `tpImp=6`, NT 2026.003) num PDF de página única, com 80 ou 58 mm de largura e a altura do conteúdo. A impressão ESC/POS não faz parte da lib.

```text
DanfeBobinaService.CriarDeArquivoXml(string caminho | Stream) / CriarDeStringXml(string)   // raiz nfeProc ou NFe
new DanfeBobinaService(NFeProc) / new DanfeBobinaService(NFe) / new DanfeBobinaService(NFe, NFeInfProt)
  → opções → [AdicionarLogoImagem/AdicionarLogoPdf] → Gerar() (opcional) → Salvar(path/stream) / ObterPdfBytes()
```

| Opção | Padrão | Observação |
|---|---|---|
| `Largura` (`LarguraBobina.Mm80` / `Mm58`) | `Mm80` | Em 58 mm os itens saem em duas linhas e o QR Code fica sempre centralizado |
| `PosicaoQrCode` (`Lateral` / `Centralizado`) | `Lateral` | Lateral = QR Code à esquerda do consumidor e da identificação |
| `ViaEstabelecimento` | `false` | Imprime "Via do Estabelecimento" ao lado da data de emissão (2ª via da contingência off-line); na contingência a 1ª via recebe "Via Consumidor" |
| `ExibirDetalheItens` | `true` | `false` gera o DANFE NFC-e resumido (só quando a UF permite e o consumidor pede); no Simplificado Tipo 2 lança `VipException` em `Gerar()` |
| `ExibirMensagemProtocolo` | `true` | Imprime o `xMsg` do protocolo (autorização com alerta, cStat 120) na divisão VIII. O Manual do DANFE NFC-e admite "a critério da UF" e a NT 2026.003 não prevê para o Tipo 2: desligue se a UF não aceitar |
| `MargemLateral` | 4 mm (80) / 5 mm (58) | Mínimo 2 mm; áreas úteis padrão de 72 mm e 48 mm |

- `AlturaPagina` (mm) fica disponível depois de `Gerar()`; `Salvar`/`ObterPdfBytes` chamam `Gerar()` se ainda não foi chamado; um segundo `Gerar()` lança `InvalidOperationException`.
- O construtor lança `VipException` para NF-e modelo 55 com `tpImp` ≠ 6 ("use o DanfeService") e para documento sem `infNFeSupl/qrCode` (gere antes com `NFe.GerarQrCode`).
- Protocolo: com `nfeProc`, imprime `nProt` e `dhRecbto`; na contingência off-line (`tpEmis=9`) o protocolo é suprimido mesmo que exista e são impressos os textos de contingência. Sem protocolo e fora da contingência, imprime "DOCUMENTO SEM AUTORIZAÇÃO DE USO - SEM VALOR FISCAL" (pré-visualização; texto da lib, não previsto no manual nem na NT, para que o DANFE de nota não autorizada não pareça válido). `xMsg` do protocolo (se `ExibirMensagemProtocolo`) e `infAdFisco` saem na divisão VIII; `vTotTrib` e `infCpl` na IX.
- Datas impressas no horário do offset do XML (`dhEmi`/`dhRecbto`), não no fuso da máquina.
- QR Code: QRCoder (nível M, UTF-8), desenhado como retângulos vetoriais, 28 mm com 2 mm de zona de silêncio por lado. Fonte Helvetica.
- Como o `DanfeService`, depende do `Vip.Pdf`/`System.Drawing.Common`: gerar o PDF só funciona no Windows.

## Contratos de resposta

Padrão nas respostas SEFAZ: objeto `XxxResposta` com propriedades `XmlEnvio`, `XmlRetorno`, `EnvelopeSoap`, `RetornoWS` e `Resultado` (com `CStat`/`Motivo` e dados específicos). Verifique `CStat` para decidir o desfecho. Códigos tratados diretamente no código:

| `CStat` | Onde | Significado |
|---|---|---|
| `104` | `Resultado.CStat` de autorização/`ConsultaAutorizacao` | Lote processado; cada nota traz protocolo próprio em `ProtNFe.InfProt` (`CStat` da nota: 100 autorizada, 110, 150, 301, 302, 303 = `NFeProcessada`) |
| `100` / `150` | `Consultar(chave).Resultado.CStat` | Autorizada / autorizada fora do prazo — gera `procNFe` |
| `128` | `Resultado.CStat` de `Cancelar`/`CancelarSubstituicao`/`CartaCorrecao` | **Lote de eventos processado** (`NFeRecepcaoEventoResult`); gatilho para montar `NFeProcEvento` |
| `135` | `Resultado.RetEvento[i].InfEvento.CStat` | **Evento registrado e vinculado** à NFe (outros processados: 136, 101, 151, 155 — `DFeConstantes.EventoProcessado`) |

Ou seja: `128` descreve o lote (mensagem `retEnvEvento`), enquanto `135` descreve o resultado de cada evento individual (`retEvento`); um lote pode ter `128` e o evento ser rejeitado, então confira ambos.

> Exemplos de uso mínimos: `README.md` (raiz) — configuração, autorização, eventos, SAT e DANFE.

## Observações de contrato público

- `CartaoCorrecao` foi renomeado para `CartaCorrecao` (quebra de compatibilidade).
- `NFeIde.DPrevEntrega` passou de `DateTimeOffset?` para `DateTime?` (B10a é `TData`, AAAA-MM-DD). Corrige a falha ao carregar XML com `<dPrevEntrega>` (versões 1.1.46+); quem atribuía `DateTimeOffset` precisa usar `.Date`/`DateTime`.
- **Preserve a assinatura dos métodos públicos e namespaces** — são o contrato consumido pelos clientes (ver `AGENTS.md`).
- `NFeService` e `CFeService` são `sealed` e herdam `VipComponent`.
- Mensagens de erro/validação em PT-BR.
