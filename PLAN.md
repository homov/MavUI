# MavUI — Material Design 3 для Avalonia 12

Окончательный план. Версия документа: 3.1. Полное покрытие MD3 1.3 stable + Material 3 Expressive. Единственное исключение — `DataGrid` (см. решение 19).

## Состояние

| Этап | Статус | Чем подтверждён |
|---|---|---|
| M0 | закрыт | сборка, headless-тесты, Native AOT гейт с побайтовым кадром, `dotnet pack` |
| M1 | закрыт | 13 headless-тестов, 13 голденов (5 вариантов × 2 плотности + 3 кадра), touch-тест, AOT гейт, `api.json` |
| M2 | закрыт (PR #1) | 8 контролов форм + `ToolTip`, headless/visual tests, gallery, `api.json`, CI; source form-controls goldens + compact/RTL goldens добиты в ветке M3 |
| M3 | в работе (PR #3) | 6 контролов, unit+visual tests, gallery, `api.json`, CI build/test/visual + AOT smoke green; M2/M3 theme literals tokenized + `ThemeLiteralGuardTests` (layout literals + StaticResource-on-density-tokens guard); M3/M2 compact+RTL goldens (incl. dark variants for M3); ButtonGroup connected segmented corners (RTL-aware) + selection/shape tests; automation peers/code a11y audit. DoD-хвосты: true 2.0 DPI RenderScaling evidence (headless sandbox limitation), manual screen-reader pass, Roslyn analyzer package (`MAV0004/0005`) |

## 0. Замороженные решения

| # | Решение | Значение |
|---|---|---|
| 1 | Платформа | Avalonia 12.2.1 |
| 2 | TFM | `net11.0` |
| 3 | Слой разметки | XAML для `ControlTheme` / шаблонов / селекторов, C# для всего остального |
| 4 | Namespace | `MavUI.Controls`, без префиксов |
| 5 | Ресурсные ключи | префикс `Mav.` |
| 6 | Базовые стили Avalonia | переопределяем все, через `ControlTheme` по `x:Key="{x:Type ...}"`, без классов-двойников |
| 7 | Новые классы | только MD3-специфичные компоненты |
| 8 | Шрифты | Roboto + Material Symbols в пакете, TTF, subset |
| 9 | Имена компонентов | словарь Compose M3 |
| 10 | Варианты | один тип на семейство + enum `Variant` / `Size`, `DefaultVariant` — `virtual` |
| 11 | Токены | генерируются из `tokens.json` |
| 12 | Агентская поддержка | часть каркаса: `llms.txt`, `api.json`, анализатор, сниппеты, шаблон |
| 13 | Плотность | две оси: `Density` (отступы) и `TouchMode` (таргеты, ripple) |
| 14 | Типографика | плотность не меняет кегль; `TextScale` — отдельная ось |
| 15 | AOT | Native AOT обязателен на десктопе; Android — trim-clean; гейт по метке `aot` |
| 16 | Демо и отладка | демо только десктопное; Android — смоук на чекпойнтах |
| 17 | Полнота | в 1.0 входит весь MD3 1.3 stable и все компоненты Expressive |
| 18 | Поставка | волнами `0.5` → `0.7` → `0.9` → `1.0`, но без сокращения объёма |
| 19 | `DataGrid` | исключён из 1.0: не гарантирует AOT; роль таблицы выполняет собственный `DataTable` |
| 20 | Правило перехода | этап (M#) не считается закрытым, пока не выполнен его DoD и общий DoD каждого контрола; следующий этап не начинается |

## 1. Архитектура

### 1.1 Проекты

```
MavUI/
  Directory.Build.props          net11.0, nullable, docs, analyzers, версия
  src/
    MavUI/                       shipping-пакет
      Theming/                   MavTheme, плотности, псевдоклассы вариантов
      Controls/                  MavUI.Controls.*
      Themes/                    *.axaml: ControlTheme, шаблоны, селекторы
      Overrides/                 *.axaml: переопределения Avalonia-типов
      Assets/Fonts/              Roboto-*.ttf, MaterialSymbols-subset.ttf
      llms.txt, AGENTS.md, api.json
    MavUI.MaterialColor/         порт material-color-utilities: HCT, схемы
    MavUI.Tokens/                генератор tokens.json -> *.axaml
    MavUI.Analyzers/             Roslyn-анализатор, отдельный пакет
    MavUI.Build/                 общие MSBuild-пропсы и цели
  samples/
    MavUI.Gallery/               единственный демо-проект, десктоп
                                 --screenshot, --profile android|desktop
    MavUI.Gallery.Droid/         минимальный, для смоук-проверки
  tests/
    MavUI.Tests/                 headless + xUnit v3
    MavUI.VisualTests/           golden images
  docs/
    PLAN.md, api-mapping.md, tokens.md, decisions/
```

Пакеты: `MavUI`, `MavUI.MaterialColor`, `MavUI.Analyzers`, `MavUI.Templates`.

### 1.2 Как работает вариант

Публично — одно свойство-enum. Внутри — псевдоклассы, которые селектит `ControlTheme`:

```csharp
public ButtonVariant Variant { get; set; }            // Filled | Tonal | Outlined | Text | Elevated
protected virtual ButtonVariant DefaultVariant => ButtonVariant.Filled;
// изменение Variant -> PseudoClasses.Set(":filled", true) и снятие остальных
```

```xml
<Style Selector="^:tonal /template/ Border#PART_Root">
  <Setter Property="Background" Value="{DynamicResource Mav.Color.SecondaryContainer}"/>
</Style>
```

`Variant` — единственный канонический способ. Style-классы для вариантов не документируются и ловятся анализатором `MAV0002`.

### 1.3 Конвейер токенов

`tokens.json` (pinned-версия Material) → `MavUI.Tokens` → `Colors.Light.axaml`, `Colors.Dark.axaml`, `Typography.axaml`, `Shape.axaml`, `Elevation.axaml`, `Motion.axaml`, `StateLayer.axaml`. Запуск вручную и в CI, результат коммитится. ~400 ключей `Mav.*`.

### 1.4 Шрифты

Roboto Regular/Medium как дефолт темы. Material Symbols Outlined — variable TTF, сабсет до используемых глифов. Apache-2.0 + `THIRD-PARTY-NOTICES.md`. API: `Icon.Glyph` + enum `Icons`.

### 1.5 Агентский контракт

| Артефакт | Что даёт | Готовность |
|---|---|---|
| `llms.txt` | карта библиотеки: имя → назначение → сниппет | M0 каркас, M2 полный |
| `api.json` | контрол → свойства, enum-значения, дефолты, сниппет | M0 генератор, M2 полный |
| 100% XML-doc | docstring в автодополнении | по мере контролов, гейт в CI |
| `snippets/*.axaml` | контрол × вариант, генерируются из Gallery | с M2 |
| `MavUI.Analyzers` | `MAV0001`–`MAV0005` | M0 каркас, M3 все правила |
| `dotnet new mavui` | канонический скаффолд | M2 |
| `Gallery --screenshot` | эталонные PNG для самопроверки | M1 |

### 1.6 Плотность

Две независимые оси:

| Ось | Значения | Что меняет |
|---|---|---|
| `Density` | `Compact`, `Standard`, `Comfortable` | высоты, paddings, gap, размеры иконок |
| `TouchMode` | `Auto`, `Off`, `On` | хит-таргет, ripple, оверлейные скроллбары, фокус-ринг |

`Auto`: Android → `Standard + On`; десктоп → `Compact + Off`; браузер → по `IPlatformSettings`.

Три слоя: `Mav.Space.*` (шкала 4) → `Mav.<Компонент>.*` (семантика) → профиль плотности подставляет значения. В шаблонах нет чисел, только `DynamicResource`. Анализаторы `MAV0004` (литерал размера) и `MAV0005` (`StaticResource` на размерный ключ).

Визуальная высота ≠ хит-таргет: `PART_Surface` центрируется внутри корня с `MinHeight = Mav.Control.MinTarget`.

| Метрика | Compact | Standard | Comfortable |
|---|---|---|---|
| `Control.MinTarget` | 24 | 32 | 48 |
| `Button.Height` | 28 | 40 | 48 |
| `Button.PaddingInline` | 12 | 24 | 24 |
| `IconButton.Size` | 28 | 40 | 48 |
| `TextField.Height` | 40 | 56 | 64 |
| `Checkbox.BoxSize` | 16 | 18 | 20 |
| `Chip.Height` | 24 | 32 | 36 |
| `ListItem.RowHeight` | 36 | 56 | 64 |
| `Menu.ItemHeight` | 28 | 32 | 48 |
| `TopAppBar.Height` | 48 | 64 | 72 |
| `NavigationBar.Height` | 56 | 80 | 88 |
| `FloatingActionButton.Size` | 40 | 56 | 56 |
| `Dialog.Padding` | 16 | 24 | 24 |
| `Slider.TrackHeight` | 2 | 4 | 6 |

Переключение — мутация ключей в словаре на месте (не замена словаря): гарантирует нотификацию `DynamicResource`. Не масштабируем через `RenderTransform`, не привязываем к DPI, не даём `Density` на отдельный контрол.

### 1.7 Native AOT

AXAML компилируется в IL на сборке, поэтому декларативный слой AOT-совместим. Ограничение — рефлексия в рантайме.

`IsAotCompatible=true`, `EnableTrimAnalyzer`, `EnableAotAnalyzer`, `EnableSingleFileAnalyzer`; `IL2xxx`/`IL3xxx` — ошибки сборки.

Правила: никакого `Activator`, `Type.GetType`, `Enum.Parse`, `PropertyInfo`, рантайм-JSON; только `CompiledBinding` + `x:CompileBindings="True"` + `x:DataType`; токены компилируются в `.axaml`; шрифты — `AvaloniaResource`; никакого `AvaloniaXamlLoader.Load(string)`; при неизбежной рефлексии — `[DynamicDependency]` + `TrimmerRootDescriptor` с комментарием.

`DynamicResource` — поиск по ключу, не рефлексия, поэтому плотность переключается и при AOT.

Гейт: CI публикует Gallery как Native AOT (по умолчанию под хостовую платформу, в CI — `linux-x64`), запускает в `--screenshot` и сверяет PNG. Запуск по метке `aot` на PR и на каждый push в `main`.

Android: Native AOT там не поддерживается как режим публикации; требование — trim-clean сборка + смоук.

### 1.8 Быстрый цикл без Android

- Gallery `--profile android`: 412×915, `Density=Standard`, `TouchMode=On`, заглушки safe-area.
- Headless-тесты инжектят `PointerType.Touch`: выделение по отпусканию, ripple, долгий тап, хит-таргет.
- Мобильные голдены снимаются на десктопе в headless.
- Эмулятор — только M3, M11, M12.

### 1.9 Динамический цвет

`MavUI.MaterialColor` — порт `material-color-utilities` (Apache-2.0): HCT, tonal palettes, 14 схем (`TonalSpot`, `Vibrant`, `Expressive`, `Neutral`, `Monochrome`, `Content`, …), уровни контраста.

`MavTheme.Seed: Color?` — при смене пересобирает `ResourceDictionary` в рантайме. Чистая математика, AOT-безопасно. Фиксированные схемы остаются дефолтом; seed — опция.

## 2. Полный состав 1.0

**49 контролов** в `MavUI.Controls`, **16 переопределений** Avalonia-типов, **6 инфраструктурных типов**. Разбивка: M1 5 · M2 8 · M3 6 · M4 4 · M5 9 · M6 7 · M7 3 · M8 3 · M9 4.

### M1 — ядро (5)

| Контрол | Варианты | Свойства |
|---|---|---|
| `Button` | `Filled`, `Tonal`, `Outlined`, `Text`, `Elevated` | `Variant`, `Content`, `LeadingIcon`, `TrailingIcon`, `ContentPadding`, `Command` |
| `IconButton` | `Standard`, `Filled`, `Tonal`, `Outlined` | `Variant`, `Icon`, `IsToggle`, `IsChecked`, `Command`, `Tooltip` |
| `Icon` | — | `Glyph`, `Size`, `IsFilled` |
| `Card` | `Filled`, `Elevated`, `Outlined` | `Variant`, `IsInteractive`, `Command`, `ContentPadding` |
| `Surface` | — | `Tone`, `Elevation`, `Shape`, `IsInteractive` |

Инфраструктура: `MavTheme`, `Ripple`, `StateLayer`, `FocusRing`, `Typography`, `Icons`, `Elevation`, `Shape`.

### M2 — базовые формы (8)

| Контрол | Варианты | Свойства |
|---|---|---|
| `TextField` | `Filled`, `Outlined` | `Label`, `Placeholder`, `Text`, `SupportingText`, `ErrorText`, `IsError`, `LeadingIcon`, `TrailingIcon`, `Prefix`, `Suffix`, `IsReadOnly`, `IsClearable`, `MaxLength` |
| `Checkbox` | — | `IsChecked` (`bool?`), `Label`, `SupportingText`, `ErrorText` |
| `RadioButton` | — | `IsChecked`, `GroupName`, `Label`, `SupportingText` |
| `Switch` | — | `IsChecked`, `Label`, `SupportingText`, `Icon` |
| `Slider` | — | `Value`, `Minimum`, `Maximum`, `StepFrequency`, `ShowValueLabel`, `TrackThickness` |
| `Divider` | — | `Orientation`, `Inset` |
| `Badge` | `Dot`, `Small`, `Large` | `Value`, `MaxValue`, `Placement` + attached `Target` |
| `ProgressIndicator` | `Linear`, `Circular` × determinate/indeterminate | `Shape`, `Value`, `IsIndeterminate`, `ShowTrack`, `ShowStopIndicator` |

### M3 — составные формы (6)

| Контрол | Варианты | Свойства |
|---|---|---|
| `Chip` | `Assist`, `Filter`, `Input`, `Suggestion` + `IsElevated` | `Variant`, `Label`, `LeadingIcon`, `TrailingIcon`, `IsSelected`, `Command` |
| `ChipGroup` | `Single`, `Multi` | `SelectedItem`, `SelectedItems`, `SelectionMode` |
| `SegmentedButton` | `Single`, `Multi` | `Items`, `SelectedIndex`, `SelectedIndices`, `Mode` |
| `RangeSlider` | — | `LowerValue`, `UpperValue`, `Minimum`, `Maximum`, `StepFrequency`, `ShowValueLabel` |
| `ButtonGroup` | `Standard`, `Connected` | `Items`, `Mode`, `SelectionMode`, `SelectedIndex`, `SelectedIndices` |
| `SplitButton` | `Filled`, `Tonal`, `Outlined`, `Elevated` | `Variant`, `Content`, `Menu`, `Command`, `MenuCommand` |

### M4 — списки и данные (4 + 1 тема)

| Контрол | Варианты | Свойства |
|---|---|---|
| `List` | — | `ItemsSource`, `ItemTemplate`, `SelectionMode`, `HasDividers` |
| `ListItem` | `OneLine`, `TwoLine`, `ThreeLine` | `Headline`, `SupportingText`, `Leading`, `Trailing`, `IsSelected` |
| `DataTable` | — | `Columns`, `ItemsSource`, `Sorting`, `ColumnResizing`, `StickyHeader`, `RowHeight`, `SelectionMode` |
| `AutoComplete` | `Menu`, `Inline` | `Text`, `ItemsSource`, `FilterMode`, `IsOpen`, `SelectedItem`, `MinLength` + exposed-dropdown режим `TextField` |

Сопутствующие: `DataColumn`, `DataRow`; тема `TreeView`/`TreeViewItem`.

### M5 — навигация (9)

| Контрол | Варианты | Свойства |
|---|---|---|
| `TopAppBar` | `Small`, `CenterAligned`, `Medium`, `Large` | `Title`, `NavigationIcon`, `Actions`, `Subtitle`, `IsScrolled` |
| `BottomAppBar` | — | `Content`, `Fab`, `Actions` |
| `TabRow` | `Primary`, `Secondary`, `Scrollable` | `Items`, `SelectedIndex`, `Variant` |
| `Tab` | — | `Icon`, `Label`, `Badge`, `IsSelected` |
| `NavigationBar` | — | `Items`, `SelectedIndex` |
| `NavigationRail` | `Collapsed`, `Expanded` | `Items`, `SelectedIndex`, `Header`, `Trailing`, `Fab` |
| `NavigationDrawer` | `Standard`, `Modal`, `Permanent` | `Items`, `IsOpen`, `Header`, `Footer`, `Mode` |
| `SideSheet` | `Standard`, `Modal` | `Content`, `IsOpen`, `Width`, `IsDismissible` |
| `Scaffold` | — | `TopBar`, `BottomBar`, `Fab`, `Body`, `Drawer`, `SnackbarHost` |

### M6 — оверлеи (7)

| Контрол | Варианты | Свойства |
|---|---|---|
| `Menu` | `Dropdown`, `Context` | `ItemsSource`, `IsOpen`, `Placement` |
| `AlertDialog` | `Basic`, `WithTitle`, `WithIcon` | `Title`, `Text`, `Icon`, `ConfirmText`, `DismissText`, `IsOpen` |
| `Dialog` | — | `Content`, `IsOpen`, `DismissOnBackdrop`, `MaxWidth` |
| `BottomSheet` | `Modal`, `Standard` | `Content`, `IsOpen`, `Detents`, `HeightFraction`, `IsDismissible` |
| `Snackbar` | `Short`, `Long`, `WithAction` | `Text`, `ActionText`, `IsOpen`, `Duration` |
| `SnackbarHost` | — | `Queue`, `MaxVisible` |
| `SearchBar` | `Bar`, `Docked` | `Text`, `Placeholder`, `LeadingIcon`, `TrailingIcon`, `IsExpanded`, `Suggestions` |

Пункт меню — переопределение Avalonia `MenuItem` (см. §5), отдельного класса нет.

### M7 — жесты и медиа (3)

| Контрол | Варианты | Свойства |
|---|---|---|
| `SwipeToDismiss` | `StartToEnd`, `EndToStart`, `Both` | `Threshold`, `Commands`, `Background`, `IsEnabled` |
| `PullToRefresh` | — | `IsRefreshing`, `RefreshCommand`, `Threshold`, `IndicatorColor` |
| `Carousel` | `MultiBrowse`, `Uncontained`, `Hero` | `ItemsSource`, `ItemTemplate`, `ItemWidth`, `PeekWidth`, `SnapMode` |

### M8 — пикеры (3)

| Контрол | Варианты | Свойства |
|---|---|---|
| `DatePicker` | `Docked`, `Modal` | `SelectedDate`, `MinDate`, `MaxDate`, `Format`, `IsOpen` |
| `DateRangePicker` | `Docked`, `Modal` | `StartDate`, `EndDate`, `Presets`, `IsOpen` |
| `TimePicker` | `Docked`, `Modal` × `Dial`/`Input` | `SelectedTime`, `Is24Hour`, `Format`, `IsOpen` |

Сопутствующие: `DatePickerDialog`, `DateRangePickerDialog`, `TimePickerDialog`, `Calendar`.

### M9 — Expressive (4)

| Контрол | Варианты | Свойства |
|---|---|---|
| `Toolbar` | `Docked` | `Items`, `Orientation`, `Vibrant` |
| `FloatingToolbar` | `Horizontal`, `Vertical` | `Items`, `Vibrant`, `Placement` |
| `FloatingActionButtonMenu` | — | `Items`, `IsOpen`, `Placement`, `MainFab` |
| `LoadingIndicator` | `Contained`, `Uncontained`, `ContainedLoadingIndicator` | `Progress`, `Shape`, `Size` |

Плюс Expressive-формы: морфящиеся `Shape`-варианты (мягкие многоугольники) в `Mav.Shape.Expressive.*`.

### Переопределения Avalonia-типов (16)

`TextBox`, `PasswordBox`, `ProgressBar`, `Separator`, `ToolTip`, `ScrollBar`, `ScrollViewer`, `ContextMenu`, `MenuItem`, `MenuFlyout`, `ComboBox`, `ComboBoxItem`, `Popup` host, `Window` chrome, `TreeView`, `TreeViewItem`.

`DataGrid`/`DataGridColumnHeader` исключены: пакет `Avalonia.Controls.DataGrid` не даёт гарантий AOT, а его функциональность закрывает собственная `DataTable`.

Побочно: `List` наследует `ListBox` → темы `ListBox`/`ListBoxItem` появляются автоматически; `TabRow` наследует `TabControl`.

## 3. Этапы

| Этап | Недели | Содержание | DoD этапа |
|---|---|---|---|
| M0 | 1–2 | Каркас, токены, тема, плотность, AOT-гейт, Gallery | 3 пакета собираются, свет/тьма и плотность переключаются в рантайме |
| M1 | 2–5.5 | Ядро: `Button`, `IconButton`, `Icon`, `Card`, `Surface`, `Ripple` | голдены 5 вариантов × 2 плотности, headless-тач, AOT-смоук |
| M2 | 5.5–10.5 | Базовые формы, `Tooltip` | 8 позиций + `Tooltip`, `--profile android` |
| M3 | 10.5–14.5 | Составные формы | 6 позиций, `SplitButton.Menu` поверх `Menu` API |
| M4 | 14.5–20 | `List`, `DataTable`, `AutoComplete`, тема `TreeView` | виртуализация 100k строк, сортировка, resize, AOT-чисто |
| M5 | 20–26 | Навигация, `Scaffold`, `SideSheet` | 9 позиций, Android-смоук, back-жест |
| M6 | 26–31 | Оверлеи | 7 позиций, a11y-аудит оверлеев, focus trap |
| M7 | 31–35 | Жесты и медиа | долгий тап, drag, инерция, отмена жеста |
| M8 | 35–39 | Пикеры | календарь, диал-циферблат, диапазон, локали |
| M9 | 39–42.5 | Expressive | toolbar, fab menu, loading, морф-формы |
| M10 | 42.5–45 | Динамический цвет | seed → палитра, 14 схем, уровни контраста |
| M11 | 45–47.5 | Мобильный проход, RTL, плотность, перф | профиль без регрессий, голдены 3 DPI |
| M12 | 47.5–49.5 | Релиз-инжиниринг | 1.0.0, AOT-бинарь, подпись, release notes |

**49.5 недель** на одного разработчика с буфером. Двумя разработчиками (потоки «данные» M4 и «навигация» M5, затем «жесты» M7 и «пикеры» M8, затем «Expressive» M9 и «цвет» M10) — **32–33 недели**.

Честно: это цена полного покрытия. 49 контролов при полном DoD — это ~0.8 недели на контрол, включая голдены, a11y, документацию и AOT-проверку.

## 4. Definition of Done для контрола

1. `ControlTheme` + шаблон, все состояния: enabled, hovered, focused, pressed, dragged, disabled, error, RTL.
2. Свойства с XML-doc и записью в `api.json`.
3. `DefaultVariant`/`Size` через псевдоклассы, без style-классов.
4. Headless-тесты: свойства, клавиатура, фокус, валидация, `Command`, тач.
5. Голдены: light/dark × Compact/Standard × 1.0/2.0 DPI, RTL.
6. A11y: `AutomationPeer`, роль, имя, состояние; проверка скринридером.
7. Сниппет, скомпилированный из Gallery.
8. Правила анализатора, если применимы.
9. Строка в `docs/api-mapping.md`.
10. Ни одного числового литерала в шаблоне.
11. Ноль предупреждений `IL2xxx`/`IL3xxx` и зелёный AOT-смоук.

## 5. Волны поставки

Объём не сокращается, но отгружается волнами — так риск «доделаем всё к финалу» не накапливается:

| Волна | Что входит | Что проверяет |
|---|---|---|
| `0.5-preview` | M0–M3 | архитектура тем, вариантов, плотности, AOT — подтверждена |
| `0.7-preview` | + M4–M6 | данные, навигация, оверлеи на реальных приложениях |
| `0.9-preview` | + M7–M10 | жесты, пикеры, Expressive, динамический цвет |
| `1.0.0` | всё, M11–M12 | полный DoD, релизные критерии |

Каждая волна — полноценный NuGet-пакет с документацией и `llms.txt`, а не «ночная сборка».

## 6. Риски

| Риск | Вероятность | Митигация |
|---|---|---|
| Ripple/state layer на Avalonia 12 | высокая | прототип в M0–M1 |
| `TextField` не собирается из `TextBox` | высокая | прототип в первый день M2; иначе свой `TextField` |
| `DataTable` и виртуализация | высокая | отдельная модель `DataColumn`/`DataRow`, профилирование в M4; `DataGrid` не используем намеренно |
| Оверлеи после переделки `Popup`/`OverlayLayer` в v12 | средняя | API-разведка в M0 |
| Carousel и инерция на touch | средняя | headless-тач + профиль Android |
| Спека Expressive меняется | средняя | фиксируем версию спеки для M9 отдельным документом |
| Взрыв матрицы голденов | высокая | полная матрица только для M1–M3, остальным — 2 плотности |
| 50 недель при полном объёме | высокая | волны `0.5/0.7/0.9`, второй разработчик с M4 |
| net11.0 сужает потребителей | низкая | осознанно; multi-target при необходимости |

## 7. Критерии релиза 1.0

- 49 контролов + 16 переопределённых типов проходят общий DoD.
- Голдены зелёные на Windows и Linux, мобильный профиль в headless.
- Android-смоук проходит; iOS вне скоупа.
- Gallery публикуется как Native AOT, снимает PNG, совпадающие с эталоном.
- Ноль `IL2xxx`/`IL3xxx` во всей цепочке зависимостей.
- A11y-аудит без блокеров; клавиатурная навигация в каждом интерактивном контроле.
- `api.json`, `llms.txt`, сниппеты и XML-doc покрывают 100% публичного API.
- Динамический цвет: 14 схем, оба уровня контраста, переключение без перезапуска.
- `dotnet new mavui` даёт работающее приложение.

## 8. Первый день

1. Solution, `Directory.Build.props`, CI, `IsAotCompatible` + анализаторы с первого коммита.
2. `MavUI.Tokens`: `tokens.json` → `Colors.*.axaml`, `Typography.axaml`.
3. `MavTheme : IStyle` + `Sizing.Compact/Standard/Comfortable.axaml`.
4. `Gallery --profile android` + AOT-смоук по метке (пустое окно достаточно).
5. Прототип `Ripple`.
6. Прототип `Button.Variant` → псевдокласс → селектор.
7. Первый голден: кнопка, light, 1.0 DPI.
