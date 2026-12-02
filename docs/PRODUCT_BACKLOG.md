# DragonCAD Product Backlog — Master Story Map

- **Status:** Baseline product backlog; discovery and acceptance criteria are intentionally iterative
- **Version:** 0.2
- **Date:** 2026-12-02
- **Authority:** This document is the canonical story map until work is migrated into tracked GitHub issues.
- **Scope rule:** A feature is not considered covered merely because an epic mentions it. Each numbered story below is an independently deliverable outcome with observable acceptance criteria.

## 1. How to use this backlog

### Story format
Stories use: **As a [persona], I want [capability], so that [outcome].**

Each story includes concise acceptance criteria. The criteria are the minimum observable behavior, not permission to ignore edge cases, accessibility, security, performance, telemetry, or documentation requirements in the relevant quality stories.

### Status vocabulary
- **Proposed:** in the product scope, not yet validated by research.
- **Ready:** dependencies, behavior, and acceptance criteria are sufficiently understood to implement.
- **In progress / Done:** only use after work is tracked and verified.
- **Research:** requires reference research, user interviews, API/vendor confirmation, or technical spikes.

All stories in this baseline start as **Proposed** unless explicitly marked Research.

### Priority
- **P0:** foundational / blocks other capabilities.
- **P1:** core product workflow.
- **P2:** important advanced capability.
- **P3:** specialist, scale, or later expansion.

Priority is not a promise of release timing.

### Definition of Done
A story is done only when:
1. Acceptance criteria pass in automated tests where practical and documented manual tests where not.
2. Domain invariants are enforced outside the UI.
3. Errors, cancellation, and recovery paths are handled.
4. Keyboard access, focus behavior, and accessibility are addressed for user-facing UI.
5. Data is persisted/migrated safely when the story changes project or user data.
6. Security, privacy, and secrets handling are reviewed where relevant.
7. User documentation and diagnostics are updated.
8. Supported-platform behavior is verified or explicitly documented as a platform limitation.
9. No placeholder/demo data is presented as real operational data.
10. Consequential AI, purchasing, release, or destructive actions require explicit user authorization.

## 2. Personas

- **Hobbyist / Maker:** learns electronics, builds prototypes, values approachable workflows.
- **Electronics Engineer:** creates precise schematics and PCBs, libraries, constraints, and manufacturing data.
- **Embedded Developer:** writes, builds, debugs, flashes, and tests firmware.
- **Product Engineer:** manages requirements, mechanical fit, system architecture, and revisions.
- **Manufacturing Engineer:** plans builds, routings, work cells, quality, and traceability.
- **Buyer / Supply Planner:** compares suppliers, availability, lead time, cost, and approved alternates.
- **Inventory Operator:** receives, stores, reserves, counts, and issues material.
- **Founder / Product Manager:** evaluates price, margins, channels, demand, cash, and launch readiness.
- **Business / Marketing Mentor:** reviews evidence and proposes improvements.
- **Administrator:** configures users, integrations, policies, backups, and security.

## 3. Epic index

| Epic | Area | Priority | Main dependency |
|---|---|---:|---|
| DC-01 | Application shell and desktop UX | P0 | None |
| DC-02 | Project lifecycle and file format | P0 | DC-01 |
| DC-03 | Shared product model, revisions, and traceability | P0 | DC-02 |
| DC-04 | Electronics libraries and component intelligence | P0 | DC-03 |
| DC-05 | Schematic capture | P0 | DC-04 |
| DC-06 | Circuit connectivity and electrical validation | P0 | DC-05 |
| DC-07 | PCB layout and geometry | P1 | DC-03, DC-04 |
| DC-08 | PCB routing, copper, and constraints | P1 | DC-07 |
| DC-09 | EDA checks and manufacturing outputs | P1 | DC-06, DC-08 |
| DC-10 | AI engineering agent | P1 | DC-03, DC-06 |
| DC-11 | Product requirements and systems engineering | P1 | DC-03 |
| DC-12 | Mechanical integration | P2 | DC-03, DC-11 |
| DC-13 | Firmware IDE and hardware bring-up | P1 | DC-03 |
| DC-14 | BOM, sourcing, and supplier intelligence | P1 | DC-04, DC-03 |
| DC-15 | Inventory and procurement | P1 | DC-14 |
| DC-16 | Production planning and execution | P1 | DC-03, DC-15 |
| DC-17 | Quality, test, and traceability | P1 | DC-16 |
| DC-18 | Costing, pricing, and run planning | P1 | DC-14, DC-16 |
| DC-19 | Business operations and finance analytics | P2 | DC-18 |
| DC-20 | Market research, marketing, and launch | P2 | DC-11, DC-19 |
| DC-21 | Mentors and expert review | P2 | DC-10 |
| DC-22 | Extensibility, scripting, and automation | P2 | DC-03 |
| DC-23 | Collaboration, sync, and access control | P2 | DC-02 |
| DC-24 | Integrations and external services | P1 | Relevant domain epic |
| DC-25 | Security, privacy, backup, and recovery | P0 | DC-02 |
| DC-26 | Performance, reliability, accessibility, and localization | P0 | DC-01 |
| DC-27 | Documentation, onboarding, and learning | P1 | DC-01 |
| DC-28 | Release engineering, packaging, and support | P0 | DC-01 |\n| DC-29 | Git-native history and collaboration | P0 | DC-02, DC-03 |\n| DC-30 | Component library, EAGLE migration, and lifecycle intelligence | P0 | DC-02, DC-03, DC-04, DC-14 |
| DC-31 | Shared interaction system and desktop workflow foundations | P0 | DC-01, DC-02, DC-03, DC-29 |
| DC-32 | Schematic capture detailed workflows | P0 | DC-04, DC-05, DC-06, DC-30, DC-31 |
| DC-33 | PCB layout, routing, and physical design | P0 | DC-07, DC-08, DC-09, DC-30, DC-31, DC-32 |
| DC-34 | Integrated IDE, firmware, and hardware bring-up | P1 | DC-13, DC-29, DC-30, DC-31 |

---

## 4. Detailed user stories\n\nThe initial DC-01 through DC-28 story baseline is supplemented by dedicated epic documents. The current detailed story set includes DC-001–DC-259, DC-260–DC-299 (DC-29), and DC-300–DC-379 (DC-30), and DC-380–DC-449 (DC-31), DC-450–DC-509 (DC-32), DC-510–DC-579 (DC-33), and DC-580–DC-639 (DC-34). Epic documents are authoritative for their detailed acceptance criteria; this index is not a claim that all features are fully decomposed or implementation-ready.\n\n- [DC-29 — Git-native history and collaboration](epics/DC-29-git-native-history-and-collaboration.md)\n- [DC-30 — Component library, EAGLE migration, and lifecycle intelligence](epics/DC-30-component-library-and-eagle-migration.md)
- [DC-31 — Shared interaction system and desktop workflow foundations](epics/DC-31-shared-interaction-system.md)\n- [Engineering standards](ENGINEERING_STANDARDS.md)
- [DC-31 — Shared interaction system and desktop workflow foundations](epics/DC-31-shared-interaction-system.md)
- [DC-32 — Schematic capture detailed workflows](epics/DC-32-schematic-capture-detailed-workflows.md)
- [DC-33 — PCB layout, routing, and physical design](epics/DC-33-pcb-layout-routing-physical-design.md)
- [DC-34 — Integrated IDE, firmware, and hardware bring-up](epics/DC-34-integrated-ide-firmware-bringup.md)

## DC-01 — Application shell and desktop UX

**Goal:** A consistent, fast, accessible engineering workstation on Windows, Linux, and macOS.

- **DC-001 (P0) — Launch on supported desktops.** As a user, I want DragonCAD to launch on Windows, Linux, and macOS.  
  *Acceptance:* CI builds each target; smoke tests launch the app; unsupported OS/runtime combinations produce a useful message.
- **DC-002 (P0) — Navigate workspaces.** As a user, I want persistent navigation between Command Center, Electronics CAD, Product Studio, IDE & Firmware, Production, Inventory & Sourcing, Business Studio, Mentors, and Settings.  
  *Acceptance:* active workspace is clear; navigation preserves open project/document context; unavailable modules are visibly marked rather than simulated.
- **DC-003 (P0) — Command palette.** As an experienced user, I want searchable commands and shortcuts.  
  *Acceptance:* commands are searchable, grouped, keyboard executable, discoverable, and expose shortcut hints.
