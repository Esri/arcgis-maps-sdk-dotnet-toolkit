# Windows pilot: WPF Legend

## Scope

This optional example exercises the default WPF Legend templates and sample.
Apply the parent skill directly to the requested control; running Legend first
is not required. LayerLegend is different and is not validated by this example.

Files:

- `src\Toolkit\Toolkit.WPF\UI\Controls\Legend\Legend.Theme.xaml`
- `src\Samples\Toolkit.SampleApp.WPF\Samples\Legend\LegendSample.xaml`
- `src\Toolkit\Toolkit.WPF\Internal\TextScaledFontSizeExtension.cs`

## Reproduction and isolated checks

1. Load the actual default templates with representative layer, sublayer, and symbol descriptions: short text, long sentences, multiline text, and a long unbroken word. Use an STA host with a Dispatcher; load into a test window where the scenario needs a presentation source.
2. Exercise 250- and 320-unit widths at 100% and 200% after the fix. Run the same checks before editing if needed to establish the cause. Intermediate or maximum factors are supplemental. Use the correct framework's logical units; these are layout regression cases, not an automatic mapping of WCAG's CSS viewport.
3. Assert the effective font size follows the base size exactly once, text is constrained to the available width, labels grow vertically, and symbols do not overlap labels. Check empty data and custom-template compatibility.
4. Constrain the sample height and verify enlarged action captions can scroll into view and retain keyboard focus and accessible names.
5. Exercise a scale change on an already displayed instance. A simulated binding input can isolate the layout, but must not be presented as proof of Windows event delivery.

Two common failures this pilot targets:

- Fixed WPF font sizes ignore accessibility text size even in a DPI-aware application.
- A horizontal StackPanel can defeat wrapping by giving the text unlimited width.

Use existing toolkit scaling for explicit label sizes when they do not
already scale. For inherited text, check the host's effective size first.
If it needs scaling, apply it once at an ancestor, not at every descendant.
Prefer a constrained star text column beside the symbol.

## Real Windows check

Follow the [shared verification contract](../../references/accessibility-verification.md)
for per-run approval. Once approved, save the original text setting and display
scale, and automate **Settings > Accessibility > Text size** using available native UI
automation. A live pre-change baseline is optional. After the fix, use a
focused live check at 100% and 200% to verify Windows integration. Keep the
sample open for live changes and check startup at the enlarged setting separately.

Verify setting readback, computed font sizes, text/clip bounds, reflow, and action
reachability without restarting. Exercise Tab/Shift+Tab and activation, inspect
native names/state and focus visibility, and use the theming skill for affected
contrast checks. Restore and read back the exact original setting in guaranteed
cleanup, including failure/cancellation, and confirm the app returns to baseline.

Do not change settings without per-run permission or use synthetic registry
updates. If supported automation is unavailable, run isolated checks and mark
real-system delivery pending rather than requiring the user to test manually.
Do not operate Narrator or infer speech from native names. Record whether the
real service-backed sample was exercised.

## Evidence boundaries

Record separately:

- Effective font-size and layout assertions.
- Real startup system setting versus live setting-change delivery.
- Keyboard/UI Automation checks versus actual Narrator output.
- Normal theme versus high-contrast visual/contrast checks.
- Default templates versus custom templates.

Do not certify complete accessibility if any of these are pending. In particular, a passing font-size assertion cannot establish focus contrast, screen-reader usability, or all-platform support.
