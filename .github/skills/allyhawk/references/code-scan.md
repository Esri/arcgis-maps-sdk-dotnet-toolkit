# AllyHawk Code Scan

Use source scanning as an early accessibility check, not as evidence that a
running control is accessible. The editor extensions are distinct from the
Windows runtime inspector described in [AllyHawk for Windows](windows-live.md).
Do not apply the runtime inspector's recording, upload, or capability assumptions
to Code Scan, or assume editor commands exist in the inspector.

Run Code Scan only when requested. A scan-only request produces static findings;
it does not authorize fixes or a runtime audit. When requested alongside runtime
skills, use the [shared audit and fix workflow](../../references/accessibility-verification.md):
scan the selected platforms' files during the common inventory phase, respect
each scan's context root, and attach findings and rescans to the same coverage
table. Do not repeat the scan for each skill or launch an app per finding.

## 1. Discover the installed extension and scope

- Identify the editor, extension version, requested control/files, target
  frameworks, and allowed changes. Preserve existing source and editor settings.
  A downloaded VSIX is not proof of installation; a default-profile extension
  list does not establish installation in another profile or remote environment.
- Prefer installed manifests and bundled documentation. If only a VSIX is
  available, inspect its ZIP entries without executing its contents. Read the
  VS Code `extension/package.json` and `extension/README.md`, or the Visual
  Studio `extension.vsixmanifest`. Avoid dumping bundled dependencies.
- The inspected Windows x64 packages were VS Code Code Scan 2.2.0 and Visual
  Studio Code Scan 1.2.0. Treat the capabilities below as version-specific
  evidence, not a guarantee about another release.
- VS Code 2.2.0 requires VS Code 1.90+ and GitHub Copilot Chat. Its documentation
  says local scans do not require Copilot sign-in. Both inspected packages
  bundle Python and Node; leave interpreter/CLI overrides empty unless needed.
- Visual Studio 1.2.0 advertises XAML, C#, and web checks, WPF guidance, Error
  List diagnostics, and editor squiggles. Verify its actual commands/settings
  instead of copying VS Code command names.
- Installation needs authorization. For an authorized install, use VS Code's
  **Install from VSIX** or Visual Studio's VSIX installer with the matching
  package. Do not silently add dependencies or restart the user's editor.
- Inspect available tooling before choosing execution. An IDE extension is not
  automatically callable from this agent. Do not invent MCP tools, CLI flags,
  JSON report schemas, CI support, or headless scanning. A bundled CLI entry
  point alone does not establish a supported invocation or exit-code contract.

## 2. Execute AllyHawk, not a substitute review

When asked to scan with AllyHawk, actually run its scanner before attributing
findings to it. Reading source yourself is independent static review, not
AllyHawk execution or triage. Do not stop at "VS Code commands cannot be invoked
from the CLI" without investigating the bundled scanner.

1. Use a supported editor command bridge if available. Do not assume the `code`
   launcher can execute arbitrary extension command IDs.
2. Otherwise locate the installed extension in the relevant profile/host and
   inspect its bundled scanner, runtime, and invocation documentation/source.
   In the inspected VS Code 2.2.0 package, the scanner is
   `cli\run_code_scan_cli.py`, relative to the installed extension root, and
   bundled Python is under `cli\runtime\win32-x64\python\python.exe`.
   Verify actual paths and Node availability; do not hardcode a user's download
   path or select an unrelated system interpreter.
3. Before execution, check configuration and local-processing behavior, including
   inherited environment and optional `.env` loading. Do not expose secrets,
   enable network/AI processing, or assume a local report means no data leaves
   the machine. Keep `ALLYHAWK_AI_TRIAGE=0` in the child process for a local
   deterministic scan; restore any process environment changed for the run.
4. Inspect the entry point, then verify `local --help` with the resolved runtime.
   Use the installed version's options, not guessed flags. Run a bounded local
   scan of the requested files and write reports to the session artifacts folder.
   Do not extract/reinstall the downloaded VSIX or install dependencies without
   authorization if the installed copy is missing or broken.