- **DC-004 (P1) — Dockable panels.** As an engineer, I want to dock, tab, resize, float, hide, and restore tool panels.  
  *Acceptance:* layouts persist per workspace; reset-to-default works; invalid layouts recover safely; multi-monitor behavior is tested.
- **DC-005 (P1) — Document tabs.** As an engineer, I want multiple project documents open together.  
  *Acceptance:* tabs show document type and dirty state; switching preserves view state; close prompts only when unsaved changes exist.
- **DC-006 (P1) — Theme system.** As a user, I want dark, light, and system themes.  
  *Acceptance:* semantic tokens drive controls; contrast is measured; theme changes do not corrupt layout or document state.
- **DC-007 (P1) — Workspace layouts.** As a user, I want named layouts for schematic, PCB, firmware, and production work.  
  *Acceptance:* save, rename, duplicate, delete, import/export, and reset layouts.
- **DC-008 (P1) — Contextual properties.** As an engineer, I want selection to drive the properties inspector.  
  *Acceptance:* inspector shows typed properties, validation state, and editable fields; changes use domain commands and support undo.
- **DC-009 (P1) — Notifications and task progress.** As a user, I want long-running tasks to report progress and allow cancellation.  
  *Acceptance:* tasks identify operation, progress, completion/failure, cancellation, and relevant logs.
- **DC-010 (P1) — Recent projects and documents.** As a user, I want to reopen recent work.  
  *Acceptance:* list is persisted, missing paths are handled, and users can clear individual/all recent entries.
- **DC-011 (P2) — Multi-window workflows.** As an engineer, I want documents or panels on separate windows/monitors.  
  *Acceptance:* windows restore positions safely and degrade gracefully when monitors disappear.
- **DC-012 (P1) — Global search.** As a user, I want to find commands, project objects, documents, components, and help.  
  *Acceptance:* result types are distinguishable; scope filters work; navigation opens the correct object.
- **DC-013 (P1) — Keyboard-first interaction.** As a power user, I want shortcuts for frequent editing and navigation actions.  
  *Acceptance:* shortcuts are configurable, conflict-checked, discoverable, and work without pointer use.
- **DC-014 (P1) — Status and provenance indicators.** As a user, I want to know whether displayed values are live, calculated, cached, estimated, stale, or sample data.  
  *Acceptance:* state is explicit and consistent; demo data cannot masquerade as live data.
- **DC-015 (P2) — Localization and units.** As an international user, I want localized UI and configurable engineering units.  
  *Acceptance:* UI strings are externalized; numeric formatting is locale-aware; engineering values retain explicit units and canonical storage.

## DC-02 — Project lifecycle and file format

**Goal:** A durable, portable, recoverable native project.

- **DC-016 (P0) — Create project.** As a user, I want to create a project from a template or blank state.  
  *Acceptance:* required metadata is validated; stable project ID is created; default folders/documents are generated.
- **DC-017 (P0) — Open project.** As a user, I want to open a native project from disk.  
  *Acceptance:* format/version is checked; missing assets and incompatible versions are explained; original data is not silently rewritten.
- **DC-018 (P0) — Save and Save As.** As a user, I want explicit save and copy workflows.  
  *Acceptance:* atomic save; dirty state clears only after success; Save As assigns correct identity and asset paths.
- **DC-019 (P0) — Versioned manifest.** As a developer, I want a schema-versioned project manifest.  
  *Acceptance:* manifest identifies project, schema, app version, documents, assets, and revision; unknown required schema versions fail safely.
- **DC-020 (P0) — Portable project package.** As a user, I want a self-contained project archive.  
  *Acceptance:* package includes referenced documents/assets/library snapshots; integrity is checked; paths are portable and traversal-safe.
- **DC-021 (P0) — Autosave and recovery.** As a user, I want work recovered after a crash or power loss.  
  *Acceptance:* recovery checkpoints are atomic; recovery candidates are listed; user can inspect, restore, or discard them.
- **DC-022 (P0) — Undo/redo journal.** As a user, I want reversible editing operations.  
  *Acceptance:* domain commands record reversible changes; redo is cleared after divergent edits; save/reopen semantics are defined.
- **DC-023 (P1) — Project templates.** As a maker, I want templates for common board/product types.  
  *Acceptance:* templates are versioned, searchable, customizable, and never overwrite existing user data.
- **DC-024 (P1) — Import/export project.** As a user, I want to exchange supported project formats.  
  *Acceptance:* imports preview mappings/warnings; exports report unsupported constructs and preserve source project.
- **DC-025 (P1) — Project validation.** As an engineer, I want a consistency check for project files and references.  
  *Acceptance:* missing references, duplicate IDs, malformed geometry, and schema violations are reported with repair guidance.
- **DC-026 (P1) — Project metadata.** As a product team, I want descriptions, authors, tags, customer/product codes, and links.  
  *Acceptance:* metadata is searchable, persisted, and separated from immutable revision data.
- **DC-027 (P1) — Asset management.** As a user, I want datasheets, images, CAD models, firmware binaries, and documents attached to a project.  
  *Acceptance:* assets have stable IDs, hashes, media types, and safe relative references.
- **DC-028 (P2) — Project compare.** As an engineer, I want to compare two revisions or project copies.  
  *Acceptance:* semantic differences are grouped by document/object; geometry and property changes are inspectable.
- **DC-029 (P2) — Project archive and restore.** As an administrator, I want scheduled and manual archives.  
  *Acceptance:* archive includes integrity metadata; restore is tested and does not overwrite without confirmation.

## DC-03 — Shared product model, revisions, and traceability

**Goal:** One connected model from requirements through design, procurement, build, and shipped product.

- **DC-030 (P0) — Stable object identities.** As a developer, I want globally unique stable IDs for domain objects.  
  *Acceptance:* IDs survive save/reload, rename, reorder, and supported imports; references do not depend on display names.
- **DC-031 (P0) — Shared product record.** As a product engineer, I want one product identity linking all workspaces.  
  *Acceptance:* documents, BOMs, firmware, production, and business scenarios reference the same product ID.
- **DC-032 (P0) — Revision graph.** As an engineer, I want named, immutable revisions and draft branches.  
  *Acceptance:* revision ancestry is recorded; released revisions cannot be edited in place; new work branches from a known baseline.
- **DC-033 (P0) — Change orders.** As a team, I want changes grouped, reviewed, and approved.  
  *Acceptance:* change record states reason, affected objects, author, validation, approvals, and resulting revision.
- **DC-034 (P0) — Cross-domain trace links.** As a product team, I want requirements linked to circuits, components, firmware, tests, and production records.  
  *Acceptance:* links are queryable; broken links are reported; traceability coverage can be measured.
- **DC-035 (P1) — Revision release gates.** As a release owner, I want configurable checks before release.  
  *Acceptance:* required ERC/DRC, BOM, documentation, firmware, and approval gates are evaluated and recorded.
- **DC-036 (P1) — Revision impact analysis.** As an engineer, I want to see downstream effects before changing a design.  
  *Acceptance:* affected BOM lines, stock, purchase orders, work orders, firmware, tests, and cost scenarios are identified.
- **DC-037 (P1) — Audit history.** As an administrator, I want an append-only record of important actions.  
  *Acceptance:* actor, timestamp, action, target, and result are recorded; records are exportable and access-controlled.
- **DC-038 (P1) — Product variants.** As a product manager, I want controlled product variants.  
  *Acceptance:* variant-specific BOM/design options are explicit; compatibility and substitution rules are validated.
- **DC-039 (P2) — Configuration rules.** As a product engineer, I want selectable options to generate valid configurations.  
  *Acceptance:* constraints prevent invalid combinations; generated configuration is reproducible and tied to a revision.

## DC-04 — Electronics libraries and component intelligence

**Goal:** Accurate, reusable, versioned electronic component definitions.

- **DC-040 (P0) — Library data model.** As a librarian, I want separate symbol, device, package, footprint, pad, pin, and gate definitions.  
  *Acceptance:* electrical identity and physical package are distinct; mappings are explicit and validated.
- **DC-041 (P0) — Library browser.** As an engineer, I want searchable local and project libraries.  
  *Acceptance:* search supports name, value, manufacturer, MPN, tags, and attributes; previews show symbol and footprint.
- **DC-042 (P0) — Place library component.** As an engineer, I want to place a component with correct pin mapping.  
  *Acceptance:* placed instance references a specific library revision and has unique instance identity.
