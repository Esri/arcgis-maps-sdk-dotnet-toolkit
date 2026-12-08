# Shared accessibility verification

Read this reference when using any of the four accessibility skills. It defines
their common permissions, automation, and evidence contract; each skill supplies
the checks for its own discipline. For skill-authoring requests, edit documentation
only. Do not start application tests or change system settings to validate prose.

## Scope and automation

- Inspect repository instructions and preserve user-owned work. Audit the requested
  control, affected actions/states, and target platforms, not the entire host app.
  Cross-skill checks cover affected behavior, not an automatic full audit.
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
Check scanner scope, severity filters, and automatic-upload behavior before
recording or generating reports; local files do not guarantee local-only
processing. Uploads and issue submissions require separate authorization.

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

Use one scoped results table across loaded skills, with **verified**, **failed**,
**pending**, or **not applicable** and a reason. Pair each outcome with its
evidence type: static review, isolated simulation, native inspection/input/events,
real-system settings, measured contrast, visual review, or user-reported reader
observation. Record the scenario, expected and actual outcome, tested configuration,
and artifact/rerun command where useful.

An unexecuted check is pending, not passed. A missing scan, excluded severity,
unresolved target, or scanner warning is not evidence that the control passed.
Attribute findings to the actual control versus host/tool before fixing them.
Native events, screenshots, scanner totals, and passing regressions do not
certify reader compatibility or complete WCAG conformance. Report meaningful
coverage and gaps once; do not duplicate reports for every loaded skill.
