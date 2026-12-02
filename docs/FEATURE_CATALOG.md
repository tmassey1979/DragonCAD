# DragonCAD Feature Catalog

This catalog is the navigation-level inventory of product capability. The canonical story IDs and acceptance criteria are in [PRODUCT_BACKLOG.md](PRODUCT_BACKLOG.md).

## Product experience
- Cross-platform desktop shell; workspace navigation; command palette; document tabs; dockable/floating panels; saved layouts; themes; keyboard shortcuts; global search; contextual properties; task progress; notifications; accessibility; localization; units; recent projects.
- Command Center with project health, recent activity, milestones, open findings, release readiness, and task queue.
- Product Studio for requirements, architecture, risk, decisions, revisions, variants, traceability, and change control.

## Project and data foundation
- Project creation, templates, open/save/Save As, autosave, crash recovery, native package, manifest, schema migrations, asset store, integrity checks, import/export, compare, archive/restore.
- Stable IDs, shared product identity, revision graph, immutable releases, branches, change orders, approvals, audit history, downstream impact analysis.

## Electronics CAD
- Library model: symbols, devices, packages, footprints, pins, gates, pads, pin mapping, attributes, datasheets, lifecycle, revision pinning, import/export, governance.
- Schematic: multi-sheet/hierarchical documents, grid, pan/zoom, selection, groups, place/move/copy/rotate/mirror, wires, junctions, labels, buses, power symbols, net classes, annotation, text/graphics, cross-probing, print/export.
- Circuit intelligence: connectivity graph, netlist, ERC, severity, waivers, simulation adapters, SPICE models, plots.
- PCB: board outline, layers/stackup, footprint placement, pads, tracks, vias, zones, copper pours, keepouts, airwires, manual routing, push/shove, differential pairs, length tuning, high-speed rules, autorouter, 3D preview, panelization, flex/HDI extensions.
- Validation and CAM: DRC, schematic/board consistency, fabrication profiles, Gerber, Excellon, BOM, pick-and-place, assembly drawings, preflight, output manifests, variant outputs.
- EAGLE compatibility: commands, shortcuts, scripts/ULP, libraries, file migration, ERC/DRC, CAM, printing, and task-based parity.

## AI engineering
- Project-aware Q&A; selection/document/project context; evidence citations; typed tool API; plans; proposals; diffs; validation; approval/reject/undo; schematic generation/editing; component selection; placement/routing assistance; error explanation; cross-domain impact; provider configuration; privacy controls; offline mode; evaluations; project-scoped memory.
- AI mentor roles share the same project model; advice carries evidence, uncertainty, severity, and cross-domain effects.

## Product and mechanical engineering
- Requirements, subsystems, interfaces, power domains, risk register, architecture decisions, verification matrix, variants, 3D assets, enclosure fit, mounting/connector clearances, thermal/mechanical evidence, service constraints.

## Firmware IDE
- Source editor, syntax/language services, project association, toolchain profiles, build tasks, diagnostics, terminal, serial monitor, flashing/programming, debugging, hardware test automation, build artifacts, Git, reproducibility.

## Supply chain and inventory
- BOM normalization; MPN/manufacturer identity; internal SKU; supplier offers; price breaks; stock; MOQ; lead time; lifecycle; quote validity; source timestamps; approved alternates; supply risk; RFQ; quote comparison.
- Inventory locations/bins; on-hand/reserved/available/quarantine/in-transit; receiving; lot tracking; issue/return; cycle counts; adjustments; reorder planning; purchase orders; returns; stock aging; valuation separation.

## Production and quality
- Released manufacturing package; work orders; routings; operations; work centers; calendars; capacity; scheduling; material requirements; shortages; assembly instructions; operator reporting; partial builds; scrap/rework; outsourced operations; production dashboards.
- Inspection plans; incoming/in-process/final checks; test procedures; measurements; nonconformance; CAPA; calibration; serial/lot genealogy; field returns.

## Business Studio
- BOM/fabrication/assembly/packaging/landed cost; quantity scenarios; MOQ and setup; yield/scrap/rework; lead time; unit economics; pricing; channel fees; discounts; fulfillment; returns; warranty; support; marketing CAC; demand; sell-through; inventory exposure; cash requirements; replenishment.
- Sales/order metrics; ASP; channel mix; refunds; revenue; COGS; gross profit; contribution; operating expenses; EBITDA/operating/net income; cash flow; runway; working capital; AR/AP; valuation; dilution; funding; use of funds; investor reports.
- Market/customer research; personas; competitor analysis; TAM/SAM/SOM; interviews; surveys; landing pages; preorder validation; positioning; messaging; SEO/content/social/email/creator/ads; launch plan; campaign metrics; readiness.

## Mentors, automation, collaboration
- Electronics, product, manufacturing, business, and marketing mentors; contextual reviews; recommendations; cross-functional review; decision history.
- Command/script interface; plugin API/catalog; EAGLE ULP migration; event hooks; automation rules.
- Local-first editing; optional shared projects; collaboration; conflict resolution; comments; review threads; roles and permissions.

