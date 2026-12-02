# DragonCAD

**An AI-native engineering, electronics CAD, firmware, and manufacturing platform.**

DragonCAD brings the work of designing a physical product into one connected engineering environment: from the first product requirement, through schematic and PCB design, firmware development, sourcing, production planning, execution, and business analysis.

The product vision combines the precision and hands-on control of traditional EDA tools such as pre-Autodesk CadSoft EAGLE with the conversational, model-aware AI workflows emerging in tools such as Flux. It extends beyond design into the practical work required to build, ship, and sustain a product.

> **Design principle:** AI should make engineering work faster and more accessible without making engineering less rigorous. Every design remains inspectable, editable, testable, and under the engineer's control.

## Product vision

DragonCAD is intended to be a unified workspace for:

- **Electronics CAD** — schematic capture, component libraries, PCB layout, routing, design rules, electrical checks, and manufacturing outputs.
- **AI engineering** — an agent that understands the actual project model and can propose, explain, validate, and apply engineering changes with approval.
- **Product engineering** — requirements, system architecture, revisions, mechanical integration, enclosure considerations, and product documentation.
- **Embedded development IDE** — firmware editing, builds, debugging, flashing, test automation, and hardware/software integration.
- **Production planning and execution** — BOMs, work orders, routings, capacity, schedules, assembly steps, quality, and traceability.
- **Sourcing and inventory** — manufacturer parts, supplier offers, lifecycle, availability, purchasing, stock, reservations, and replenishment.
- **Business operations** — costing, pricing, margins, production-run scenarios, sales channels, cash requirements, and operational metrics.
- **Engineering mentors** — contextual guidance across electronics, product design, manufacturing, and business.

See [Product Vision](docs/PRODUCT_VISION.md) for the complete concept and [Workspaces](docs/WORKSPACES.md) for the proposed application areas.

## Platform direction

The initial desktop direction is **C#/.NET with Avalonia UI**.

Avalonia provides a practical cross-platform desktop UI target for:

- Windows
- Linux
- macOS

.NET MAUI is not the preferred foundation because it does not provide an official Linux desktop target. DragonCAD's domain and CAD engines must remain independent of the UI framework so that rendering and interaction technology can evolve without rewriting the engineering model.

## Architectural direction

DragonCAD will be modular, model-first, and revision-aware.

- A shared product/project model connects engineering, sourcing, production, and business data.
- Schematic and PCB are distinct engineering views connected through a common logical circuit model.
- CAD geometry and operations live in domain services, not in UI controls.
- Project data uses stable identities, explicit schema versions, and reproducible revisions.
- AI operates on structured project data and domain commands—not merely screenshots or generated text.
- Cost, availability, lead time, and quotes carry provenance and timestamps.
- Released manufacturing revisions are immutable snapshots; new changes create new revisions.

See [Architecture](docs/ARCHITECTURE.md) and [Design Principles](docs/DESIGN_PRINCIPLES.md).

## Status

**Project stage: desktop shell foundation.**

The repository now contains an initial Avalonia desktop application scaffold with DragonCAD visual tokens, workspace navigation, a Command Center landing screen, and a contextual Engineering Agent placeholder. This is an early UI foundation—not yet a functional CAD editor.

The application has not yet been built or runtime-verified on Windows, Linux, or macOS. Project persistence, docking, real project-backed status, the schematic/PCB engine, and AI integration remain future work. No EAGLE feature parity, live supplier integration, or production-ready manufacturing capability is claimed.

The next milestone is to validate the shell on all three desktop platforms, then establish the versioned project model and first schematic workflow.

## Proposed top-level structure

```text
DragonCAD/
├── docs/
│   ├── decisions/
│   ├── UI_FOUNDATION.md
│   └── product/ (product and design documents)
├── src/
│   └── DragonCAD.App/       # Avalonia desktop shell
├── tests/
├── samples/
└── tools/
```

The detailed module boundaries will be refined as implementation begins. Avoid creating empty projects for every proposed capability before their contracts and dependencies are understood.

## Guiding commitments

1. Engineering correctness before AI spectacle.
2. Human control and review for consequential changes.
3. One coherent product model across the lifecycle.
4. Cross-platform support as a first-class requirement.
5. Traceability from requirements to design, BOM, build, and shipped revision.
6. Clear distinction between verified facts, estimates, forecasts, and live supplier data.
7. Extensible architecture without sacrificing a cohesive user experience.

## Running the desktop shell

Prerequisites: .NET 10 SDK.

```bash
dotnet restore DragonCAD.sln
dotnet run --project src/DragonCAD.App/DragonCAD.App.csproj
```

The initial shell uses placeholder Command Center content. Workspace navigation is present as a UI scaffold; most workspace destinations are not implemented yet.

## Documentation

- [UI Foundation](docs/UI_FOUNDATION.md)
- [Product Vision](docs/PRODUCT_VISION.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Design Principles](docs/DESIGN_PRINCIPLES.md)
- [AI Engineering Agent](docs/AI_ENGINEERING_AGENT.md)
- [Workspaces](docs/WORKSPACES.md)
- [Roadmap](docs/ROADMAP.md)
- [Master Product Backlog and Story Map](docs/PRODUCT_BACKLOG.md)
- [Feature Catalog](docs/FEATURE_CATALOG.md)\n- [Engineering Standards — SOLID, Clean Code, architecture, testing, security](docs/ENGINEERING_STANDARDS.md)\n- [DC-30 — Component Library and EAGLE Migration (80 stories)](docs/epics/DC-30-component-library-and-eagle-migration.md)

## Naming

The product name is **DragonCAD**. The repository and documentation use that spelling consistently.

### Version control and collaboration

- [Git-native history and collaboration epic (40 stories)](docs/epics/DC-29-git-native-history-and-collaboration.md)
- [ADR-0003: Git-native project history architecture](docs/decisions/0003-git-native-history-and-collaboration.md)\n- [ADR-0004: Component library and migration architecture](docs/decisions/0004-component-library-and-migration.md)
- [DC-31: Shared interaction system](docs/epics/DC-31-shared-interaction-system.md)
- [DC-31 — Shared interaction system and desktop workflow foundations](epics/DC-31-shared-interaction-system.md)
- [DC-32 — Schematic capture detailed workflows](epics/DC-32-schematic-capture-detailed-workflows.md)
- [DC-33 — PCB layout, routing, and physical design](epics/DC-33-pcb-layout-routing-physical-design.md)
- [DC-34 — Integrated IDE, firmware, and hardware bring-up](epics/DC-34-integrated-ide-firmware-bringup.md)