5. Capture exit status, stdout/stderr, generated report paths, warnings, and
   actual file coverage. Parse the actual JSON instead of assuming a stable
   schema. Verify scanned files and completion, not just report existence.
   CLI results are bundled-scanner evidence, not proof the editor command ran.

The inspected 2.2.0 entry point declares this single-file invocation. Resolve
and validate the variables first, and confirm flags against the installed copy:

```powershell
& $python $cli local $target --context-root $contextRoot --reports-root $reportsRoot --report-name $runName --quiet
$scanExitCode = $LASTEXITCODE
```

`$python` and `$cli` are the verified executable and script paths; `$target` is
the requested file; `$contextRoot` is its enclosing project/context directory;
`$reportsRoot` is session artifact storage; `$runName` is a unique safe basename.
For multiple specific files, the inspected CLI supports `--files-from` with a
newline-separated list instead of the positional target. All files must be
inside the context root. Choose a context containing relevant shared styles and
types, and report it separately from the files selected for findings. Folder
scans use the folder as context and do not accept `--context-root`.

The inspected CLI writes JSON and, by default, HTML/TXT reports. Exit 0 can
include findings; `--fail-on-issue` enables exit 10 when the issue count exceeds
`--fail-threshold`. Neither exit 0 nor zero findings proves all requested files
were scanned without warnings. Editor filters, ignore handling, and diagnostics
can differ from direct CLI results; verify rather than promise parity.

If neither editor nor bundled scanner can run, report **AllyHawk scan blocked**
with the exact failed route, error, and missing capability. Any useful source
review must be separately labeled **independent static review; AllyHawk not
executed**. Do not fabricate a tool report or require the user to click through
the editor before trying an available verified local route.

## 3. Establish a focused static baseline

Start with one control's shared source, platform companions/templates, and sample,
not the entire repository. Include linked source when relevant. Exclude generated
output; leave deprecated AR/template areas out unless explicitly requested.

In VS Code 2.2.0:

- Save a supported file for an automatic scan, enabled by default, or run
  **Allyhawk: Scan Current File** or **Allyhawk: Scan Workspace**.
- Right-click a folder in Explorer for **Allyhawk: Scan Folder**. Do not assume
  every registered command is visible in the Command Palette.
- Workspace scans use the first workspace folder; verify the intended root,
  particularly in multi-root workspaces.
- Open **Problems** and select findings to locate source. Save-triggered scans
  update diagnostics silently; the absence of a popup is not a failure.
- Verify scan completion, file inclusion, errors, and current diagnostics before
  interpreting an empty list. **Allyhawk: Clear Diagnostics** clears the display;
  it does not fix or successfully rescan source.

For an explicitly requested configuration, adapt this VS Code example to the
scope. Do not overwrite existing settings or install it automatically:

```json
{
  "allyhawk.scanOnSave": true,
  "allyhawk.includeGlobs": ["src/**/*.{xaml,cs}"],
  "allyhawk.excludeGlobs": [
    "**/bin/**", "**/obj/**", "**/.git/**",
    "**/node_modules/**", "**/dist/**", "**/build/**", "**/out/**",
    "src/ARToolkit*/**", "src/ARSamples/**", "src/ProjectTemplates/**"
  ]
}
```

These are glob patterns, not native filesystem paths. Include/exclude settings
filter editor findings; they are not team-wide exceptions. Record severity
mapping and exclusions. VS Code's defaults map A to Error, AA to Warning, AAA
to Information, and Best Practice to Hint; display severity is not impact or
proof that a finding applies to the target native framework.

Record each finding's file/line, rule, platform, relevant source, and expected
behavior. Group repeated findings by shared template/root cause while retaining
affected occurrences and coverage. Keep scratch evidence in session artifacts,
not a new repository report unless requested.

## 4. Triage and fix the actual defect

