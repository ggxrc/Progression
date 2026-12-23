# Phase 1: Foundation, CI & Configuration - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-12-23
**Phase:** 1-Foundation, CI & Configuration
**Areas discussed:** V1 vs V2 Scope / EXP Terminology / Terraria Overhaul, ModConfig Structure & Presets, `/prog` Commands & Access Control, Legacy Code & Documentation Cleanup, Build / Metadata (`build.txt`) / CI & Code Layout

---

## V1 vs V2 Scope, EXP Terminology & Terraria Overhaul

### Fronteira V1 (reescrita) vs V2 (conteúdo novo)
| Option | Description | Selected |
|--------|-------------|----------|
| Realinhar V1 = reescrita de `Common/` e mover Overcharge + Zonas Radioativas para V2 | Inclui World Progression & Leveled Enemies na V1; move Overcharge e Zonas Radioativas (só no PRD) para V2 | ✓ |
| Manter Overcharge e Zonas Radioativas na V1 e trazer World Progression & Leveled Enemies | Mantém ideias do PRD na V1 | |
| Manter o ROADMAP.md atual exatamente como está | Sem realinhar | |

### Modelo de dados na V1
| Option | Description | Selected |
|--------|-------------|----------|
| Arquitetura e persistência da V1 já preparadas para EXP-como-Energia | Schema limpo para a V2 encaixar sem quebrar saves | ✓ |
| V1 fiel ao modelo clássico de Level/XP puro | Expandir schema só na V2 | |

**User's choice:** Opção 1
**Notes:** `"opcao 01, e não é XP, é EXP"`

### UI de gerenciamento desativada e extras de sensory juice
| Option | Description | Selected |
|--------|-------------|----------|
| Deixar UI de gerenciamento para a V2 e focar a V1 nos efeitos visuais existentes + áudio/feedback tátil | Alinhado com `EnergyManagementUI` na V2 | ✓ |
| Incluir UI simples de inspeção na V1 | Reescrevendo `SignatureManagementUI` | |
| Apenas efeitos visuais de `Common/Visual/` sem orbs/screen shake | Deixar extras para V2 | |

**User's choice:** Opção 1
**Notes:** `"opção 01, e os juice são pensados para usar com o mod Terraria Overhaul, então trate o Terraria Overhaul como uma dependencia opcional para quem quer uma experiencia mais satisfatoria graficamente"`

---

## Estrutura dos ModConfigs & Presets

### Organização das abas de ModConfig
| Option | Description | Selected |
|--------|-------------|----------|
| 2 abas limpas (`ServerConfig` com `[Header]` + `ClientConfig`) | Mais fácil de navegar e permite presets atômicos | ✓ |
| 4 abas modulares por domínio | Separa cada pilar em sua própria aba | |
| Manter 7 abas separadas do legado | Reescrita limpa das 7 abas | |

### Comportamento do preset de dificuldade
| Option | Description | Selected |
|--------|-------------|----------|
| Seletor `DifficultyPreset` (`Balanced`/`Casual`/`Hardcore`/`Custom`) | Preenche os campos; editar manualmente muda para `Custom` automaticamente | ✓ |
| Preset como multiplicador global em segundo plano | Mantém campos intactos | |
| Botão/enum que aplica ao salvar sem rastrear `Custom` | Sem detecção de desvio | |

### Escopo dos campos na Fase 1
| Option | Description | Selected |
|--------|-------------|----------|
| Definir todos os campos da V1 já na Fase 1 (zero campos mortos da V2) | Sem Overcharge/Zonas Radioativas até a V2 | ✓ |
| Adicionar cada seção incrementalmente nas Fases 2–5 | Apenas casca na Fase 1 | |

### Permissão em Multiplayer (`AcceptClientChanges`)
| Option | Description | Selected |
|--------|-------------|----------|
| Apenas host (Host & Play) ou console do servidor dedicado | Clientes recebem mensagem localizada de recusa | ✓ |
| Host/servidor por padrão com opção de liberar para todos | Para servidores privados de amigos | |

**User's choice:** Todas as opções recomendadas (2 abas, `DifficultyPreset` com auto-`Custom`, campos V1 completos na Fase 1, `AcceptClientChanges` restrito a host/servidor).

---

## Comandos `/prog` & Controle de Acesso

### Subcomandos na V1 / Fase 1
| Option | Description | Selected |
|--------|-------------|----------|
| Hub modular `/prog`: Fase 1 entrega `help`, `status`, `preset` e roteador limpo | Subcomandos `item`/`world`/`event` plugados nas Fases 2–4 sem stubs mortos | ✓ |
| Todos os subcomandos flat já registrados na Fase 1 | Retornando aviso de pendente até Fases 2–4 | |
| Apenas comandos de inspeção e itens | Sem `world`/`events` | |

### Política de permissão
| Option | Description | Selected |
|--------|-------------|----------|
| Somente-leitura (`help`, `status`) sempre liberados; mutação exige `DebugMode=true` e autoridade host/servidor em MP | Mais seguro para servidores | ✓ |
| Em SP sempre liberados; em MP exige `DebugMode=true` + host | Mais solto em SP | |
| Tudo (exceto `help`) exige `DebugMode=true` | Mais restritivo | |

