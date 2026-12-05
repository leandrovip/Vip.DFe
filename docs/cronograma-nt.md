# Cronograma das Notas Técnicas NF-e/NFC-e

> Datas de homologação e produção das NTs que afetam o **Vip.DFe**. Complementa [`notas-tecnicas.md`](notas-tecnicas.md), que registra o **status de implementação** de cada NT.
> Atualize junto com a captura de NTs (skill [`nt-referencias`](../.claude/skills/nt-referencias/SKILL.md)). Datas **a confirmar** ainda não foram conferidas no PDF oficial em `referencias/nt/`.

## Próximos marcos

| Data | Ambiente | NT | Marco | Obrigatório? | Status na lib | Fonte |
|---|---|---|---|---|---|---|
| **07/12/2026** | Homologação | 2025.002-RTC (v1.60) | Schema com os campos da v1.60: grupo BC `gPagAntecipado` movido para o item (VD), `gIdentificacaoAdicional`, `gContranotaPR`, `identProd`, `gRedBC`, `cCIBObra`, `nDPI`, `indTransicao408`, `xDecPag`, `indRefPerda`, `tpNFDebito = 09` etc. | A confirmar | Pendente (pacote de schema ainda não publicado em 2026-12-04) | NT 2025.002 v1.60, cronograma ("até 07/12/2026"); produção **a confirmar** |
| **14/12/2026** | Produção | 2026.005 (v1.01) | Leiaute IBS/CBS no Simples Nacional (`tpRegimeIBSCBS`, `cAtivSN`, `gTribSN`) | Não (campos opcionais) | Implementado (leiaute; PR #6, testes em homologação pendentes) | NT v1.01: produção 14/12/2026 (antes 16/11/2026; Aviso SVRS 3022 de 12/11/2026) |
| **14/12/2026** | Produção | 2026.008 (v1.02) | Campos `vUnComLiq`, `vProdLiq`, `vProdLiqTot`, grupo `ICMSPrevistoPagtoAntecip` | Não (opcionais) | Implementado (leiaute; idem) | NT v1.02: produção 14/12/2026, exceto as regras NB01-30, VB01-10 e VB01-20 |
| **14/12/2026** | Produção | 2026.006 (v1.02) | Evento 110300 (split payment; grupo `gPgtoVinc`) | Não (facultativo) | Pendente (fora de escopo; tag já no XSD do PL_010h) | NT v1.02, cronograma |
| **14/12/2026** | Produção | 2026.002 (v1.11) | RV BA02-35, VC02-40, I08-180: NF-e de saída não pode referenciar NFC-e (mod. 65), CF-e (mod. 59) ou NF-e com `tpImp=6`, salvo NF-e complementar | Sim | Validação da SEFAZ (sem impacto no leiaute) | NT 2026.002 v1.11, histórico |
| **01/12/2026** | Produção | 2026.010 (v1.00) | DANFE com tributos da RTC (quadro IBS/CBS/IS, CRT no emitente, IBS/CBS/IS por item) | Leiaute de impressão | Em implementação (`feat/danfe-rtc`; QR Code mod. 55 aguarda NT) | NT 2026.010, cronograma |
| 01/02/2027 | Homologação | 2026.008 (v1.01) | Regra NB01-30: `ICMSPrevistoPagtoAntecip` obrigatório se `tpNFDebito = 06` ou `tpOperGov = 4` | Condicional | Em implementação (grupo) | NT 2026.008 v1.01, observação 1 |
| 01/03/2027 | Produção | 2026.008 (v1.01) | Regra NB01-30 (idem) | Condicional | Em implementação (grupo) | NT 2026.008 v1.01, observação 2 |
| **01/03/2027** | Produção | 2026.005 | Simples Nacional passa a emitir NF-e com IBS/CBS (venda de mercadorias) | Sim (optantes do SN) | — | Ato Conjunto RFB/CGIBS nº 7/2026 (DOU 13/11/2026; antes 01/01/2027) |
| 22/02/2027 (hom.) / 22/03/2027 (prod.) | Homologação / Produção | 2025.002-RTC (v1.60) | Regras novas dos campos da v1.60 (C24–C27, E22/E23, I07, UB16a–c, UB56a, UB118a, UB122a, VC01-60, VC02-60/70, VC04, VD01/VD03, 5E17-90) | Sim | Pendente | NT 2025.002 v1.60, cronograma |
| 29/03/2027 (hom.) / 26/04/2027 (prod.) | Homologação / Produção | 2025.002-RTC (v1.60) | Segundo bloco de regras criadas/alteradas (BC01-10, I17c-10, UB12-05, UB116-40, UB122-20/30/40, VC02-02/03/72, VC04-20/50/60 etc.) | Sim | Pendente | NT 2025.002 v1.60, cronograma |

## Marcos já vigentes

| Data | Ambiente | NT | Marco | Status na lib |
|---|---|---|---|---|
| 01/09/2025 | Produção | 2025.001 (v1.01) | QR Code v3 da NFC-e disponível (opcional para PJ; orientado para produtor rural PF, exceto PR) | Implementado como opção (`NFeConfig.NFCeVersaoQrCode`, padrão v2) |
| 13/10/2025 | Produção | 2025.001 (v1.02) | Rej. 452: resposta assíncrona proibida para lote com uma única NF-e (GAP03a-3) | Implementado (`NFeConfig.EnviarModoSincrono = true` por padrão) |
| até 15/06/2026 | Homologação | 2026.004 (v1.01) + NT Conjunta DF-e 2025.001 | CNPJ alfanumérico (schemas de CNPJ/chave/Id, DV da chave com ASCII−48, código de barras CODE-128 C/A) | Implementado (NT 2026.004 v1.01, cronograma; a NTCJ 2025.001 v1.00 previa 06/04/2026) |
| **01/07/2026** | Produção | 2026.004 (v1.01) + NT Conjunta DF-e 2025.001 | CNPJ alfanumérico (idem) | Implementado (NT 2026.004 v1.01, cronograma; a NTCJ 2025.001 v1.00 previa 06/07/2026) |
| **16/11/2026** | Produção | 2025.002-RTC (v1.53) | Referência em devolução: `NFref` no cabeçalho **ou** `DFeReferenciado` no item (VC02-14/VC02-20; homologação até 09/11/2026) — não adiada pelo Aviso SVRS 3022 | Suportado (modelo aceita as duas formas; validação com o consumidor) |
| **16/11/2026** | Produção | 2026.007 (v1.00/v1.10) | Emissão por contribuinte sem IE (facultativa) e validações LCC-RFB/CCC; em homologação, CNPJ alfanumérico não rejeita 181/182–186 | Pendente (`emit/IE` opcional só no XSD do PL_010h; domínio exige IE) — não foi adiada pelo Aviso SVRS 3022 |
| 01/07/2026 (hom.) / **03/08/2026** (prod.) | Homologação / Produção | 2026.003 (v1.00) | QR Code v3 obrigatório na NF-e com tpImp=6 (infNFeSupl) | Implementado |

## Pacotes de schema publicados

| Pacote | NTs | Publicado em | No repositório (`schemas/`) |
|---|---|---|---|
| PL_010h v1.03 | 2026.005 v1.00, 2026.006 v1.00, 2026.008 v1.01 | 13/11/2026 | Em implementação: `leiauteNFe` e `DFeTiposBasicos` (inclui o acumulado de 010f/010g) |
| PL_010g v1.03 | 2026.006 v1.00, 2026.008 v1.00 | 26/10/2026 | Não |
| PL_010f v1.04 | 2025.002 v1.50, 2026.007 v1.00 | 31/08/2026 | Não |
| PL_010e v1.02 | 2025.002 v1.40, 2026.002 v1.0, 2026.003 v1.0 | 10/07/2026 | Não |
| PL_010d v1.03 | 2026.004 v1.01 (CNPJ alfanumérico) | 10/07/2026 | Parcial: `leiauteInutNFe` e `leiauteConsSitNFe` copiados; padrões de CNPJ/chave/Id de eventos aplicados em `tiposBasico_v1.03` e nos leiautes de CC-e/cancelamento/substituição |

> Fonte dos pacotes: página "Esquemas XML" do Portal Nacional da NF-e, consultada em 2026-11-26 e em 2026-12-04 (sem pacote novo; a NT 2025.002 v1.60 ainda não tem schema). Antes da NT 2026.005, `leiauteNFe`/`DFeTiposBasicos`/`tiposBasico_v4.00` de `schemas/` eram idênticos (ignorando fim de linha) ao **PL_010e v1.02** — conferido em 2026-11-26.
