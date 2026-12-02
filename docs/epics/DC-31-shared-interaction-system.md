# DC-31 — Shared Interaction System and Desktop Workflow Foundations

- **Status:** Proposed; foundational P0/P1
- **Story range:** DC-380–DC-449
- **Dependencies:** DC-01 application shell, DC-02 project lifecycle, DC-03 shared model, DC-29 Git history
- **Purpose:** Define reusable, consistent, testable interaction behavior across every DragonCAD workspace. This epic describes interaction primitives; domain epics still own domain-specific workflows and acceptance criteria.

## Product rules

- Every interaction works predictably with pointer and keyboard where applicable.
- Shared behavior is implemented once as reusable application services/components, with domain-specific policies supplied by the owning workspace.
- User actions are commands with explicit preconditions, results, undo/redo semantics, validation, and telemetry/privacy policy.
- Preview before mutation for consequential spatial or batch actions.
- Cancellation restores the pre-operation state; partial completion is explicit and recoverable.
- No interaction depends solely on color, hover, pointer precision, or a hidden modifier.
- CAD coordinates, document coordinates, screen coordinates, and physical units are distinct types/concepts.
- Drag/drop is a family of typed operations, not a generic "move anything anywhere" mechanism.

## Pointer, selection, and hit testing

- **DC-380 P0 — Unified selection model.** Selection is stable-ID based, scoped to a document/workspace, supports single/multiple/none, and synchronizes canvas, tree, list, and properties inspector.
- **DC-381 P0 — Pointer hit testing.** Resolve topmost/nearest eligible object using configurable tolerances; distinguish overlapping selectable objects; expose cycling/ambiguity UI.
- **DC-382 P0 — Click selection.** Define replace/add/toggle selection, modifier keys, blank-space behavior, and click-vs-drag threshold consistently.
- **DC-383 P0 — Box selection.** Support left-to-right containment and right-to-left intersection where relevant; preview selected set; filter by object type/visibility/lock.
- **DC-384 P1 — Lasso selection.** Freeform selection with deterministic intersection rules, cancellation, and accessible alternative.
- **DC-385 P1 — Select by type/property.** Query selection by object type, layer, net, value, status, rule finding, and attributes; preview before applying.
- **DC-386 P1 — Selection sets and isolation.** Save/reuse named sets; isolate selected objects; restore previous visibility/selection.
- **DC-387 P1 — Lock/hide/selectability controls.** Locked/hidden/nonselectable objects are visually distinct and cannot be accidentally edited.
- **DC-388 P1 — Selection navigation.** Cycle overlapping objects and move selection by hierarchy, connectivity, spatial adjacency, and next/previous result.

## Drag, drop, move, and transform

- **DC-389 P0 — Typed drag session.** Drag sessions carry source identity/type, allowed operations, pointer origin, preview, cancellation token, and target negotiation; invalid drops do not mutate data.
- **DC-390 P0 — Drag preview and target feedback.** Show ghost/outline, valid/invalid target state, snap result, and precise placement before commit.
- **DC-391 P0 — Move selected objects.** Move one or many selected objects with live preview, constraints, snapping, collision/overlap policy, and one atomic undoable command.
- **DC-392 P0 — Copy selected objects.** Copy creates new stable IDs, preserves internal references, remaps external references by policy, and previews the result.
- **DC-393 P1 — Duplicate in place/offset.** Duplicate with deterministic offset or cursor placement; repeated duplication behavior is configurable.
- **DC-394 P1 — Rotate objects.** Rotate around explicit pivot with angle entry, increments, preview, orientation rules, and undo.
- **DC-395 P1 — Mirror/flip objects.** Define axis, anchor, text/readability policy, pin/pad identity preservation, and domain-specific restrictions.
- **DC-396 P1 — Align and distribute.** Align edges/centers/baselines and distribute spacing; support key object, selection bounds, numeric spacing, preview, undo.
- **DC-397 P1 — Reorder and reparent by drag/drop.** Tree/list/tab reordering validates parent/child rules and prevents cycles or invalid ownership.
- **DC-398 P1 — Cross-document drag/drop.** Define copy/link/move semantics, source revision, ID remapping, dependencies, and confirmation across documents/projects.
- **DC-399 P1 — File and asset drop.** Accept supported files into projects, classify safely, preview import mapping, quarantine unsafe content, and preserve originals.
- **DC-400 P1 — Library-to-editor drag/drop.** Place component/library items into valid editors; enforce required definitions/variants and create undoable placement.
- **DC-401 P1 — Inventory-to-production drag/drop.** Allocate stock to BOM/work order only through validated reservation commands; prevent oversubscription and stale quantity assumptions.
- **DC-402 P1 — Drag auto-scroll and edge behavior.** Auto-scroll large canvases/lists/panels with speed limits, target visibility, and cancellation.
- **DC-403 P1 — Drag keyboard modifiers.** Define copy/link/constrain/alternate action modifiers, display hints, support configurable bindings, and provide non-modifier alternatives.
- **DC-404 P1 — Touch/stylus input.** Where platform supports it, support pen/touch selection and gestures without breaking mouse precision workflows.
- **DC-405 P1 — Drag/drop accessibility.** Provide keyboard equivalent, focusable source/targets, announced target validity, and accessible alternative to spatial dragging.

