# API mapping

How MavUI names map to Material Design 3. The machine-readable form of this table is
[`api.json`](../src/MavUI/api.json), regenerated with:

```
dotnet run --project src/MavUI.ApiGen -- src/MavUI/api.json
```

| MavUI | Material Design 3 | Avalonia base | Notes |
|---|---|---|---|
| `Button` | Common button | `Avalonia.Controls.Button` | `Variant` selects filled/tonal/outlined/text/elevated; `LeadingIcon`/`TrailingIcon` are glyph strings |
| `IconButton` | Icon button | `Avalonia.Controls.Button` | Standard/filled/tonal/outlined, plus toggle via `IsToggle`/`IsChecked`; `Tooltip` sets the attached tip |
| `Icon` | Material Symbols | `TemplatedControl` | `Glyph` from `Icons`, `Size`, `IsFilled` switches to the filled font |
| `Card` | Card | `ContentControl` | Filled/elevated/outlined; `IsInteractive` adds focus, state layer, ripple and `Command` |
| `Surface` | Surface | `ContentControl` | `Tone` (surface/container/primary/…), `Elevation` 0–5, `Shape` (corner radius), `IsInteractive` |
| `TextField` | Text field | `TemplatedControl` | `Variant` Filled/Outlined; label, supporting/error text, leading/trailing icon, prefix/suffix, clear, read-only, max length |
| `Checkbox` | Checkbox | `ToggleButton` | `IsChecked` (tri-state), `Label`, `SupportingText`, `ErrorText`, `IsError` |
| `RadioButton` | Radio button | `Avalonia.Controls.RadioButton` | `Label`, `SupportingText`; grouping via Avalonia `GroupName` |
| `Switch` | Switch | `ToggleButton` | `Label`, `SupportingText`, optional thumb `Icon` |
| `Slider` | Slider | `RangeBase` | `StepFrequency`, `ShowValueLabel`, `TrackThickness`; keyboard and pointer input |
| `Divider` | Divider | `TemplatedControl` | `Orientation`, `Inset` |
| `Badge` | Badge | `TemplatedControl` | `Variant` Dot/Small/Large, `Value`, `MaxValue`, `Placement`; attach with `Badge.Target` |
| `ProgressIndicator` | Progress indicator | `RangeBase` | `Shape` Linear/Circular, `IsIndeterminate`, `ShowTrack`, `ShowStopIndicator` |
| `Chip` | Chip | `Avalonia.Controls.Button` | `Variant` Assist/Filter/Input/Suggestion; `Label`, `LeadingIcon`/`TrailingIcon`, `IsSelected`, `IsElevated`; Filter/Input toggle selection on click |
| `ChipGroup` | Chip set | `ItemsControl` | `SelectionMode` Single/Multi; tracks `SelectedItem`/`SelectedItems` for contained chips |
| `SegmentedButton` | Segmented button | `ItemsControl` | `Mode` Single/Multi; `SelectedIndex`/`SelectedIndices`; segments are `SegmentedButtonItem` |
| `RangeSlider` | Slider (range) | `TemplatedControl` | `LowerValue`/`UpperValue` on shared track; `Minimum`/`Maximum`, `StepFrequency`, `ShowValueLabel` |
| `ButtonGroup` | Button group | `ItemsControl` | `Mode` Standard/Connected; `SelectionMode` Single/Multi; `SelectedIndex`/`SelectedIndices` for connected toggle groups; connected segmented corner radii (RTL-aware) |
| `SplitButton` | Split button | `TemplatedControl` | Primary action (`Content`/`Command`) plus secondary `Menu` flyout (`MenuFlyout`); `Variant` filled/tonal/outlined/elevated |
| `ToolTip` | Tooltip | Avalonia `ToolTip` (theme override) | Inverse-surface tooltip style |
| `StateLayer` | State layer | `Border` | Infrastructure: follows the templated host; hover 0.08, focus 0.12, pressed 0.12 |
| `FocusRing` | Focus indicator | `Control` | Infrastructure: visible on `:focus-visible` only, drawn outside the surface |
| `Ripple` | Ripple | `Control` | Infrastructure: drawn in `Render`, no animation objects or per-frame allocations |
| `Typography` | Type scale | attached property | `m:Typography.Style="TitleLarge"` applies size, line height and weight from tokens |
| `MavTheme` | Theme | `Styles` | Owns tokens and density; `Density` changes size tokens in place |
| `Density` | Density | enum | `Compact`, `Standard`, `Comfortable`; independent from `TouchMode` (planned) |
| `Icons` | Material Symbols | enum | 4304 members generated from `tokens/icons.codepoints` |

## Excluded

| Avalonia type | Reason |
|---|---|
| `DataGrid` | No Native AOT guarantee for its reflection-based column model; the table role is filled by the planned `DataTable`. Recorded in [`decisions/0001-scope.md`](decisions/0001-scope.md). |
