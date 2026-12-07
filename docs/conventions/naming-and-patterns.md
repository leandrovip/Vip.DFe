# Convenções de Nomenclatura e Padrões

> Fonte de verdade: código em `src/Vip.DFe`. Itens incertos marcados como **Hipótese a validar**.

## Estrutura e namespaces

- **Uma pasta por camada** (`Domain`, `Services`, `Core`, `Infra`, sem numeração desde 2026-12). O nome da camada não entra no namespace; as subpastas, sim: `Vip.DFe.NFe`, `Vip.DFe.SAT`, `Vip.DFe.Danfe`, `Vip.DFe.Serializer`, `Vip.DFe.Cryptography`, etc.
- **Sub-pastas seguem o leiaute fiscal**: `NotaFiscal/Identificacao`, `Emitente`, `Destinatario`, `Detalhe`, `Total`, `Transporte`, `Pagamento` — refletindo os grupos do XML.

## Entidades de domínio

- POCOs `sealed` por padrão, herdam `GenericClone<T>` e implementam `INotifyPropertyChanged` (via `PropertyChanged.Fody`, não manual).
- Raízes XML: `[DFeRoot("nome", Namespace = ...)]`; grupos: `[DFeElement]` com `Id` (código do manual), `TipoCampo`, `Min`/`Max`, `Ocorrencia` (`Obrigatoria`/`NaoObrigatoria`/`MaiorQueZero`), `Ordem`.
- Documentos processados/assináveis: `DFeDocument<T>` / `DFeSignDocument<T>` (propriedade `Signature`).

## Serviços

- Orquestradores: `XxxService`.
  - `NFeService` e `CFeService`: `sealed`, herdam `VipComponent` (com `Configuracoes`/`Documentos`/eventos `On*`/`StatusChanged`).
  - `DanfeService` e `DanfeEventoService`: `public class ... : IDisposable` (não são `sealed` e não herdam `VipComponent`; ver `DanfeService.cs:18` e `DanfeEventoService.cs:16`).
- Serviços SEFAZ: `ServXxx` (`NFeServAutorizacao`, `NFeServRetAutorizacao`, `NFeServConsultaProtocolo`, `NFeServStatusServico`, `NFeServInutilizacao`, `NFeServRecepcaoEvento`) + interfaces `INFeXxx`.
- SAT: `SatManager`, `SatLibrary`, `SatCdecl`/`SatStdCall` + `ISatLibrary`.

## Padrão de contrato SEFAZ (Request/Response/Resposta)

Cada operação segue:

```text
XxxRequest / XxxResponse   → contrato da mensagem SOAP
XxxResposta                → resultado de alto nível (XmlEnvio, XmlRetorno, EnvelopeSoap, RetornoWS, Resultado)
XxxServXxx                 → serviço que executa a operação
```

- Bases: `RequestBase`/`ResponseBase`/`NFeResultBase`/`NFeServBase` (`Services/NFe/ServBase`).
- Respostas SAT: `Vip.DFe.SAT.Response` (`SatResponse` + especializações por operação).

## Configuração

- `XxxConfig` por domínio (`NFeConfig`, `SatConfig`), com sub-objetos `Webservices`, `Arquivos`, `Certificado` (NFe) e `SatArquivos` (SAT).
- Construtores `internal XxxConfig(parent)`; propriedades públicas; `TypeConverter` para uso em designer (`VipExpandableObjectConverter`).

## Elementos opcionais na serialização

- Elementos opcionais usam o padrão `ShouldSerializeXxx()` (método `bool` na própria classe, normalmente `private`, às vezes `public`), consumido pelo serializador para decidir se a tag é emitida. Exemplos em `NFeIde.cs`: `ShouldSerializeCMunFGIBS()`, `ShouldSerializeTpNFDebito()`, `ShouldSerializeGCompraGov()`; em `infNFe.cs`: `ShouldSerializeAvulsa()`.
- **Regra**: não emitir tags opcionais vazias. Se o grupo/campo não tem conteúdo (ou a condição de negócio não se aplica), `ShouldSerializeXxx()` deve retornar `false`.
- Commit de referência: `fix(nfe): Corrige serialização XML de elementos opcionais na NFe`.

## Caracteres no XML gerado (TString)

