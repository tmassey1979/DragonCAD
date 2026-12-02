# DC-33 — PCB Layout, Routing, and Physical Design: Detailed Specification

- **Status:** Proposed; core P0/P1
- **Story range:** DC-510–DC-579
- **Dependencies:** DC-04/DC-30 component model, DC-07 PCB baseline, DC-08 routing baseline, DC-09 DRC/CAM, DC-31 shared interaction system, DC-32 schematic/netlist
- **Purpose:** Decompose board setup, physical editing, placement, routing, copper, constraints, 3D, and review into testable workflows.

## Board and stackup setup
- **DC-510 P0 — Create PCB document from product.** Create board linked to product/revision with stable identity, units, origin, grid, and schema.
- **DC-511 P0 — Board outline editor.** Draw/edit closed board contours with lines/arcs, holes, cutouts, fillets, dimensions, and self-intersection validation.
- **DC-512 P1 — Board shape and region management.** Support multiple board regions, slots, cutouts, keep-in/out areas, and region-specific rules.
- **DC-513 P0 — Layer stackup editor.** Configure copper/dielectric layers, order, material, thickness, copper weight, dielectric constant, loss tangent, and impedance inputs.
- **DC-514 P1 — Layer type and display configuration.** Configure signal, plane, mask, paste, silkscreen, assembly, fabrication, courtyard, documentation, and user layers.
- **DC-515 P1 — Layer pair and via structure definitions.** Define allowed layer transitions, blind/buried/microvia structures, drill classes, and fabrication constraints.
- **DC-516 P1 — Board origin and coordinate systems.** Define design/fabrication/assembly origins and transformations; exports state coordinate convention and units.
- **DC-517 P1 — Board constraints profiles.** Create reusable constraints by manufacturer/process/technology with revision and source.
- **DC-518 P1 — Board variants and regions.** Support product variants and region-specific population/stackup/geometry constraints with explicit compatibility.
- **DC-519 P2 — Flex and rigid-flex stackup.** Model bend regions, bend radius, layers, stiffeners, and 3D folded representation with limitations explicit.

## Footprint placement and physical editing
- **DC-520 P0 — Import schematic components to PCB.** Create PCB component instances from canonical netlist and exact footprint variant; report missing footprints/mappings.
- **DC-521 P0 — Place footprint.** Place with preview, snap/grid, valid board-region feedback, reference/value visibility, and undo.
- **DC-522 P0 — Move/rotate footprint.** Preserve pad/net identities and update ratsnest; support exact angle/coordinate entry and constrained placement.
- **DC-523 P1 — Flip footprint to opposite side.** Apply defined side transformation, text policy, layer mapping, and via/pad implications.
- **DC-524 P1 — Align/distribute footprints.** Align centers/edges/pad rows and distribute by exact spacing with preview and undo.
- **DC-525 P1 — Component groups and placement rooms.** Group related components, constrain regions, and preserve grouping through moves/revisions.
- **DC-526 P1 — Placement constraints.** Enforce height, edge clearance, orientation, keep-in/out, thermal, RF, connector, and mechanical constraints.
- **DC-527 P1 — Courtyard and assembly visualization.** Show overlap/clearance and assembly access; distinguish warnings from hard violations.
- **DC-528 P1 — 3D board preview.** Render board, footprints, models, holes, stackup, and enclosure context with model alignment diagnostics.
- **DC-529 P1 — Placement compare and review.** Compare revisions for component movement, rotation, side, footprint, and placement constraint changes.

