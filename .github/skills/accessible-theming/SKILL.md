---
name: accessible-theming
description: Audit, fix, and verify system-aware light, dark, and high-contrast appearance in WPF, WinUI, and .NET MAUI toolkit controls and samples. Use for theming, contrast themes, Increase Contrast, system colors, unreadable states, or WCAG color-contrast issues.
---

# Accessible theming and high contrast

Make every part of a control readable and operable in the user's system appearance.
Prefer native semantic colors and existing theme resources over fixed colors.
Dark appearance is not the same as high contrast. Using a system resource alone
does not prove that the rendered foreground/background pair meets contrast requirements.

Read the [shared verification contract](../references/accessibility-verification.md)
for automated checks, per-run settings permission, restoration, and evidence limits.

## 1. Establish scope and platform expectations

- Identify the control, sample, target platforms, supported OS versions, and allowed
  changes. Inspect repository instructions and preserve user-owned changes.
- This repository's WPF controls support normal appearance and Windows contrast
  themes; do not introduce or require WPF dark-theme support for this work.
- WinUI and .NET MAUI controls should support light, dark, and the contrast settings
  exposed by each target OS. Windows contrast themes, Apple Increase Contrast, and
  Android contrast settings are not interchangeable APIs or palettes.
- Follow system settings by default, both at startup and while the control is open.
  Preserve an intentional host application's theme override outside contrast mode;
  do not let an ordinary light/dark choice suppress system contrast adaptation.
- Automate isolated palette checks and, with per-run permission, real settings
  changes using the shared contract. Do not alter system appearance without that
  permission or treat a test palette as proof of OS theme-change delivery.

## 2. Inventory the entire control

Trace default styles, merged dictionaries, data/control templates, native handlers,
code-created views, generated rich text, and runtime state changes. Inspect the
actual visual tree, not just the root Background and Foreground.

| Area | Include in the audit |
| --- | --- |
| Text | Titles, captions, secondary text, placeholders, input/selected text, links, validation, errors, empty/loading states, and generated content |
| Surfaces | Root and nested panels, cards, alternating rows, text boxes, lists, tooltips, menus, flyouts, popups, sheets, and overlays |
| Graphics | Font glyphs, FontImageSource, vector fills/strokes, essential icons, borders, dividers, progress indicators, and selection marks |
| Interaction | Normal, hover/pointer-over, pressed, selected/checked, expanded, disabled, keyboard focus, and focused/unfocused selection |
| Content | Attachments, media captions, charts, pagination, source selectors, filters, and dynamically added or recycled items |

Audit hardcoded names/hex colors, opacity, gradients, animations, local values,
cached brushes, image assets, and transparency over maps/images. A transparent
background is not a guaranteed readable surface. Give control chrome an appropriate
system-colored backing in contrast mode.

Do not communicate errors, selection, links, or state through hue alone. Preserve
text, shapes, underlines, borders, or other visible cues and accessibility semantics.
Do not recolor user imagery or map symbology indiscriminately; document any essential
content exception narrowly. Adjacent captions, controls, and focus indicators are
not exempt merely because the control contains a map or photograph.

## 3. Reuse repository mechanisms

Read the relevant references below before implementing. They are prior art, not a
certified list of accessible controls; inspect their limitations and measure the
result. Do not copy hardcoded colors, reduced opacity, or legacy bindings blindly.

### WPF: system brushes and contrast-aware templates

- Use dynamic system resources so changes to the active contrast palette propagate:
  `{DynamicResource {x:Static SystemColors.WindowBrushKey}}` for a window surface
  paired with `WindowTextBrushKey`; `ControlBrushKey` with `ControlTextBrushKey`
  for control surfaces; `HighlightBrushKey` with `HighlightTextBrushKey` for
  highlighted content. Use `GrayTextBrushKey` for genuinely disabled content.
  Use the appropriate system link color for links and verify it against its surface.
- Prefer brush keys for brush properties. For a Color property, use the matching
  dynamic color key. Do not capture `SystemColors` once in a new fixed brush.
  Code-created dependency properties can use `SetResourceReference`.
