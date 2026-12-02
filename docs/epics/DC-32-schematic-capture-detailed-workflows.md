# DC-32 — Schematic Capture: Detailed Workflow and Editing Specification

- **Status:** Proposed; core P0/P1
- **Story range:** DC-450–DC-509
- **Dependencies:** DC-04/DC-30 component model, DC-05 schematic baseline, DC-06 connectivity/ERC, DC-31 shared interaction system
- **Scope:** This epic decomposes schematic capture into independently testable workflows. Shared selection, drag/drop, commands, snapping, clipboard, undo, focus, and accessibility contracts are defined in DC-31 and are not reimplemented here.

## Document and sheet lifecycle
- **DC-450 P0 — Create schematic document.** Create a typed schematic document linked to a product/project; validate metadata, stable identity, units, grid, and schema.
- **DC-451 P0 — Add, rename, reorder, and delete sheets.** Preserve stable sheet IDs and references; prevent deleting referenced content without explicit resolution; undo all structural edits.
- **DC-452 P0 — Multi-sheet navigation.** Navigate sheet list, hierarchy, previous/next, and linked objects; restore per-sheet viewport and selection.
- **DC-453 P1 — Sheet templates and title blocks.** Apply templates/title blocks with editable fields, revision metadata, and safe replacement preview.
- **DC-454 P1 — Sheet frame and page setup.** Configure page size, orientation, margins, frame zones, title block, and print scale without changing electrical geometry.
- **DC-455 P1 — Schematic hierarchy.** Create hierarchical sheets/instances with stable paths, ports, and explicit parent-child relationships; detect cycles and unresolved references.
- **DC-456 P1 — Reusable schematic blocks.** Define parameterized reusable blocks with documented ports, versioning, dependencies, and controlled instantiation.
- **DC-457 P1 — Sheet and design variants.** Support population/design variants and conditional content without duplicating logical identities; resolve variant-specific connectivity.
- **DC-458 P2 — Multi-channel/repeated circuitry.** Represent repeated channels with instance paths, reference annotation rules, and shared-source definitions.
- **DC-459 P1 — Sheet compare and print preview.** Compare sheet revisions semantically and preview page tiling, scale, clipping, and title-block values.

## Component placement and annotation
- **DC-460 P0 — Place library component.** Place selected device/gate variant from library with preview, valid symbol selection, stable instance identity, and exact library revision pinning.
- **DC-461 P0 — Place multi-gate device units.** Place additional gates while preserving shared device identity, unit numbering, reference designator, and package mapping.
- **DC-462 P0 — Place power/supply symbols.** Support explicit and library-defined supply symbols with visible connectivity semantics and ERC behavior.
- **DC-463 P1 — Place connectors and off-page references.** Create typed ports/off-page connectors with scope, direction, naming, and cross-sheet resolution.
- **DC-464 P0 — Reference designator annotation.** Annotate by sheet, hierarchy, prefix, and configurable sequence; detect duplicates and preserve stable instance IDs.
- **DC-465 P1 — Re-annotate selected/all components.** Preview changed references and downstream effects; support deterministic ordering and undo.
- **DC-466 P1 — Component value and field visibility.** Configure value, name, MPN, footprint, manufacturer, and custom fields per instance/library policy.
- **DC-467 P1 — Attribute propagation and override.** Define inherited library attributes vs instance overrides; show source and prevent accidental loss on library update.
- **DC-468 P1 — Component variant population.** Resolve DNP/fit options and alternate device choices per variant; generate clear BOM/population outputs.
- **DC-469 P1 — Pin/gate swap in placed design.** Enforce library swap equivalence, update connectivity and annotation atomically, and report physical mapping implications.

## Wires, junctions, labels, buses, and connectivity authoring
- **DC-470 P0 — Draw orthogonal wires.** Create connected wire segments with grid snapping, bend preview, endpoint feedback, and atomic undo.
- **DC-471 P1 — Draw angled/curved wire segments.** Support configured routing styles and geometry constraints without ambiguous electrical junctions.
- **DC-472 P0 — Wire endpoint attachment.** Attach to pins, wire endpoints, junctions, ports, and labels according to explicit electrical rules; detect near-miss gaps.
- **DC-473 P0 — Junction creation and deletion.** Create/remove junctions with clear connected-branch semantics; never infer a junction from visual crossing alone unless configured and explicit.
- **DC-474 P0 — Wire crossing semantics.** Distinguish crossing-with-connection, crossing-without-connection, and bridge styles; render and serialize consistently.
- **DC-475 P0 — Wire bend editing.** Insert, remove, move, and reshape vertices while preserving intended connectivity and minimum geometry constraints.
- **DC-476 P1 — Wire net highlighting.** Highlight complete connected net across sheets/hierarchy and list all member pins/segments/labels.
- **DC-477 P0 — Net labels.** Place local/global/hierarchical labels with scope, naming rules, collision handling, and live connectivity preview.
- **DC-478 P1 — Label rename and propagation.** Rename a net label with preview of all affected connectivity and references; support undo and conflict diagnostics.
- **DC-479 P1 — Bus definition and drawing.** Define bus names/ranges and draw bus segments with validated member syntax and visual expansion.
- **DC-480 P1 — Bus entries and member connections.** Connect scalar nets to bus members; validate index/range/name and prevent accidental ambiguous joins.
- **DC-481 P1 — Net aliases and equivalence.** Define aliases with explicit scope and conflict rules; show canonical name and all aliases.
- **DC-482 P1 — No-connect markers.** Mark intentionally unused pins; distinguish from unconnected errors and preserve per-variant semantics.
- **DC-483 P1 — Net class assignment.** Assign nets to typed classes with precedence, inheritance, and downstream PCB constraint linkage.
- **DC-484 P1 — Differential pair declarations.** Define positive/negative net relationships, naming, polarity, and pair-level constraints; detect incomplete or conflicting pairs.
- **DC-485 P2 — Net tie and intentional connection exceptions.** Model approved net-tie components/connection exceptions with explicit ERC/PCB semantics.