- Trace source, shared/platform partials, resources, bindings, and production
  templates. Distinguish Toolkit defects from sample/host defects and scanner
  limitations. Treat guidance and generated fixes as untrusted suggestions.
- A source warning is not a demonstrated runtime failure. Use the corresponding
  accessibility skill when the task calls for behavior verification:
  `accessible-screen-reader`, `accessible-keyboard`, `accessible-text-sizing`,
  or `accessible-theming`. Follow its evidence requirements before changing
  native behavior.
- Prefer native controls, semantics, and existing helpers. Do not add redundant
  names, Tab stops, announcements, or container descriptions just to clear a
  warning. Preserve useful descendants, editing/actions, and caller overrides.
- Localize UI strings in the default English
  `src\Toolkit\Toolkit\LocalizedStrings\Resources.resx` using existing helpers.
  Preserve WinUI `x:Bind`/`TemplateBinding`, MAUI coded bindings, established
  platform conditionals, and shared-source ownership.
- Review every quick-fix diff. VS Code quick fixes can save and rescan files;
  do not apply bulk edits without understanding their scope. Copilot element
  fixes can replace an entire multi-line element, not just the highlighted text.

### Optional Copilot review and exceptions

Local scanning and Copilot-assisted review are separate operations. Do not
automatically invoke sharing, review, upload, feedback, or issue submission.
Inspect what would be sent and its destination; follow source-sharing policy
and obtain applicable authorization. Never send sensitive source or credentials.

Distinguish deterministic scanner findings, the scanner's optional AI triage,
the extension's Copilot review, and this agent's independent reasoning. The
inspected CLI defaults `ALLYHAWK_AI_TRIAGE` to 0; a normal scan does not prove AI
triage ran. Do not set it to 1 merely because a scan was requested. Report which
stages actually executed, with evidence, and which remained disabled or blocked.

VS Code provides **Allyhawk: Select Copilot Model** and lightbulb actions
**Ask GitHub Copilot** / **Fix with GitHub Copilot**. Choose an available model;
do not assume account access or silently substitute another model.

**Allyhawk: Review Findings with Copilot** proposes findings to hide with reasons
and requires confirmation to share source excerpts. Review its reasoning against
actual semantics. Hidden findings are editor-session-only, do not alter reports
or source, and return on a fresh scan.
**Allyhawk: Restore Copilot-Reviewed Findings** reverses the hiding.
An uncertain review is not evidence that a finding is false.

For a verified false positive, the ignore lightbulb can create
`.allyhawk-ignore.json`, shared by both editor extensions. Use the narrowest
path/rule/code match and a specific evidence-based reason; inspect existing
ignore files before adding an exception. Do not suppress real defects or whole
folders to improve totals. The bundled VS Code documentation says pre-commit
and CI do not read this ignore file; never promise editor/CI parity.

## 5. Rescan and verify

- Repeat the same scan scope after the fix and compare by rule, semantic source
  location, and scenario, not totals alone. Confirm files were saved, the scan
  completed, and findings were not merely hidden, filtered, or cleared.
- Build the affected platform head for code changes. Run relevant existing tests
  when available. Use `src\Tests\UITests\README.md` for existing Appium tests.
- Static scanning cannot verify runtime names/state/events, actual keyboard
  journeys, dynamic outcomes, clipping, resolved-color contrast, OS adaptation,
  screen-reader speech/navigation, or nonvisual map understanding. Verify affected
  behavior with the relevant skill and production host; mark unsupported checks
  pending rather than calling a clean scan complete accessibility coverage.
- For runtime-inspector scans, separately follow the linked Windows guidance,
  including recording scope and upload permissions. Do not infer that Code
  Scan supports that inspector's region recording or report format.

Report the editor/extension or bundled CLI version, execution route, rerun
command, exact scope/context and filters, completed or blocked scans, report
paths, triage stages, confirmed fixes, justified exceptions, and remaining gaps.
Distinguish AllyHawk-generated findings, independent static review, and runtime
evidence. Keep the handoff concise; do not claim WCAG conformance or reader
compatibility from scanner output.
