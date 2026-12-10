# Windows keyboard verification troubleshooting

Use this reference when native inspection/input is inconclusive on WPF, WinUI,
or MAUI Windows. It supplements the keyboard skill and shared permission contract;
it does not authorize desktop input, system-setting changes, or extra audit scope.
For skill-authoring tasks, read/edit documentation only.

## Choose the next diagnostic, not another identical probe

| Observation | Next step |
| --- | --- |
| UIA repeatedly reports Window or Pane during Tab navigation | Inspect framework keyboard focus while continuing native traversal, then verify the focused action's outcome. Do not infer a trap or duplicate stop from the provider's report alone. |
| A component exists in code but is absent from UIA | Check the actual rendered view and its reveal conditions. Missing automation descendants and missing rendered UI are different problems; use the skill's sample-coverage route before creating a fixture. |
| Focus disappears during a view change | Observe the framework focus target before the old content is hidden and after the new content is ready. Check whether the focused element was removed and whether a queued request is still valid. |
| A suspicious stop appears outside the control | Identify its owning visual/logical subtree. Report host behavior separately rather than changing the toolkit to compensate. |
| A failure appears after an edit | Compare the exact route with the preserved baseline before attributing it to the edit. Classify control, host, and tooling causes separately. |

WPF templates can contain visually present descendants that their automation
peers do not expose, as happened with FloorFilter's headerless browse tabs.
WinUI/MAUI providers can report a coarse input Pane rather than the focused XAML
control. Neither report establishes the actual keyboard target by itself.

During implementation tasks, use narrowly scoped, temporary framework diagnostics
where necessary: WPF keyboard focus and relevant ancestry, or WinUI FocusManager
with the correct XamlRoot and the focused control's FocusState. Log actual native
input transitions, not direct Focus calls presented as traversal proof. Include
nonvisual WPF content such as Hyperlinks when inspecting focus ancestry. Remove
temporary instrumentation before the final clean-build smoke.

## Sequence input around observed states

- Record the current view, filter value, selection, and relevant navigation state.
  A reopened browser may show facilities rather than the initial sites view.
  Derive the expected route from current state instead of hardcoding the first-run
  heading or a fixed Tab count across all configurations.
- Wait for actionable data, not merely the page title. Before Enter/Space, assert
  that focus belongs to the intended action/item. Split traversal and activation
  when a transition is asynchronous, and reacquire elements after replacement.
- Use bounded waits for specific outcomes. Confirm old content is dismissed and
  the intended new content is ready; a toolbar action that remains visible beside
  an open pane is not proof that the pane closed. On a timeout, inspect the actual
  state before retrying instead of replaying the same input chain.
- Scope selectors to the intended control/page. A generic name such as Close can
  match the native titlebar instead of the browse page's Close button.
- Verify foreground ownership before input and stop on unexpected foreground
  changes. For pointer checks, prefer semantic targets with inspected bounds;
  recheck coordinates after DPI/layout changes. If a provider only hit-tests to a
  coarse Pane, retain process/foreground guards, verify the intended bounds and
  resulting action, and record the limitation rather than disabling checks globally.
- UIA state changes can precede a rendered frame. Capture screenshots after the
  intended result has settled; do not interpret a stale frame as a product defect.

## Preserve reusable evidence

Record a small route recipe and per-scenario expected/actual result alongside
the platform, host/deployment configuration, loaded Toolkit path/hash, DPI,
viewport, and applicable settings. Capture useful focus transitions and settled
screenshots at meaningful state changes, not whole trees after every key.
Keep baselines and final evidence distinct; mark superseded attempts explicitly.

Prefer the existing UI-test projects for reusable native-input regressions.
Keep helpers scoped to a verified target window/process with bounded waits and
cleanup; do not hardcode session PIDs, screen coordinates, or sample-only routes
into the generic skill. Framework MoveFocus and simulated handler tests remain
separate evidence types from native input, even when they exercise real templates.

FloorFilter demonstrated why the compact matrix must include search/result
boundaries, reactivation of the selected item, automatic dependent selection, and
native Back -> reopen -> Close. It also demonstrated mixed-input focus checks:
pointer-open -> keyboard Escape must preserve the appropriate visible focus.
Treat these as reusable scenario patterns, not assumptions that every control
uses the same keys, view hierarchy, or native navigation mechanism.