- Reuse `src\Toolkit\Toolkit.WPF\Themes\HighContrast.xaml` styles:
  `ToolkitHighContrastTextBlock`, `ToolkitHighContrastButtonStyle`,
  `ToolkitHighContrastListViewStyle`, and `ToolkitHighContrastListBoxItemStyle`
  where applicable. Merge the dictionary and preserve existing style inheritance.
- Use the established `{Binding Path=(SystemParameters.HighContrast)}` triggers
  when normal appearance needs separate values. Restore normal appearance when
  contrast mode is turned off.
- Updating an outer button/list brush may not update a template's inner border or
  its hover/pressed animations. Inspect dependency-property precedence: local values
  can override style triggers, and state backgrounds must change with foregrounds.
- Let nested text and glyphs inherit the current state foreground where possible;
  bind vector Fill/Stroke to that foreground rather than an unrelated fixed brush.
  Highlighted descendants must use highlight text, not ordinary window text.
- Preserve visible keyboard focus when replacing templates. Keep updates on the
  owning dispatcher; avoid duplicate or leaking settings subscriptions.

References:

- `src\Toolkit\Toolkit.WPF\UI\Controls\OrientedImagery\OrientedImagery.Theme.xaml`
  and `Paginator.Theme.xaml`: paired state colors, glyph inheritance, and contrast
  triggers that separate ordinary hover colors from system contrast colors.
- `src\Toolkit\Toolkit.WPF\UI\Controls\SearchView\SearchView.Theme.xaml`:
  system-color-backed brushes and custom button/list states; audit remaining
  literal colors, opacity, and animation precedence.
- `src\Toolkit\Toolkit.WPF\UI\Controls\BookmarksView\BookmarksView.Theme.xaml`:
  native list/item presentation and public item customization. Verify inherited
  defaults and list selection/focus; absence of custom colors is not a contrast test.
- `src\Toolkit\Toolkit.WPF\UI\Controls\PopupViewer\PopupViewer.Theme.xaml`:
  shared contrast styles, field rows, captions, attachments, and navigation.

### WinUI: native theme resources and explicit contrast mappings

- Prefer appropriate native semantic brushes consumed through `{ThemeResource ...}`.
  Where custom resources are necessary, define matching keys in `Default` (dark
  fallback), `Light`, and `HighContrast` theme dictionaries.
- In `HighContrast`, map semantic roles to dynamic system colors, for example
  `SystemColorWindowColor` with `SystemColorWindowTextColor`, and
  `SystemColorHighlightColor` with `SystemColorHighlightTextColor`.
  Use `SystemColorGrayTextColor` for disabled content and the appropriate system
  link/button roles where needed. Never assume contrast mode means white on black.
- Update visual-state setters, focus brushes, borders, icons, and popup resources,
  not just the default setters. Do not assume a normal-theme resource resolves to
  a useful contrast-mode value; inspect its actual resolved brush.
- Avoid opacity-based dimming of meaningful content in contrast mode. Existing
  Oriented Imagery resources use full opacity for contrast-mode state content.
- Preserve native high-contrast adjustment unless there is a specific demonstrated
  reason to change it. Scope `HighContrastAdjustment="None"` narrowly and verify
  the replacement system-aware rendering for every affected child/state; never
  disable adjustment broadly just to preserve branding or hide a defect.
- Preserve `x:Bind`/`TemplateBinding` and AOT compatibility. Do not add a parallel
  theme subscription system when native resource reevaluation already suffices.