- **DC-043 (P1) — Library editor.** As a librarian, I want to create/edit symbols, packages, devices, and mappings.  
  *Acceptance:* geometry and pin rules validate; changes can be previewed and versioned.
- **DC-044 (P1) — Datasheet association.** As an engineer, I want datasheets linked to component records.  
  *Acceptance:* source URL/file, revision, retrieval date, and checksum are retained where available.
- **DC-045 (P1) — Component parameters.** As an engineer, I want structured electrical, thermal, mechanical, and lifecycle attributes.  
  *Acceptance:* units, tolerances, operating conditions, and source provenance are stored.
- **DC-046 (P1) — Library version pinning.** As a team, I want project components pinned to known library revisions.  
  *Acceptance:* library updates do not silently alter existing designs; upgrade diff is reviewable.
- **DC-047 (P1) — Library import/export.** As a user, I want supported legacy and interchange library formats.  
  *Acceptance:* mappings and unsupported fields are reported; imported objects are validated before use.
- **DC-048 (P2) — Library governance.** As an organization, I want approved, deprecated, and restricted parts.  
  *Acceptance:* policy metadata is searchable and release checks can enforce it.
- **DC-049 (P2) — Component lifecycle alerts.** As a buyer, I want obsolete, NRND, and end-of-life warnings.  
  *Acceptance:* source and checked-at timestamp are shown; stale/unknown states are not presented as current facts.

## DC-05 — Schematic capture

**Goal:** Precise, efficient, multi-sheet schematic design.

- **DC-050 (P0) — Schematic document model.** As an engineer, I want sheets, symbols, pins, wires, labels, and connectivity references stored semantically.  
  *Acceptance:* model is independent of renderer and round-trips through project serialization.
- **DC-051 (P0) — Schematic viewport.** As an engineer, I want precise pan, zoom, grid, and coordinate readout.  
  *Acceptance:* cursor-centered zoom, smooth pan, configurable grid, snapping, and deterministic coordinates.
- **DC-052 (P0) — Place, move, rotate, mirror.** As an engineer, I want standard symbol editing tools.  
  *Acceptance:* selection, multi-select, move, copy, rotate, mirror, delete, and cancel behave predictably and undo correctly.
- **DC-053 (P0) — Draw wires.** As an engineer, I want to connect pins with orthogonal and supported wire styles.  
  *Acceptance:* endpoints snap to pins/grid; junction semantics are explicit; connectivity updates deterministically.
- **DC-054 (P0) — Nets and labels.** As an engineer, I want named nets, global labels, and local labels.  
  *Acceptance:* naming scope and collision behavior are documented; connectivity is consistent across sheets.
- **DC-055 (P1) — Multi-sheet design.** As an engineer, I want multiple sheets with navigable hierarchy.  
  *Acceptance:* sheets can be added, renamed, reordered, nested where supported, and cross-referenced.
- **DC-056 (P1) — Buses and bus entries.** As an engineer, I want grouped signal wiring.  
  *Acceptance:* bus members are explicit and validated; visual bus membership matches logical connectivity.
- **DC-057 (P1) — Power symbols and net classes.** As an engineer, I want power symbols and electrical net classifications.  
  *Acceptance:* symbol scope and net class assignment are visible and deterministic.
- **DC-058 (P1) — Pin/gate swaps and variants.** As an engineer, I want supported pin/gate swaps and design variants.  
  *Acceptance:* swap eligibility is library-defined; swaps preserve logical mapping and are undoable.
- **DC-059 (P1) — Text, graphics, frames, and title blocks.** As an engineer, I want documentation graphics on sheets.  
  *Acceptance:* drawing objects are separate from electrical objects and export/print correctly.
- **DC-060 (P1) — Schematic annotations.** As an engineer, I want automatic and manual reference designators.  
  *Acceptance:* uniqueness is enforced; bulk annotation previews changes and supports undo.
- **DC-061 (P1) — Search and cross-probe.** As an engineer, I want to find components/nets and cross-probe to PCB.  
  *Acceptance:* selecting a result navigates to the correct sheet/object and highlights linked PCB entities when present.
- **DC-062 (P1) — Schematic print/export.** As an engineer, I want scale-aware PDF and image output.  
  *Acceptance:* sheet/page selection, title blocks, line weights, text legibility, and output preview work.
- **DC-063 (P2) — Reusable blocks and hierarchy.** As an engineer, I want reusable circuit blocks.  
  *Acceptance:* block interfaces are explicit; instances preserve unique identities and connectivity.
- **DC-064 (P2) — Schematic compare.** As an engineer, I want semantic comparison of schematic revisions.  
  *Acceptance:* additions, removals, wiring, values, and property changes are grouped and navigable.

## DC-06 — Circuit connectivity and electrical validation

**Goal:** The schematic represents a deterministic, electrically meaningful circuit.

- **DC-065 (P0) — Connectivity engine.** As an engineer, I want connectivity derived from pins, wires, junctions, and labels.  
  *Acceptance:* connectivity is independent of visual overlap; deterministic test fixtures cover edge cases.
- **DC-066 (P0) — ERC engine.** As an engineer, I want electrical rule checking.  
  *Acceptance:* pin-type conflicts, unconnected pins, output conflicts, and configurable rules produce located findings.
- **DC-067 (P0) — ERC severity and waiver.** As an engineer, I want severity, suppression, and waiver controls.  
  *Acceptance:* waivers require reason, author, scope, and optional expiry; release policy can reject unapproved waivers.
- **DC-068 (P1) — Netlist generation.** As an engineer, I want a machine-readable netlist.  
  *Acceptance:* stable identifiers and pin mappings are exported; deterministic output is regression-tested.
- **DC-069 (P1) — Circuit graph queries.** As an AI/tool developer, I want graph queries for paths, power domains, and signal relationships.  
  *Acceptance:* APIs expose typed graph data and provenance without relying on rendered pixels.
- **DC-070 (P1) — Electrical simulation adapter.** As an engineer, I want to run supported simulation workflows.  
  *Acceptance:* models, simulator version, inputs, and results are associated with a revision; unsupported models are reported.
- **DC-071 (P2) — SPICE model management.** As an engineer, I want simulation models associated with components.  
  *Acceptance:* model source/version and pin mapping are validated and retained.
- **DC-072 (P2) — Simulation result visualization.** As an engineer, I want plots and measurements.  
  *Acceptance:* axes, units, cursors, exports, and run comparisons are supported.

## DC-07 — PCB layout and geometry

**Goal:** A precise board model and editing environment.

- **DC-073 (P0) — Board document model.** As an engineer, I want boards, outlines, layers, footprints, pads, vias, tracks, and zones represented semantically.  
  *Acceptance:* model is independent of UI and serializes deterministically.
- **DC-074 (P0) — PCB viewport.** As an engineer, I want high-performance pan, zoom, grid, selection, and coordinate readout.  
  *Acceptance:* precision is maintained at extreme zoom; rendering remains responsive on representative boards.
- **DC-075 (P0) — Board outline editing.** As an engineer, I want create/edit/measure board boundaries.  
  *Acceptance:* closed contours and manufacturability constraints are validated.
- **DC-076 (P0) — Footprint placement.** As an engineer, I want place, move, rotate, flip, align, and group components.  
  *Acceptance:* side/layer changes update pad mapping correctly; placement is undoable.
- **DC-077 (P1) — Layer stackup.** As an engineer, I want configure copper, dielectric, mask, paste, and silkscreen layers.  
  *Acceptance:* layer count/order/material/thickness are explicit and tied to fabrication profile.
- **DC-078 (P1) — Pad and footprint editor.** As a librarian, I want create/edit footprints and pad geometry.  
  *Acceptance:* pad types, shapes, drill, mask/paste, numbering, and courtyard are validated.
- **DC-079 (P1) — 3D board preview.** As a product engineer, I want inspect the populated board in 3D.  
  *Acceptance:* component models align to footprints; missing models are identified; camera and visibility controls work.
- **DC-080 (P1) — Placement tools.** As an engineer, I want alignment, distribution, grouping, locking, and placement constraints.  
  *Acceptance:* operations preserve design rules and support undo.
- **DC-081 (P2) — High-density and flex support.** As an engineer, I want advanced board construction options.  
  *Acceptance:* supported flex regions, rigid-flex transitions, microvias, and HDI constraints are explicit and validated.
- **DC-082 (P2) — PCB compare.** As an engineer, I want geometric and semantic board revision comparison.  
  *Acceptance:* component, pad, track, zone, layer, and outline differences are inspectable.

