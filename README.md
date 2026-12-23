# Progression

[![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4%20(.NET%208)-green.svg)](https://github.com/tModLoader/tModLoader)
[![Version](https://img.shields.io/badge/version-0.1.2-blue.svg)](https://github.com/ggxrc/Progression)
[![Status](https://img.shields.io/badge/status-rewrite%20em%20andamento-yellow.svg)](.planning/PROJECT.md)

**Progression** é uma reescrita limpa do mod de progressão para **Terraria / tModLoader (1.4.4 / .NET 8)** que trata **EXP como um elemento energético tangível**. Equipamentos absorvem EXP através do combate e evoluem de forma equilibrada em **Singleplayer** e **Multiplayer**, com feedback visual e sonoro projetado para complementar opcionalmente o **Terraria Overhaul**.

> **Nota:** Este repositório está em reescrita limpa do antigo `SignatureEquipmentDeluxe`. O sistema antigo de Runas foi removido em favor de uma temática coesa de **EXP como energia** (com Overcharge, Instabilidade e Zonas Radioativas planejados para a V2).

---

## Visão Geral

- **EXP como Energia:** armas, armaduras, acessórios e projéteis absorvem EXP naturalmente pelo uso, com tiers de escalonamento, hard caps, overrides e blacklists para compatibilidade com mods como Calamity e Thorium.
- **Progressão de Mundo e Inimigos Nivelados:** acompanhamento de nível de mundo por chefes e marcos, com inimigos escalados e notificações de progressão.
- **Eventos Dinâmicos, Kill Streaks e Anti-Farm:** multiplicadores empilháveis em bosses, invasões e eventos, bônus de sequência de abates (`KillStreakHUD`) e penalidades configuráveis contra farm.
- **Efeitos Visuais e Áudio:** auras, trilhas de projéteis, brilho no inventário, animações de level-up e suporte opcional ao **Terraria Overhaul** (`sortAfter` + detecção em runtime, sem dependência de compilação).
- **Configuração Modular:** `ServerConfig` (presets `Casual`, `Balanced`, `Hardcore` e `Custom`) e `ClientConfig` (controles visuais, performance e Overhaul).
- **Multiplayer e Localização:** autoridade cliente/servidor com sincronização via pacotes, proteção para servidor dedicado (`!Main.dedServ`), hub de comandos `/prog` e traduções em `en-US` e `pt-BR`.

---

## Escopo: V1 vs V2

### V1 (Reescrita Limpa)
1. Fundação limpa em tModLoader 1.4.4 (.NET 8), CI via GitHub Actions e configurações modulares (`ServerConfig` / `ClientConfig`).
2. Progressão de equipamentos baseada em EXP-como-energia (schema preparado para a V2).
3. Progressão de mundo e inimigos nivelados.
4. Eventos dinâmicos, kill streaks (`KillStreakHUD`) e sistema anti-farm.
5. Pacote de efeitos visuais, feedback sensorial e sinergia opcional com **Terraria Overhaul**.

### V2 (Novas Mecânicas Planejadas)
- **Overcharge & Instabilidade:** risco/recompensa com consequências na morte.
- **Zonas Radioativas de Energia:** geradas por mortes em estado de overcharge, com tiers crescentes de perigo e explosão final.
- **Manipulação Ativa de EXP:** extrair, transferir e infundir energia entre equipamentos (`EnergyManagementUI`).
- **Prestígio / Ascensão**, anomalias de mundo, painel de analytics e perfis prontos para modpacks (Calamity / Thorium).

---

## Requisitos e Build

- **Terraria:** 1.4.4.x
- **tModLoader:** 1.4.4 (runtime **.NET 8.0**)
- **Build:** `Progression.csproj` usa `<Import Project="..\tModLoader.targets" />` e é compilado via tModLoader ou **GitHub Actions CI**.

```bash
git clone https://github.com/ggxrc/Progression.git
cd Progression
dotnet build
```

*(Ou abra no tModLoader em **Workshop → Develop Mods → Progression → Build**.)*

---

## Estrutura do Projeto

- `Progression.csproj` / `Progression.sln` / `build.txt` — metadados e projeto principal do mod.
- `Localization/` — arquivos HJSON (`en-US` e `pt-BR`).
- `.planning/` — roadmap, decisões e documentação da reescrita.
- `Common/` e `docs/` — arquivos legados em processo de substituição durante a Fase 1.

---

## Autor

Desenvolvido por **ggxrc**.
