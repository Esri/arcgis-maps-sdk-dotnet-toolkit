---
name: accessible-text-sizing
description: Audit, fix, and verify system text sizing and readable layouts in WPF, WinUI, and .NET MAUI controls and samples. Use for accessibility font scaling, Dynamic Type, large text, clipped labels, wrapping, reflow, or text-spacing issues.
---

# Accessible text sizing

Make text follow the user's system settings without losing content or functionality. Font scaling alone is not sufficient: verify the rendered layout and interaction.

Follow the [shared audit and fix workflow](../references/accessibility-verification.md).
Record system text size, display/DPI scaling, application zoom, and magnification
independently so a change in one is not mistaken for another.

## Inventory every text source

Before runtime checks or production edits, trace every user-visible text
source to where it is rendered. Start at the host's control declaration or
construction and follow:

- XAML, styles, control and data templates, nested controls, and caller
  customization used by the host.
- Code-behind, shared and platform code, native handlers, and text assembled
  by formatters, converters, or bindings. Include localized resource keys and
  data-bound names and values, not just literal strings.
- Conditional surfaces and states: tabs, popups, inspectors, generated and
  virtualized rows, input values and placeholders, progress, empty states,
  warnings, and errors.

Use the shared coverage table to record each source (file and symbol, resource
key, or binding), the rendering element or template, where its effective font
size comes from, its layout constraints, and the route/data needed to expose it.
Account for every source; group them only when they use the same rendering
template, font inheritance and scaling, layout constraints, and assertions.
Identify glyph-only icons and accessibility-only strings separately: they
are not visible text-sizing targets.

## Text-sizing mechanisms

### WPF

- Reuse `src\Toolkit\Toolkit.WPF\Internal\TextScaledFontSizeExtension.cs` for explicit base sizes: `{internal:TextScaledFontSize FontSize=14}`. Use its `SetFontSize` helper for code-created text when appropriate.
- Verify a binding follows `Windows.UI.ViewManagement.UISettings.TextScaleFactor` at startup and after changes. WPF DPI awareness alone does not implement Windows accessibility text scaling.
- Keep runtime updates on the owning UI thread. Do not duplicate subscriptions or multiply an already scaled inherited value.
- Prefer existing STA checks of the production control with a Dispatcher for layout and binding assertions. Use a loaded test window when a popup, focus, or virtualization depends on a presentation source.

### WinUI

- Inspect native text scaling and `IsTextScaleFactorEnabled` on applicable controls. Prefer native behavior; prove a gap before adding a multiplier.
- Check custom templates, fixed row heights, icon-plus-caption layouts, and code-generated text. Preserve `x:Bind`/`TemplateBinding` conventions and AOT compatibility.
- Use a WinUI app/test host on its UI thread for production-template checks; a WPF STA test does not exercise WinUI.

### .NET MAUI

- Inspect `FontAutoScalingEnabled`, inherited styles, and native handlers on each actual target. Preserve coded bindings and AOT compatibility.
- Android: verify system font scaling with native scalable text units and configuration changes. Do not treat display density as font scale.
- iOS: verify Dynamic Type, including accessibility categories, and runtime content-size changes. Categories need not be a linear multiplier.
- Mac Catalyst: verify the settings and native font behavior actually exposed by the target OS/framework. Document unavailable settings rather than inventing an equivalent.
- Windows: verify the WinUI-backed text behavior independently from WPF.
- Do not disable native scaling to make a layout fit or apply a second scale to an already scaled native font.
- Exercise the actual target with its native handlers in a platform app/test host. Reuse existing Appium routes where applicable; a passing check on one MAUI target does not cover the others.

For untested platform APIs, verify current official platform documentation and repository prior art before changing code.