## DC-08 — PCB routing, copper, and constraints

- **DC-083 (P0) — Manual interactive routing.** As an engineer, I want route tracks between connected pads.  
  *Acceptance:* routing honors active layer, width, clearance, angle mode, snapping, and connectivity.
- **DC-084 (P1) — Push/shove routing.** As an engineer, I want existing tracks to move safely while routing.  
  *Acceptance:* shove preview is deterministic; locked objects remain fixed; violations are reported.
- **DC-085 (P1) — Vias and layer transitions.** As an engineer, I want place and configure vias.  
  *Acceptance:* via type/drill/diameter and allowed layer transitions follow stackup rules.
- **DC-086 (P1) — Airwires and unrouted status.** As an engineer, I want see remaining connections.  
  *Acceptance:* airwires update after edits and distinguish logical unconnected nets from unrouted copper.
- **DC-087 (P1) — Copper zones and pours.** As an engineer, I want assign copper areas to nets.  
  *Acceptance:* fill respects clearances, thermal settings, islands, priorities, and keepouts; refill is deterministic.
- **DC-088 (P1) — Routing constraints.** As an engineer, I want net classes and per-net rules.  
  *Acceptance:* width, clearance, via, differential, and length constraints can be assigned and checked.
- **DC-089 (P2) — Differential pairs.** As an engineer, I want route matched differential pairs.  
  *Acceptance:* pair rules include gap, width, skew, and tuning; violations are measurable.
- **DC-090 (P2) — Length tuning.** As an engineer, I want tune trace lengths and skew.  
  *Acceptance:* interactive tuning reports measured length and tolerance.
- **DC-091 (P2) — Autorouter.** As an engineer, I want automatic routing suggestions.  
  *Acceptance:* algorithm settings and unrouted/violating results are reported; autorouting never silently changes locked routes.
- **DC-092 (P2) — High-speed constraints.** As an engineer, I want impedance, length, delay, and topology constraints.  
  *Acceptance:* calculations disclose assumptions and stackup inputs; rule violations are actionable.
- **DC-093 (P2) — Keepouts and copper restrictions.** As an engineer, I want define restricted regions.  
  *Acceptance:* keepouts can target tracks, vias, components, copper, and layers.
- **DC-094 (P2) — Interactive geometry tools.** As an engineer, I want dimension, measure, shove, rip-up, and route editing commands.  
  *Acceptance:* command behavior, selection scope, and undo semantics are consistent.

## DC-09 — EDA checks and manufacturing outputs

- **DC-095 (P0) — DRC engine.** As an engineer, I want design rule checking for geometry and connectivity.  
  *Acceptance:* clearance, width, drill, annular ring, edge, mask, silk, and unconnected conditions are checked against configurable rules.
- **DC-096 (P0) — DRC markers and waivers.** As an engineer, I want findings navigable and reviewable.  
  *Acceptance:* marker selects offending objects; waiver includes reason and is preserved in revision history.
- **DC-097 (P1) — Schematic/PCB consistency.** As an engineer, I want detect mismatches between circuit and board.  
  *Acceptance:* missing/extra components, pin/net mismatch, and stale board links are reported.
- **DC-098 (P1) — Fabrication profiles.** As an engineer, I want manufacturer-specific constraints.  
  *Acceptance:* profile contains capabilities and provenance; selected profile drives preflight checks.
- **DC-099 (P1) — Gerber export.** As an engineer, I want generate fabrication layer files.  
  *Acceptance:* layer mapping, units, origin, apertures, and output manifest are inspectable.
- **DC-100 (P1) — Excellon drill export.** As an engineer, I want drill files and tool reports.  
  *Acceptance:* plated/non-plated drills and slot data are correctly separated and validated.
- **DC-101 (P1) — BOM export.** As a buyer, I want export a revision-specific BOM.  
  *Acceptance:* references, quantities, values, MPN, approved alternates, and DNP status are configurable.
- **DC-102 (P1) — Assembly outputs.** As a manufacturer, I want pick-and-place, centroid, paste, and assembly drawing outputs.  
  *Acceptance:* units, rotations, side, origin, and component mapping are validated.
- **DC-103 (P1) — Fabrication preflight.** As an engineer, I want inspect all manufacturing files before release.  
  *Acceptance:* missing/empty/invalid files and rule violations block or warn according to profile.
- **DC-104 (P2) — Panelization.** As a manufacturing engineer, I want arrange boards into panels.  
  *Acceptance:* rails, tabs, mouse bites, fiducials, tooling holes, and panel constraints are modeled.
- **DC-105 (P2) — Assembly variant outputs.** As a manufacturer, I want outputs for product variants and DNP options.  
  *Acceptance:* outputs identify exact variant and source revision.

## DC-10 — AI engineering agent

**Goal:** AI works against the structured engineering model with reviewable, deterministic actions.

- **DC-106 (P0) — Project-aware read access.** As an engineer, I want ask questions about the active project.  
  *Acceptance:* answers cite project objects/documents and distinguish known facts from inference.
- **DC-107 (P0) — Context selection.** As a user, I want scope the agent to selection, document, workspace, or whole project.  
  *Acceptance:* context scope is visible and can be changed/cleared.
- **DC-108 (P0) — Typed command API.** As a developer, I want AI tools invoke validated domain operations.  
  *Acceptance:* tools have schemas, authorization, validation, audit records, and no arbitrary direct database mutation.
- **DC-109 (P0) — Proposed change preview.** As an engineer, I want inspect AI-proposed changes before application.  
  *Acceptance:* preview lists affected objects, before/after values, rationale, and validation impact.
- **DC-110 (P0) — Approval and rollback.** As a user, I want approve, reject, or undo AI changes.  
  *Acceptance:* no consequential write occurs before approval; accepted change is one undoable transaction.
- **DC-111 (P1) — Schematic generation.** As a maker, I want describe a circuit and receive a draft schematic.  
  *Acceptance:* requirements, assumptions, selected parts, unresolved questions, and ERC findings are presented.
- **DC-112 (P1) — Schematic editing.** As an engineer, I want request changes in natural language.  
  *Acceptance:* agent proposes typed edits; connectivity and ERC run before acceptance.
- **DC-113 (P1) — Component recommendation.** As an engineer, I want alternatives ranked against electrical and physical requirements.  
  *Acceptance:* ratings, derating, footprint, lifecycle, cost, and source evidence are compared.
- **DC-114 (P1) — PCB placement assistance.** As an engineer, I want placement suggestions.  
  *Acceptance:* constraints and objective weights are shown; proposal is previewed and reversible.
- **DC-115 (P1) — PCB routing assistance.** As an engineer, I want routing suggestions.  
  *Acceptance:* proposed routes are checked against constraints and never silently replace locked routes.
- **DC-116 (P1) — Explain validation findings.** As an engineer, I want actionable explanations for ERC/DRC issues.  
  *Acceptance:* explanation links to rule, objects, severity, evidence, and suggested fixes.
- **DC-117 (P1) — Cross-domain impact reasoning.** As a product team, I want know the effects of a design change on BOM, inventory, production, and cost.  
  *Acceptance:* affected downstream records and uncertainty are reported before approval.
- **DC-118 (P1) — AI provider configuration.** As an administrator, I want configure approved AI providers and models.  
  *Acceptance:* credentials are stored securely; model capabilities, costs, and data handling are visible.
- **DC-119 (P1) — Privacy and offline mode.** As a user, I want control what project data leaves my machine.  
  *Acceptance:* data scopes are explicit; local-only mode disables remote transmission; secrets and sensitive files are excluded by policy.
- **DC-120 (P2) — Agent task plans.** As a user, I want multi-step plans with checkpoints.  
  *Acceptance:* plan steps, dependencies, expected effects, and approval gates are visible; user can pause/cancel.
- **DC-121 (P2) — Agent evaluation suite.** As a product team, I want regression tests for AI-assisted engineering.  
  *Acceptance:* benchmark cases score correctness, tool safety, hallucination, validation, and reproducibility.
- **DC-122 (P2) — Agent memory scoped to project.** As a user, I want project decisions/preferences retained with control.  
  *Acceptance:* memory has provenance, scope, edit/delete controls, and never overrides explicit project constraints.

## DC-11 — Product requirements and systems engineering

- **DC-123 (P0) — Requirements register.** As a product engineer, I want create, categorize, prioritize, and track requirements.  
  *Acceptance:* each requirement has stable ID, description, owner, status, rationale, and verification method.
