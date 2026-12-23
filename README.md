# Progression

[![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4%20(.NET%208)-green.svg)](https://github.com/tModLoader/tModLoader)
[![Versão](https://img.shields.io/badge/version-0.2.0-blue.svg)](build.txt)
[![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow.svg)](.planning/ROADMAP.md)

**Progression** é uma reescrita limpa de um mod de progressão para **Terraria / tModLoader (1.4.4 / .NET 8)** que trata **EXP como um elemento energético**: os equipamentos o absorvem em combate e evoluem, em **Singleplayer** e **Multiplayer**.

> **Estado atual (0.2.0):** só a fundação está pronta (configurações, predefinições, `/prog` e localização). Ainda não há ganho de EXP nem níveis.

## Já disponível

- **Configurações:** `ServerConfig`, com as predefinições `Casual`, `Balanced`, `Hardcore` e `Custom` (editar um valor da predefinição muda para `Custom`), e `ClientConfig` (HUD, efeitos, desempenho e Terraria Overhaul).
- **Localização:** `en-US` e `pt-BR`.
- **Comando `/prog`:**

| Comando | O que faz | Quem pode |
|---|---|---|
| `/prog help` | Lista os subcomandos | Todos |
| `/prog status` | Versão, predefinição, modo e detecção do Terraria Overhaul | Todos |
| `/prog preset <casual\|balanced\|hardcore>` | Aplica e salva uma predefinição | Com `DebugMode` ligado: singleplayer, anfitrião ou console do servidor |

No console do servidor dedicado, digite sem a barra (`prog status`). No multiplayer, as respostas saem no idioma do servidor.

## Escopo da V1

1. Fundação e configurações.
2. Progressão de equipamentos baseada em EXP como energia.
3. Progressão de mundo e inimigos com nível.
4. Eventos, sequências de abates (kill streaks) e anti-farm.
5. Efeitos visuais e sensoriais.

Novas mecânicas (overcharge, zonas radioativas, manipulação ativa de EXP, entre outras) ficam para a V2.

## Mod complementar opcional

O **Terraria Overhaul** combina com o Progression para um combate com mais impacto visual e sonoro. Ele é opcional: o mod o detecta em tempo de execução e não há dependência de compilação.

## Build

Requer tModLoader 1.4.4 e o SDK do .NET 8. A pasta do mod precisa se chamar `Progression`, dentro de `ModSources`:

```bash
git clone https://github.com/ggxrc/Progression.git Progression
```

Depois, no tModLoader, abra **Workshop → Develop Mods** e compile o Progression.

**CI:** o workflow [`.github/workflows/build.yml`](.github/workflows/build.yml) (GitHub Actions, `windows-latest`, .NET 8.0) valida a localização, compila o `.tmod` e o publica como artefato.

**Localização:** antes de enviar mudanças em `Localization/`, verifique a paridade entre os idiomas:

```bash
python3 scripts/check_localization.py
```

## Estrutura

- `Progression.cs` — classe do mod e detecção do Terraria Overhaul.
- `Common/Configs/`, `Common/Commands/` — configurações e o comando `/prog`.
- `Localization/` — textos em `en-US` e `pt-BR`.
- `scripts/` — validação de localização.
- `.planning/` — roadmap e decisões da reescrita.

## Autor

Desenvolvido por **ggxrc**. Inspirado neste [mod da Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2829442749).
