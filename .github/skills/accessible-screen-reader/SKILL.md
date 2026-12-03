---
name: accessible-screen-reader
description: Audit and improve screen-reader accessibility in WPF, WinUI, and .NET MAUI toolkit controls and samples using behavior-first action/outcome checks, native inspection, and automated regressions. Use for missing feedback after clicks or state changes, accessible names, roles, values, headings, reading order, errors, warnings, suggestions, dynamic status announcements, and user-reported reader issues.
---

# Accessible screen-reader experience

Make complete tasks discoverable and operable without sight. A populated name,
a passing automation test, or a delivered notification does not prove that a
screen-reader user can understand and operate the interface.

## Start here: five gates

Follow these gates in order. Use only the platform references relevant to the
task; do not expand a targeted fix into an all-platform or full-WCAG audit.
For requests to author or improve this skill, change documentation only.

1. **Scope and permission.** Identify the control/sample, target platforms,
   intended reader and input routes, and allowed changes. Inspect repository
   instructions and preserve user-owned work. Ask only for unresolved scope,
   permissions, or decisions that affect the fix. Establish what verification is
   available: automated regression, native inspection, or static review.
   User-provided reader observations are optional supplementary evidence. Follow
   the automation workflow below. Record unknown versions/settings as unknown,
   not assumed defaults.
2. **Reproduce the actual failure.** Use the shipping sample/host and intended
   action, including pointer opening when reported. Confirm the loaded toolkit
   build, not just the source branch. Record the steps and observed failure before
   changing behavior. Perform the action-to-outcome audit below before deciding
   which semantics or announcements to add. Use available automation to reproduce
   defects; a user bug report is helpful but not a prerequisite. State the
   verification limit when reader output cannot be observed; do not require a
   manual reader run before proceeding with supported checks.
3. **Locate the failing layer.** Trace host/ancestors, applied styles/templates,
   generated content, native semantics, actions/events, and reader behavior.
   Inspect the actual exposed tree, not just properties on a child. Verify
   unfamiliar APIs against official documentation for the target framework/OS.
   Proceed with a demonstrated defect; do not invent peers or focus workarounds
   merely because speech has not been observed.
4. **Make the smallest supported fix.** Prefer native controls, existing peers,
   handlers, and repository helpers. Correct the failing layer instead of
   compensating with longer names or extra announcements. Preserve useful
   children, native editing/actions, caller overrides, and lifecycle behavior.
   Use the semantic and feedback rules below.
5. **Retest and report.** Repeat the original failing task in the actual host,
   then the applicable checklist routes and directly affected edge cases. Add
   focused regressions and build the relevant head/sample for code changes.
   Report each result with its evidence type. Stop when the scoped tasks are
   verified or the remaining blocker is explicit; do not keep adding speculative
   fixes to obtain a success-shaped result.

Do not install readers/tools, alter machine-wide settings, enable recording, or
take over a shared desktop without authorization. Let the user operate settings
UI and restore original settings afterward. Use nonsensitive representative
data in logs; do not commit automatically.

## Practical automated verification

Automate the checks that available tooling can establish; do not ask the user to
perform checks Copilot can safely run. User reports can supply additional bugs
and reader observations, but are not required to begin a scoped investigation.

1. **Discover capabilities before choosing a test.** Inspect existing targeted
   tests, `src\Tests\UITests\README.md`, and available native inspection/input
   tools. Distinguish builds, fixture tests, actual-host native accessibility
   inspection, and native keyboard/pointer input. Use only capabilities actually
   available in the environment. Do not install dependencies or create a new
   harness without the required authorization.
2. **Run the supported checks.** Build the affected head/sample and add or run
   focused regressions for demonstrated defects. Audit scoped actions and their
   outcomes through the production host. Inspect reachable names, roles, values,
   state, children, and patterns; inspect events where tooling supports them.
   Exercise activation, search, selection, dismissal, and return where affected.
   Use native input for navigation checks, not direct Invoke as a substitute.
   Keep fixture and actual-host results separate. Desktop-driving tests need
   permission even when the user requests automated testing.