## Canvas navigation and precision

- **DC-406 P0 — Pan viewport.** Pan by supported mouse/keyboard/trackpad methods without changing document geometry; preserve view state.
- **DC-407 P0 — Zoom viewport.** Zoom around pointer/selection/center with limits, smoothness, exact percentage, and deterministic behavior.
- **DC-408 P0 — Fit and frame commands.** Fit all, selected, page, board, object, and previous view; avoid clipping and preserve useful margins.
- **DC-409 P0 — Grid and snap engine.** Separate display grid from snap grid; support units, origins, multiple grids, overrides, and deterministic coordinate conversion.
- **DC-410 P1 — Snap guides and alignment hints.** Offer temporary object/edge/center/grid guides with clear priority and escape/disable controls.
- **DC-411 P1 — Precision coordinate entry.** Enter exact position, dimension, angle, spacing, and units; validate ranges and round-trip values without precision loss.
- **DC-412 P1 — Measurement and dimension tools.** Measure distance, angle, radius, clearance, and area with explicit units, precision, and reference geometry.
- **DC-413 P1 — View layers and visibility.** Toggle, isolate, reorder, lock, and configure layers; maintain editor-specific presets and clear active-layer indication.
- **DC-414 P1 — View navigation history.** Back/forward viewport states, recent zooms, and named views independent of document undo history.

## Clipboard, commands, and shortcuts

- **DC-415 P0 — Typed clipboard contract.** Copy/paste structured objects with schema/version, dependencies, stable-ID remapping, and safe fallback for unsupported payloads.
- **DC-416 P0 — Cut/copy/paste operations.** Respect selection, permissions, document types, reference integrity, and undo; cut only removes after clipboard success.
- **DC-417 P1 — Clipboard interoperability.** Support text, images, supported interchange formats, and DragonCAD-native payloads with explicit conversion previews.
- **DC-418 P0 — Central command registry.** Commands have stable IDs, labels, categories, availability predicates, execution, result, cancellation, and shortcut metadata.
- **DC-419 P0 — Context menus.** Menus reflect selection/context, permissions, and valid operations; keyboard invocation and consistent ordering supported.
- **DC-420 P1 — Shortcut manager.** Configurable per workspace/context; conflict detection, defaults, import/export, reset, discoverability, and platform conventions.
- **DC-421 P1 — Command search and aliases.** Search synonyms, recent/favorite commands, command descriptions, shortcut hints, and fuzzy matching.
- **DC-422 P1 — Repeat last command.** Repeat eligible commands with safe parameter reuse; never replay destructive or external actions without required confirmation.
- **DC-423 P1 — Command macros/recording.** Record supported deterministic command sequences, parameterize inputs, preview effects, and report non-recordable actions.

## Editing, properties, forms, and feedback

