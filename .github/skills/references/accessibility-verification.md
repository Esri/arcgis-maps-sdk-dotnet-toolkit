# Shared accessibility verification

Use **one workflow and one coverage table** for the selected runtime skills.
Each skill supplies checks, not another audit sequence. For skill-authoring
requests, edit documentation only; do not run apps or change settings.

## Audit and fix workflow

1. **Establish scope from context.** Use the request, supplied evidence, and
   repository context to identify the control, platforms, and accessibility needs.
   Use the user's app or a representative sample. Proceed on reasonable,
   reversible assumptions and note them in the handoff. Ask one focused question
   only if a material ambiguity blocks meaningful work. An audit reports
   findings; a fix request also authorizes production changes.
2. **Complete the source inventory before any live checks.** This is a
   separate gate from the live baseline in step 4. Do not launch, inspect, or
   interact with a running host, change settings, or edit production code
   until the inventory is recorded for every in-scope control and platform.
   - Start from the host's control declaration or construction. Read the
     shared and platform implementations, default templates and their
     referenced styles and nested templates, and public customization used
     by the host. Trace template parts, commands, visibility and state
     changes, and code-created UI to the components they affect. A file list,
     search hits, or a scan of explicit properties alone is not an inventory.
   - Seed the single coverage table with every in-scope UI component,
     available action, and consequential state. Include secondary tabs,
     inspectors, expanders, popups, conditional commands, generated or
     virtualized items, and loading, empty, warning, error, and recovery
     states. For each row, record the platform, source file and symbol or
     template part, entry route and data/configuration prerequisites, and
     expected outcome for each applicable selected area. Group equivalent
     repeated items only when they use the same template, behavior, and checks.
   - Reconcile the table with the source: account for each discovered surface,
     action, and state with a row or an explicit scope exclusion and reason.
     If required source has not been traced, stop at this gate. If a
     source-confirmed state has no known live route or data, keep it in the
     table as **pending** with the prerequisite or blocker; do not omit it.
     If live inspection later reveals an omitted component or state, trace it
     and update the inventory before continuing checks for that surface.