3. **Keep unsupported reader testing out of the workflow.** Do not start/stop
   Narrator, inject screen-reader shortcuts, capture speech, or build a
   reader-control harness as part of this skill. Native accessibility events,
   app-authored announcement strings, and successful input do not establish
   spoken output or eyes-free use. Report reader behavior as untested unless
   the user supplies observations. Additional user-reported bugs are optional;
   do not ask for a manual reader run as a completion prerequisite.
4. **Leave repeatable regressions and an honest handoff.** Use existing test
   projects, bounded waits, and readiness signals. Record the tested build,
   routes, assertions, outcomes, and exact commands needed to rerun. Distinguish
   tests added from tests executed, and list missing tools/permissions explicitly.
   Stop test-owned helpers and release injected keys. Stop desktop-driving tests
   on unexpected foreground changes or user interruption. Do not mark the sample
   reader-accessible solely because automation passed.

## Behavior first: action-to-outcome audit

Do not stop after checking names or Tab navigation. First understand what the
control does, then check whether a user who cannot see the screen has equivalent
information about the outcome. Audit all distinct user-facing actions within the
requested control/task, not the entire application. User reports supplement this
inventory; do not wait for the user to enumerate every missing announcement.

1. **Inventory actions and consequential changes.** Inspect the public behavior,
   event handlers, applied templates, and sample usage. List opening, toggling,
   editing, clearing, selecting, committing, navigation, dismissal, retry, and
   relevant asynchronous/system-driven updates. Include dependent controls and
   content changed by an action, not just the clicked element. Use representative
   data and safe test routes; do not perform destructive actions or external
   side effects without authorization.
2. **Observe before and after.** Capture the relevant application state, exposed
   native subtree, input focus, selected/expanded/enabled states, values, titles,
   and durable status text. Activate through the supported pointer or keyboard
   route and wait for the specific expected outcome. Requery replaced elements;
   distinguish loading, intermediate, and settled states. A different runtime
   ID, changed screenshot, arbitrary delay, or any changed result name is not
   proof that the correct page/data/outcome arrived. Static code tracing can
   supplement inspection but must not be reported as observed behavior.
3. **Identify the information gap.** For each meaningful outcome, establish what
   the user needs to know, where that information is reachable, and how a change
   is exposed. Inspect native events when supported. If event capture is absent,
   record that limit and review the notification implementation separately;
   missing capture is not proof that no event was raised. Do not infer Narrator
   silence from tree differences alone.
4. **Choose feedback, then retest.** Apply the decision rules below only to
   demonstrated gaps. Repeat the action through the original route and check
   the expected data/state, reachable information, applicable native feedback,
   and focus behavior. Do not add an announcement merely to make a test pass.

Maintain an action ledger in the investigation output or existing session
tracking, not a new repository document unless requested:

| Action and starting state | Observed application outcome | Information needed without sight | Existing accessible information/event | Gap and chosen fix | Retest outcome/evidence |
| --- | --- | --- | --- | --- | --- |

Record the input route, tested host/build, and expected final state with each
action. Separate observed facts from expected behavior and proposed feedback.
Cover normal, empty, failure, recovery, and repeated-action states where relevant.

### Feedback decision rules

- **Native state/value:** prefer genuine selection, toggle, expansion, value,
  enabled, and focus semantics and their native events. Repair missing/stale
  state rather than adding those states to names or duplicating them in speech.
- **New context:** expose the pane/page/dialog title, purpose, meaningful
  structure, content, and actions. Preserve native context feedback and intended
  focus behavior. Add a supported context notification only for a demonstrated
  gap; do not move focus just to force speech.
- **Outcome outside the current focus:** provide concise, localized, durable
  status text and a supported polite notification/live-region mechanism when the
  user otherwise lacks timely outcome information. State what changed and its
  useful consequence, not just "Updated" or the clicked action's name.