- **DC-424 P0 — Domain command execution contract.** Commands validate preconditions, apply atomically, return typed outcomes, support cancellation, and produce undo records where reversible.
- **DC-425 P0 — Undo/redo integration.** One user-intent operation creates a coherent history unit; group related edits; define non-undoable external effects and compensating actions.
- **DC-426 P0 — Properties inspector contract.** Typed property editors validate locally and in domain; commit/cancel semantics explicit; multi-selection mixed values supported.
- **DC-427 P1 — Inline editing.** Rename/value/text editing supports validation, keyboard navigation, commit/cancel, focus restoration, and undo.
- **DC-428 P1 — Multi-edit properties.** Edit common properties across selected objects; distinguish unchanged/mixed/unsupported values; preview and validate all targets atomically.
- **DC-429 P1 — Validation feedback.** Inline, canvas, list, and global findings share stable IDs/severity/rule/evidence/navigation; stale findings are marked.
- **DC-430 P1 — Notifications and toasts.** Distinguish transient notice, actionable failure, background completion, and persistent warning; avoid hiding critical errors.
- **DC-431 P1 — Task center.** List long-running jobs with progress, phase, cancellation, logs, retry policy, and result navigation; progress is truthful.
- **DC-432 P1 — Confirmation policy.** Confirm destructive, irreversible, external, paid, publish, or high-impact actions with scope/consequences; avoid needless confirmation for reversible local edits.
- **DC-433 P1 — Empty/loading/error states.** Every data-driven view has useful empty, loading, partial, offline, permission, and recoverable error states.
- **DC-434 P1 — Search/filter/sort contract.** Consistent query syntax, filter chips, sort direction, clear/reset, persistence, and no-results explanation.
- **DC-435 P1 — Bulk operations.** Preview affected count/items, permissions, skipped items, validation, cancellation, progress, rollback/partial result, and audit where consequential.

## Workspace, document, and navigation behavior

- **DC-436 P0 — Focus model.** Keyboard focus order, active editor, modal scope, focus restoration, and visible focus are deterministic.
- **DC-437 P1 — Tab lifecycle.** Open, pin, reorder, duplicate view, split, close, close others, close saved, restore closed, and dirty-state protection.
- **DC-438 P1 — Dock layout behavior.** Dock, tab, split, float, resize, collapse, hide, restore, reset, and multi-monitor recovery.
- **DC-439 P1 — Breadcrumb and object navigation.** Show project/document/hierarchy/object context and support keyboard navigation to parent/related objects.
- **DC-440 P1 — Recent/favorite navigation.** Recent documents, locations, components, commands, searches, and named views with privacy controls.
- **DC-441 P1 — Cross-probe navigation.** Selecting an object in one view highlights/navigates linked representations in other views while preserving independent selection where needed.
- **DC-442 P1 — Multi-view synchronization.** Define shared document state vs independent viewport/selection state across split views and windows.
- **DC-443 P2 — Workspace customization.** Save, share, import/export, version, reset, and migrate layouts with missing-panel recovery.

## Accessibility, input adaptation, and interaction quality

- **DC-444 P0 — Accessible interaction primitives.** Semantic roles/names, screen-reader announcements, keyboard operation, focus visibility, and accessible errors.
- **DC-445 P0 — High-DPI and scaling.** Crisp rendering and usable hit targets across monitor scale factors; geometry remains independent of display scale.
- **DC-446 P1 — Reduced motion and animation settings.** Respect OS preference; provide immediate alternatives and avoid motion-only feedback.
- **DC-447 P1 — Input device profiles.** Mouse, trackpad, pen, and keyboard navigation profiles; configurable gestures and platform conventions.
- **DC-448 P1 — Interaction telemetry privacy.** Local diagnostics are opt-in where appropriate; no project geometry/content or sensitive values sent by default.
- **DC-449 P1 — Interaction conformance test harness.** Reusable automated tests for selection, drag/drop, snapping, clipboard, focus, undo, cancellation, keyboard, accessibility, and platform behavior.

## Cross-workspace scenarios required for acceptance

Test representative flows across schematic, PCB, component library, IDE, file/project browser, production planning, inventory, sourcing, and business workspaces. Each workspace must declare its valid draggable sources/targets, copy/move/link semantics, coordinate system, constraints, validation, and undo policy. A generic shared interaction engine does not imply every object can be dropped into every target.

## Exit criteria

- Shared primitives are reused by at least schematic, PCB, component library, project browser, and one non-CAD workspace.
- Pointer and keyboard workflows are tested; drag/drop includes invalid target, cancellation, snapping, multi-selection, and undo.
- No partial mutation remains after cancelled/failed atomic operations.
- Coordinate/unit conversion tests demonstrate no accumulated geometry drift.
- Accessibility and high-DPI tests run on supported platforms.
- Domain-specific epics link to these shared contracts rather than re-specifying contradictory behavior.
