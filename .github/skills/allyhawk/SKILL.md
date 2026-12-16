---
name: allyhawk
description: Run AllyHawk Code Scan for a Toolkit control and platform, triage an existing report or editor diagnostics, or perform an explicitly requested AllyHawk for Windows live scan or recording. Use for AllyHawk findings, fixes, false positives, rescans, and installation guidance.
---

# AllyHawk accessibility scans

Choose the route the user requested. A **scan or recording is report-only**:
do not edit source, apply quick fixes, or add ignore rules. A request to
**triage or fix** reported issues includes fixing confirmed in-scope defects
and rechecking them, unless the user asks for analysis only. Neither a generic
accessibility audit nor a Code Scan request authorizes a Windows recording.

| Request | Action |
| --- | --- |
| Code Scan for a control/platform | Identify the files, run the actual scanner, and show its findings. No app launch required. |
| Triage existing results | Use the supplied report, file path, or pasted diagnostics as the baseline. Do not claim to have run that scan. Ask for the missing report or scope if the findings cannot be identified. |
| Windows live scan or recording | Use the Windows inspector only for the requested host, control, and actions. List the issues from the completed report. |
| Both scans | Keep static and live evidence distinct in one findings table. Scan shared source once, and operate only one target app at a time. |

## Code Scan: scope, execute, show findings

Trace the control definition, linked/shared source, platform companions, default
templates, and relevant resources or host code. Use project imports to establish
which files apply to the requested platform; do not scan the whole repository
or include other heads by default. Distinguish files selected for findings
from the larger context the scanner needs to resolve styles and types.

Follow the [Code Scan execution reference](references/code-scan.md) for editor
commands, verified bundled CLI invocation, local-processing controls, and report
validation. Prefer the requested editor if available; otherwise present verified
CLI findings in Copilot and identify the route. CLI output does not populate
VS Code's Problems panel or Visual Studio's Error List. If a particular output
surface is required but inaccessible, say so. Report version, actual file
coverage, warnings, and findings by rule and file/line. Distinguish **zero
findings on a completed scope** from excluded files or an incomplete scan.

## Windows: scope, record or scan, show findings

Follow the [Windows inspector reference](references/windows-live.md) and the
[shared runtime permissions and evidence contract](../references/accessibility-verification.md).
Use the requested WPF, WinUI, or MAUI Windows app, production control, and
representative data. Confirm capture scope and upload behavior before recording.
Verify the target, control subtree, severity filters, and completion of each
requested action. Read the actual report and list rule, affected element/state,
and observed issue. Separate failed capture steps or unreachable states from
violations; a zero count on a failed step is not a pass.

## If the requested tool is unavailable

Distinguish **not installed** from **installed but not runnable here**, an
unsupported platform, or a scan that ran with errors. Name the missing tool,
editor profile/host or app, and the route tried. A downloaded installer is not
proof of installation. Do not install software or restart an editor without
authorization.

- **VS Code Code Scan:** Obtain the matching AllyHawk Code Scan VSIX from the
  approved distributor. In the intended profile/host use **Extensions → … →
  Install from VSIX**, then verify the extension is enabled and its scan command
  appears. Check the installed version's prerequisites.
- **Visual Studio Code Scan:** Obtain the Visual Studio edition of the VSIX;
  open it with Visual Studio's VSIX Installer, select the intended instance,
  follow its restart instructions, and verify it under **Manage Extensions**.
- **AllyHawk for Windows:** This is a separate desktop inspector; installing
  either editor extension does not install it. Obtain the approved Windows
  installer from the organization's software catalog or AllyHawk distributor,
  follow its installation instructions, then launch it and confirm the target
  app is selectable. If the distribution location is unknown, ask for the
  approved package or link; do not guess a download URL.

If execution remains blocked, give the exact blocker. The user can still supply
a previous report or copy diagnostics from Problems/Error List for triage;
label that evidence separately from a new scan or independent code review.

## Triage, fix, and rerun

1. Match each finding to the scanned revision/configuration where known. Trace
   the cited source or native element to its template, state, and owner
   (Toolkit, sample/host, or tooling). Group duplicates by root cause but retain
   every occurrence. If the report is stale, incomplete, or lacks enough detail
   to locate the issue, refresh the permitted baseline or mark it pending.
2. **Confirmed defect:** Record expected versus observed behavior and fix the
   responsible in-scope layer. For runtime claims, use the relevant keyboard,
   screen-reader, text-sizing, or theming checks in the real host. Respect
   caller overrides and native behavior; a quick fix is a suggestion, not proof.
3. **Confirmed false positive:** Record why the rule does not apply and the
   supporting evidence. For Code Scan, use the editor's narrow rule/path/code
   exception in `.allyhawk-ignore.json` when appropriate; preserve existing
   entries and verify the installed version's format. Do not equate suppression
   with a fix or assume CLI/CI honors editor ignores. For Windows live findings,
   record the disposition in the audit, **not** in the Code Scan ignore file.
   If evidence is insufficient, mark **pending**; do not suppress it.
4. After changes, build/test the affected code and repeat the original audit
   with comparable scope: same scanner/files/context/filters for Code Scan;
   same app, subtree, states, actions, and severities for an authorized live
   rerun. Respect recording permissions on reruns. Compare by rule and semantic
   location, not counts. Record persistent and new findings; distinguish a
   verified repair from an edit awaiting retest. Never present a different
   tool, a cleared diagnostics panel, or an unexecuted rerun as verification.

Lead the handoff with **fixed and reverified**, **confirmed false positives**,
and **open or pending**. For scan-only requests list findings as *not triaged*
instead. Use one row per finding or root cause:

| Source / rule | File:line or element / state | Disposition and evidence | Fix or exception | Rerun result / blocker |
| --- | --- | --- | --- | --- |

Include the report path or diagnostic source and enough scope to reproduce it.
If another accessibility skill is in use, add these fields to the shared audit
rather than starting a second report.
