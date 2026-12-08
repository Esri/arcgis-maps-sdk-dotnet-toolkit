---
name: accessible-keyboard
description: Audit, fix, and verify keyboard-only accessibility in WPF, WinUI, and .NET MAUI toolkit controls and samples. Use for mouse-only actions, Tab navigation, meaningful focus order, explicit focus management, keyboard traps, shortcuts, or hardware-keyboard support.
---

# Accessible keyboard interaction

Make every action available by mouse or pointer operable using only a keyboard.
Users must be able to enter a control, discover and operate its components, and
leave it in both directions. Use platform-native interaction patterns and a
meaningful focus order; adding every visual element to the Tab sequence is not
accessibility.

Read the [shared verification contract](../references/accessibility-verification.md)
for permissions, automated settings checks, cleanup, and evidence limits.

## 1. Establish scope and expected interactions

- Identify the control, sample, target platforms, supported OS/framework versions,
  and allowed changes. Inspect repository instructions and preserve user-owned
  changes. For skill-authoring requests, change documentation only.
- Before changing keyboard behavior, establish and record a real-keyboard baseline
  for each target being changed, using the existing controls and templates.
  Code inspection, successful builds, and behavior on another platform are not
  substitutes. Fix only demonstrated gaps: leave working native behavior unchanged
  and do not copy handlers or workarounds between platforms without reproducing
  the need. If native verification is unavailable, report the blocker and ask for
  guidance rather than adding speculative keyboard code. Preserve a reproducible
  pre-change state without reverting user-owned edits, and compare the same
  interactions before and after the fix. Include pointer behavior in the baseline
  when changing selection or activation. When attributing a newly reported failure
  to the change, compare that scenario against the preserved baseline where
  feasible; otherwise state that the attribution is inferred, not verified.
- Inventory every pointer action and record its keyboard equivalent, including
  hover-revealed actions, double-click, right-click/context menus, drag/reorder,
  sliders, map/image pan and zoom, media, links, pagination, and dismiss buttons.
  Include default and public custom templates, generated content, and popups.
- Provide equivalent outcomes, not simulated mouse coordinates. Prefer native
  commands and shared action logic so keyboard and pointer paths have the same
  validation, enabled state, errors, and result. Do not remove pointer behavior.
- Establish the intended navigation pattern for each component before editing:
  independent controls normally use Tab; native composite widgets commonly use
  one Tab entry point with arrow-key navigation within the group.
- Record the host controls immediately before and after the toolkit control.
  Control-local navigation must integrate with the application's focus sequence,
  not stop at the toolkit boundary.
- Apply the shared per-run permission/restoration protocol before changing real
  keyboard/accessibility settings. Never change keymaps merely to make a test pass.

## 2. Design a meaningful keyboard contract

Write a small action/key/focus-result matrix for the actual control. Use native
defaults unless a demonstrated gap requires custom handling.

| Interaction | Expected behavior |
| --- | --- |
| Enter and leave | Tab enters from the previous host control and eventually reaches the next; Shift+Tab does the reverse. Nonmodal content never cycles indefinitely. |
| Traverse components | Order follows reading order and task flow, respects layout direction, and skips hidden, collapsed, decorative, and normally disabled elements. Avoid redundant container/child stops. |
| Activate | Native buttons use their platform activation keys, commonly Space and Enter; links and other roles follow their native convention. Activation occurs once, not on both key-down and key-up. |
| Navigate a composite | Follow its native list, tree, toolbar, tab, radio-group, or menu pattern. Use arrows, Home/End, and Page Up/Down where appropriate; keep focus and selection distinct where the pattern requires it. |
| Edit values | Preserve text editing, caret movement, selection, clipboard shortcuts, IME composition, and multiline Enter/Tab behavior. Sliders/spinners expose keyboard increments and limits. |
| Open secondary actions | Context menus, hover actions, tooltips with necessary information, flyouts, and disclosures have a discoverable keyboard route. Use Menu/Shift+F10 where supported. |
| Dismiss or return | Escape/Back or the native equivalent closes the applicable transient surface; a visible keyboard-operable close/cancel route exists. Focus returns to a meaningful target. |
| Manipulate content | Pan, zoom, drag, reorder, and other pointer operations have keyboard alternatives, such as commands or move buttons, without requiring timed keystrokes or a held pointer. |