## Pads, tracks, vias, and routing
- **DC-530 P0 — Interactive track routing.** Route net connections with layer-aware snapping, angle modes, width rules, live clearance feedback, and undo.
- **DC-531 P0 — Route endpoint and pad attachment.** Attach to pads/vias/tracks with explicit connectivity and copper geometry validation.
- **DC-532 P1 — Route corner styles.** Support 45-degree, 90-degree, rounded, and supported free-angle corners with configurable transitions.
- **DC-533 P1 — Track width and impedance rules.** Apply net/class/layer width and impedance constraints; show effective rule and source.
- **DC-534 P1 — Via placement and transitions.** Place allowed through/blind/buried/microvias; validate drill, annular ring, layer pair, and process.
- **DC-535 P1 — Push-and-shove routing.** Move existing tracks/vias to create legal paths while preserving constraints; preview all displaced geometry and undo atomically.
- **DC-536 P1 — Walk-around routing.** Route around obstacles with deterministic clearance and corner behavior; expose failure reason.
- **DC-537 P1 — Differential pair routing.** Maintain pair gap, width, skew, layer transitions, polarity, and coupled routing constraints.
- **DC-538 P1 — Length matching and tuning.** Tune single nets/pairs to target length/skew with defined tolerances and report achieved values.
- **DC-539 P1 — Interactive route editing.** Insert/delete vertices, change layers/widths, drag segments, and preserve connectivity/clearance.
- **DC-540 P1 — Ratsnest and airwire calculation.** Show unrouted connections, optimize display order, and update deterministically after edits.
- **DC-541 P1 — Route completion and connectivity status.** Distinguish connected, incomplete, intentionally unconnected, and unresolved nets; never imply completion from visual overlap.
- **DC-542 P2 — Autorouter constraints and jobs.** Configure routing passes, allowed layers/vias, priorities, rip-up, time limits, cancellation, and reproducible job settings.
- **DC-543 P2 — Autorouter results review.** Compare before/after completion, vias, length, violations, and changes; accept/reject whole or selected routes.
- **DC-544 P2 — High-speed topology assistance.** Support topology rules for length, delay, skew, differential pairs, and controlled impedance with solver assumptions disclosed.

## Copper zones, planes, and thermal behavior
- **DC-545 P0 — Copper zone definition.** Draw polygon/keepout boundaries with net, layer, priority, clearance, and fill policy.
- **DC-546 P0 — Copper pour fill/rebuild.** Recalculate fill deterministically after relevant edits; show stale/fill-in-progress state and cancellation behavior.
- **DC-547 P1 — Zone priority and island removal.** Define priority and isolated island policies; report removed islands and connectivity consequences.
- **DC-548 P1 — Thermal relief configuration.** Configure spoke count/width/gap and solid connections by pad/net/zone rules; show effective rule.
- **DC-549 P1 — Plane and split-plane management.** Define plane layers and split regions with explicit net assignments and short-circuit checks.
- **DC-550 P1 — Copper stitching and via arrays.** Add ground stitching/via arrays by rules; preview counts, spacing, keepouts, and DRC impact.
- **DC-551 P1 — Copper balance and manufacturability checks.** Report copper distribution, slivers, acid traps, islands, and fabrication-specific limitations.

## Constraints, keepouts, and physical design rules
- **DC-552 P0 — Clearance rules.** Configure object-pair clearances with class/net/layer/region precedence and explain effective rule.
- **DC-553 P0 — Width, drill, annular ring, and mask rules.** Configure manufacturing limits and validate pads/tracks/vias against profile.
- **DC-554 P1 — Keepout zones.** Define copper, track, via, component, text, and placement keepouts with scope and precedence.
- **DC-555 P1 — Differential/high-speed constraint profiles.** Configure impedance, pair gap, skew, length, delay, topology, and via transition rules.
- **DC-556 P1 — Length and delay constraints.** Define target/min/max by net/class and report calculation method and propagation assumptions.
- **DC-557 P1 — Board edge and mechanical clearance.** Validate copper/components/holes against board edges, cutouts, mounting features, and enclosure geometry.
- **DC-558 P1 — Thermal and current capacity checks.** Estimate trace/via current and temperature rise with explicit model, copper, ambient, and confidence assumptions.
- **DC-559 P1 — Constraint exceptions and waivers.** Record exact object/rule/reason/approver/revision; waivers expire or invalidate when affected geometry changes.
- **DC-560 P1 — Constraint visualization.** Overlay effective constraints, clearances, keepouts, impedance zones, and violations with decluttering controls.