## Graphics, notes, and documentation
- **DC-486 P1 — Schematic graphics primitives.** Draw lines, rectangles, circles, arcs, polygons, and fills on defined non-electrical layers.
- **DC-487 P1 — Text and rich annotations.** Add text, formatted notes, hyperlinks, fields, and engineering units with predictable fonts and export.
- **DC-488 P1 — Callouts and revision notes.** Link notes to stable objects/findings/revisions; preserve anchors when objects move or change.
- **DC-489 P1 — Datasheet and document links.** Attach component datasheets and project documents with source, revision, and safe external-link handling.
- **DC-490 P1 — Sheet cross-reference tables.** Generate references for off-page connectors, hierarchical ports, and related sheet locations; update deterministically.
- **DC-491 P2 — Design notes and calculation blocks.** Store equations/assumptions with typed units and visible provenance; distinguish explanatory notes from validated calculations.

## Navigation, inspection, and editing assistance
- **DC-492 P0 — Find component by reference/value.** Search current sheet/all sheets by reference, value, MPN, attributes, and stable identity; navigate and highlight.
- **DC-493 P0 — Find net and pin.** Search by net name, component reference, pin number/name, and hierarchy path; show all endpoints.
- **DC-494 P1 — Cross-probe schematic to PCB.** Select a component/net/pin and navigate to linked PCB objects; show missing/unplaced/unrouted state.
- **DC-495 P1 — Cross-probe to library definition.** Navigate from placed symbol/pin to exact pinned library revision, device/gate, and pin metadata.
- **DC-496 P1 — Highlight connectivity paths.** Trace connected path and branch endpoints; distinguish logical connectivity from geometric proximity.
- **DC-497 P1 — Object properties and source inspection.** Inspect identity, library revision, attributes, connectivity, validation, and provenance without editing.
- **DC-498 P1 — Schematic design rules and conventions.** Configure title, naming, annotation, sheet, and graphical conventions; report violations separately from electrical ERC.
- **DC-499 P1 — Schematic compare view.** Compare revisions with added/removed/moved/modified components, wires, labels, pins, and attributes; navigate each change.
- **DC-500 P1 — Schematic cleanup suggestions.** Detect dangling wires, inconsistent labels, overlaps, unreadable text, and layout issues; suggestions are previewable and never auto-apply.

## Output, interoperability, and production handoff
- **DC-501 P0 — Generate canonical netlist.** Export deterministic netlist with stable component/pin/net identities, attributes, variants, and source revision.
- **DC-502 P1 — Netlist formats.** Support documented interchange formats with mapping reports, encoding/units, and unsupported-field warnings.
- **DC-503 P1 — Schematic PDF/print output.** Export sheets with scale, page layout, fonts, line weights, links, and reproducible metadata.
- **DC-504 P1 — Vector graphics export.** Export supported vector format preserving geometry/text/layers and reporting unsupported constructs.
- **DC-505 P1 — BOM extraction from schematic.** Produce variant-aware grouped BOM with manufacturer/MPN, value, footprint, DNP, quantity, and provenance.
- **DC-506 P1 — Schematic-to-PCB consistency.** Compare logical components, pins, nets, and variants against PCB; report missing, extra, and mismatched items.
- **DC-507 P1 — EAGLE schematic migration validation.** Compare imported sheet hierarchy, symbols, wires, labels, buses, junctions, attributes, and connectivity to source.
- **DC-508 P2 — Schematic design review package.** Bundle revision, sheets, netlist, ERC report, BOM, referenced docs, and provenance manifest.
- **DC-509 P2 — Schematic release baseline.** Freeze a reviewed schematic revision with checks, approvals, outputs, and trace links to product revision.

## Cross-cutting acceptance

All stories use DC-31 shared selection, drag/drop, snapping, command, clipboard, undo, focus, accessibility, task, and error contracts. Electrical meaning is stored in the connectivity model, not inferred from pixels. Every mutation is stable-ID based, undoable where appropriate, deterministic under save/reload, and covered by domain tests plus UI workflow tests. Imported content preserves source provenance and reports unsupported semantics.

## Exit criteria

A user can author a multi-sheet hierarchical schematic using library components, gates, pins, wires, buses, labels, and variants; navigate and inspect connectivity; compare and validate revisions; generate deterministic netlists/BOM/print outputs; and migrate supported EAGLE schematics with a semantic comparison report.