## Platform operations
- Provider adapter framework; Git; supplier/fabricator; cloud storage; issue tracker; accounting/e-commerce adapters.
- Secret storage; privacy/data boundaries; threat model; safe archive extraction; permission enforcement; backup/restore; security updates; opt-in telemetry.
- Performance budgets; large-project rendering; geometry determinism; crash diagnostics; accessibility; high-DPI; localization.
- Onboarding; tutorials; contextual help; migration guide; engineering references; sample gallery.
- CI; cross-platform packaging; signing/notarization; update channels; support bundles; feature flags; compatibility policy.

## Explicitly not assumed
- Cloud account required for local CAD.
- AI is allowed to apply consequential design or purchasing changes without approval.
- Supplier stock/pricing is accurate without source and retrieval timestamp.
- A supplier API, quote API, or legacy file format is supported before a working adapter and tests exist.
- EAGLE feature parity is complete before the reference research matrix is complete.
- Business forecasts are accounting actuals or investment advice.


## Component library — a core product pillar
- Stable component identities and revision-pinned library items; project/user/organization/vendor/built-in library scopes; governance, review, quality dashboards, deduplication, and dependency impact.
- Logical component, device/technology variant, symbol, pin, gate/unit, package, footprint, pad, pin-to-pad mapping, electrical parameters, timing characteristics, thermal data, simulation models, mechanical models, manufacturer MPN, orderable packaging SKU, supplier SKU, supplier offer, and lifecycle records are distinct linked entities.
- Symbol/pin/gate editor; package/footprint/pad editor; multi-gate devices; pin/gate swapping; hidden/supply pins; explicit electrical pin types; package and footprint variants; 3D models.
- Datasheet evidence links, unit-aware min/typ/max values, test conditions, timing tables/diagrams, AI-assisted extraction with human verification, SPICE/IBIS model support, parametric comparison.
- Manufacturer and supplier identity resolution; orderable packaging variants; timestamped price/stock/lead-time offers; approved alternates with compatibility evidence; PCN/EOL and supply risk; purchase readiness.
- EAGLE .lbr research and migration: symbols, pins, gates, packages, devices, technologies, attributes, connect mappings, metadata, batch import, staging, reports, regression corpus, licensing/provenance. Additional EDA adapters each require independent support matrices.
- Fast parametric search, unified component detail, preview-before-place, library drag/drop, favorites/collections, revision impact review.


## Shared interaction foundations
- Unified selection and hit testing; click, box, lasso, query, saved selection, lock/hide/isolation, overlap cycling, hierarchy/connectivity navigation.
- Typed drag sessions, preview/target negotiation, move/copy/duplicate, rotate/mirror, align/distribute, reorder/reparent, cross-document and file drops, library placement, production allocation, auto-scroll, modifiers, touch/stylus, keyboard and accessibility alternatives.
- Canvas pan/zoom/fit, grid/snap, guides, exact coordinate entry, measurement, layer visibility, viewport history.
- Typed clipboard, cut/copy/paste, interoperability; command registry, context menus, shortcut manager, command search, repeat and macro recording.
- Atomic domain commands, undo/redo grouping, properties inspector, inline/multi-edit, validation, notifications, task center, confirmation policies, empty/loading/error states, search/filter/sort, safe bulk operations.
- Focus, tabs, docking, breadcrumbs, recent/favorite navigation, cross-probing, synchronized multi-view, workspace layouts.
- Accessibility primitives, high-DPI scaling, reduced motion, input profiles, privacy-aware diagnostics, reusable interaction conformance tests.


## Detailed schematic workflows
- Schematic document/sheet lifecycle, hierarchy, reusable blocks, variants, multi-channel designs, page setup, compare and print preview.
- Component/gate placement, annotation, fields, attributes, population variants, pin/gate swaps.
- Wire authoring, junctions/crossings, bend editing, labels/scopes, buses, aliases, no-connect, net classes, differential pairs, net ties.
- Graphics/notes, cross references, datasheet links, calculation blocks, search, connectivity tracing, cross-probing, cleanup.
- Netlist, BOM, PDF/vector output, schematic-to-PCB consistency, EAGLE migration validation, review/release packages.
## Detailed PCB workflows
- Board outline/regions, layer stackup, origins, constraints profiles, board variants, flex/rigid-flex.
- Footprint placement/transforms, grouping, height/edge/thermal/mechanical constraints, 3D and enclosure checks.
- Interactive routing, width/impedance, vias, push-and-shove, differential pairs, length tuning, ratsnest, autorouter, high-speed topology.
- Copper zones/fill/priority/islands/thermals/planes/stitching; clearance/drill/mask/keepout/waiver rules.
- 3D review, panelization, compare, cleanup, cross-probe, EAGLE/interchange migration, fabrication/assembly preflight and outputs, release baselines.
## Integrated IDE and firmware workflows
- Firmware project association, source tree, multi-file editor, editing/navigation, search/replace, snippets, formatting and profiles.
- Language server, diagnostics, completion, references, safe rename/refactor, hardware-symbol links.
- Toolchain profiles, build tasks/configurations/matrices, artifacts, reproducibility, package/dependency management, adapters.
- Integrated terminal, serial monitor/plotting, device discovery, flash/verify, debug, reset/boot, multi-device sessions.
- Hardware pin mapping, peripheral checks, test plans/automation, fixture integration, logs, HIL orchestration, update/diagnostics packages.
- Git review, task presets, automation, script sandboxing, extension APIs/trust, remote development, AI code proposals, firmware release baseline.
