# Guia de uso: Distribuição DF-e e Manifestação do Destinatário

Este guia orienta quem integra a `Vip.DFe` (VipERP ou outro sistema) para **baixar as NF-e emitidas contra um CNPJ/CPF** e **manifestar o destinatário**. O foco é evitar o **consumo indevido (cStat 656)**, que bloqueia o CNPJ no Ambiente Nacional por pelo menos 1 hora.

Fontes oficiais: NT 2014.002 v1.40 (Distribuição DF-e) e NT 2020.001 v1.60 (Manifestação do Destinatário), no submódulo `referencias/`. A referência da API está em [`modules/api.md`](modules/api.md#distribuição-df-e-e-manifestação-do-destinatário). A tela "Distribuição DF-e / Manifestação" do projeto Demo (`src/Vip.DFe.Demo/frmDistribuicaoDFe.cs` e `Services/DistribuicaoDemoService.cs`) serve de exemplo funcional.

## 1. Pré-requisitos

| Item | O que fazer |
|---|---|
| Certificado | Use o certificado do **interessado** (destinatário). O CNPJ-base do certificado precisa ser o mesmo CNPJ consultado; senão o retorno é a rejeição **593**. Um certificado da matriz consulta qualquer filial, mas **cada CNPJ de 14 dígitos tem a sua própria sequência de NSU**. Para CPF, o CPF do certificado precisa ser o consultado (**472**). |
| Schemas (XSD) | O pacote NuGet **não leva os XSD**. Distribua a pasta `schemas/` do repositório e aponte `Configuracoes.Arquivos.DiretorioSchemas` para ela. Sem os 14 arquivos novos (`distDFeInt_v1.01.xsd`, `tiposDistDFe_v1.01.xsd`, `envConfRecebto_v1.00.xsd`, `leiauteConfRecebto_v1.00.xsd`, `e2102*_v1.00.xsd` etc.), a lib responde `Schema não encontrado: <caminho>`. |
| Ambiente | `Configuracoes.Ambiente` decide se a consulta vai para homologação ou produção. A UF configurada não importa: os dois serviços sempre vão para o **Ambiente Nacional**, inclusive em contingência. |
| Gravação | Com `Configuracoes.Arquivos.Salvar = true`, a lib grava `procNFe` e `procEventoNFe` em `{Diretorio}\{CNPJ}\NFe\Recebidos\yyyyMM`. O XML continua disponível em memória em `NFeDocumentoDistribuido.Xml` para o sistema guardar onde quiser. |

## 2. Conceitos

- **NSU (Número Sequencial Único):** é a posição de cada documento na fila do interessado no Ambiente Nacional. Cada consulta devolve no máximo **50 documentos**, em ordem crescente de NSU.
- **`UltNSU`:** é o último NSU entregue nesta consulta. É o valor a mandar na próxima consulta.
- **`MaxNSU`:** é o maior NSU existente para o interessado. Quando `UltNSU == MaxNSU`, não há mais documentos no momento.
- **O que chega para o destinatário:**

| Tipo (`NFeDocumentoDistribuido.Tipo`) | Conteúdo | Quando chega |
|---|---|---|
| `ResumoNFe` (`resNFe`) | Resumo: chave, emitente, valor, situação | Logo após a autorização, antes de qualquer manifestação |
| `NFe` (`procNFe`) | XML completo, com protocolo | Depois de **Ciência**, **Confirmação** ou **Operação não realizada**. Gera um NSU novo. O Desconhecimento não libera o XML. |
| `ResumoEvento` (`resEvento`) | Resumo de um evento, como o cancelamento pelo emitente | Quando o evento é registrado. O cancelamento chega mesmo sem manifestação. |
| `Evento` (`procEventoNFe`) | Evento completo | Conforme a NT 2014.002 |

- **Disponibilidade:** os documentos ficam disponíveis por **90 dias** a partir da recepção no Ambiente Nacional. Depois disso, o retorno é **632**.

## 3. Regras do Ambiente Nacional que geram consumo indevido (656)

| Situação | Consequência |
|---|---|
| Consultar de novo em **menos de 1 hora** depois de um **137** (nenhum documento) ou de `UltNSU == MaxNSU` | **656** e bloqueio de 1 hora. **Cada nova tentativa durante o bloqueio reinicia a contagem.** |
| Mandar um `ultNSU` **diferente** do último devolvido: menor, maior, de volta ao 0 ou fora de ordem | **656** |
| Duas aplicações consultando o **mesmo CNPJ** com sequências próprias (ex.: o ERP e o sistema do contador) | Uma atrapalha a outra e as duas recebem **656** |
| Mais de **20 consultas por hora** em `consNSU` (`DistribuicaoDFePorNsu`) ou `consChNFe` (`DistribuicaoDFePorChave`) | **656** |

A lib **não bloqueia nem repete** chamadas por conta própria: ela só informa. Controlar a frequência é responsabilidade do sistema que consome a lib, usando as propriedades da resposta:

| Propriedade | Significado |
|---|---|
| `PossuiMaisDocumentos` | cStat 138 e `UltNSU < MaxNSU`: consulte **de novo agora**, com o `UltNSU` devolvido |
| `DeveAguardar` | 137, 656 ou 138 com `UltNSU == MaxNSU`: **pare** e só consulte de novo depois de `ProximaConsultaPermitida` |
| `ProximaConsultaPermitida` | `DhResp` + 1 hora quando `DeveAguardar`. É calculada com o relógio da SEFAZ; acrescente uma margem de alguns minutos. |

## 4. Boas práticas de integração (VipERP e outros)

### 4.1 Um único responsável pela sequência de cada CNPJ
- Faça a consulta em **um único ponto**, como um job no servidor ou um serviço agendado. Nunca a partir de cada estação ou de cada usuário do ERP.
- Garanta que **não haja duas consultas simultâneas** do mesmo CNPJ e ambiente. Use um lock no banco (ex.: `SELECT ... FOR UPDATE` ou um lock com nome) ou um mutex de sistema.
- Se outro sistema do cliente também consulta o mesmo CNPJ (escritório contábil, outro ERP), combine quem fica responsável. As sequências concorrentes geram 656.

### 4.2 Persistência do NSU (responsabilidade de quem consome a lib)
- Guarde, por **CNPJ (14 dígitos) + ambiente**: `UltNSU`, `MaxNSU`, `ProximaConsultaPermitida`, data da última consulta, último cStat e motivo.
- **Grave os documentos e o novo `UltNSU` na mesma transação.** Avance o NSU só depois que os documentos estiverem guardados, para não pular documentos se o processo cair.
- **Nunca volte o NSU** e nunca recomece do 0 depois da primeira consulta. O 0 só vale na primeira vez. Ele devolve o que o Ambiente Nacional recebeu nos últimos 3 meses.
- Use **sempre o `UltNSU` devolvido**, inclusive em 137.
- Documentos devem ser **idempotentes**. Use chave única por (CNPJ, NSU) e trate o `procNFe` como substituto do `resNFe` da mesma chave.

### 4.3 Laço de consulta recomendado
1. Antes de consultar, compare `agora` com a `ProximaConsultaPermitida` gravada. Se ainda estiver na janela, **não consulte**.
2. Chame `DistribuicaoDFePorUltimoNsu(cnpj, ultNsuGravado)`.
3. Guarde os documentos e o `Resultado.UltNSU` (item 4.2).
4. Se `PossuiMaisDocumentos`, volte ao passo 2 **imediatamente**. Coloque um limite de segurança no número de voltas.
5. Se `DeveAguardar`, grave `ProximaConsultaPermitida` (com margem) e encerre até o próximo agendamento.
6. Com o sistema em dia, a frequência adequada é **uma consulta por hora**, no máximo. Consultar mais vezes não traz documentos mais cedo e só arrisca o 656.
7. Não deixe o CNPJ sem consultar por muito tempo:
   - Depois de **60 dias** sem usar o serviço, o Ambiente Nacional deixa de gerar NSU para o interessado, e o primeiro acesso seguinte volta 137 sem retroativos.
   - Documentos com mais de **90 dias** já não estão disponíveis.

### 4.4 Tratamento por cStat

| cStat | Ação |
|---|---|
| 138 | Guarde os documentos e o `UltNSU`; siga o laço (item 4.3) |
| 137 | Guarde o `UltNSU` e aguarde 1 hora |
| 656 | **Não tente de novo antes de 1 hora**: cada tentativa reinicia o bloqueio. Registre e alerte. Na consulta por último NSU, o retorno traz o `ultNSU` correto: use-o. |
| 108, 109, 999, timeout, falha de rede | Erro temporário: repita com intervalo crescente (ex.: 5, 15, 30 min), **sem avançar o NSU** |
| 214, 215, 252, 280–286, 402, 404, 472, 489, 490, 593 | Erro de configuração: certificado, CNPJ, ambiente ou schema. **Não repita**; corrija e só então volte a consultar |
| 632, 640, 641, 653, 654 | Documento indisponível, fora do prazo ou sem permissão. Registre e siga em frente |

- Um documento com `Erro` preenchido (ex.: falha ao descompactar) **não derruba o lote**. Registre o `Nsu` para investigar e continue. Se precisar, busque só ele depois com `DistribuicaoDFePorNsu`, que conta no limite de 20 por hora.

### 4.5 Consultas pontuais
- `DistribuicaoDFePorNsu` e `DistribuicaoDFePorChave` servem para casos isolados, com limite de 20 por hora. **Não use em laço** para baixar tudo.
- Para obter o XML completo depois da Ciência, o caminho normal é a **próxima consulta por último NSU**, que traz o `procNFe` num NSU novo. Use a consulta por chave só quando houver urgência. Ela devolve só a NF-e, sem eventos.

## 5. Manifestação do destinatário

| Tipo (`NFeTipoManifestacao`) | Evento | Prazo, contado da autorização da NF-e | Observações |
|---|---|---|---|
| `CienciaOperacao` | 210210 | 10 dias | Libera o XML completo. Não é conclusiva. É rejeitada (655) depois de uma conclusiva. |
| `ConfirmacaoOperacao` | 210200 | 90 dias | Conclusiva. Depois dela, o emitente **não pode mais cancelar** a NF-e. |
| `DesconhecimentoOperacao` | 210220 | 90 dias | Conclusiva. Justificativa opcional, de 15 a 255 caracteres. Não libera o XML. |
| `OperacaoNaoRealizada` | 210240 | 90 dias | Conclusiva. **Justificativa obrigatória**, de 15 a 255 caracteres (rejeição 595 sem ela). |

- **Fluxo típico:**
  1. Chega um `ResumoNFe`.
  2. Envie `CienciaOperacao`. Muitos sistemas fazem isso automaticamente, para liberar o XML.
  3. Na próxima consulta, chega o `procNFe`.
  4. Na conferência da mercadoria, o usuário decide entre `ConfirmacaoOperacao`, `DesconhecimentoOperacao` e `OperacaoNaoRealizada`.
- Cada evento conclusivo pode ser enviado **no máximo 2 vezes**, e vale o último registrado. Use `sequencialEvento` = 1 e, num reenvio, 2 (rejeição 594 se exceder).
- **Resultado:**
  - `resposta.Resultado.CStat` = 128 indica que o lote foi processado.
  - O resultado do evento está em `resposta.Resultado.RetEvento[0].InfEvento.CStat`: **135/136** = registrado; **573** = duplicidade, já registrado antes, então trate como sucesso.
  - Prazo vencido = **596**.
- O evento autorizado fica em `resposta.ProcEvento`. Com `Arquivos.Salvar`, é gravado na pasta `Autorizado`, como os demais eventos.
- Alguns setores são **obrigados** a manifestar (combustíveis, cigarros, bebidas etc.; NT 2020.001, seção 5). Essa regra de negócio fica com o sistema que consome a lib.

## 6. Exemplo (job de sincronização)

```csharp
using Vip.DFe.NFe;
using Vip.DFe.NFe.Enum;

// estado = registro persistido por CNPJ + ambiente (UltNsu, ProximaConsulta...)
if (estado.ProximaConsulta.HasValue && DateTimeOffset.Now < estado.ProximaConsulta.Value)
    return; // ainda na janela de 1 hora: não consultar

using (var nfe = new NFeService())
{
    nfe.Configuracoes.CNPJ = cnpj;
    nfe.Configuracoes.Ambiente = ambiente;
    nfe.Configuracoes.Certificado.Certificado = numeroSerie;   // ou caminho/bytes, conforme o cadastro
    nfe.Configuracoes.Certificado.Senha = senha;
    nfe.Configuracoes.Arquivos.DiretorioSchemas = pastaSchemas;
    nfe.Configuracoes.Arquivos.Salvar = false;                 // o ERP guarda os XML no banco
    nfe.Configuracoes.Webservices.UF = uf;
    nfe.Configuracoes.Webservices.Configurar();

    for (var volta = 0; volta < 100; volta++)                  // limite de segurança
    {
        var resposta = nfe.DistribuicaoDFePorUltimoNsu(cnpj, estado.UltNsu);
        var r = resposta.Resultado;

        if (r.CStat == 138 || r.CStat == 137)
        {
            using (var tx = BeginTransaction())
            {
                foreach (var doc in resposta.Documentos)
                {
                    if (doc.Erro != null) { Log($"NSU {doc.Nsu}: {doc.Erro}"); continue; }
                    SalvarDocumento(doc.Nsu, doc.Tipo, doc.Chave, doc.Xml); // idempotente
                }
                estado.UltNsu = r.UltNSU;      // avança só junto com os documentos
                estado.MaxNsu = r.MaxNSU;
                SalvarEstado(estado);
                tx.Commit();
            }
        }

        if (resposta.PossuiMaisDocumentos) continue;           // há mais: consulta já

        if (resposta.DeveAguardar)
            estado.ProximaConsulta = resposta.ProximaConsultaPermitida?.AddMinutes(5);
        else
            Log($"Distribuição DF-e: {r.CStat} - {r.Motivo}");  // erro: tratar conforme o item 4.4

        SalvarEstado(estado);
        break;
    }

    // Manifestação (ex.: ciência automática de cada resumo novo); não conta na janela de 1 hora da distribuição
    foreach (var chave in ResumosSemManifestacao(cnpj))
    {
        var man = nfe.ManifestarDestinatario(cnpj, chave, NFeTipoManifestacao.CienciaOperacao);
        var cStatEvento = man.Resultado.RetEvento[0].InfEvento.CStat; // 135/136 = registrado; 573 = já registrado
        if (man.ProcEvento != null) SalvarEvento(chave, man.ProcEvento.GetXml());
    }
}
```

## 7. Checklist de produção
- [ ] XSD novos distribuídos e `DiretorioSchemas` configurado.
- [ ] Um único job por CNPJ e ambiente, com lock contra execução simultânea.
- [ ] `UltNSU` e `ProximaConsultaPermitida` persistidos por CNPJ e ambiente, na mesma transação dos documentos.
- [ ] Nenhuma consulta dentro da janela de 1 hora; 656 nunca é repetido automaticamente.
- [ ] Erros temporários com intervalo crescente; erros de configuração interrompem a rotina até serem corrigidos.
- [ ] Consultas por NSU e por chave limitadas a casos pontuais (no máximo 20 por hora).
- [ ] Manifestação conclusiva dentro de 90 dias, e ciência dentro de 10 dias quando o XML completo for necessário.
- [ ] Homologação concluída antes da produção (as hipóteses em aberto estão em [`notas-tecnicas.md`](notas-tecnicas.md)).