- **Errors and recovery:** expose the actual problem, relevant input association,
  and available recovery action. Urgent feedback is for genuinely blocking
  conditions. Never announce success before the operation succeeds or silently
  hide failures.
- **Visual-only consequences:** expose task-relevant textual alternatives or
  accessible commands for changed map/chart/image content. Selecting a map layer
  or floor does not by itself make its spatial content understandable. Describe
  the supported outcome and report remaining nonvisual task limitations.
- **No meaningful information change:** do not announce hover, decoration,
  animation frames, every keystroke, or every tree mutation. An unchanged value
  alone does not prove an action completed; verify the operation's actual
  outcome. Repeated real actions and failures still need their appropriate
  feedback. Do not invent extra speech when native feedback already represents
  the result.

### Behavior regression checks

Choose applicable cases from this table; mark omissions as untested or not
applicable with a reason. Do not expand a scoped task into every possible platform
and state combination.

| Case | Check that catches the defect |
| --- | --- |
| Open, switch, expand, collapse | Correct context, title, content, expansion state, and available actions are exposed; hidden/stale content is not presented as current. |
| Select versus commit | Navigation/focus does not unexpectedly activate an item. Commit updates the intended selection and dependent content; cancellation preserves the intended prior state. |
| Edit, filter, clear | The input keeps its persistent label/value and typing focus; source-derived zero/one/many results and recovery are correct. Equal counts with different results must not leave stale identities/content. |
| Loading, completion, error, retry | Intermediate and final states are accurate, status remains reviewable, and failures expose recovery. Verify ordering of status updates and notification calls/events at the available evidence level. |
| Rapid or out-of-order updates | Only the current operation/query changes the final data/status. Stale announcements and deferred focus work are cancelled; routine feedback is scoped/coalesced rather than flooding the queue. |
| Repeat, no-op, disabled | Repeated activation behaves as intended, disabled actions remain unavailable, and no-op/cancelled/failed operations do not emit false success feedback. |
| Dismiss, Back, removal | Closed or removed content no longer receives input or delayed feedback; a surviving focus destination exists and reopen succeeds. |
| Scroll, recycle, reload, custom templates | Current items retain correct names/state/actions, useful children and caller overrides survive, and handler/peer replacement does not retain stale subscriptions. |
| Multiple instances | Updates, queued notifications, and focus changes belong to the initiating control/operation rather than another instance. |

Assert exact expected outcomes using authoritative application data and native
semantics, not test IDs, generic string changes, realized-container counts, or
source-level property assignments alone. Native pattern invocation, pointer
activation, and keyboard navigation establish different routes; label each
separately. Event/notification assertions must identify their source and current
payload without claiming spoken delivery. Keep probes bounded and reuse existing
test/inspection helpers; unavailable event tooling is a reported limit, not a
reason to create an unrequested reader-control harness.

## Core task checklist

Apply only relevant rows using native inspection and supported input; mark others
not applicable with a reason. Test forward and reverse native navigation where
available. Reader scan/structural navigation and spoken output are not established
by these automated checks.

| Task | Required check |
| --- | --- |
| Discover and understand | Inspect reachable titles, instructions, headings, meaningful static text, reading order, and task-relevant alternatives in the native tree. |
| Open or change context | Verify the new dialog/pane/page's title, content, and actions are exposed after native activation or pointer opening. |
| Navigate and operate | Check each action's name/role/state and native patterns; exercise supported input and verify the resulting state. Inspect heading/link/list/table semantics where applicable. |
| Edit, search, or select | Identify the input and value; preserve caret/editing/IME behavior. Reach results and accept/cancel selection without unexpected navigation. |
| Handle changes and recovery | Verify zero/one/many results, loading/completion, warnings/errors, disabled states, and recovery. Status text remains exposed after updates; inspect native events where tooling supports them. |
| Dismiss and return | Leave without a native keyboard trap, restore meaningful input focus, and reopen successfully. Removed focused content has a surviving destination. |

