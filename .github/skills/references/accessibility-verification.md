# Shared accessibility verification

Use **one workflow and one coverage table** for the selected runtime skills.
Each skill supplies checks, not another audit sequence. For skill-authoring
requests, edit documentation only; do not run apps or change settings.

## Audit and fix workflow

1. **Confirm scope.** Use the control, platforms, accessibility areas, and audit
   or fix intent the user supplied. Use their page/app if specified, otherwise
   the representative sample. Ask only for missing decisions. An audit reports
   findings; it does not authorize production edits.
2. **Inventory from code before opening an app.** In one source pass across the
   selected platforms, trace shared code, platform templates/handlers, public
   customization, and host usage. List every in-scope component, action, and
   consequential state: include hidden pages, conditional commands, popups,
   generated/virtualized items, and loading, empty, error, and recovery paths.
   Record platform differences, source location, route/data prerequisite, and
   expected outcome for each applicable check.
3. **Baseline one app at a time, before fixes.** Preserve a reproducible
   pre-change build/configuration without reverting user edits. Open the first
   platform's host and exercise all reachable inventory rows. While each state
   is available, collect evidence for **all selected areas** (for example,
   keyboard focus at enlarged text size and its contrast on the same button).
   Keep distinct assertions, and test setting transitions and startup where
   required. Finish that app's checks and cleanup before operating the next.
   Record all failures, not just the first.
4. **Reconcile coverage.** Compare observations to the code inventory for every
   selected platform and area. For missing UI, try existing routes, valid data,
   and supported public configuration. Distinguish a visible component missing
   from the accessibility tree from a state the host never entered. Mark
   unreachable or untested rows **pending** with the prerequisite and blocker;
   use **not applicable** only for a demonstrated platform/configuration exclusion.
   Do not hold up reachable work or substitute another platform's results.
5. **Resolve confirmed issues according to intent.** For audit only, report
   confirmed defects without applying fixes. For a fix request, address all
   confirmed in-scope defects in one coding phase across platforms; change
   shared code once where appropriate. Reverify affected rows and dependent
   behavior on each affected target, **one app at a time**, combining selected
   checks as in the baseline. Compare the same routes, data, and outcomes.
   Iterate on remaining failures; distinguish applied changes from verified fixes.
6. **Follow up on pending states.** Summarize the first pass, then ask for the
   specific route, context, or sample data needed for each missing state. If
   unavailable, propose the smallest temporary data or sample/test-host change:
   name the files, state it exposes, and how it will be removed. **Get explicit
   approval for that setup before creating it**, even on a fix request. If
   declined or infeasible, leave the rows pending. Use the real control and
   production template through a supported data path; do not mock the UI,
   bypass the failing layer, or force private visibility.
7. **Close only the newly reachable rows.** With supplied data or approved
   setup, baseline those rows on the pre-fix build before claiming a repair.
   Apply fixes only in fix mode and recheck using the same setup and per-app
   sequence. If a comparable baseline is unavailable, state that limit.
   Remove only the temporary edits/data you introduced, including after failure
   or cancellation. Check the resulting diff preserves user work and intended
   fixes/regressions. Smoke-check affected normal-host paths on the final build;
   distinguish setup-only evidence from what the original sample exposes.
   Update the same report rather than restarting the audit.

## Evidence collection

- Prefer existing tests, native inspection/input tools, and production templates.
  Discover capabilities before choosing commands. Verify unfamiliar APIs against
  official documentation; do not invent supported automation or install tools
  without authorization.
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
  Compare the same affected scenarios before and after a fix. Mock UI, source
  inspection, and a successful build are not actual-host accessibility evidence.
- Use bounded waits for specific outcomes, not arbitrary delays or infinite
  retries. Requery replaced elements. For native navigation, use native input,
  not direct Focus/Invoke as proof of the keyboard or pointer route.
- Add focused regressions for changed behavior and build the relevant head/sample.
  Use `src\Tests\UITests\README.md` for existing UI automation. Documentation-only
  changes need no platform build.

## Permission, settings, and cleanup

Desktop/device input, screenshots, and recordings require authorization. Use
nonsensitive representative data and inspect only the intended test target.
Uploads and issue submissions require separate authorization.

Before **each run that changes real OS/device accessibility settings**, ask for
permission naming the target machine/device, settings, intended values, shared
desktop impact, and restoration plan. Permission for a previous run, ordinary
desktop input, or this skill's existence does not authorize settings changes.
Do not delegate available automated checks to the user as the default workflow.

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