- Do not add Tab stops to noninteractive elements such as decorative borders,
  layout containers, static labels, or decorative images. Focus the actual
  interactive control, not both its wrapper and its content. Removing a redundant
  keyboard stop must not hide meaningful content from assistive technology or
  remove native text-selection/copy behavior.
- Avoid duplicate Tab stops for the same logical action: if a button and its
  surrounding border, icon, or overlapping control perform the same command,
  expose one keyboard target while preserving pointer operation. For example,
  audit Oriented Imagery pagination so a Previous or Next button does not have
  an additional focusable wrapper doing that same action. Previous and Next are
  distinct actions and must each remain keyboard operable; do not merge them.
- When an audit finds existing unnecessary or duplicate Tab stops in the control
  under review, remove those stops rather than only reporting them or avoiding
  new ones. Remove the redundant keyboard focus target, not the visual element
  or functionality. Verify forward and reverse traversal afterward, preserving
  meaningful accessible content, pointer behavior, and every distinct action.
- Keep all functionality keyboard accessible. WCAG 2.1.1 has a narrow exception
  for functions whose underlying input inherently depends on the movement path;
  dragging, map navigation, or a complex visual surface alone is not an exception.
  Document any genuinely applicable exception instead of silently omitting actions.
- Do not force Tab to visit each item in a large native list when arrow keys are
  the expected interaction. Conversely, do not hide independent item actions
  behind selection with no keyboard path.
- For composites combining an editable search field and results, verify the
  input/result boundary in both directions. Where the native pattern uses arrow
  keys between them, ensure the input's key handling does not block the return
  route into results. Check filtered, empty, and virtualized results; with no
  results, keep focus on a meaningful available control. Preserve native text
  editing, modifiers, and IME behavior, and never activate a result merely by
  moving focus.
- Before changing selection or activation, trace how native selection events,
  explicit activation, bindings, and controller updates interact. Check linked
  two-way bindings, including hidden lists, for feedback when items are replaced,
  selection is cleared/restored, or a sole item is automatically selected. An
  intermediate programmatic selection change is not necessarily user activation.
  Establish a deliberate commit path and verify updates settle without recursive
  callbacks or oscillation; do not assume two-way bindings are inherently safe
  or replace them indiscriminately.
- Prefer logical/visual tree order. Use explicit TabIndex values only to fix a
  demonstrated ordering requirement, scoped to the relevant navigation container;
  avoid broad renumbering that competes with the host's order.
- Do not intercept OS, assistive-technology, or host shortcuts globally. Scope
  custom shortcuts to the relevant focus context, document them accessibly, and
  provide ordinary navigable commands rather than shortcuts alone.
- For single-character shortcuts, allow disabling or remapping, or make them active
  only while their component has focus, as required by WCAG 2.1.4.
- Mark an input event handled only when the intended action or focus transfer
  actually succeeds. Do not swallow Tab, Shift+Tab, Escape, modifiers, or unrelated
  keys at a parent merely to patch one child.

## 3. Manage focus deliberately, only when necessary

- Prefer built-in focus traversal and control behavior. Add explicit focus
  management for demonstrated gaps, not to continuously force focus into a widget.
  Distinguish keyboard focus, logical focus, selection, and screen-reader focus.
- Focus must be visible and brought into view without being covered by control
  chrome, overlays, sticky headers, or scroll clipping. Preserve native focus
  visuals when retemplating and distinguish focused from selected states.
- Exclude controls visually covered by an overlay from forward, reverse, and
  directional keyboard navigation, even if they remain visible in the native
  tree. Restore their navigation when the overlay closes, without trapping focus
  or excluding still-visible controls. Verify overlapping and side-by-side layouts.
- When a user opens a popup or changes a control's view, place focus according to
  the native pattern. A modal dialog needs an appropriate initial focus target;
  opening suggestions while typing normally keeps focus in the input.
- A modal surface may intentionally contain focus while open, with its background
  unavailable, but must have a keyboard dismissal/completion route. Restore focus
  when it closes. Do not apply modal Tab cycling to an ordinary user control,
  nonmodal popup, or pane.