For changed dynamic behavior, also cover rapid updates, delayed/out-of-order
responses, unchanged counts with changed content, dismissal/unload, and repeated
actions. For affected templates/lists, cover scrolling, virtualization/recycling,
retemplate/reload, multiple instances, and representative custom templates.
Include long/localized text and right-to-left layout where they affect the fix.
Do not require irrelevant scenarios for every control.

## Evidence and stopping rules

Use precise claims. The evidence types below establish different things:

| Evidence | What it establishes | What it does not establish |
| --- | --- | --- |
| Official documentation | An API or limitation is documented for a target version. | Compatibility of this control with a particular reader. |
| Static review | A code/template defect or implementation property is identified. | Native exposure, activation, or speech. |
| Native tree/actions/events | The inspected host exposes particular semantics, actions, or events. | Reader discovery, spoken output, or gesture behavior. |
| Automated regression | The tested production path or explicitly scoped fixture passes its assertions. | Untested hosts, input routes, or live-reader behavior. |
| Optional user-provided reader report | The user observed success or failure for the reported reader, build, mode, and input. | Other readers/platforms/settings or complete conformance. |

- Label outcomes **verified**, **failed**, **pending**, or **not applicable**,
  always paired with evidence type and scope. Reserve **reader-verified** for an
  observed successful reader task; record user-reported evidence as such.
- A user's report of silence or unreachable content is a failed reader check,
  even if fixtures pass. Preserve that failure in the record. After a fix, mark
  the new build's reader retest pending until performed; native success does not
  erase the earlier failure.
- Inspect the full actual-host ancestor/template path before claiming a child
  is reachable. A fixture that overrides `Template`, changes styles, or removes
  a parent can bypass the defect. Keep fixture evidence scoped and add a
  regression through the production composition when that layer changes.
- Record user-reported speech as reported, not an expected speech script.
  If tools inspect events but not audio, say so. Direct automation Invoke,
  screenshots, OCR, or sighted mouse rescue do not prove eyes-free operation.
- If reproduction or native inspection is blocked, report the exact gap and
  request necessary guidance before speculative native/focus changes. Clearly
  sourced static defects may be addressed within the agreed scope, with live
  checks left pending. Do not blame reader settings without evidence.
- Use scoped, bounded probes and readiness signals. No arbitrary sleeps, global
  listeners, infinite retries, or silent fallbacks for unavailable support.
  Reuse existing tooling; do not build a new harness unless needed and authorized.

Record OS/framework and loaded build once, plus the native tooling and input
routes used. Include reader/version/settings only when supplied with a user
report; otherwise mark them unknown without requesting them for automated checks.
For each task report expected information, observed output, outcome/evidence, and
any remaining gap. Do not repeatedly ask for known information or invent missing
configuration. Correct earlier reports when new evidence contradicts them.
Report which action-ledger entries were exercised, failed, or could not be
verified. Do not call the control fully audited if only names were checked or
other scoped actions/states remain unexamined.

## Semantic rules

- **Identity and actions:** use a specific name aligned with visible text and
  a genuine native role/action. An icon glyph, type name, test `AutomationId`,
  or a click handler on text is not a semantic button/link. Preserve native
  state/value, selection, expansion, item position, and supported patterns.
- **Avoid duplicate speech:** do not add roles, checked state, or position to
  names when native semantics already supply them. Add concise context only for
  ambiguity, such as a facility's site or a repeated item's action.
- **Inputs and relationships:** provide persistent labels, values, applicable
  required/read-only/invalid state, and associated instructions/errors. A
  placeholder, tooltip, or optional hint is not the only route to essential
  information. Preserve label/value, heading/content, and caption relationships.
- **Structure:** use real heading/link/list/table semantics. Choose heading
  levels for the host hierarchy, not automatically level 1 for every control.
  A layout grid with a table role is not a navigable table without cell/header
  relationships and patterns.
- **Reading order and grouping:** expose useful static text and generated
  content without making every label a Tab stop. Exclude decorative/duplicate
  wrappers, not useful descendants. Do not describe an entire container if that
  hides child actions; observe the platform-specific grouping limitations below.