### Aliases legados
| Option | Description | Selected |
|--------|-------------|----------|
| Remover os 4 comandos soltos do legado e manter apenas `/prog` | Sem poluição de comandos | ✓ |
| Manter aliases curtos redirecionando para `/prog` | Compatibilidade com hábitos antigos | |

### Idioma das mensagens
| Option | Description | Selected |
|--------|-------------|----------|
| 100% localizado (`en-US` e `pt-BR` via HJSON) com prefixo `[Progression]` e `EXP` | Padrão consistente | ✓ |
| Saída técnica fixa em inglês | Apenas inglês | |

**User's choice:** Todas as opções recomendadas.

---

## Limpeza do Código & Docs Legados

### Destino de `Common/` e arquivos antigos
| Option | Description | Selected |
|--------|-------------|----------|
| Remover todo `Common/`, `SignatureEquipmentDeluxe.csproj`, `tmodproject.json` e `.disabled` já na Fase 1 | Histórico Git preserva fórmulas; CI compila 100% código novo desde o dia 1 | ✓ |
| Mover `Common/` para `_legacy/` excluída do build | Deletar só ao fechar V1 | |

### Destino de `.github/*-instructions.md` e `docs/`
| Option | Description | Selected |
|--------|-------------|----------|
| Remover `.github/copilot-instructions.md`, `.github/developer-instructions.md` e `docs/` | Evita conflito com nova arquitetura; histórico Git preserva | ✓ |
| Remover apenas `.github/*-instructions.md` | Manter `docs/` com aviso de legado | |
| Manter tudo intacto até fechar V1 | Revisar depois | |

### `icon.png`, `description*.txt` e `README.md`
| Option | Description | Selected |
|--------|-------------|----------|
| Preservar `icon.png`/`icon_small.png`; atualizar `description.txt`, `description_workshop.txt` e `README.md` enxutos na Fase 1 | Sem referências a Runas, citando Terraria Overhaul opcional | ✓ |
| Atualizar apenas `description.txt` na Fase 1 | Deixar resto para fechamento da V1 | |

### Arquivos de localização HJSON
| Option | Description | Selected |
|--------|-------------|----------|
| Recomeçar `en-US` e `pt-BR` do zero na Fase 1 | Apenas chaves ativas, paridade 100%, terminologia `EXP` | ✓ |
| Manter HJSONs atuais (~2.100 linhas) e limpar aos poucos | Limpeza gradual | |

**User's choice:** Todas as opções recomendadas.

---

## Build, Metadados (`build.txt`) & Terraria Overhaul

### Versão e empacotamento em `build.txt`
| Option | Description | Selected |
|--------|-------------|----------|
| `version = 0.2.0` durante V1 (1.0.0 no release), `hideCode = false`, `includeSource = false`, `buildIgnore` completo | Formato numérico exigido pelo tModLoader | ✓ |
| `version = 1.0.0` já na Fase 1 com `includeSource = true` | Empacota `.cs` | |
| Manter `version = 0.1.2` até fechar V1 | Sem bump agora | |

### Declaração de Terraria Overhaul
| Option | Description | Selected |
|--------|-------------|----------|
| `sortAfter = TerrariaOverhaul` + `ModLoader.TryGetMod("TerrariaOverhaul", out _)` + toggles no `ClientConfig` + docs | Sem exigir DLL na CI | ✓ |
| Apenas recomendação textual | Sem `sortAfter` nem detecção em runtime | |

### Gatilhos e etapas do GitHub Actions (`.github/workflows/build.yml`)
| Option | Description | Selected |
|--------|-------------|----------|
| `push` (`main`), `pull_request` e `workflow_dispatch`: valida paridade HJSON + build `.tmod` (`windows-latest`, `.NET 8.0`) + artifact | Cobertura completa de CI | ✓ |
| Mesmo fluxo + release automático em tags `v*` | Extra de release | |
| Apenas `push` e `workflow_dispatch` sem checagem HJSON | Mais simples | |

### Estrutura de pastas e namespaces C#
| Option | Description | Selected |
|--------|-------------|----------|
| Convenção canônica tModLoader 1.4.4: `Progression.cs` na raiz + `Common/` sob `Progression.*` | Sem prefixos `Signature*` | ✓ |
| Pastas por domínio na raiz (`Core/`, `Progression/`, etc.) | Sem `Common/` | |

**User's choice:** Todas as opções recomendadas.

---

## the agent's Discretion

- Default numeric values for `Casual`, `Balanced`, and `Hardcore` preset profiles inside `ServerConfig`.
- Exact `[Header]` ordering and tooltip wording inside `ServerConfig` and `ClientConfig`.
- Implementation language (Python or Node) for the CI HJSON key-parity check script.
- Exact stable tModLoader 1.4.4 release version pin in `.github/workflows/build.yml`.

## Deferred Ideas

- Overcharge & Instability (`OVR-01..03`) — V2
- Radioactive Energy Zones (`RAD-01..04`) — V2
- Active EXP-Energy Manipulation & `EnergyManagementUI` (`MAN-01..02`) — V2
- Prestige (`PRG-01`), World Anomalies (`ANM-01`), Analytics (`ANL-01`), Curated Modpack Presets (`CMP-01`) — V2
- `/prog` subcommands for `item`, `world`, and `event`/`streak` — Phases 2–4
