## ACT Version 3.8.5.288
### `zh-TW`

Traditional Chinese (Taiwan) translation of the ACT 3.8.5.288 exports in `en-US`, with the same files as `en-US`: `ActLocalization.csproj` builds `ActLocalization_zh-TW.dll`, and `Advanced Combat Tracker.exe.InternalStrings.cs` can also be loaded by itself as a plugin.

- Only entries that are actually translated are listed. `ImportControlTextXML()` also overwrites texts that ACT sets at runtime (saved settings, version numbers, status lines), so unchanged entries are left out on purpose.
- Kept in English on purpose:
  - data/parsing terms: keys starting with `attackTypeTerm-`, `damageTypeTerm-`, `data-`, `encounterData-`, `encounterTerm-`, `mergedEncounterTerm-`, `specialAttackTerm-`, `zoneDataTerm-`, `zoneTerm-` (parsing plugins, OverlayPlugin and cactbot look some of them up by name);
  - texts that ACT saves or compares: `ui-processPriority*`, `ui-soundType*`, `ui-textExportDefault`, `uiFormCustomEncRange-*`, `uiTitle-*`, `fileDialogDefault-*`, `ui-customTriggerGeneralCategory`;
  - controls whose Text is data: the six Main Table sort buttons (`btnEDSort`, `btnEDSort2`, `btnMDSort`, `btnMDSort2`, `btnATSort`, `btnATSort2`; ACT saves the text as the sort column) and `rtbFeedback` (ACT compares it with the English hint).
- Placeholders (`{0}`), `&` accelerators, `&&`, `|` and line breaks match the English text.