References (under `src\Toolkit\Toolkit.WinUI\UI\Controls\`):

- `OrientedImagery\OrientedImagery.Theme.xaml`: light/dark/contrast role dictionaries,
  state brushes, borders, pagination, overlays, and contrast-specific opacity.
- `SearchView\SearchView.Theme.xaml`: system mappings for query, source selection,
  suggestions, results, accent actions, and pointer states.
- `BookmarksView\BookmarksView.Theme.xaml`: native ListView and overridable item
  templates; verify selected, hovered, and focused item content.
- `PopupViewer\PopupViewer.Theme.xaml`: themed field rows, dividers, nested content,
  and media; investigate rather than blindly copy adjustment opt-outs.

### .NET MAUI: theme bindings plus platform contrast settings

- Use native semantic colors where accessible through the target framework/handler.
  For ordinary light/dark appearance use existing dynamic resources, AppThemeBinding,
  `SetAppThemeColor`, or `SetAppTheme`. Light/dark binding alone does not implement
  accessibility contrast adaptation.
- Reuse `src\Toolkit\Toolkit.Maui\Internal\HighContrastTheme.cs`,
  `HighContrastThemeExtensions.cs`, and `HighContrastColors.cs`. Use
  `SetHighContrastColor` for color/brush properties and `CreateHighContrastSetter`
  for applicable styles, with the correct `HighContrastColorRole`.
- Pair `Foreground` with `Background`, and `HighlightForeground` with `Highlight`.
  Apply roles to labels, shapes, FontImageSource, nested surfaces, and state marks,
  not just VisualElement.BackgroundColor. Do not overwrite a contrast binding later
  with `SetAppThemeColor` or a local color during an ordinary state/theme update.
- The helper already centralizes theme/settings notifications and dispatches refresh
  to the main thread. Reuse it instead of creating per-element global subscriptions.
  For native event wiring, handle unload/reload and handler recreation without
  duplicate listeners or retained control instances.
- Windows: use the user-selected contrast palette. Inspect
  `HighContrastTheme.Windows.cs` and SearchView's Windows companion for settings
  changes, theme precedence, and native view updates.
- iOS and Mac Catalyst: inspect `HighContrastTheme.iOS.cs` for Increase Contrast
  notifications. The current helper uses a theme-dependent black/white contrast
  fallback, not a Windows-style system palette. Prefer native semantic colors
  where available; verify the settings and behavior on each actual target.
- Android: inspect `HighContrastTheme.Android.cs`. Current contrast monitoring is
  version-gated: contrast changes on API 34+, high-contrast text on API 36+.
  Do not use hidden APIs or claim older targets are covered automatically.
  The current helper uses a theme-dependent black/white fallback when enabled.
- Verify requested app theme, contrast setting, and native handler state separately
  on Windows, Android, iOS, and Mac Catalyst. Report missing APIs/settings rather
  than inventing equivalence or claiming all platforms passed.
- Preserve coded bindings and AOT compatibility for new application-data bindings.

References:

- `src\Toolkit\Toolkit.Maui\OrientedImageryViewer\`: appearance, sheets, toolbar,
  Windows native resource dictionaries, and runtime color updates.
- `src\Toolkit\Toolkit.Maui\SearchView\`: dynamic color resources and platform
  companions. Its Windows contrast wiring is not evidence of mobile coverage.
- `src\Toolkit\Toolkit.Maui\BookmarksView\BookmarksView.cs`: native CollectionView
  item presentation; inspect handler selection/focus and custom templates.
- `src\Toolkit\Toolkit\UI\Controls\PopupViewer\`: MAUI companions for contrast-aware
  captions, fields, attachments, navigation, glyphs, and nested surfaces.

## 4. Measure WCAG contrast, not just resource usage

Use [WCAG 2.2](https://www.w3.org/TR/WCAG22/) with
[WCAG2ICT](https://www.w3.org/TR/wcag2ict/) for native software interpretation.
This workflow provides engineering evidence, not conformance certification.

| Criterion | Required check |
| --- | --- |
| 1.4.3 Contrast (Minimum), AA | Text/images of text at least 4.5:1; qualifying large text at least 3:1 |
| Large-text qualification | At least 18 pt regular or 14 pt bold, or equivalent; record actual native font units, size, and weight rather than treating every 14-unit font as large |
| 1.4.11 Non-text Contrast, AA | Visual information necessary to identify controls/states and meaningful graphics at least 3:1 against adjacent colors |
| 1.4.1 Use of Color, A | Meaning and state are not conveyed by color alone |
| 2.4.7 / 2.4.11, AA | Keyboard focus is visible and not entirely obscured by author-created content |
| 1.4.6 Contrast (Enhanced), AAA | If explicitly requested: at least 7:1 normal text and 4.5:1 large text; do not mislabel these as AA requirements |

- Test every applicable state in light, dark, and contrast modes, not only the
  mode intended for low-vision users. A passing high-contrast palette does not
  excuse failing normal-mode contrast.
- Resolve effective foreground/background colors at runtime, including alpha
  compositing, parent opacity, inherited resources, overlays, and state animations.
  Record both colors, the surface/state, and the unrounded computed ratio.
- Calculate contrast using the WCAG sRGB relative-luminance method in
  [Technique G18](https://www.w3.org/WAI/WCAG22/Techniques/general/G18).
  Compare full-precision values with the threshold; 4.499:1 fails 4.5:1.
  Do not use anti-aliased glyph-edge pixels as the nominal foreground color.
- For gradients, images, or variable backdrops, check the least-contrasting relevant
  area or supply a reliable backing surface. Visually inspect thin strokes as well.
- Disabled/inactive components and purely decorative content have specified
  exceptions; record their applicability. Secondary text, placeholders, and
  unselected-but-enabled controls are not disabled-content exceptions.
- Preserve user-chosen system contrast colors, including custom palettes. Do not
  replace a low-contrast user selection with a hardcoded palette or guarantee ratios
  for every possible user palette. Distinguish application-authored failures from
  user palette choices and unmodified native appearance; document exceptions narrowly.

## 5. Automated verification

1. Reproduce the problem with representative offline content and the real control
   templates. Include nested popups and generated content, not a parallel mock UI.
2. Automate isolated checks through the existing production theme mechanism for
   applicable normal appearance and contrast modes. On Windows, cover light- and
   dark-background contrast palettes plus a custom role palette. On Android,
   iOS, and Mac Catalyst, use their actual supported contrast model, not assumed
   Windows roles. Where injection is unavailable, report the gap rather than
   adding production bypasses. Verify startup, live transitions on the same
   instance, palette changes, and restoration to prior appearance.
3. For each requested platform, discover supported device/emulator or Settings UI
   automation. With permission for this run, change real appearance/contrast
   settings using the shared restoration protocol. Read back the selected mode
   and palette/contrast value, assert resolved application colors/state updates,
   and verify startup separately. Restore exact original settings and app
   appearance even after failures. Unsupported or declined real-settings checks
   remain pending; do not require manual testing to finish supported checks.
4. Open menus/flyouts before and after switching; add/recycle list items, change
   selection, show errors/loading/empty states, and reopen/retemplate the control.
   Check for stale brushes, missing borders/icons, lost focus, and reset user styles.
5. Exercise keyboard focus, hover, press, selection, disabled states, and touch
   where applicable. Verify focus and selection remain distinguishable together.
   Inspect native accessible names, roles, and states when templates/handlers
   change. Reader speech/navigation are not verified by these checks.
6. Preserve public templates, brushes, and style customization. Test defaults and
   representative overrides separately; do not silently replace host-set values.
7. Automate assertions for effective foreground/background, opacity/compositing,
   state indicators, borders, and glyphs using runtime-resolved values. Calculate
   and assert the full-precision ratios in section 4 for each affected state.
   A resource-key assertion or screenshot alone is insufficient; report pairs
   that cannot be measured reliably instead of declaring them passed. Use scoped
   rendered evidence to check gradients, variable surfaces, and thin indicators.
8. Add focused regressions for changed resource/state behavior and runtime updates,
   and build the affected head/sample. Include affected enlarged-text layouts
   using `accessible-text-sizing`; do not expand into an unrelated sizing audit.

Use the shared results format. Include platform/control part, actual OS/app mode,
palette/contrast value, interaction state, resolved color pair, measured ratio,
applicable threshold/exception, and settings-restoration result. Distinguish
isolated palette behavior from real OS integration; reader output remains untested.

## Official references

- [Windows contrast themes and system color pairing](https://learn.microsoft.com/en-us/windows/apps/design/accessibility/high-contrast-themes)
- [WPF dynamic resource behavior](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/dynamicresource-markup-extension)
- [.NET MAUI system theme changes](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/system-theme-changes)
- [WCAG text contrast](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html)
- [WCAG non-text contrast](https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html)

Verify official platform documentation and existing repository code before using
an unfamiliar API. For font scaling and reflow, also use the `accessible-text-sizing`
skill; improving contrast must not break enlarged text or readable layouts.
