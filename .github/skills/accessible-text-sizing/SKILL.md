---
name: accessible-text-sizing
description: Audit, fix, and verify system text sizing and readable layouts in WPF, WinUI, and .NET MAUI controls and samples. Use for accessibility font scaling, Dynamic Type, large text, clipped labels, wrapping, reflow, or text-spacing issues.
---

# Accessible text sizing

Make text follow the user's system settings without losing content or functionality. Font scaling alone is not sufficient: verify the rendered layout and interaction.

Read the [shared verification contract](../references/accessibility-verification.md)
for automated checks, per-run settings permission, restoration, and evidence limits.

## 1. Establish a bounded scope

- Identify the control, sample, platforms, and allowed changes. Start with one representative control when piloting this skill.
- Inspect repository instructions, existing helpers, templates, generated text, and related tests before editing. Preserve user-owned changes.
- Separate system text size, display/DPI scaling, application zoom, and magnification. Record each independently.
- Automate isolated checks and, with per-run permission, real system-setting checks
  using the shared contract. Do not change settings without that permission.

## 2. Trace the actual text-sizing mechanism

Inventory layer and item labels, captions, buttons, input text, error/loading/empty states, popups, and code-generated text. Check inherited font sizes and custom templates, not only explicit `FontSize` attributes.

### WPF

- Reuse `src\Toolkit\Toolkit.WPF\Internal\TextScaledFontSizeExtension.cs` for explicit base sizes: `{internal:TextScaledFontSize FontSize=14}`. Use its `SetFontSize` helper for code-created text when appropriate.
- Verify a binding follows `Windows.UI.ViewManagement.UISettings.TextScaleFactor` at startup and after changes. WPF DPI awareness alone does not implement Windows accessibility text scaling.
- Keep runtime updates on the owning UI thread. Do not duplicate subscriptions or multiply an already scaled inherited value.

### WinUI

- Inspect native text scaling and `IsTextScaleFactorEnabled` on applicable controls. Prefer native behavior; prove a gap before adding a multiplier.
- Check custom templates, fixed row heights, icon-plus-caption layouts, and code-generated text. Preserve `x:Bind`/`TemplateBinding` conventions and AOT compatibility.

### .NET MAUI

- Inspect `FontAutoScalingEnabled`, inherited styles, and native handlers on each actual target. Preserve coded bindings and AOT compatibility.
- Android: verify system font scaling with native scalable text units and configuration changes. Do not treat display density as font scale.
- iOS: verify Dynamic Type, including accessibility categories, and runtime content-size changes. Categories need not be a linear multiplier.
- Mac Catalyst: verify the settings and native font behavior actually exposed by the target OS/framework. Document unavailable settings rather than inventing an equivalent.
- Windows: verify the WinUI-backed text behavior independently from WPF.
- Do not disable native scaling to make a layout fit or apply a second scale to an already scaled native font.

For untested platform APIs, verify current official platform documentation and repository prior art before changing code.

