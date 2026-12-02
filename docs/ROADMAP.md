# DragonCAD Roadmap

This roadmap is a proposed sequence, not a promise of dates. Each phase should produce a demonstrable, testable result before expanding scope.

## Phase 0 — Product foundation

**Goal:** establish shared understanding and technical direction.

- Product vision and design principles.
- Cross-platform framework evaluation.
- Domain boundaries and project-format design.
- Reference workflow research and feature inventory.
- UX concept exploration and interaction prototypes.
- Architecture decision records for major choices.

**Exit criteria:** agreed first milestone, architecture skeleton, and explicit scope boundaries.

## Phase 1 — Desktop shell and project model

**Goal:** open a project and navigate a useful cross-platform application shell.

**Initial shell scaffold added:**
- Avalonia desktop application project and solution.
- Dark Fluent theme foundation and DragonCAD resource tokens.
- Shared application header and workspace navigation.
- Command Center landing screen and contextual Engineering Agent placeholder.
- Initial UI foundation documentation and desktop framework decision record.

**Remaining work:**
- Build and run verification on Windows, Linux, and macOS.
- Theme switching, accessibility, keyboard navigation, and command palette.
- Dockable document/tool panels and layout persistence.
- Project create/open/save workflow and versioned project manifest.
- Logging, diagnostics, automated build pipeline, and sample project.

**Exit criteria:** create, save, close, and reopen a sample project on all three desktop platforms, with a usable and verified shell.

## Phase 2 — Electronics domain and schematic MVP

**Goal:** establish a real logical circuit model and usable schematic workflow.

- Component, symbol, device, pin, gate, and net definitions.
- Library loading and project-local library references.
- Multi-sheet schematic document.
- Core editing operations and undo/redo.
- Connectivity engine.
- Initial ERC rules and regression fixtures.
- Native project serialization for schematic data.

**Exit criteria:** build and edit a representative circuit, save/reopen it, and verify connectivity deterministically.

## Phase 3 — PCB foundation

**Goal:** connect the logical circuit to a precise board model.

- Board outline, layers, stackup, footprints, pads, and placement.
- Airwires and net connectivity.
- Manual routing, vias, and copper areas.
- Geometry and constraint engine.
- Initial DRC.
- Schematic/PCB synchronization.
- Manufacturing export foundation.

**Exit criteria:** produce a simple board with validated connectivity and inspectable manufacturing outputs.

## Phase 4 — AI engineering assistant

**Goal:** make AI useful against real project data.

- Read-only project understanding.
- Contextual Q&A and evidence references.
- Typed domain command interface.
- Proposal previews and review diffs.
- Controlled schematic edits.
- Validation orchestration and clear reporting.
- Provider abstraction and offline/manual fallback.

**Exit criteria:** an AI proposal can modify a draft circuit through domain commands, pass deterministic checks, and be reviewed before acceptance.

## Phase 5 — Firmware IDE and product engineering

**Goal:** connect electronics to embedded software and system requirements.

- Firmware project association with hardware revisions.
- Toolchain profiles and build output.
- Terminal/serial integration.
- Debug/flash adapter prototypes.
- Requirements and subsystem tracking.
- Mechanical integration metadata and linked assets.

**Exit criteria:** build firmware for a documented target and associate its result with a project revision.

## Phase 6 — BOM, sourcing, and inventory

**Goal:** make engineering data actionable for procurement.

- BOM generation and normalization.
- Manufacturer part identity and approved alternates.
- Supplier adapter contracts.
- Price/stock/lead-time provenance and timestamps.
- Inventory, reservations, purchase orders, and receiving.
- Shortage and lifecycle risk reporting.

**Exit criteria:** create a revision-specific BOM and produce a traceable material availability report.

## Phase 7 — Production planning and execution

**Goal:** plan and record repeatable prototype and production builds.

- Work orders, routings, and operations.
- Capacity and schedule model.
- Material reservation and shortage handling.
- Assembly instructions.
- Quality checks, test records, and rework.
- Lot/serial traceability.
- Actual cost and yield capture.

**Exit criteria:** execute a sample build against a released revision and preserve its production record.

## Phase 8 — Business Studio and advanced intelligence

**Goal:** connect engineering and production to commercial decisions.

- Cost and landed-cost models.
- Pricing and channel scenarios.
- Production-run quantity comparisons.
- Cash and inventory exposure.
- Forecast versus actual reporting.
- Demand validation and launch planning.
- Evidence-based business and investor materials.

**Exit criteria:** produce a transparent, auditable scenario from BOM and production assumptions without confusing estimates with actuals.

## Cross-cutting quality gates

Every phase must maintain:
- Windows, Linux, and macOS build/test coverage appropriate to the current scope.
- Stable project serialization and migration tests.
- Domain invariants and regression fixtures.
- Clear error handling and diagnostics.
- Documentation for user-visible behavior and important architecture changes.
- Security review for external integrations and secrets.
- Accessibility and keyboard workflow consideration.

## Scope discipline

Do not attempt to implement the full platform in one pass. The CAD model, project format, and deterministic validation foundations are prerequisites for trustworthy AI and downstream production workflows.

Feature parity with legacy EAGLE should be tracked through a researched, testable compatibility matrix rather than assumed from a list of remembered features.