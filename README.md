# MavUI

Material Design 3 control library for [Avalonia](https://avaloniaui.net) 12, targeting `net11.0`.
The plan lives in [PLAN.md](PLAN.md).

Status: **M1 — core, in progress**. Tokens, theme, density profiles, fonts and the first controls
(`Button`, `IconButton`, `Icon`, `Card`, `Surface` with `Ripple`) exist; the rest of the catalogue is
under construction.

## Layout

```
src/MavUI/            shipping package: controls, ControlThemes, tokens, fonts
src/MavUI.Tokens/     generator: tokens/tokens.json -> *.axaml + token table
samples/MavUI.Gallery/ desktop demo and reference-frame renderer
tests/MavUI.Tests/    headless tests (xUnit v3, Avalonia.Headless)
eng/aot-smoke.ps1     publish Native AOT, render, compare with the JIT frame
tokens/tokens.json    single source of truth for colors, shape, typography, density
```

## Build and test

```pwsh
dotnet build MavUI.slnx
dotnet test tests/MavUI.Tests/MavUI.Tests.csproj
```

## Regenerate tokens

Design tokens are generated, and the output is committed so that reviews show the diff.

```pwsh
dotnet run --project src/MavUI.Tokens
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
<m:IconButton Variant="Filled" Icon="{m:IconGlyph Settings}" />
```

Fonts (Roboto, Material Symbols) are packaged and resolved by URI, no system installation is needed.
`{m:IconGlyph <Icons member>}` turns a strongly-typed icon into its glyph string.

In C# both `Avalonia.Controls.Button` and `MavUI.Controls.Button` are in scope by default, so alias
the MavUI one: `using Button = MavUI.Controls.Button;`.

## License

Library code: MIT. Bundled fonts: Apache-2.0 (see `THIRD-PARTY-NOTICES.md` when fonts land).