- **DC-124 (P1) — Requirement traceability.** As a systems engineer, I want link requirements to design elements and tests.  
  *Acceptance:* coverage and orphan requirements are reported.
- **DC-125 (P1) — System architecture.** As a product engineer, I want define subsystems, interfaces, power domains, and data/control flows.  
  *Acceptance:* architecture elements link to implementation artifacts and revisions.
- **DC-126 (P1) — Risk register.** As a product team, I want track technical, supply, safety, and delivery risks.  
  *Acceptance:* probability, impact, mitigation, owner, and status are recorded.
- **DC-127 (P1) — Engineering decisions.** As a team, I want document architecture and design decisions.  
  *Acceptance:* decision includes context, options, rationale, consequences, and supersession links.
- **DC-128 (P2) — Verification matrix.** As a product engineer, I want map requirements to verification evidence.  
  *Acceptance:* test, analysis, inspection, and demonstration methods are supported with pass/fail evidence.

## DC-12 — Mechanical integration

- **DC-129 (P1) — Mechanical asset association.** As a product engineer, I want attach enclosure and mechanical CAD files.  
  *Acceptance:* formats, units, revision, and source are recorded.
- **DC-130 (P1) — Board/enclosure fit check.** As a product engineer, I want inspect PCB fit in an enclosure.  
  *Acceptance:* board outline, mounting holes, keepouts, connectors, and clearance envelopes are compared.
- **DC-131 (P2) — 3D component models.** As an engineer, I want associate STEP/3D models with footprints.  
  *Acceptance:* origin, rotation, scale, and model revision are validated.
- **DC-132 (P2) — Thermal/mechanical analysis links.** As a product engineer, I want attach analysis inputs/results.  
  *Acceptance:* assumptions, tool/version, material properties, and revision are recorded; results are not presented as certified without evidence.
- **DC-133 (P2) — Enclosure design notes and interfaces.** As a product team, I want record connector access, mounting, sealing, and service constraints.  
  *Acceptance:* interface requirements link to board/mechanical geometry.

## DC-13 — Firmware IDE and hardware bring-up

- **DC-134 (P0) — Firmware project association.** As an embedded developer, I want firmware linked to a product and hardware revision.  
  *Acceptance:* target board, revision, toolchain, and source root are explicit.
- **DC-135 (P1) — Code editor.** As a developer, I want syntax-aware editing and navigation.  
  *Acceptance:* highlighting, diagnostics, find/replace, symbols, and configurable formatting work for supported languages.
- **DC-136 (P1) — Build profiles.** As a developer, I want configure toolchains and build configurations.  
  *Acceptance:* profiles capture compiler, flags, environment, target, and reproducible command.
- **DC-137 (P1) — Build and diagnostics.** As a developer, I want run builds and inspect errors.  
  *Acceptance:* output is streamed, errors navigate to source, cancellation works, and exit status is retained.
- **DC-138 (P1) — Integrated terminal.** As a developer, I want a terminal scoped to the project.  
  *Acceptance:* working directory and environment are controlled; dangerous commands are not silently elevated.
- **DC-139 (P1) — Serial monitor.** As a developer, I want connect to serial devices.  
  *Acceptance:* port/baud/settings are configurable; logs can be timestamped, filtered, and saved.
- **DC-140 (P1) — Flash/program adapter.** As a developer, I want program supported boards.  
  *Acceptance:* tool/target detection, command preview, progress, cancellation, and failure logs are available.
- **DC-141 (P2) — Debug adapter.** As a developer, I want debug supported MCUs.  
  *Acceptance:* breakpoints, stepping, registers, memory, and variables work for declared supported probes/toolchains.
- **DC-142 (P2) — Hardware test automation.** As a developer, I want execute repeatable bench tests.  
  *Acceptance:* test definitions, device setup, results, logs, and hardware revision are recorded.
- **DC-143 (P2) — Firmware artifact management.** As a team, I want retain binaries, maps, symbols, and checksums.  
  *Acceptance:* artifacts are immutable and linked to source commit/build profile/hardware revision.

## DC-14 — BOM, sourcing, and supplier intelligence

- **DC-144 (P0) — BOM normalization.** As a buyer, I want a structured BOM generated from a design revision.  
  *Acceptance:* quantities aggregate correctly while preserving reference designators and variant/DNP distinctions.
- **DC-145 (P0) — Manufacturer part identity.** As a buyer, I want MPN, manufacturer, package, and lifecycle identity.  
  *Acceptance:* manufacturer part is distinct from internal SKU and supplier offer.
- **DC-146 (P1) — Supplier offer model.** As a buyer, I want compare offers across suppliers.  
  *Acceptance:* supplier SKU, price breaks, currency, MOQ, stock, lead time, region, and timestamp are represented.
- **DC-147 (P1) — Supplier adapters.** As an administrator, I want connect supported supplier catalogs.  
  *Acceptance:* adapter contracts normalize data; API limits/errors are handled; credentials are secure; provider terms are respected.
- **DC-148 (P1) — Price/availability freshness.** As a buyer, I want know when a quote or stock figure was checked.  
  *Acceptance:* fetched-at, source, currency, quantity tier, and stale state are visible.
- **DC-149 (P1) — Approved alternates.** As an engineer, I want define electrically/physically approved substitutes.  
  *Acceptance:* approval records criteria and approver; no alternate silently replaces a selected part.
- **DC-150 (P1) — BOM cost rollup.** As a product manager, I want estimate BOM cost at build quantities.  
  *Acceptance:* price breaks, attrition, alternates, currency conversion assumptions, and missing prices are explicit.
- **DC-151 (P2) — Supply risk.** As a buyer, I want identify single-source, obsolete, constrained, and long-lead components.  
  *Acceptance:* risk scoring explains inputs and data age.
- **DC-152 (P2) — RFQ package.** As a buyer, I want generate supplier RFQ requests.  
  *Acceptance:* revision, quantities, specifications, and response fields are included; sending requires confirmation.
- **DC-153 (P2) — Supplier quote comparison.** As a buyer, I want compare returned quotations.  
  *Acceptance:* normalized landed cost, MOQ, lead time, validity, and exclusions are shown.

## DC-15 — Inventory and procurement

- **DC-154 (P0) — Inventory item model.** As an inventory operator, I want track internal SKU, MPN, lot, location, and unit.  
  *Acceptance:* quantity precision and unit conversions are controlled; item identity is not confused with supplier SKU.
- **DC-155 (P1) — Stock by location.** As an operator, I want view stock across bins, sites, and warehouses.  
  *Acceptance:* on-hand, reserved, available, quarantine, and in-transit quantities are distinct.
- **DC-156 (P1) — Receive material.** As an operator, I want receive purchase order lines.  
  *Acceptance:* received quantity, lot, date, supplier, inspection status, and discrepancies are recorded.
- **DC-157 (P1) — Reserve and issue material.** As a planner, I want reserve components for a work order and issue actual quantities.  
  *Acceptance:* reservations prevent double allocation; shortages are surfaced; issue/return is auditable.
- **DC-158 (P1) — Stock adjustments and cycle counts.** As an operator, I want reconcile physical and system stock.  
  *Acceptance:* reason, actor, time, counted quantity, and approval thresholds are recorded.
- **DC-159 (P1) — Purchase orders.** As a buyer, I want create, approve, send, and track POs.  
  *Acceptance:* line pricing, currency, expected dates, status, attachments, and approval history are retained; sending is confirmed.
- **DC-160 (P1) — Reorder planning.** As a planner, I want reorder point and demand-based recommendations.  
  *Acceptance:* lead time, safety stock, demand, open POs, and reservations contribute transparently.
- **DC-161 (P2) — Supplier returns.** As a buyer, I want record returns and credits.  
  *Acceptance:* return reason, quantity, RMA, shipment, and credit status are tracked.
- **DC-162 (P2) — Inventory valuation.** As a business owner, I want configurable inventory valuation views.  
  *Acceptance:* costing method is explicit; operational stock quantity is separate from accounting valuation.
- **DC-163 (P2) — Stock aging and obsolescence.** As a planner, I want identify aging/unused inventory.  
  *Acceptance:* age, demand, lifecycle, and write-off assumptions are visible.

## DC-16 — Production planning and execution

- **DC-164 (P0) — Manufacturing revision release.** As a manufacturing engineer, I want release a frozen build package.  
  *Acceptance:* design/BOM/process documents are revision-pinned and immutable; supersession is explicit.