- Todo texto gravado no XML (elemento e atributo) passa por `ConteudoXmlHelper.Limpar` (`Core/Helpers/ConteudoXmlHelper.cs`), chamado em `PrimitiveSerializer.ProcessContent` **independente de `RemoverAcentos`** (issue #29). O tipo `TString` dos schemas só aceita U+0020 a U+00FF.
- Troca: travessões, hífens Unicode, sinal de menos (U+2212) e marcador (U+2022) → `-`; aspas duplas curvas → `"`; aspas simples curvas → `'`; reticências (U+2026) → `...`; caracteres de controle (tab, CR, LF) → espaço. O que sobrar acima de U+00FF (emoji, €, ™, ideogramas) é removido.
- **Texto válido não muda**: sem caractere fora da faixa, a mesma instância é devolvida (sem alocação), sem aparar nem juntar espaços — um XML autorizado, carregado e gerado de novo continua idêntico e mantém a assinatura. Bordas com espaço continuam a cargo de `RemoverEspacos`/`TrimVip`. A leitura (desserialização) não é alterada.
- Em homologação, o `xProd` do item 1 e o `xNome` do destinatário são mascarados pela lib; para testar caracteres nesses campos, use o item 2 ou mais.

## Quebra de linha nos campos de texto livre

- O XML não aceita quebra de linha (o `TString` proíbe caracteres de controle). A convenção é **`;`**: em `infCpl`, `infAdFisco`, `infAdProd` e `xCorrecao` (CC-e), cada quebra (CRLF do Windows, CR ou LF) vira **um único** `;` (`StringExtensions.RemoveBreakline`). Duas quebras seguidas viram `;;` (linha em branco).
- O DANFE converte `;` em quebra de linha: A4 (informações complementares e informações adicionais do produto) e bobina (informações complementares e do fisco, `BobinaViewModel.QuebrarLinhas`).
- Nos demais campos (`xProd`, `xNome`, endereço etc.), a quebra de linha vira espaço (`ConteudoXmlHelper`).
- **Para quem consome a lib (ex.: VipERP):** pode enviar o texto com quebras de linha normais ou com `;`. Não use `;` como pontuação comum nesses campos (ex.: "Pedido 123; entrega amanhã"): o DANFE quebra a linha ali; para separar na mesma linha, use `,` ou ` - `. A troca não aumenta o tamanho do texto (limites do XSD: `infCpl` 5000, `infAdFisco` 2000, `infAdProd` 500).

## Núcleo

- `DFeSerializer`/`DFeSerializer<T>` (opções em `SerializerOptions`; `SaveOptions` flags).
- `SigningManager` estático para assinatura XMLDSig; `ChaveDFe.Gerar`/`DigitoVerificador` para chave de 44 dígitos.
- `Guard.Against<TException>(condicao, mensagem)` com mensagens PT-BR; exceções de domínio: `VipException`.

## Exceções e validação

- `Guard.Against<ArgumentException/ArgumentNullException/VipException>` nas entradas públicas.
- Mensagens de erro PT-BR, em maiúsculas no estilo `"ERRO: ..."`.
- Validação estrutural via XSD + atributos de serialização (Min/Max/Ocorrencia).

## Inconsistências observadas

- **`Domain/Enum` vs `Shared/Enum`**: enums do núcleo ficam em `Vip.DFe.Enum` (`Ocorrencia`, `SaveOptions`, `SignDigest`, `TipoCertificado`), enums fiscais compartilhados em `Vip.DFe.Shared.Enum` — atenção a namespaces duplicados na base (ex.: `Vip.DFe.Enum` e `Vip.DFe.SAT.Enum` coexistem).
- **Uso de `Vip.Fiscal` na Demo vs modelos próprios na lib** (duplicidade de modelos de imposto).
- **`propertyChanged` via Fody** mas comentários/`[DesignerSerializationVisibility]` manuais em propriedades — sem padrão único documentado.
- **`XxxResposta.Resultado` vs `XxxResponse`**: nomes próximos para conceitos diferentes (resultado de alto nível vs mensagem) — `Hipótese a validar` se a distinção está clara para consumidores.
- **Arquivos de teste com sufixo `Tests` e pastas espelhando namespace** (`Core/`, `NFe/`, `Danfe/`) — padrão ok, mas cobertura mínima.
- **Tabs como indentação** no csproj; código usa espaços. Não existe `.editorconfig` no repositório (fato) e não há StyleCop configurado.
