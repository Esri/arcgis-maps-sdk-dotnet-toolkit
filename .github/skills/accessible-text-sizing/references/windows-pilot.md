# Windows pilot: WPF Legend

## Scope

Exercise the default WPF Legend templates and its sample before applying this skill to additional controls. LayerLegend is a different control; do not treat this pilot as its validation.

Files:

- `src\Toolkit\Toolkit.WPF\UI\Controls\Legend\Legend.Theme.xaml`
- `src\Samples\Toolkit.SampleApp.WPF\Samples\Legend\LegendSample.xaml`
- `src\Toolkit\Toolkit.WPF\Internal\TextScaledFontSizeExtension.cs`

## Reproduction and isolated checks

1. Load the actual default templates with representative layer, sublayer, and symbol descriptions: short text, long sentences, multiline text, and a long unbroken word.
2. Exercise 250- and 320-unit widths at factors 1, 1.25, 1.5, 1.75, 2, and 2.25. Use the correct framework's logical units; these are layout regression cases, not an automatic mapping of WCAG's CSS viewport.
3. Assert the effective font size follows the base size exactly once, text is constrained to the available width, labels grow vertically, and symbols do not overlap labels. Check empty data and custom-template compatibility.
4. Constrain the sample height and verify enlarged action captions can scroll into view and retain keyboard focus and accessible names.
5. Exercise a scale change on an already displayed instance. A simulated binding input can isolate the layout, but must not be presented as proof of Windows event delivery.

Two common failures this pilot targets:

- Fixed WPF font sizes ignore accessibility text size even in a DPI-aware application.
- A horizontal StackPanel can defeat wrapping by giving the text unlimited width.

Use existing toolkit scaling for explicit label sizes. Scale inherited sample text at one ancestor, not at every descendant. Prefer a constrained star text column beside the symbol.

## Real Windows check

Have the user operate **Settings > Accessibility > Text size**. Record the initial setting and display scale. Keep the sample open while applying intermediate sizes, 200%, and the available maximum (Windows commonly exposes 225%).

Verify labels and action captions update without restarting, stay readable, and remain reachable when the pane/window shrinks. Exercise Tab/Shift+Tab, activation, Narrator names/state, focus visibility, and high contrast. The user restores their original setting afterward.

Do not change the user's settings, use synthetic registry updates, or require magnification as the only way to resize text. An offline fixture is useful for repeatable layout checks; also record whether the real service-backed sample was exercised.

## Evidence boundaries

Record separately:

- Effective font-size and layout assertions.
- Real startup system setting versus live setting-change delivery.
- Keyboard/UI Automation checks versus actual Narrator output.
- Normal theme versus high-contrast visual/contrast checks.
- Default templates versus custom templates.

Do not certify complete accessibility if any of these are pending. In particular, a passing font-size assertion cannot establish focus contrast, screen-reader usability, or all-platform support.