Platform references: [Windows text scaling](https://learn.microsoft.com/en-us/windows/apps/develop/input/text-scaling) and [.NET MAUI fonts](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/fonts).

## 3. Fix the layout, not just the font

- Use finite-width text containers, Auto/star grid sizing, wrapping, and content-driven heights.
- A horizontal StackPanel can measure text at infinite width: `TextWrapping=Wrap` alone will not make its labels fit. Constrain the text column and verify the item presenter stretches.
- Audit fixed `Height`, `Width`, maximum sizes, line counts, truncation, clipping, and virtualization assumptions. Keep useful minimum sizes and preserve symbol/icon alignment.
- Support vertical scrolling when content exceeds the available height. Avoid requiring horizontal scrolling to read every line of ordinary text.
- Do not use Viewbox shrinking, forced small fonts, ellipsis, clipping, or hover-only tooltips as a substitute for readable expanded text. If full content needs disclosure, it must be discoverable and keyboard/screen-reader accessible.
- Keep app-defined glyph icons separate from text-scaling decisions. Verify icons and controls remain visible and operable.
- Preserve public customization, localized content, bindings, normal-size appearance, and pointer/keyboard behavior.

## 4. Apply native-software accessibility guidance

Use [WCAG2ICT](https://www.w3.org/TR/wcag2ict/) to interpret [WCAG 2.2](https://www.w3.org/TR/WCAG22/) for native software. This is an engineering audit, not a conformance certification.

| Criterion | Check |
| --- | --- |
| 1.4.4 Resize Text | 200% text size and intermediate settings without content/function loss; also test the supported OS maximum. |
| 1.4.10 Reflow | Narrow effective viewports without two-dimensional text scrolling. Record native unit mapping; CSS pixels are not physical pixels. Maps/diagrams can require two dimensions, but adjacent labels are not automatically exempt. |
| 1.4.12 Text Spacing | Where supported, test overrides together: line height 1.5, paragraph spacing 2, letter spacing 0.12, word spacing 0.16 times font size. These are override tests, not mandatory defaults. Record unsupported native properties and applicability. |
| 1.4.3 Contrast | Check text contrast, generally 4.5:1, or 3:1 for qualifying large text. Do not assume accessibility scaling excuses poor contrast at the default size. |
| 1.4.11 Non-text Contrast | Check essential controls and focus/state indicators, generally 3:1 against adjacent colors. Preserve system high-contrast colors. |
| 2.1.1, 2.4.7, 2.4.11 | All controls remain keyboard operable; focus is visible and not entirely obscured by author-created content after resizing. |
| 2.5.8 Target Size | Inspect interactive targets, spacing, and exceptions; document native unit mapping instead of copying CSS measurements blindly. |
| 4.1.2 Name, Role, Value | Inspect native names, roles, and state after resizing; reader speech/navigation remain untested. |

References: [resize text](https://www.w3.org/WAI/WCAG22/Understanding/resize-text.html), [reflow](https://www.w3.org/WAI/WCAG22/Understanding/reflow.html), [text spacing](https://www.w3.org/WAI/WCAG22/Understanding/text-spacing.html).

## 5. Automated verification

1. Reproduce against the real control/templates with representative long,
   multiline, localized, and unbroken labels, empty content, symbols, and finite
   narrow/resized viewports. Prefer offline data for isolated layout checks;
   exercise the normal service-backed host separately where relevant.
2. Automate an isolated scale matrix through the production scaling mechanism:
   baseline, intermediate sizes, 200%, and the supported maximum. Percent-based
   examples are 100%, 125%, 150%, 175%, and 200%; use native Dynamic Type categories
   on Apple platforms rather than inventing percentage equivalents. Record values
   actually supported. Label beyond-OS-range stress inputs as simulation only.
3. Assert computed sizes follow the expected framework mapping exactly once.
   Measure text extent, arranged/clip bounds, finite width, wrapping, vertical
   growth, and overlap with icons/actions. A full Text property or UIA name alone
   does not establish that all text is rendered. Scroll to the last item/action
   and verify it remains visible and operable with native input where available.
   Inspect rendered evidence where layout metrics cannot establish clipping.
4. On an already displayed instance, change the isolated scale and repeat the
   affected layout, focus, editing, and activation assertions. Include default
   and representative caller templates. Cross-check contrast only for affected
   text/state pairs using `accessible-theming`, not a full unrelated theme audit.
5. Discover the available native automation for each requested Windows, Android,
   iOS, or Mac Catalyst target. With permission for this run, automate real text
   settings using the shared restoration protocol. Verify setting readback,
   effective app text sizes, runtime reflow, and startup behavior. If the route
   is unsupported or permission is declined, retain the isolated results and
   mark OS notification/integration checks pending with the exact reason.
6. Add focused regressions and build the affected head/sample for code changes.
   Suggest skill improvements separately; edit skills only when requested.

The [WPF Legend example](references/windows-pilot.md) illustrates this protocol;
it is not a prerequisite or evidence that other controls/platforms passed.

## Report

Use the shared results format. Include native scale/category, effective font
sizes, DPI/viewport, layout measurements, input outcomes, and settings-restoration
result. Separate isolated layout evidence from real OS event delivery and mark
reader speech/navigation untested.