- Capture the invoking element when opening a transient surface. On close, restore
  it if still loaded, visible, enabled, and focusable; otherwise choose a meaningful
  surviving neighbor or host target. Never restore focus to a removed container.
- If an item with focus is removed, hidden, or disabled, move focus predictably to
  the next/previous logical item or owning component. For empty lists, use a real
  available action or appropriate owner, not a nonexistent first item.
- Do not steal focus on load, binding updates, background refreshes, selection
  changes, pointer hover, or async completion after the user has moved elsewhere.
  Before a deferred focus request, confirm the operation is still current and
  focus remains in the context that requested the transfer.
- Run focus requests on the owning UI thread after the target is loaded/realized.
  Check focus API results and handle failure using repository-standard reporting
  and a bounded, meaningful fallback. Avoid arbitrary delays, infinite retries,
  or success claims when focus never moved.
- Handle virtualization, recycled containers, retemplating, handler recreation,
  unload/reload, and multiple control instances. Detach handlers and cancel stale
  work; do not retain another instance's target or search an unrelated window.
- Stop continuous pan/zoom/key-repeat actions on key release, lost focus, unload,
  or window deactivation so missed key-up events cannot leave content moving.

## 4. Apply platform-specific behavior

Verify official platform documentation and repository prior art before using an
unfamiliar API. The following references are starting points, not proof that the
referenced implementation is accessible or a pattern to copy without review.

### WPF

- Inspect `Focusable`, `IsTabStop`, `KeyboardNavigation.TabNavigation`,
  `DirectionalNavigation`, and `TabIndex` on the real template and item containers.
  Understand focus scopes and the difference between logical and keyboard focus.
- Prefer native Button, ListBox/ListView, TreeView, Slider, and command behavior
  over pointer-only panels. Preserve `FocusVisualStyle` or an equally visible
  replacement in custom templates.
- Use `MoveFocus`/`TraversalRequest`, `Keyboard.Focus`, or the appropriate element
  focus method only when native traversal is insufficient. Verify the destination
  and result. A nested focus scope does not itself justify containing Tab.
- Audit preview/bubbling key handlers together: parent preview handlers must not
  consume keys needed by text inputs or cause double activation.
- Inspect `src\Toolkit\Toolkit.UI.Controls\SearchView\SearchView.cs` for source,
  suggestion, and boundary navigation, and
  `src\Toolkit\Toolkit.WPF\UI\Controls\OrientedImagery\Paginator.cs` for pagination.
  Review both forward and reverse traversal rather than copying an escape hack.

### WinUI

- Inspect `IsTabStop`, `TabIndex`, `TabFocusNavigation`, and applicable directional
  navigation settings on controls and item containers. Preserve native list/menu
  interaction and system keyboard-focus visuals.
- Use `FocusManager` traversal with the correct `XamlRoot` and search scope.
  Searching only inside the toolkit control cannot prove users can leave it.
  Use the appropriate `FocusState` for the actual input source and check success.
- Prefer native commands and scoped `KeyboardAccelerator` behavior. Treat
  `PreviewKeyDown`, `KeyDown`, and handled-event subscriptions carefully so native
  activation and framework navigation do not also execute a custom action.
- Preserve `x:Bind`/`TemplateBinding` conventions and AOT compatibility.
- Inspect `src\Toolkit\Toolkit.WinUI\UI\Controls\OrientedImagery\OrientedImageryPaginator.cs`,
  `OrientedImagery.Theme.xaml.cs` in the same folder, and the shared SearchView
  implementation for prior art. Verify focus restoration and boundary behavior.

### .NET MAUI

- Test each native handler on Windows, Android, iOS, and Mac Catalyst separately.
  A shared `Focus()` call or a Windows-only key handler does not establish
  cross-platform hardware-keyboard support.
- Prefer native focusable controls and commands over tap-only labels, images, or
  gesture recognizers. Accessibility names/semantic ordering alone do not add
  keyboard activation or guarantee keyboard traversal order.
- Use supported focus/navigation APIs for the actual framework version. Do not
  assume a portable TabIndex or arbitrary cross-platform key event exists; use
  established platform partials/handlers where required. Preserve coded bindings.
