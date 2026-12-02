# DC-34 — Integrated IDE, Firmware, and Hardware Bring-Up

- **Status:** Proposed; core P0/P1
- **Story range:** DC-580–DC-639
- **Dependencies:** DC-02 project lifecycle, DC-03 product/revision model, DC-13 IDE baseline, DC-29 Git, DC-30 components, DC-31 interactions
- **Purpose:** Specify the integrated software development environment as a first-class engineering workspace connected to hardware design, builds, devices, tests, and releases.

## Workspace, projects, and source navigation
- **DC-580 P0 — Firmware project model.** Associate one or more firmware projects with product/board/variant IDs and exact revision relationships.
- **DC-581 P0 — Source tree and workspace browser.** Browse files/folders, filter, reveal paths, create/rename/move/delete with safe project-root boundaries and undo where feasible.
- **DC-582 P0 — Multi-file editor tabs.** Open, pin, split, preview, reorder, restore, and close files with dirty-state and external-change protection.
- **DC-583 P0 — Language-aware editor foundation.** Provide syntax highlighting, code folding, bracket matching, indentation, whitespace controls, encoding, line endings, and large-file behavior.
- **DC-584 P1 — Editor navigation.** Go to line/symbol/file, back/forward, bookmarks, breadcrumbs, outline, and recent locations.
- **DC-585 P1 — Multi-cursor and selection editing.** Support multiple carets, column selection, line operations, duplicate/move lines, and accessible alternatives.
- **DC-586 P1 — Search and replace.** Search current file/workspace/regex with preview, scope, case/word options, replacement preview, and undo.
- **DC-587 P1 — Code snippets and templates.** Create/import/manage snippets with language/project scope, placeholders, and safe expansion.
- **DC-588 P1 — Formatter integration.** Configure formatters per language/project; preview changes; respect ignore files and cancellation.
- **DC-589 P1 — Editor settings and profiles.** Configure fonts, tab width, wrapping, minimap, rulers, themes, and workspace-specific profiles.

## Language services and code intelligence
- **DC-590 P0 — Language server protocol integration.** Discover/configure LSP servers, manage lifecycle, capabilities, logs, and isolation per workspace.
- **DC-591 P1 — Diagnostics and squiggles.** Display compiler/language diagnostics with severity, source, location, stale state, and navigation.
- **DC-592 P1 — Completion and signature help.** Context-aware completion, documentation, overloads, and keyboard acceptance behavior.
- **DC-593 P1 — Go to definition/references.** Navigate definitions, declarations, implementations, and references with workspace indexing.
- **DC-594 P1 — Rename symbol safely.** Preview semantic references and edits; avoid blind text replacement; apply atomically with undo.
- **DC-595 P1 — Refactoring actions.** Support language-provided safe refactors with preview, conflict reporting, and tests where available.
- **DC-596 P1 — Inline documentation and symbol outline.** Show source docs, types, and file symbol hierarchy without blocking editing.
- **DC-597 P2 — Cross-language hardware symbol links.** Link firmware register/pin references to MCU component pins, peripherals, nets, and datasheet evidence when mappings exist.

## Build systems, toolchains, and artifacts
- **DC-598 P0 — Toolchain profiles.** Configure compiler, SDK, board support package, programmer, environment, and version with validation.
- **DC-599 P0 — Build task model.** Define build/clean/test/package tasks with inputs, outputs, dependencies, cancellation, and structured results.
- **DC-600 P0 — Build execution.** Run builds asynchronously with streaming output, exit status, duration, cancellation, and reproducible command details.
- **DC-601 P1 — Build configurations.** Support debug/release/custom configurations, defines, optimization, symbols, and per-variant settings.
- **DC-602 P1 — Build problem navigation.** Parse compiler output into navigable diagnostics while preserving raw logs and unknown tool formats.
- **DC-603 P1 — Artifact management.** Track binaries, maps, symbols, checksums, toolchain, configuration, source revision, and retention.
- **DC-604 P1 — Build reproducibility.** Capture dependency locks, compiler versions, environment inputs, and build provenance; report nondeterministic inputs.
- **DC-605 P1 — Build matrix.** Build supported boards/MCUs/variants/configurations with parallelism limits, per-target results, and cancellation.
- **DC-606 P1 — Dependency/package management.** Resolve libraries and packages with version constraints, licenses, hashes, offline cache, and vulnerability status.
- **DC-607 P2 — Build cache.** Cache deterministic intermediate outputs with content keys, invalidation, quota, and safe cleanup.
- **DC-608 P2 — Custom build system adapters.** Add documented adapters for CMake, Make, PlatformIO, Arduino CLI, vendor IDE CLIs, and other verified toolchains.

