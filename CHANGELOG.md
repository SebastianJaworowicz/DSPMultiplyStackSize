# Changelog

## 1.0.14 — unofficial compatibility build

- Reconstruct a maintainable SDK-style C# project from the publicly available source and the observed behavior of the 1.0.13 release.
- Restore 1.0.13's updated UI references, localization, override storage in BepInEx config, and warper slot hook.
- Create missing Outline and Shadow components when needed; tolerate absent decorative UI children.
- Derive item picker geometry from the runtime type instead of assuming a fixed picker size.
- Guard editor initialization and callbacks so failures do not prevent the global multiplier or vanilla picker from working.
- Retain the original plugin GUID, assets and configuration. Use standard .NET JSON serialization with the existing item-ID dictionary format.
- Handle invalid input, stack-size overflow, null prototypes, and storage-cache bounds; respect the warper-slot configuration.
- Add offline tests for settings and stack-size calculations.

Build and offline checks passed for DSP 0.10.35.29659. In-game verification pending.