## 3D, panelization, and board review
- **DC-561 P1 — 3D model alignment.** Edit package model origin/rotation/offset and compare body dimensions against footprint/courtyard.
- **DC-562 P1 — Enclosure interference review.** Check board, components, connectors, mounting, and enclosure clearances against mechanical model.
- **DC-563 P1 — Board panelization.** Arrange multiple boards with rails, tabs, mouse bites, fiducials, tooling holes, and panel constraints.
- **DC-564 P2 — Multi-board assembly.** Represent board-to-board connectors, harnesses, alignment, and system-level mechanical constraints.
- **DC-565 P1 — PCB design review mode.** Capture comments/annotations anchored to stable objects and revisions; track resolution.
- **DC-566 P1 — PCB compare view.** Compare placements, geometry, tracks, vias, zones, stackup, constraints, and rules across revisions.
- **DC-567 P1 — PCB cleanup and optimization suggestions.** Detect avoidable vias, acute angles, neckdowns, congestion, poor return paths, and manufacturability risks; preview-only proposals.
- **DC-568 P1 — PCB-to-schematic cross-probe.** Navigate selected footprint/pad/track/net to schematic component/pin/net and show consistency.
- **DC-569 P1 — Board completeness dashboard.** Summarize unplaced components, unrouted nets, stale zones, DRC, unverified models, and release blockers.
- **DC-570 P2 — Multi-board and rigid-flex 3D assembly.** Visualize connected boards and flex transitions in folded product context.

## Import, export, and interoperability
- **DC-571 P1 — EAGLE board migration validation.** Compare board outline, layers, footprints, pads, tracks, vias, zones, rules, and connectivity against source.
- **DC-572 P1 — PCB interchange adapters.** Import/export supported documented formats with mapping report, units, layers, unsupported feature diagnostics, and fixtures.
- **DC-573 P1 — Board fabrication preflight.** Validate stackup, drill tables, minimum features, edge clearances, output layers, and manufacturer profile.
- **DC-574 P1 — Board manufacturing outputs.** Generate Gerber/Excellon and supported IPC outputs with deterministic naming, units, origins, and revision manifest.
- **DC-575 P1 — Assembly outputs.** Generate pick/place, centroid, assembly drawings, paste layers, panel outputs, and variant-specific placements.
- **DC-576 P1 — Output viewer and verification.** Reopen generated outputs in an independent viewer/validator and compare layer extents, drill counts, and board revision.
- **DC-577 P1 — PCB release package.** Bundle native revision, stackup, fabrication/assembly outputs, BOM, DRC, waiver records, and provenance manifest.
- **DC-578 P2 — Fabricator-specific output profiles.** Version manufacturer-specific layer, drill, naming, panel, and process settings with source and validation date.
- **DC-579 P2 — PCB release baseline.** Freeze board revision, constraints, validation evidence, output hashes, approvals, and linked product revision.

## Cross-cutting acceptance

All geometry is stored in documented physical units and coordinate systems with deterministic precision. Connectivity is derived from the electrical graph, not rendered overlap. Every placement/routing/copper operation uses DC-31 interaction contracts, stable identities, atomic undo, cancellation, and validation. DRC and manufacturing checks identify exact rule, objects, severity, evidence, and actionable location. Generated manufacturing outputs are tied to exact source revision and profile.

## Exit criteria

A user can create a constrained multilayer board from schematic connectivity, place all required footprints, route nets manually, use copper zones and vias, validate constraints/DRC, inspect 3D/mechanical fit, compare revisions, and generate reproducible fabrication and assembly outputs with a traceable release baseline.