- **DC-165 (P1) — Work orders.** As a planner, I want create work orders for a product revision and quantity.  
  *Acceptance:* order records target revision, quantity, due date, priority, and status.
- **DC-166 (P1) — Routing and operations.** As a manufacturing engineer, I want define operation sequences.  
  *Acceptance:* operation instructions, work center, expected time, tools, and predecessor rules are modeled.
- **DC-167 (P1) — Production scheduling.** As a planner, I want schedule work against capacity.  
  *Acceptance:* work center calendars, shifts, downtime, queue, and constraints affect schedule; conflicts are visible.
- **DC-168 (P1) — Material planning.** As a planner, I want calculate shortages for a work order.  
  *Acceptance:* BOM demand, scrap/yield assumptions, available stock, reservations, and open POs are reconciled.
- **DC-169 (P1) — Assembly instructions.** As an operator, I want revision-specific assembly steps and visuals.  
  *Acceptance:* instructions are sequenced, versioned, accessible at station, and tied to exact build revision.
- **DC-170 (P1) — Operation reporting.** As an operator, I want record started/completed quantities and time.  
  *Acceptance:* partial completions, pauses, scrap, rework, and operator identity are captured.
- **DC-171 (P2) — Work center management.** As a planner, I want configure equipment, capability, maintenance, and capacity.  
  *Acceptance:* capability and downtime affect scheduling.
- **DC-172 (P2) — Outsourced operations.** As a planner, I want track external fabrication/assembly stages.  
  *Acceptance:* supplier, shipment, due date, received quantity, and inspection state are tracked.
- **DC-173 (P2) — Production dashboard.** As a manager, I want see WIP, schedule, blockers, yield, and throughput.  
  *Acceptance:* metrics define formulas and source records; filters support product/order/work center.
- **DC-174 (P2) — Rework and deviation.** As a quality engineer, I want authorize deviations and rework.  
  *Acceptance:* affected units, disposition, approvals, instructions, and outcome are traceable.

## DC-17 — Quality, test, and traceability

- **DC-175 (P0) — Inspection plans.** As a quality engineer, I want define incoming, in-process, and final inspections.  
  *Acceptance:* characteristic, method, sampling, limits, and reaction plan are versioned.
- **DC-176 (P1) — Test records.** As an operator, I want record test measurements and pass/fail.  
  *Acceptance:* result links to unit/lot, test procedure revision, equipment, operator, and timestamp.
- **DC-177 (P1) — Nonconformance reports.** As a quality engineer, I want log defects and dispositions.  
  *Acceptance:* defect, severity, containment, root cause, corrective action, and closure are tracked.
- **DC-178 (P1) — Lot and serial tracking.** As a manufacturer, I want trace components and finished units.  
  *Acceptance:* genealogy links consumed lots to produced serials and shipped units.
- **DC-179 (P1) — Calibration records.** As a quality manager, I want track test equipment calibration.  
  *Acceptance:* due dates, certificates, status, and affected test records are visible.
- **DC-180 (P2) — CAPA workflow.** As a quality manager, I want corrective/preventive action management.  
  *Acceptance:* containment, root-cause method, action owner, effectiveness check, and audit trail exist.
- **DC-181 (P2) — Field failure and returns.** As a product owner, I want connect customer returns to production genealogy.  
  *Acceptance:* returned unit, failure symptom, lot, revision, and disposition are linked.

## DC-18 — Costing, pricing, and production-run planning

- **DC-182 (P0) — Cost model.** As a founder, I want calculate unit cost from traceable assumptions.  
  *Acceptance:* BOM, fabrication, assembly, packaging, freight, duty, setup, yield, scrap, and overhead inputs are explicit.
- **DC-183 (P1) — Landed cost.** As a buyer, I want estimate total delivered material cost.  
  *Acceptance:* shipping, insurance, duty, tax, brokerage, currency, and allocation basis are explicit.
- **DC-184 (P1) — Production quantity scenarios.** As a founder, I want compare multiple run sizes.  
  *Acceptance:* setup/MOQ/price breaks/yield/lead-time assumptions produce comparable scenario outputs.
- **DC-185 (P1) — Unit economics.** As a founder, I want model contribution margin by channel.  
  *Acceptance:* fees, payment processing, fulfillment, discounts, returns, warranty, support, and variable marketing are included.
- **DC-186 (P1) — Pricing strategy.** As a founder, I want compare target price and margin options.  
  *Acceptance:* gross margin, contribution margin, and markup are distinguished; taxes and channel fees are not double-counted.
- **DC-187 (P1) — Cash requirement forecast.** As a founder, I want estimate cash tied up before sales receipts.  
  *Acceptance:* deposits, supplier terms, inventory, production milestones, sales timing, and payment delays are modeled.
- **DC-188 (P1) — Demand/inventory scenario.** As a founder, I want estimate unsold stock and replenishment needs.  
  *Acceptance:* demand ranges, sell-through, safety stock, storage/carrying cost, and stockout risk are visible.
- **DC-189 (P2) — Sensitivity analysis.** As a founder, I want see which assumptions most affect profitability.  
  *Acceptance:* input ranges and scenario deltas are visualized with formula provenance.
- **DC-190 (P2) — Actual versus estimate.** As a founder, I want compare forecast to actual production/sales costs.  
  *Acceptance:* actuals never overwrite historical assumptions; variance is explained by source records.

## DC-19 — Business operations and finance analytics

- **DC-191 (P1) — Sales and order register.** As a founder, I want track orders, units, ASP, channel, discounts, and refunds.  
  *Acceptance:* order status and revenue recognition assumptions are explicit.
- **DC-192 (P1) — Channel performance.** As a founder, I want compare direct, marketplace, retail, wholesale, and OEM channels.  
  *Acceptance:* channel-specific fees, returns, CAC, and contribution are comparable.
- **DC-193 (P1) — Profit and loss view.** As a founder, I want view revenue, COGS, gross profit, operating expenses, and net income estimates.  
  *Acceptance:* each metric has a definition and source; forecasts are labeled.
- **DC-194 (P1) — Cash flow and runway.** As a founder, I want model cash balance, inflows, outflows, burn, and runway.  
  *Acceptance:* timing assumptions and uncertainty are visible; forecast is not represented as bank actuals.
- **DC-195 (P2) — Working capital.** As a founder, I want monitor inventory, receivables, payables, and cash conversion.  
  *Acceptance:* formulas and source periods are explicit.
- **DC-196 (P2) — Funding scenarios.** As a founder, I want model investment amount, valuation, dilution, and use of funds.  
  *Acceptance:* pre/post-money, instrument assumptions, and dilution math are transparent.
- **DC-197 (P2) — Investor reporting.** As a founder, I want generate evidence-backed business summaries.  
  *Acceptance:* claims trace to source data; assumptions and risks are included; export is reviewable.
- **DC-198 (P2) — Accounting export.** As a founder, I want export records for an accounting system.  
  *Acceptance:* mappings, period, currency, and reconciliation totals are validated.

## DC-20 — Market research, marketing, and launch

- **DC-199 (P1) — Customer segments and personas.** As a product manager, I want define target users and use cases.  
  *Acceptance:* segment assumptions, evidence, and validation status are recorded.
- **DC-200 (P1) — Competitor analysis.** As a founder, I want compare competing products and alternatives.  
  *Acceptance:* features, prices, positioning, sources, and research dates are recorded.
- **DC-201 (P1) — Market sizing.** As a founder, I want estimate TAM/SAM/SOM.  
  *Acceptance:* bottom-up/top-down methods disclose sources, assumptions, and uncertainty.
- **DC-202 (P1) — Demand validation.** As a founder, I want manage interviews, surveys, landing pages, and preorders.  
  *Acceptance:* evidence, sample size, conversion, and limitations are tracked.
- **DC-203 (P2) — Positioning and messaging.** As a marketer, I want define value proposition and messaging by segment.  
  *Acceptance:* messages map to evidence-backed benefits and approved claims.
- **DC-204 (P2) — Launch plan.** As a marketer, I want plan milestones, channels, content, and owners.  
  *Acceptance:* tasks, dates, dependencies, budgets, and status are trackable.
- **DC-205 (P2) — Campaign analytics.** As a marketer, I want track spend, reach, clicks, conversion, CAC, and sales.  
  *Acceptance:* source attribution and metric definitions are explicit.
