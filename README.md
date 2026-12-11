# MavUI

Material Design 3 control library for [Avalonia](https://avaloniaui.net) 12, targeting `net11.0`.
The plan lives in [PLAN.md](PLAN.md).

Status: **M2 closed; M3 in progress (PR #3).** Tokens, theme, density profiles, fonts and the core
controls (`Button`, `IconButton`, `Icon`, `Card`, `Surface`) plus the M2 form controls
(`TextField`, `Checkbox`, `RadioButton`, `Switch`, `Slider`, `Divider`, `Badge`,
`ProgressIndicator`, `ToolTip`) are done. M3 composite form controls
(`Chip`, `ChipGroup`, `SegmentedButton`, `RangeSlider`, `ButtonGroup`, `SplitButton`) are implemented
with unit/visual tests, AOT smoke, tokenized themes, and a theme-literal guard test; remaining DoD
tails are tracked in [PLAN.md](PLAN.md) (full 1.0/2.0 DPI evidence, manual screen-reader pass,
Roslyn analyzer package).

## Layout

```
src/MavUI/            shipping package: controls, ControlThemes, tokens, fonts
src/MavUI.Tokens/     generator: tokens/tokens.json -> *.axaml + token table
src/MavUI.ApiGen/     generator: assembly + XML docs -> api.json
samples/MavUI.Gallery/ desktop demo and reference-frame renderer
tests/MavUI.Tests/    headless behaviour tests (xUnit v3, Avalonia.Headless)
tests/MavUI.VisualTests/ golden-frame tests (Skia rendering, PNG baselines)
docs/api-mapping.md   M3 -> MavUI mapping
eng/aot-smoke.ps1     publish Native AOT, render, compare with the JIT frame
tokens/tokens.json    single source of truth for colors, shape, typography, density
```

## Build and test

```pwsh
dotnet build MavUI.slnx
dotnet test tests/MavUI.Tests/MavUI.Tests.csproj
dotnet test tests/MavUI.VisualTests/MavUI.VisualTests.csproj
```

The visual suite renders controls with Skia in the headless backend and compares them with the PNG
files in `tests/MavUI.VisualTests/baselines`. To accept a deliberate visual change, regenerate the
baselines and review the diff:

```pwsh
$env:MAVUI_UPDATE_BASELINES = '1'
dotnet test tests/MavUI.VisualTests/MavUI.VisualTests.csproj
Remove-Item Env:\MAVUI_UPDATE_BASELINES
```

## Regenerate tokens and API

Design tokens and `api.json` are generated, and the output is committed so that reviews show the diff.

```pwsh
dotnet run --project src/MavUI.Tokens
dotnet run --project src/MavUI.ApiGen -- src/MavUI/api.json
```

## Run the gallery

```pwsh
dotnet run --project samples/MavUI.Gallery
dotnet run --project samples/MavUI.Gallery -- --screenshot artifacts/screenshots/gallery.png
dotnet run --project samples/MavUI.Gallery -- --screenshot artifacts/screenshots/phone.png --profile android
```

`--profile android` renders at 412×915 with `Density.Standard`, which is the fast loop for mobile
layout work: no emulator, no device.

## Native AOT gate

```pwsh
pwsh -NoProfile -File eng/aot-smoke.ps1
```

The script publishes the gallery with `PublishAot`, renders the reference frame with the native
binary and compares it byte for byte with the framework-dependent frame. CI runs this leg on
`main` and on pull requests labelled `aot`.

## Using the theme

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="MyApp.App">
  <Application.Styles>
    <FluentTheme />
    <MavTheme xmlns="using:MavUI.Theming" Density="Standard" />
  </Application.Styles>
</Application>
```

```xml
<m:Button xmlns:m="using:MavUI.Controls" Variant="Tonal" Content="Tonal" />
<m:Button Variant="Filled" Content="Save" LeadingIcon="{m:IconGlyph Save}" />
<m:IconButton Variant="Filled" Icon="{m:IconGlyph Settings}" Tooltip="Settings" />
```

Fonts (Roboto, Material Symbols) are packaged and resolved by URI, no system installation is needed.
`{m:IconGlyph <Icons member>}` turns a strongly-typed icon into its glyph string. `api.json` ships in
the package and lists every type, property, pseudo-class and default value.

In C# both `Avalonia.Controls.Button` and `MavUI.Controls.Button` are in scope by default, so alias
the MavUI one: `using Button = MavUI.Controls.Button;`.

## License

Library code: MIT. Bundled fonts: Apache-2.0 (see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)).