Platform references: [Windows text scaling](https://learn.microsoft.com/en-us/windows/apps/develop/input/text-scaling) and [.NET MAUI fonts](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/fonts).

## Layout requirements

- Use finite-width text containers, Auto/star grid sizing, wrapping, and content-driven heights.
- A horizontal StackPanel can measure text at infinite width: `TextWrapping=Wrap` alone will not make its labels fit. Constrain the text column and verify the item presenter stretches.
- Audit fixed `Height`, `Width`, maximum sizes, line counts, truncation, clipping, and virtualization assumptions. Keep useful minimum sizes and preserve symbol/icon alignment.
- Support vertical scrolling when content exceeds the available height. Avoid requiring horizontal scrolling to read every line of ordinary text.
- Do not use Viewbox shrinking, forced small fonts, ellipsis, clipping, or hover-only tooltips as a substitute for readable expanded text. If full content needs disclosure, it must be discoverable and keyboard/screen-reader accessible.
- Keep app-defined glyph icons separate from text-scaling decisions. Verify icons and controls remain visible and operable.
- Preserve public customization, localized content, bindings, normal-size appearance, and pointer/keyboard behavior.

## Native-software accessibility guidance

Use [WCAG2ICT](https://www.w3.org/TR/wcag2ict/) to interpret [WCAG 2.2](https://www.w3.org/TR/WCAG22/) for native software. This is an engineering audit, not a conformance certification.

| Criterion | Check |
| --- | --- |
| 1.4.4 Resize Text | Verify content and functionality at default and enlarged text sizes after a fix, using 100% and 200% where supported or the platform's native settings. |
| 1.4.10 Reflow | Narrow effective viewports without two-dimensional text scrolling. Record native unit mapping; CSS pixels are not physical pixels. Maps/diagrams can require two dimensions, but adjacent labels are not automatically exempt. |
| 1.4.12 Text Spacing | Where supported, test overrides together: line height 1.5, paragraph spacing 2, letter spacing 0.12, word spacing 0.16 times font size. These are override tests, not mandatory defaults. Record unsupported native properties and applicability. |
| 1.4.3 Contrast | Check text contrast, generally 4.5:1, or 3:1 for qualifying large text. Do not assume accessibility scaling excuses poor contrast at the default size. |
| 1.4.11 Non-text Contrast | Check essential controls and focus/state indicators, generally 3:1 against adjacent colors. Preserve system high-contrast colors. |
| 2.1.1, 2.4.7, 2.4.11 | All controls remain keyboard operable; focus is visible and not entirely obscured by author-created content after resizing. |
| 2.5.8 Target Size | Inspect interactive targets, spacing, and exceptions; document native unit mapping instead of copying CSS measurements blindly. |
| 4.1.2 Name, Role, Value | Inspect native names, roles, and state after resizing; reader speech/navigation remain untested. |

References: [resize text](https://www.w3.org/WAI/WCAG22/Understanding/resize-text.html), [reflow](https://www.w3.org/WAI/WCAG22/Understanding/reflow.html), [text spacing](https://www.w3.org/WAI/WCAG22/Understanding/text-spacing.html).

## Scale and reflow checks

1. **On Android and iOS, a live pre-change baseline is required.** Follow the
   [shared mobile target selection and baseline rules](../references/accessibility-verification.md#android-and-ios-target-selection-and-baselines)
   before editing, even if source evidence is clear.
   **On other platforms, a live pre-change baseline is recommended, not
   required for text-sizing fixes.** After completing the source inventory,
   proceed on clear evidence, such as a fixed font size or a measured layout
   constraint. If the cause is uncertain, reproduce the affected path in the
   production template or real host before choosing a fix. This exception does
   not waive another selected skill's baseline requirement.
2. Verify each distinct rendering path in the production control/templates.
   Prefer automated layout checks through the production scaling mechanism
   at **100% and 200%** where supported. Otherwise verify the native default
   and an enlarged accessibility setting, record the actual category or
   value, and do not invent percent equivalents. Test normal and constrained
   widths with representative long, multiline, localized, and unbroken
   content, plus empty content and icons where relevant. Reuse existing tests
   or use direct checks if no test covers the path. Prefer offline fixtures
   for layout checks; exercise the service-backed host where its behavior
   matters. Label beyond-OS-range inputs as simulation only.
3. Assert computed sizes follow the expected framework mapping exactly once.
   Measure text extent, arranged/clip bounds, finite width, wrapping, vertical
   growth, and overlap with icons/actions. At each tested size, verify that
   the active state's text can be read in full and its actions remain reachable,
   including the last item in scrollable content.
   A full Text property or UIA name alone does not establish that the text is
   rendered. Inspect rendered evidence where layout metrics cannot establish
   clipping.
4. On an already displayed instance, change the isolated scale and repeat the
   affected layout, focus, editing, and activation assertions. Include default
   and representative caller templates. Cross-check contrast only for affected
   text/state pairs using `accessible-theming`, not a full unrelated theme audit.
5. When authorized and feasible, run a focused real-settings smoke check per
   affected platform/host. Compare OS readback with effective text sizes and
   reflow on an already-open control and at startup under the enlarged setting.
   Isolated layout evidence does not establish OS-setting delivery. Document
   settings the platform does not expose and mark feasible but unexercised
   checks pending with the missing prerequisite.

The [WPF Legend example](references/windows-pilot.md) illustrates this protocol;
it is not a prerequisite or evidence that other controls/platforms passed.

Reconcile the shared table against the source inventory. Include native
scale/category, effective font sizes, DPI/viewport, layout measurements, input
outcomes, and settings restoration when applicable. Do not claim full
text-sizing verification while distinct rendering paths remain untested.
