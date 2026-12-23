---
status: partial
phase: 01-foundation-ci-configuration
source: [01-VERIFICATION.md]
started: 2026-12-23
updated: 2026-12-23
---

## Current Test

[awaiting human testing]

## Tests

### 1. CI run on GitHub Actions
expected: green run with the Progression-tmod artifact; then pin TML_TAG (v2026.10.3.1 builds locally)
result: [passed] run 51466779949 on 24e7952 is green with the Progression-tmod artifact; TML_TAG pinned to v2026.10.3.1

### 2. Server config screen, en-US and pt-BR
expected: presets apply on Save and manual edits show Custom; decide whether discarding an edit made with a preset change before the same Save is acceptable
result: [pending]

### 3. Multiplayer with a second player
expected: guest is refused, host is accepted, guest receives the preset
result: [pending]

### 4. Client config screen
expected: sections are localized and values persist
result: [pending]

### 5. /prog from chat in singleplayer
expected: help, status and preset work, with and without Terraria Overhaul
result: [pending]

## Summary

total: 5
passed: 1
issues: 0
pending: 4
skipped: 0
blocked: 0

## Gaps