3. **When collecting a live baseline, do it one app at a time before editing
   production code.** Preserve a reproducible pre-change build/configuration
   without reverting user edits. For Android and iOS, follow the
   [mobile target selection and baseline rules](#android-and-ios-target-selection-and-baselines).
   Open the first platform's host and exercise the inventory in every baseline
   configuration required by the selected skills. Do not treat
   the initial view as the full control. Use normal interaction routes to
   reveal conditional content: expand sections, open nested surfaces, change
   selection, filter, scroll to realize items, and trigger loading, empty,
   error, and recovery states where applicable. Record the route and confirm
   the host reached the expected state before judging it. While it is active,
   collect evidence for **all selected areas**: measure the rendered contrast
   of the active state, verify keyboard entry, operation, and exit, inspect
   the native accessibility tree and available events after the transition,
   and check text reflow at the tested sizes. Use the appropriate route for
   each assertion: a pointer-opened surface does not prove keyboard access,
   and native semantics do not prove spoken output.
   Keep distinct assertions, and test setting transitions and startup where
   required. Finish that app's checks and cleanup before operating the next.
   Record all failures, not just the first.
4. **Apply the baseline gate where required.** Compare observations to the code inventory for every
   selected platform and area. For missing UI, try existing routes, valid data,
   and supported public configuration. Distinguish a visible component missing
   from the accessibility tree from a state the host never entered. Verify
   intentionally hidden content is not presented as active while closed and
   becomes available through the expected route. If a valid baseline route
   fails to reveal content that should be available, record the observed
   failure; do not mark the dependent checks as passed. Mark unreachable or
   untested rows **pending** with the prerequisite and blocker;
   use **not applicable** only for a demonstrated platform/configuration exclusion.
   **Do not edit production code until each required in-scope baseline row has
   been exercised live on the pre-change host and its outcome recorded.** A row
   can fail and still count as exercised; a build, source review, isolated
   simulation, unentered state, or other platform's result cannot satisfy the
   live baseline. Continue gathering reachable evidence if blocked, then
   report the exact gap and resolve it with step 6 before editing. If the user
   explicitly narrows scope, document the excluded rows and apply the same gate
   to the remaining scope.

   **Text-sizing fix exception outside Android and iOS:** Follow the
   [text-sizing skill](../accessible-text-sizing/SKILL.md) for what evidence
   is sufficient to edit. The complete source inventory still applies, but a
   live pre-change text-sizing baseline does not gate fixes supported by source
   or production-template evidence on other platforms. Leave unexercised states pending and
   verify them on the revised build when reachable. This exception does not
   waive another selected area's required baseline for the same change.
5. **Resolve confirmed issues according to intent.** For audit only, report
   confirmed defects without applying fixes. For a fix request, address all
   confirmed in-scope defects in one coding phase across platforms; change
   shared code once where appropriate. Reverify affected rows and dependent
   behavior on each affected target, **one app at a time**, combining selected
   checks in the configurations required for final verification by each skill.
   Compare the same routes, data, and outcomes wherever the matrices overlap.
   Iterate on remaining failures; distinguish applied changes from verified fixes.
6. **Follow up on pending states together.** After completing reachable work,
   group unresolved states that need user input. In one request, ask for the
   missing routes or data and, where feasible, offer the smallest temporary
   data or sample/test-host change as an alternative. Name the files, states
   it exposes, and how it will be removed. **Get explicit approval for that setup
   before creating it**, even on a fix request. If declined or infeasible, leave
   the rows pending. Use the real control and production template through a
   supported data path; do not mock the UI, bypass the failing layer, or force
   private visibility.
7. **Close only the newly reachable rows.** With supplied data or approved
   setup, collect a pre-change baseline where required by step 4. Apply fixes
   only in fix mode, and verify using the same setup and per-app sequence.
   If a required comparable baseline remains unavailable, keep the affected
   scope blocked by step 4.
   Remove only the temporary edits/data you introduced, including after failure
   or cancellation. Check the resulting diff preserves user work and intended
   fixes. Smoke-check affected normal-host paths on the final build;
   distinguish setup-only evidence from what the original sample exposes.
   Update the same report rather than restarting the audit.

## Android and iOS target selection and baselines

- **Require a live pre-fix baseline for every selected runtime skill** on
  Android and iOS: keyboard, screen reader, text sizing, and theming. After the
  source inventory, exercise and record every required in-scope row before
  production edits, even when a text-sizing defect is clear in source. This
  does not change AllyHawk Code Scan or report-triage requirements.
- **Confirm the target before the baseline.** Unless the user already explicitly
  chose a target, ask whether to use an Android emulator or iOS simulator, or
  whether a connected physical device is available for testing. If both
  platforms are in scope, collect the choice for each in one request. Confirm
  the specific target if the choice is ambiguous; do not silently substitute
  another target. Target selection does not authorize input, settings changes,
  or recording.
- **On iOS, prefer Xcode MCP Bridge.** Discover its available capabilities and
  verify that it supports the selected target and the required checks. If it is
  unavailable or cannot test the selected device or simulator, stop before
  switching targets or tools. Ask the user whether to use an iOS simulator, use
  another supported route, or leave the affected checks pending. Only offer
  routes that can actually exercise the required behavior.
- **Reverify on the baseline target.** Record the target model or simulator
  profile, OS version, and relevant settings. If it becomes unavailable, ask
  before switching. On the approved replacement, exercise the required rows
  on the preserved pre-change build before comparing the revised build. If the
  pre-change build cannot be run there, report the comparison as pending;
  results from different targets are not a before/after comparison.

## Evidence collection

- Use production templates and native inspection/input tools for direct
  verification. Reuse existing tests when they cover the scenario. Discover
  capabilities before choosing commands. Verify unfamiliar APIs against official
  documentation; do not invent supported automation or install tools without
  authorization.
- **Automate text-scaling and high-contrast verification by default** on each
  requested platform. Run isolated checks without waiting for a manual test.
  Also run real-settings checks when tooling and per-run permission allow them.
  If a device, API, input route, or setting is unavailable, complete the supported
  checks and report the exact gap; do not assume another platform covers it.
- Keep isolated simulation separate from real OS integration. An injected scale,
  palette, theme resource, or test notification can exercise production bindings,
  layout, and state updates, but does not prove OS settings/event delivery.
  Setting a child FontSize or brush directly does not verify the production
  adaptation path. Do not add a public testing API or weaken production behavior
  merely to make a test pass.
- Confirm the loaded Toolkit build/path or hash, framework, host, representative
  data, viewport, DPI/display scale, text setting, and appearance as relevant.
  When a pre-change baseline exists, compare the same affected scenarios on
  the revised build. Mock UI, source inspection, and a successful build are not
  actual-host accessibility evidence.
- Use bounded waits for specific outcomes, not arbitrary delays or infinite
  retries. Requery replaced elements. For native navigation, use native input,
  not direct Focus/Invoke as proof of the keyboard or pointer route.
- Build the affected platform head and host for code changes. If no relevant
  tests exist, proceed with direct checks rather than adding tests or treating
  their absence as a blocker. Use `src\Tests\UITests\README.md` when running
  existing Appium tests. Do not add or modify test code unless explicitly
  requested. If a scenario cannot be checked directly or with existing
  automation, record it as pending and name the blocker. Documentation-only
  changes need no platform build.

## Permission, settings, and cleanup

Desktop/device input, screenshots, and recordings require authorization. Use
nonsensitive representative data and inspect only the intended test target.
Uploads and issue submissions require separate authorization.

Run builds and isolated checks without asking the user to choose a verification
mode. Before a feasible native run, bundle any still-needed approvals for that
run into one request with separately approvable items: target app/device and
input, screenshots or recordings, any temporary setup, and any real settings
changes. For settings changes, include the exact settings and values, who else
may be affected, and how the original values will be restored and verified.
Ask only for actions the run needs. Do not ask again for an already-approved
action within the same run unless its scope changes. Keep separate upload and
issue-submission authorization and honor mandatory tool approval prompts.

Real settings changes still require explicit approval for each run. If approval
is missing or declined, continue with authorized checks and mark the remaining
verification pending; apply the live-baseline gate only where required by step 4.
Do not delegate available automated checks to the user
as the default workflow.

1. Read and save the exact original values, active theme/palette, and any host
   override the run will change. Do not proceed if they cannot be read or restored.
   Prepare cleanup before the first change.
2. Use available supported OS/emulator/device automation or the real Settings UI.
   Do not guess registry keys, use undocumented overrides, or treat a theme
   simulation as an OS setting change. If no supported automated route exists,
   report the real-settings check pending rather than asking for manual testing
   as a completion prerequisite.
3. Keep the same control instance open while changing settings; wait for both the
   setting readback and the expected application state. Test startup under an
   enlarged/contrast setting separately from live-change delivery.
4. Restore the exact saved values in guaranteed cleanup (for example `finally`)
   on success, assertion failure, or cancellation. Read back the restored settings
   and confirm the still-open app returns to its prior presentation. Never assume
   cleanup ran after an interruption.
5. On unexpected foreground changes or user interruption, stop test input.
   Restore only through the known safe cleanup route; do not fight the user's
   input. If restoration fails or cannot be confirmed, stop further changes and
   promptly report the remaining setting and recovery needed. Do not claim a
   successful restored run.

Stop only test-owned helpers, release injected keys, and preserve useful scoped
evidence. Do not commit or expand into unrelated fixes automatically.

## Screen-reader boundary

Copilot does not have reliable access to screen-reader speech/output in this
workflow. Do not start/stop Narrator, TalkBack, VoiceOver, or another reader,
inject reader shortcuts, capture speech, or create a reader-control harness.
Do not ask the user to run a reader as a completion prerequisite.

Automate native names, roles, values, state, structure, supported actions, and
events where available. These checks do **not** verify spoken output, reader
navigation, or eyes-free usability. Mark those untested unless the user supplies
observations; retain any reported failure until a user-reported retest addresses
it. Record reader/version/settings only when supplied, without guessing.

## Evidence and handoff

Lead with **Fixed and reverified**, **Confirmed issues still open** (including
audit-only findings), and **Pending verification** (what is missing and what
would unblock it). Do not count a fix awaiting retest as verified. Back the
summary with the same coverage table used during the run:

| Platform / component / state | Area and expected outcome | Baseline | Fix or finding | Final status and evidence / blocker |
| --- | --- | --- | --- | --- |

Use **verified**, **failed**, **pending**, or **not applicable**, with a reason.
Distinguish unchanged passes from verified fixes. Pair each outcome with its
evidence type: static review, isolated simulation, native inspection/input/events,
real-system settings, measured contrast, visual review, or user-reported reader
observation. Record the scenario, expected and actual outcome, tested configuration,
and artifact/rerun command where useful.

An unexecuted check is pending, not passed.
Attribute findings to the actual control versus host/tool before fixing them.
Native events, screenshots, and passing regressions do not
certify reader compatibility or complete WCAG conformance. Report meaningful
coverage and gaps once; do not duplicate reports for every loaded skill.