- **Focus:** accessibility focus, keyboard input focus, selection, and reading
  position are distinct. Do not continuously synchronize them or intercept
  reader navigation keys. Preserve native text editing and mode transitions;
  browser shortcuts are not guaranteed in native applications.
- **Non-text tasks:** provide task-relevant textual information and accessible
  commands for maps, imagery, and charts. A "Map" name alone does not enable
  nonvisual spatial exploration. State any remaining task limitations.
- **Repository conventions:** localize UI-authored names, hints, errors, and
  announcements in `src\Toolkit\Toolkit\LocalizedStrings\Resources.resx`
  (default English only). Reuse resource/markup helpers and localized count
  formatting. Preserve caller overrides, WinUI `x:Bind`/`TemplateBinding`, and
  MAUI coded-binding/AOT conventions.

## Dynamic feedback and focus

- Prefer native state/value/focus events where sufficient. For statuses, expose
  durable accessible text and use a supported live-region or notification
  mechanism. Update the text/state before raising its event. Do not duplicate
  native output with identical manual announcements or app text-to-speech.
- Routine search/progress messages should not interrupt current speech.
  Reserve urgent processing for genuinely blocking/urgent information, not
  every message called "warning" or "error". Respect reader settings.
- Announce current result availability, not the whole list after every
  keystroke. Count the current available data, not realized containers or stale
  responses. Handle zero results explicitly; expose item identity, selection,
  and a route between input and results. Preserve typing and input focus.
- Scope/coalesce notifications by control and operation using supported queue
  policy. Cancel stale work on a newer query, dismissal, unload, retemplate, or
  handler replacement. Deduplication must not suppress a repeated real action
  or failure. Use the owning UI thread and loaded native element/peer; detach
  subscriptions and surface missing support through repository diagnostics.
- Opening/switching a pane needs context feedback as well as child access.
  Hearing the first input's name does not necessarily identify the new pane.
  Use a readable title/heading and appropriate context notification when native
  feedback is insufficient; do not move focus solely to force speech.
- Modal dialogs need title/message/actions, appropriate initial focus,
  unavailable background, and meaningful restoration. Nonmodal panes must not
  trap navigation or hide unrelated content. Status/error updates must not steal
  focus; intentional transitions and removal of focused content need appropriate
  surviving destinations, with stale deferred focus work cancelled.

## Platform references

These are implementation starting points, not reader certification. Consult
official documentation for the actual supported version before unfamiliar API
use. Inspect existing repository helpers before adding new ones. Reader-specific
routes below are optional manual reference for user reports, not required Copilot
execution steps or prerequisites for completing native verification.

### WPF

- Use `System.Windows.Automation` names, label associations, help text, and native
  peers/patterns. Inspect raw, control, and content views through the actual
  window. Template text and non-item children can be omitted by ancestor peers.
  Inspect `ItemsControl`/`TabControl` composition, especially hidden-header page
  switchers; preserve real user-operable tabs and their semantics.
- For a demonstrated peer gap, use an appropriate derived peer through
  `OnCreateAutomationPeer`, preserving native children/actions. A name or
  `AutomationControlType` override alone does not restore reachability.
- Check `src\Toolkit\Toolkit\UI\Controls\PopupViewer\AccessibleTextBlock.WPF.cs`
  for template-text/heading prior art. Verify `GetHeadingLevelCore` availability;
  do not copy WinUI attached-property types into WPF.
- `AutomationProperties.LiveSetting` and `AutomationEvents.LiveRegionChanged`
  concern live regions. `AutomationPeer.RaiseNotificationEvent` separately offers
  notification-kind/processing choices on supported targets. Verify delivery.
- User reports of Narrator reading, editing, and activation can supplement native
  checks. Do not infer NVDA/JAWS behavior from WPF automation results.

References: [custom-control automation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control),
[heading API](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.peers.automationpeer.getheadinglevelcore),
[live settings](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.automationproperties.livesetting),
[notification API](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.peers.automationpeer.raisenotificationevent).