- **DC-206 (P2) — SEO/content/social planner.** As a marketer, I want plan content and distribution.  
  *Acceptance:* calendar, channel, target keyword/topic, asset, owner, and performance link exist.
- **DC-207 (P2) — Launch readiness review.** As a product owner, I want assess support, documentation, compliance, packaging, supply, and returns readiness.  
  *Acceptance:* checklist has owners, evidence, blockers, and sign-off.

## DC-21 — Mentors and expert review

- **DC-208 (P1) — Mentor roles.** As a user, I want specialized electronics, product, manufacturing, business, and marketing mentors.  
  *Acceptance:* roles share the same project context and clearly disclose their scope.
- **DC-209 (P1) — Contextual review.** As a user, I want ask a mentor to review a selected object, document, or scenario.  
  *Acceptance:* review references actual project facts and provides evidence/uncertainty.
- **DC-210 (P1) — Findings and recommendations.** As a user, I want recommendations ranked by severity and impact.  
  *Acceptance:* each finding includes rationale, affected objects, confidence, and next step.
- **DC-211 (P2) — Cross-functional design review.** As a team, I want combined review across electrical, mechanical, firmware, supply, manufacturing, and business.  
  *Acceptance:* conflicting recommendations are surfaced rather than merged into false consensus.
- **DC-212 (P2) — Review history.** As a user, I want track accepted, rejected, and deferred recommendations.  
  *Acceptance:* decisions and outcomes are linked to revisions.

## DC-22 — Extensibility, scripting, and automation

- **DC-213 (P1) — Command/script interface.** As a power user, I want automate repeatable application tasks.  
  *Acceptance:* commands are documented, versioned, permission-scoped, and produce deterministic results.
- **DC-214 (P1) — Plugin API.** As a developer, I want extend DragonCAD with plugins.  
  *Acceptance:* API contracts, compatibility versions, permissions, lifecycle, and failure isolation are defined.
- **DC-215 (P2) — EAGLE-like ULP/script migration.** As a legacy user, I want migrate supported automation scripts.  
  *Acceptance:* compatibility subset is documented; conversion reports unsupported APIs and side effects.
- **DC-216 (P2) — Event hooks and automation rules.** As an administrator, I want trigger workflows on project events.  
  *Acceptance:* rules are auditable, idempotent where required, permission-scoped, and can be disabled.
- **DC-217 (P2) — Plugin catalog.** As a user, I want discover/install/update/remove trusted extensions.  
  *Acceptance:* signing, publisher identity, permissions, version compatibility, and rollback are supported.

## DC-23 — Collaboration, sync, and access control

- **DC-218 (P1) — Local-first operation.** As a user, I want all core project editing to work without a cloud account.  
  *Acceptance:* project creation/edit/save works offline; network loss does not block local work.
- **DC-219 (P2) — Shared project workspace.** As a team, I want share project access.  
  *Acceptance:* membership, role, invitation, and revocation are controlled.
- **DC-220 (P2) — Concurrent edit strategy.** As a team, I want avoid silent overwrite when multiple people edit.  
  *Acceptance:* locks/branches/merge conflicts are explicit; no last-write-wins data loss.
- **DC-221 (P2) — Comments and review threads.** As a reviewer, I want comment on project objects and revisions.  
  *Acceptance:* comments anchor to stable object/revision IDs and retain history.
- **DC-222 (P2) — Sync status and conflict resolution.** As a user, I want know what is synced and resolve conflicts.  
  *Acceptance:* queued, synced, failed, and conflicted states are clear; user can inspect resolution before apply.
- **DC-223 (P2) — Role-based permissions.** As an administrator, I want control view/edit/release/purchase privileges.  
  *Acceptance:* least-privilege roles are enforced by service/domain boundaries, not only hidden UI controls.

## DC-24 — Integrations and external services

- **DC-224 (P0) — Integration adapter framework.** As a developer, I want provider-neutral contracts.  
  *Acceptance:* adapters expose capabilities, health, auth, rate limits, provenance, and normalized errors.
- **DC-225 (P1) — Git integration.** As a developer, I want version-control source and firmware artifacts.  
  *Acceptance:* status, diff, commit, branch, and remote operations are explicit and preserve project consistency.
- **DC-226 (P1) — Supplier catalog integrations.** As a buyer, I want connect supported distributors/catalogs.  
  *Acceptance:* provider-specific availability and terms are verified before enablement.
- **DC-227 (P1) — Fabrication/assembly quote integrations.** As an engineer, I want request board/manufacturing quotes.  
  *Acceptance:* quote inputs, provider response, expiry, currency, assumptions, and confirmation status are retained.
- **DC-228 (P2) — Cloud storage integration.** As a user, I want optional backup/share through supported storage providers.  
  *Acceptance:* sync is opt-in; conflicts and data residency are disclosed.
- **DC-229 (P2) — Issue/project tracker integration.** As a team, I want link requirements and engineering work to external trackers.  
  *Acceptance:* mapping and sync direction are explicit; duplicate/conflict behavior is documented.
- **DC-230 (P2) — Accounting/e-commerce integration.** As a founder, I want exchange approved business records.  
  *Acceptance:* read/write scopes, reconciliation, retries, and audit records are supported.

## DC-25 — Security, privacy, backup, and recovery

- **DC-231 (P0) — Secret storage.** As a user, I want API keys and credentials stored securely.  
  *Acceptance:* OS credential store is used where available; secrets are never committed, logged, or exported by default.
- **DC-232 (P0) — Data boundary controls.** As a user, I want control which project data is sent to remote services.  
  *Acceptance:* provider scopes are explicit; sensitive assets can be excluded; consent is recorded.
- **DC-233 (P0) — Safe archive handling.** As a user, I want project packages protected against malicious paths/content.  
  *Acceptance:* path traversal, oversized entries, malformed files, and unsafe extraction are rejected.
- **DC-234 (P1) — Threat model.** As a product team, I want documented trust boundaries and threat mitigations.  
  *Acceptance:* assets, plugins, scripts, AI tools, network adapters, and update channels are covered.
- **DC-235 (P1) — Permission checks.** As an administrator, I want sensitive actions authorized consistently.  
  *Acceptance:* purchase, release, destructive delete, secret access, and remote write operations require appropriate grants.
- **DC-236 (P1) — Backup policy.** As a user, I want configure backup frequency and retention.  
  *Acceptance:* backup status is visible; restore is tested; backup failures notify without corrupting live data.
- **DC-237 (P1) — Privacy controls.** As a user, I want inspect/export/delete account and telemetry data where applicable.  
  *Acceptance:* policy and retention are documented; deletion scope and exceptions are clear.
- **DC-238 (P2) — Security update process.** As an administrator, I want signed, verifiable application/plugin updates.  
  *Acceptance:* signature and integrity are checked; rollback/recovery is documented.

## DC-26 — Performance, reliability, accessibility, and localization

- **DC-239 (P0) — Performance budgets.** As a user, I want large projects remain responsive.  
  *Acceptance:* representative benchmarks define startup, open/save, pan/zoom, selection, and validation budgets.
- **DC-240 (P0) — Large-document rendering.** As an engineer, I want rendering scale to large schematics and boards.  
  *Acceptance:* stress fixtures measure frame time and memory; virtualization/culling is used where appropriate.
- **DC-241 (P0) — Deterministic geometry tests.** As a developer, I want reproducible geometric operations.  
  *Acceptance:* precision, tolerances, units, and floating-point behavior are specified and regression-tested.
- **DC-242 (P0) — Crash diagnostics.** As a user, I want useful diagnostics after a failure.  
  *Acceptance:* logs are structured, redact secrets, correlate operations, and can be exported with consent.
- **DC-243 (P1) — Accessibility audit.** As a user relying on assistive technology, I want accessible navigation and controls.  
  *Acceptance:* focus order, screen-reader names, contrast, scaling, and keyboard operation are tested.
- **DC-244 (P1) — High-DPI and scaling.** As a user, I want usable UI on varied display scales.  
  *Acceptance:* text, canvas geometry, hit targets, and dock panels scale correctly.
- **DC-245 (P1) — Localization readiness.** As a developer, I want localizable resources and unit-safe data.  
  *Acceptance:* no user-facing strings are hard-coded in domain logic; numeric storage is locale-neutral.
- **DC-246 (P2) — Telemetry opt-in.** As a user, I want understand and control diagnostics sharing.  
  *Acceptance:* opt-in/out is clear; payload is minimized and inspectable; no project content is sent by default.