## Terminal, devices, serial, and programming
- **DC-609 P0 — Integrated terminal.** Provide shell sessions rooted safely in project/workspace with profiles, environment, output history, and process cancellation.
- **DC-610 P1 — Task terminal integration.** Run tasks in managed terminals with command provenance, exit code, cancellation, and raw output retention.
- **DC-611 P0 — Serial monitor.** Connect to authorized serial ports with baud/data/stop/parity settings, timestamps, filtering, capture, and disconnect recovery.
- **DC-612 P1 — Serial plotting.** Parse configurable telemetry streams and plot values with units, time base, pause, export, and malformed-line handling.
- **DC-613 P1 — Device discovery.** Enumerate supported debug/programming/serial devices with permission, driver, identity, and ambiguity handling.
- **DC-614 P1 — Flash/program device.** Select target/artifact/programmer, preview operation, verify compatibility, require confirmation for destructive actions, and report result.
- **DC-615 P1 — Firmware verification/readback.** Verify programmed image/hash where supported; distinguish unsupported readback from successful verification.
- **DC-616 P1 — Debug adapter integration.** Configure supported debug probes and backends with capability discovery and secure process handling.
- **DC-617 P1 — Source-level debugging.** Breakpoints, stepping, watches, call stack, threads, memory/register views, and graceful unsupported-feature behavior.
- **DC-618 P1 — Hardware reset and boot modes.** Control supported reset/boot pins and sequences with explicit target/probe compatibility.
- **DC-619 P2 — Multi-device sessions.** Manage multiple connected devices with clear session identity, exclusive resource handling, and per-device logs.

## Hardware/software integration and testing
- **DC-620 P0 — Firmware-to-board pin mapping.** Link MCU pins/peripherals to schematic nets and PCB pads using explicit verified mapping data.
- **DC-621 P1 — Peripheral configuration review.** Compare firmware peripheral/pin configuration against design connectivity and report conflicts.
- **DC-622 P1 — Hardware test plans.** Define test steps, instruments, limits, firmware revision, board revision, and expected evidence.
- **DC-623 P1 — Automated hardware tests.** Execute scripts against supported instruments/devices with timeouts, cancellation, safety interlocks, and result provenance.
- **DC-624 P1 — Test result traceability.** Link result, operator, device serial/lot, firmware, board revision, environment, and calibration evidence.
- **DC-625 P1 — Test fixture integration.** Define fixture interfaces, pin maps, calibration, supported commands, and fixture revision.
- **DC-626 P1 — Hardware log capture.** Capture serial/debug/test logs with timestamps and link them to build, device, and test session.
- **DC-627 P2 — Hardware-in-the-loop orchestration.** Coordinate build, flash, instrument setup, test execution, analysis, and cleanup with safety gating.
- **DC-628 P2 — Firmware update package.** Create signed/versioned update bundles with target compatibility, release notes, checksums, and rollback policy.
- **DC-629 P2 — Field diagnostics bundle.** Collect opt-in device logs/config/build identifiers with privacy controls and redaction.

## IDE Git, automation, and extensibility
- **DC-630 P0 — Shared Git history in IDE.** Show project branch/history/diff/status using DC-29 services and standard friendly terminology.
- **DC-631 P1 — Code-aware change review.** Review source diffs, generated files, build artifacts, and cross-linked hardware objects before publish.
- **DC-632 P1 — Debug/build task presets.** Save/share task configurations with schema version, project scope, and secret-safe environment handling.
- **DC-633 P1 — Workspace automation hooks.** Trigger validated tasks on explicit user events; prevent recursive/untrusted execution and provide audit.
- **DC-634 P1 — Scripted engineering workflows.** Run approved scripts with permissions, sandboxing, inputs/outputs, cancellation, and logs.
- **DC-635 P1 — IDE extension API.** Expose versioned capability-limited extension points for language tools, tasks, debuggers, and views.
- **DC-636 P1 — Extension trust and permissions.** Sign/verify packages where supported; declare permissions; isolate untrusted extensions; allow disable/revoke.
- **DC-637 P2 — Remote development support.** Connect to remote build/debug environments with secure transport, capability discovery, and clear local/remote file state.
- **DC-638 P2 — AI code assistance with project context.** Provide explain/edit/test proposals linked to source revision and related hardware; preview diffs and require approval.
- **DC-639 P2 — Firmware release baseline.** Freeze source revision, toolchain, build configuration, artifacts, tests, signatures, approvals, and compatible hardware revisions.

## Exit criteria

A user can associate firmware with a board/product revision, edit and navigate source, build with recorded toolchains, inspect diagnostics, connect to supported devices, flash/debug, run traceable hardware tests, and publish a reproducible firmware release linked to exact hardware revisions. All external processes are cancellable, logged safely, and never execute untrusted project scripts without explicit trust/permission.