### WinUI and MAUI Windows

- Use `Microsoft.UI.Xaml.Automation`, not WPF types. Verify names, `LabeledBy`,
  `HelpText`, heading properties, native actions, and state/events. Inspect
  descendants after changing `AccessibilityView`; reducing duplicate wrappers
  must not remove useful content.
- WinUI supports heading levels 1-9; exposure does not guarantee reader
  discovery. In MAUI, inspect the actual WinUI handler's semantic mapping.
- Review `src\Toolkit\Toolkit\Internal\ScreenReaderHelpers.cs` before reuse.
  Its announcement helpers currently skip empty `ListView` sources; use an
  exposed status element for zero-result messages. Verify visibility, peer,
  dispatcher, and queue behavior rather than assuming the helper succeeds.
- Use SearchView and PopupViewer as prior art, not certified examples. Inspect
  native heading/link/table semantics; do not infer Narrator navigation or spoken
  output from their presence.

References: [Windows accessibility information](https://learn.microsoft.com/en-us/windows/apps/design/accessibility/basic-accessibility-information),
[WinUI headings](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.automation.automationproperties.headinglevel),
[notification API](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.automation.peers.automationpeer.raisenotificationevent).

### .NET MAUI shared semantics

- Prefer `SemanticProperties.Description`, `Hint`, and `HeadingLevel` over legacy
  Xamarin.Forms automation properties. They do not implement missing native
  roles/actions or guarantee equivalent behavior across platforms.
- `Description` on a `Label` replaces its spoken `Text`; retain meaningful visible
  content. On Android, setting it on `Entry`/`Editor` can break TalkBack actions.
  Use documented input labeling/hints and verify editing. `Entry.Placeholder`
  and `Hint` share an Android property; avoid conflicting values and do not rely
  on a disappearing placeholder alone.
- **iOS parent/child warning:** Microsoft documents that `Description` on a
  control with children prevents screen-reader navigation to the children.
  Describing the children too does not resolve this parent-level restriction.
  Leave the parent undescribed when children need individual navigation, and
  apply semantics to meaningful children. Intentional single-element grouping
  must not hide independently needed content/actions. This is accessibility
  focus, not keyboard input focus; verify VoiceOver swipe/touch traversal and
  activation, including inherited template/style semantics.
- Do not indiscriminately set `IsInAccessibleTree=true` on containers. Scope
  `ExcludedWithChildren` only to genuinely unavailable content. MAUI documents
  numeric headings on Windows but a single heading level on Android/iOS;
  do not infer Mac Catalyst behavior from iOS.
- `SemanticScreenReader.Default.Announce(string)` has no portable urgency or
  queue parameter. Use verified native platform partials/handlers when required,
  not assumed polite/assertive behavior. `SetSemanticFocus()` targets
  accessibility focus, not keyboard `Focus()` or general status feedback.

Reference: [MAUI semantics and limitations](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/accessibility),
[official iOS Description warning](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/accessibility?view=net-maui-10.0#description).

### Android / TalkBack

- Test touch exploration, forward/reverse swipes, activation, reading controls,
  scrolling, adjustable values, local actions, text entry, and system Back without
  sighted rescue. App-authored swipe/drag/long-press actions need accessible
  alternatives; distinguish them from the reader's own gestures.
- Test an external keyboard separately when in scope. Record the actual
  Default/Enhanced keymap and modifier; web browse-mode shortcuts do not prove
  native MAUI support. Check leaving the on-screen keyboard and dismissing popups.
- Inspect native handler semantics for labels, headings/pane titles,
  collection/items, actions, and state/live updates. Verify API-level availability
  and deprecations; do not paste Jetpack Compose semantics into MAUI Views.
  TalkBack version/OEM/settings affect behavior.

References: [native Views accessibility](https://developer.android.com/guide/topics/ui/accessibility/views/principles-views.md.txt),
[TalkBack navigation](https://support.google.com/accessibility/android/answer/6006598),
[keyboard/keymaps](https://support.google.com/accessibility/android/answer/6110948).

### iOS / iPadOS and Mac Catalyst / VoiceOver

- Test swipes, touch exploration, activation, continuous reading, rotor
  categories/actions, scrolling, adjustable controls, editing, and dismissal.
  Test external-keyboard navigation separately when in scope, recording the
  actual Quick Nav and relevant device settings.
- Inspect native labels/values/hints/traits, grouping, and actions when shared
  semantics are insufficient. Verify real headings/links for rotor discovery
  and appropriate content/layout notifications without resetting focus
  unnecessarily. Apply the MAUI parent/child warning above.
- Mac Catalyst requires its own macOS VoiceOver run: keyboard/trackpad navigation,
  group interaction, rotor, editing, and dismissal. Verify UIKit-to-macOS
  exposure; iPhone gestures or Full Keyboard Access do not certify this route.
- Consult device/version-specific guidance; do not invent Windows scan toggles,
  portable heading shortcuts, or unsupported gestures.

References: [Apple VoiceOver design](https://developer.apple.com/design/human-interface-guidelines/voiceover),
[VoiceOver/user guides](https://developer.apple.com/documentation/accessibility/voiceover),
[Mac Catalyst accessibility](https://developer.apple.com/documentation/accessibility/accessibility_design_for_mac_catalyst).

## WCAG interpretation and limits

Use [WCAG 2.2](https://www.w3.org/TR/WCAG22/) with
[WCAG2ICT](https://www.w3.org/TR/wcag2ict/) as native-software engineering guidance,
not conformance certification. Native properties/patterns/events are not
HTML/ARIA; embedded web content needs its own web checks.

| Area | Relevant criteria and checks |
| --- | --- |
| Content and relationships | 1.1.1, 1.3.1-1.3.3, 1.4.1 (A): non-text alternatives, structure, sequence, and nonvisual equivalents for sensory/color cues. |
| Operation and navigation | 2.1.1, 2.1.2, 2.1.4, 2.4.3, 2.4.4 (A); 2.4.6 (AA): keyboard access/no traps, scoped shortcuts, focus order, link purpose, descriptive headings/labels. |
| Pointer alternatives and labels | 2.5.1, 2.5.3 (A); 2.5.7 (AA): required gesture/drag alternatives and visible text in accessible names. Keyboard/reader actions alone do not prove the single-pointer requirement. |
| Predictability and recovery | 3.2.1, 3.2.2, 3.3.1, 3.3.2 (A); 3.3.3 (AA): no unexpected context changes on focus/input, identified errors, instructions, and safe correction suggestions. |
| Semantics and feedback | 4.1.2 (A), 4.1.3 (AA): name/role/value/actions and programmatic status feedback without taking focus. |

[4.1.3](https://www.w3.org/WAI/WCAG22/Understanding/status-messages.html) does not
require speaking every tree change. A result count is a status; the full result
list is not. Expansion state belongs to 4.1.2; focus-taking dialogs are context
transitions. Do not add redundant speech to satisfy a criterion.

Assess AAA criteria such as 2.4.9 and 2.4.10 only when requested; do not label them
AA. Use `accessible-keyboard`, `accessible-theming`, and `accessible-text-sizing`
for their separate contracts when relevant. Screen-reader checks alone do not
establish complete WCAG or all-platform accessibility.

## Validation and handoff

For code changes, use existing targeted tests/builds and
`src\Tests\UITests\README.md` for Appium setup. Keep tests focused on the changed
semantics, events, lifecycle, or production hosting defect. Documentation-only
skill edits need no platform builds.

Complete the scoped native checks with available tooling and report any blocked
checks explicitly. User reader reports may supplement the results but are not
required. Report changed files, action/outcome coverage and identified feedback
gaps, a compact task/evidence table, and verification limits, including untested
speech and reader navigation. Native keyboard success does not establish reader
gestures or eyes-free use. Never claim reader compatibility from nonempty names,
successful event dispatch, or passing native automation tests.