## DC-27 — Documentation, onboarding, and learning

- **DC-247 (P0) — First-run onboarding.** As a new user, I want create/open a project and understand the workspace.  
  *Acceptance:* onboarding is skippable, repeatable, and does not block experienced users.
- **DC-248 (P1) — Interactive tutorials.** As a learner, I want guided schematic, PCB, and firmware exercises.  
  *Acceptance:* tutorials use sample projects and verify completion states.
- **DC-249 (P1) — Contextual help.** As a user, I want help relevant to the active tool and selection.  
  *Acceptance:* help links are versioned and searchable; missing help is reportable.
- **DC-250 (P1) — EAGLE migration guide.** As a legacy user, I want understand equivalent commands and workflows.  
  *Acceptance:* compatibility table distinguishes direct equivalents, partial support, and unsupported behavior.
- **DC-251 (P1) — Engineering reference docs.** As an engineer, I want documented file formats, rule semantics, and export behavior.  
  *Acceptance:* docs match tested behavior and include examples.
- **DC-252 (P2) — Sample project gallery.** As a user, I want learn from realistic example products.  
  *Acceptance:* samples cover beginner through advanced and identify license/source of assets.

## DC-28 — Release engineering, packaging, and support

- **DC-253 (P0) — Cross-platform CI.** As a maintainer, I want build and test on each supported OS.  
  *Acceptance:* pull requests run restore/build/test; failures block merge according to branch policy.
- **DC-254 (P0) — Release packaging.** As a user, I want installable platform packages.  
  *Acceptance:* Windows, Linux, and macOS artifacts are versioned, checksummed, and smoke-tested.
- **DC-255 (P1) — Code signing/notarization.** As a user, I want verified installers and executable identity.  
  *Acceptance:* platform signing requirements are documented and validated for public releases.
- **DC-256 (P1) — Update channel.** As a user, I want stable and preview update channels.  
  *Acceptance:* channel, version, release notes, integrity, and rollback behavior are explicit.
- **DC-257 (P1) — Support bundle.** As a user, I want export diagnostics for support.  
  *Acceptance:* bundle includes app/platform/version/logs and selected project diagnostics while excluding secrets by default.
- **DC-258 (P2) — Feature flags.** As a maintainer, I want safely enable experimental capabilities.  
  *Acceptance:* flags have owner, default, scope, expiry/review date, and safe fallback.
- **DC-259 (P2) — Compatibility policy.** As a user, I want know supported project/app versions.  
  *Acceptance:* support window, migration policy, and downgrade behavior are documented.

---

## 5. EAGLE compatibility research track

Legacy EAGLE parity is a research-backed compatibility objective, not a claim that the stories above are exhaustive. Create a feature-by-feature matrix from the relevant EAGLE 7.x manuals, command reference, library documentation, ULP documentation, file-format notes, and user workflows.

Research tasks:
- **DC-R001:** Capture every schematic command, selection mode, shortcut, grid, layer, and editing operation.
- **DC-R002:** Capture every PCB command, routing mode, polygon behavior, layer operation, and board editing operation.
- **DC-R003:** Inventory ERC/DRC rule types, configuration, severity, and waiver behavior.
- **DC-R004:** Inventory library formats, device/package/symbol semantics, attributes, and library management.
- **DC-R005:** Inventory ULP language/API, script execution, dialogs, and automation patterns.
- **DC-R006:** Inventory CAM processor outputs, Gerber/Excellon options, print/export, and manufacturing conventions.
- **DC-R007:** Inventory project/schematic/board file behavior, forward/back annotation, consistency checks, and recovery.
- **DC-R008:** Build representative task-based parity tests, not just command-name comparisons.
- **DC-R009:** Mark each legacy feature as native equivalent, compatible import/export, partial, intentionally different, or unsupported.
- **DC-R010:** Validate migration against real user projects and document conversion loss.

## 6. Product-level non-functional requirements

These requirements apply across epics and must be refined into implementation-specific tests.

- **NFR-001 Correctness:** electrical connectivity, geometry, units, and cost calculations must be deterministic and testable.
- **NFR-002 Precision:** CAD coordinates use explicit canonical units and documented tolerances; display rounding never changes stored geometry.
- **NFR-003 Portability:** core project data is portable and does not require a cloud account.
- **NFR-004 Recoverability:** interrupted writes cannot leave the only project copy corrupt.
- **NFR-005 Explainability:** validation findings and AI recommendations link to the underlying rule, data, and evidence.
- **NFR-006 Provenance:** external facts retain source, retrieval time, currency/units, and applicable quantity/region.
- **NFR-007 Security:** secrets are isolated; untrusted plugins/scripts/files are sandboxed or constrained.
- **NFR-008 Extensibility:** domain APIs and file schemas are versioned and documented.
- **NFR-009 Performance:** performance budgets are measured on published representative datasets and reference hardware.
- **NFR-010 Accessibility:** core workflows are keyboard operable and accessible at supported display scales.
- **NFR-011 Observability:** logs, diagnostics, and task status help identify failures without leaking private design data.
- **NFR-012 Reproducibility:** released revisions, exports, firmware builds, and manufacturing records can be reconstructed from retained inputs.
- **NFR-013 Safety:** no AI-generated engineering result is treated as validated solely because a model says it is; deterministic checks and qualified review remain necessary.
- **NFR-014 Financial integrity:** estimate, quote, purchase commitment, invoice, actual cost, and accounting valuation are separate states.
- **NFR-015 Auditability:** consequential changes and approvals are attributable and time-stamped.

## 7. Dependency and delivery sequence

1. **Foundation gate:** DC-001, DC-016–022, DC-030, DC-231–233, DC-239, DC-253.
2. **Real schematic gate:** DC-040–042, DC-050–054, DC-065–068, plus persistence/undo tests.
3. **Board gate:** DC-073–078, DC-083, DC-086, DC-095, DC-099–103.
4. **Trustworthy AI gate:** DC-106–110, DC-118–119, and validated domain command APIs.
5. **Firmware and product gate:** DC-123–128, DC-134–140.
6. **Supply gate:** DC-144–150, DC-154–160.
7. **Build execution gate:** DC-164–170, DC-175–179.
8. **Commercial gate:** DC-182–190, then DC-199–207.
9. **Scale gate:** collaboration, plugin ecosystem, advanced EDA, analytics, and integrations.

A gate is reached only when its exit tests pass. Phases may overlap where contracts are stable, but downstream features must not invent missing upstream facts.

## 8. Open product decisions

These are deliberate decisions to resolve with a short research spike or architecture decision record before implementation:

1. Native project container: directory, ZIP-like archive, or both.
2. Canonical geometry units, numeric precision, and serialization format.
3. CAD renderer strategy and GPU/fallback behavior.
4. Docking framework versus custom docking host.
5. Command/event model and undo/redo transaction boundaries.
6. Library licensing, distribution, and community contribution policy.
7. EAGLE import/export compatibility scope and legal/format constraints.
8. Simulation engine(s) and licensing.
9. Supplier/fabricator integrations, API access, terms, and regional coverage.
10. Local AI versus hosted AI defaults and supported providers.
11. Plugin isolation and scripting runtime.
12. Optional cloud collaboration architecture and conflict model.
13. Supported MCU/toolchain/debug probe matrix.
14. Cost accounting methods and jurisdiction-specific tax boundaries.
15. Regulatory/compliance scope and how certified workflows are represented.

## 9. Backlog governance

- Every new feature request is mapped to an existing epic or creates a justified new epic.
- Every story must have a unique ID, persona, outcome, acceptance criteria, dependencies, priority, and verification approach.
- Split stories that cannot be completed and demonstrated independently.
- Keep technical tasks linked to the user outcome they enable.
- Do not close a story because code exists; close it after acceptance evidence exists.
- Record intentional exclusions and deferred features rather than silently dropping them.
- Update the epic index, dependency sequence, and feature catalog when scope changes.
- Before calling the backlog exhaustive, complete the EAGLE research track and review every workspace with representative users.


## Epic index update — DC-29

| Epic | Area | Priority | Main dependency |
|---|---|---:|---|
| DC-29 | Git-native project history and collaboration (DC-260–DC-299) | P0 | DC-02, DC-03 |

Full story set: [DC-29 Git-native history and collaboration](epics/DC-29-git-native-history-and-collaboration.md). Architecture: [ADR-0003](decisions/0003-git-native-history-and-collaboration.md).