- Windows: verify the WinUI-backed native focus tree, Tab boundaries, and focus
  visuals; do not infer behavior from WPF.
- Android: use a hardware keyboard to verify Tab/Shift+Tab, D-pad/arrows, activation,
  and Back/Escape where applicable. Distinguish native input focus from TalkBack
  accessibility focus. Preserve native text editing and modifier handling.
- iOS: verify hardware-keyboard navigation with the applicable Full Keyboard Access
  setting recorded. Use native focus/key-command behavior where needed; do not
  repurpose system navigation keys or assume Windows Tab conventions.
- Mac Catalyst: verify macOS keyboard-navigation/Full Keyboard Access settings as
  actually exposed, native focus behavior, Command-modifier conventions, and
  applicable cancel keys. Do not assume iOS results cover Catalyst.
- Screen-reader keyboard navigation and switch navigation are complementary checks,
  not substitutes for operating the control with only a hardware keyboard.
- Inspect `src\Toolkit\Toolkit.Maui\SearchView\SearchView.Windows.cs`,
  `SearchView.Android.cs`, and `SearchView.ios.cs`, plus platform companions for
  `src\Toolkit\Toolkit.Maui\Internal\PopupKeyboardNavigation`.
  Reuse applicable lifecycle/focus helpers instead of adding global listeners.

## 5. Use WCAG for native-software accessibility

