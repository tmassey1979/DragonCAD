# Architecture Direction

## 1. Goals

DragonCAD must support Windows, Linux, and macOS desktop environments while maintaining a precise, testable engineering core.

The architecture should support a long-lived CAD domain, multiple workspace experiences, AI-assisted operations, and connected product lifecycle data.

## 2. Desktop technology

### Preferred direction: C#/.NET + Avalonia UI

Avalonia is the preferred desktop UI framework because it supports Windows, Linux, and macOS from a shared .NET codebase.

.NET MAUI is not selected as the primary desktop framework because it does not provide an official Linux desktop target. A platform that is missing from the initial framework choice would undermine a core product requirement.

This is a direction, not an irreversible commitment. Validate packaging, rendering performance, accessibility, input behavior, and native integration with early prototypes.

### Separation of UI and domain

Avalonia must not own CAD rules or the authoritative project state. UI controls should issue domain commands and render model state. CAD operations must be testable without launching the desktop application.

## 3. Architectural layers

### Presentation
- Avalonia desktop shell.
- Workspace navigation, docking, toolbars, property panels, dialogs, and themes.
- Schematic and PCB viewports.
- Command palette, keyboard shortcuts, and accessibility.

### Application
- Use cases and workflows.
- Command handling, validation orchestration, undo/redo coordination.
- Project open/save/import/export.
- Revision and release operations.
- AI proposal review and approval workflows.

### Domain
- Product and project identities.
- Requirements and engineering decisions.
- Logical circuit model.
- Schematic model.
- PCB model and design constraints.
- Component/library identities.
- BOM, sourcing, inventory, production, and costing concepts.
- Domain events and invariants.

### Infrastructure
- Project persistence and schema migrations.
- Library and supplier adapters.
- Toolchain integrations.
- Search and indexing.
- AI provider adapters.
- Logging, diagnostics, telemetry (opt-in and privacy-conscious).

## 4. CAD model boundaries

The schematic and PCB are separate representations connected through shared logical circuit data.

The logical model owns concepts such as components, pins, nets, and connectivity. The schematic owns symbols, sheets, labels, and graphical relationships. The PCB owns footprints, pads, placement, routing, copper, layers, and board geometry.

A change to one representation may require synchronization or validation in another, but the two should not be collapsed into one UI-centric data structure.

Geometry operations should be deterministic and independently testable. Rendering is a projection of model state, not the source of truth.

## 5. Project format

The intended native project is a versioned, portable package (working extension: `.dragoncad` or `.dcproj`). A container format such as ZIP may be appropriate, but the exact packaging is an implementation decision.

The format should provide:

- A manifest with format and schema versions.
- Stable IDs for project objects.
- Structured logical circuit, schematic, and PCB data.
- Component and library revision references.
- Design rules, stackup, constraints, and project settings.
- Firmware references and linked assets.
- Revision metadata and engineering change history.
- Validation and migration support.

Saving should be atomic and resilient to interruption. The application should support recovery from interrupted edits and detect incompatible or newer project formats.

Do not embed opaque UI state as the only representation of engineering data.

## 6. Command model, undo, and AI

Important model changes should be expressed as explicit commands with validated inputs and outcomes.

This enables:

- Consistent manual and AI-driven operations.
- Undo/redo and auditability.
- Preview and review of proposed changes.
- Automated testing.
- Future scripting and plugin APIs.

Commands should define preconditions, affected objects, validation requirements, and reversible behavior where feasible.

## 7. Revision and release model

A product has a stable identity and a sequence of revisions. A revision links the applicable requirements, electronics, PCB, firmware, BOM, and manufacturing definition.

A released manufacturing revision should be immutable. Changes create a new revision or controlled engineering change. Production records must retain the exact revision they were built against.

Historical actuals must not be overwritten by updated forecasts or supplier prices.

## 8. Integrations

External services should be behind adapters with explicit capability and availability states.

Potential integrations include:
- Component and supplier catalogs.
- PCB fabrication and assembly providers.
- Embedded compilers, debuggers, and flashing tools.
- Version control and issue tracking.
- AI model providers.

Each integration should declare whether data is live, cached, estimated, manually entered, or unavailable. Credentials and secrets must not be stored in project files or source control.

## 9. Proposed solution organization

The following is a conceptual boundary map, not a requirement to create every project immediately:

```text
src/
  DragonCAD.App/              # Avalonia shell and composition root
  DragonCAD.Application/      # use cases and orchestration
  DragonCAD.Domain/           # shared product and engineering concepts
  DragonCAD.Project/          # project format, persistence, migrations
  DragonCAD.Geometry/         # units, primitives, spatial operations
  DragonCAD.Electronics/      # components, pins, nets, logical circuit
  DragonCAD.Schematic/        # schematic document and operations
  DragonCAD.PCB/              # board model, routing, layers, rules
  DragonCAD.Libraries/        # symbols, footprints, device definitions
  DragonCAD.Validation/       # ERC, DRC, manufacturability checks
  DragonCAD.Firmware/         # embedded project and toolchain integration
  DragonCAD.Production/       # BOM, work orders, routing, quality
  DragonCAD.SupplyChain/      # suppliers, offers, inventory, purchasing
  DragonCAD.Business/         # costing, pricing, scenarios, metrics
  DragonCAD.AI/               # agent orchestration and tool contracts
  DragonCAD.Infrastructure/   # external adapters and platform services
tests/
  DragonCAD.*.Tests/
```

Start with a small number of projects and split modules when ownership, dependency, or build boundaries justify it.

## 10. Testing strategy

- Unit tests for domain invariants and geometry.
- Property-based tests for geometry and connectivity transformations where useful.
- Golden-file tests for project serialization and migrations.
- Integration tests for project open/save and cross-model synchronization.
- ERC/DRC regression fixtures.
- Cross-platform UI smoke tests.
- Deterministic tests for AI command proposals and validation (mock model providers).
- Adapter contract tests for external integrations.

CAD correctness must not depend on probabilistic AI behavior.