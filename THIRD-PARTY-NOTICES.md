# Third-party notices

MavUI bundles the following fonts. Both are licensed under the Apache License 2.0;
the license text ships in `src/MavUI/Assets/Fonts/LICENSE-Apache-2.0.txt` and in the NuGet package.

| Font | Version / source | License | Files |
|---|---|---|---|
| Roboto | googlefonts/roboto-2, hinted static instances (Regular, Medium) | Apache-2.0 | `Roboto-Regular.ttf`, `Roboto-Medium.ttf` |
| Material Symbols Outlined | google/material-design-icons, variable outline font instantiated at `FILL=0` and `FILL=1`, subset to `tokens/icons.codepoints` | Apache-2.0 | `MaterialSymbols-0.ttf`, `MaterialSymbols-1.ttf` |

Regenerate the font assets with `eng/fetch-fonts.ps1` (requires Python and `fonttools`).

## Material icons

The icon names in `tokens/icons.codepoints` come from Material Symbols. Codepoints are used as
enum values in `MavUI.Controls.Icons`; glyphs are rendered with the bundled subset fonts.