Interpret [WCAG 2.2](https://www.w3.org/TR/WCAG22/) using
[WCAG2ICT](https://www.w3.org/TR/wcag2ict/). This is an engineering workflow, not
a conformance certification.

| Criterion | Required check |
| --- | --- |
| 2.1.1 Keyboard, A | All functionality has a keyboard route without specific timing for individual keystrokes, subject only to the narrow path-dependent-input exception. |
| 2.1.2 No Keyboard Trap, A | Users can move focus away using the keyboard. Any nonstandard exit method is communicated accessibly; prefer standard navigation/dismissal. |
| 2.1.4 Character Key Shortcuts, A | Single-character shortcuts can be disabled/remapped or are active only on component focus. |
| 2.4.3 Focus Order, A | Sequential navigation preserves meaning and operability, including dynamic content and transitions into/out of the control. |
| 2.4.7 Focus Visible, AA | Every keyboard-operable component has a visible keyboard-focus indicator. |
| 2.4.11 Focus Not Obscured (Minimum), AA | Author-created content does not entirely hide the focused component. Prefer keeping the whole focus target and indicator visible. |
| 1.4.11 Non-text Contrast, AA | Author-styled essential focus/state indicators meet applicable 3:1 contrast requirements against adjacent colors; assess native-appearance exceptions explicitly. |
| 1.4.13 Content on Hover or Focus, AA | Applicable additional content is dismissible, hoverable, and persistent under the criterion's conditions; keyboard focus can reveal necessary content. |
| 2.5.7 Dragging Movements, AA | Also provide a single-pointer alternative without dragging where required; keyboard support alone does not satisfy this separate criterion. |
| 3.2.1 On Focus, A | Receiving focus does not unexpectedly activate actions, submit, navigate, or otherwise change context. |
| 4.1.2 Name, Role, Value, A | Custom interactive components expose meaningful names, roles, state, and supported actions to assistive technology. |

If explicitly requested, assess 2.1.3 Keyboard (No Exception), 2.4.12 Focus Not
Obscured (Enhanced), and 2.4.13 Focus Appearance as AAA criteria. Do not label
AAA requirements as AA or claim full WCAG compliance from keyboard checks alone.

## 6. Reproduce, verify, and report

Establish trustworthy evidence for each live run:

- Confirm the actual running platform, configuration, and deployment mode. Verify
  the loaded toolkit module path and its matching build identity or file hash,
  not just the sample executable path or a successful build. A rebuild may leave
  an installed or packaged deployment stale; verify the deployed toolkit matches
  the output being tested before drawing conclusions.
- For native input checks, confirm the intended application/window is active and
  visible. Verify pointer coordinates and scaling when injecting clicks; do not
  assume the automation driver honors coordinate offsets. Observe the intended
  item and resulting state, not just tool success. Stale sessions, minimized
  windows, and input that missed its target are invalid attempts, not passes.
  If a window disappears, check process liveness and available crash evidence
  before calling it either an automation failure or an application crash.

1. Reproduce the failure using the real control/templates with representative data.
   In a host page, place a focusable control before and after the control under
   test. Use existing samples/test pages rather than a parallel mock implementation.
2. Without using the mouse to recover focus, traverse forward from the preceding
   host control through every logical component and out to the following host
   control. Repeat backward. Record the actual focus sequence and compare it with
   the intended contract; a tab-stop property check alone is not evidence.
   Explicitly check for extra stops on noninteractive/decorative elements and
   duplicate targets for the same logical action, including template wrappers.
3. Execute every inventoried pointer action with keyboard input and verify the
   observable result, not just receipt of a key event. Check single activation,
   native editing, modifiers, held/released keys, and focus visibility.
   Separately regression-test affected actions with actual pointer input, not
   automation Invoke or keyboard equivalents. For selection changes, cover
   unfiltered and filtered results, switching after a prior selection, reselecting
   the current item, and zero/one/multiple-item cases. Include automatic dependent
   selection and Back/reopen transitions; verify the final selection, navigation,
   and process stability, not merely the absence of an immediate exception.
4. Open and dismiss menus, suggestions, flyouts, sheets, and dialogs. Verify
   initial focus, background availability, cancellation, restoration, and that
   neither entry nor exit requires pointer input. Test nested surfaces.
5. Test empty/loading/error states, disabled/hidden actions, filtering, removal of
   the focused item, async refreshes, virtualization, scrolling, resize/reflow,
   right-to-left layouts, custom templates, reload, and multiple instances.
   Select cases affected by the requested change; this is not a requirement to
   audit every platform/state for a targeted fix.
   Ensure async completion does not steal focus after the user leaves.
6. Automate affected focus checks in normal/contrast appearance and enlarged text
   using `accessible-theming` and `accessible-text-sizing`. Use isolated checks
   first; real settings changes require per-run permission and restoration.
   Inspect native names, roles, values, and focus/state events where available.
   Do not operate a screen reader or require a manual reader run; speech and
   reader navigation remain untested unless the user supplies observations.
7. Add focused regressions for changed behavior in existing tests. Use
   `src\Tests\UITests\README.md` for Appium setup. Send real keyboard events for
   traversal tests; direct `Focus()` calls or automation Invoke cannot prove the
   keyboard route works. Coordinate tests that take over the shared desktop.
   Exercise the failing platform's native selection/binding path where feasible:
   another platform's tests or direct handler calls do not cover generated-binding
   feedback. If automated coverage is unavailable, preserve the manual regression
   case and identify that coverage gap explicitly.
8. Build the relevant head/sample and run the smallest applicable tests for code
   changes. Documentation-only skill edits do not require platform builds.
   Static review, simulated key handlers, and builds are not live keyboard evidence.

Use the shared results format with action/keys, expected and actual focus/result,
host entry/exit sequence, native input route, and keyboard-navigation settings.
Label simulated handlers separately from native input. Never infer absence of
traps from one passing entry path or reader compatibility from keyboard success.

## Official references

- [WCAG keyboard](https://www.w3.org/WAI/WCAG22/Understanding/keyboard.html)
- [WCAG no keyboard trap](https://www.w3.org/WAI/WCAG22/Understanding/no-keyboard-trap.html)
- [WCAG focus order](https://www.w3.org/WAI/WCAG22/Understanding/focus-order.html)
- [WPF focus overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/focus-overview)
- [Windows keyboard accessibility](https://learn.microsoft.com/en-us/windows/apps/design/accessibility/keyboard-accessibility)
- [.NET MAUI accessibility](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/accessibility)
- [Android keyboard navigation](https://developer.android.com/develop/ui/views/touch-and-input/keyboard-input/navigation)
- [Apple keyboard accessibility](https://developer.apple.com/documentation/accessibility/keyboards)

Web ARIA interaction patterns can inform a custom widget's keyboard contract, but
do not apply HTML attributes to native controls or override native conventions
without verifying their platform equivalent.
