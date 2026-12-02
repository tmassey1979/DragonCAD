# DC-30 — Component Library, EAGLE Migration, and Lifecycle Intelligence

- **Status:** Proposed; foundational P0/P1 scope
- **Date:** 2026-12-02
- **Story range:** DC-300–DC-379
- **Dependencies:** project lifecycle, shared product model, electronics CAD, sourcing
- **Principle:** Components are a first-class product domain and foundational to schematic capture, PCB design, simulation, BOM, sourcing, inventory, production, firmware integration, and AI engineering.

## Outcome

DragonCAD provides a trustworthy, extensible component ecosystem that ingests legacy EAGLE libraries and other supported formats, preserves engineering meaning, and connects logical components to symbols, pins, gates, packages, footprints, pads, electrical/timing characteristics, simulation models, manufacturer identities, purchasable orderables, supplier offers, and lifecycle data.

## Core domain model — distinctions that must never be collapsed

- **Manufacturer:** organization that makes a part.
- **MPN:** manufacturer part number; preserve original spelling while supporting normalized search.
- **Logical component:** engineering concept used in a design.
- **Device/variant:** specific electrical configuration and mapping between logical pins/gates and physical package pins/pads.
- **Symbol:** schematic representation; one logical component may use multiple symbols or units.
- **Pin:** logical electrical terminal with stable identity, name/number, electrical type, direction, swap group, visibility, and connection semantics.
- **Gate/unit:** separately placeable schematic portion; multi-gate devices and power units must be representable.
- **Package:** physical package definition and dimensions.
- **Footprint:** PCB land pattern, pads, courtyard, fabrication/silkscreen layers, assembly geometry, and metadata.
- **Pad:** physical copper connection point with stable identity, number, shape, layers, drill, mask/paste, and thermal/electrical properties.
- **Pin-to-pad mapping:** explicit mapping from logical pins to physical pads, including intentional NC and package variants.
- **Electrical characteristics:** ratings and operating characteristics with units, dimensions, min/typ/max, conditions, temperature, frequency, tolerance, and source.
- **Timing characteristics:** propagation delay, setup/hold, rise/fall, pulse width, clock/data limits, switching data, timing diagrams, and test conditions.
- **Simulation model:** SPICE, IBIS, Verilog-A, VHDL-AMS, or another explicitly supported model; model format and license tracked independently.
- **Mechanical model:** 3D package/body model with coordinate/orientation conventions.
- **Purchasable orderable:** actual orderable MPN/SKU and packaging variant (reel, tray, tube, cut tape, bulk); not a generic logical component.
- **Supplier offer:** supplier-specific SKU, price breaks, currency, stock, MOQ, lead time, region, quote validity, retrieval time, and provenance.
- **Lifecycle record:** active, NRND, obsolete, discontinued, last-time-buy, or source-defined status with date/evidence.
- **Library item/revision:** versioned content with origin, author, license/redistribution terms, validation state, and history.

One logical component may map to many MPNs; one MPN may have multiple package variants or orderable packaging SKUs. Never silently equate symbol identity, MPN, supplier SKU, and purchasable orderable.

## Stories

### Library foundation and governance
- **DC-300 P0 — Unified component identity.** Stable IDs for components, symbols, pins, gates, packages, footprints, pads, models, and mappings. IDs survive rename/reorder/import; references validate; duplicate IDs are detected.
- **DC-301 P0 — Separate logical and commercial identities.** Model logical components, MPNs, orderable SKUs, and supplier offers separately. Relationships are explicit; no implicit substitution.
- **DC-302 P0 — Versioned library schema.** Deterministic schema migrations preserve unknown extension data where feasible.
- **DC-303 P0 — Library repositories and scopes.** Support project, user, organization, vendor, and built-in libraries with visible precedence, ownership, trust, read-only state, and sync behavior.
- **DC-304 P0 — Immutable used-component snapshots.** A design retains exact component revisions; library updates never silently mutate existing designs.
- **DC-305 P1 — Library revision history.** Compare/restore/review changes to pins, geometry, ratings, models, mappings, metadata, and provenance.
- **DC-306 P1 — Library validation states.** Draft, validated, approved, deprecated, and quarantined states retain evidence, reviewer, policy, and date.
- **DC-307 P1 — Library permissions.** Read/write/approve/publish permissions enforced in domain services and audited.
- **DC-308 P1 — Library package import/export.** Portable packages include dependency closure, manifest, checksums, licenses, and compatibility.
- **DC-309 P1 — Dependency graph.** Find designs, variants, BOMs, and production baselines using a library item; show impact before updates.
- **DC-310 P1 — Duplicate detection and merge.** Cluster exact/near duplicates; reviewable reversible merge preserves aliases and references.
- **DC-311 P1 — Library quality dashboard.** Report missing/invalid fields, unverified footprints, stale datasheets, and licensing issues with object links.
- **DC-312 P2 — Organization library releases.** Signed/versioned releases, pinned dependencies, release notes, and rollback.
- **DC-313 P2 — Contribution workflow.** Submit/review/approve/publish with provenance, validation, comments, and attribution.

### Symbols, pins, gates, and schematic semantics
- **DC-314 P0 — Symbol editor.** Create/edit geometry, text, pins, visibility, units, grid, selection, undo/redo, and validation.
- **DC-315 P0 — Pin identity and properties.** Stable IDs, names/numbers, electrical types, directions, swap groups, visibility, and semantics independent of graphics.
- **DC-316 P0 — Multi-gate devices.** Model separately placeable gates/units, shared package identity, power gates, and unit numbering.
- **DC-317 P1 — Pin/gate swapping.** Enforce explicit swap groups/equivalence and update annotations/connectivity atomically.
- **DC-318 P1 — Alternate symbol representations.** Multiple graphics preserve the same logical pin identity and electrical behavior.
- **DC-319 P1 — Hidden and supply pins.** Hidden/implicit connections remain inspectable and ERC-visible.
- **DC-320 P1 — Pin electrical compatibility.** Typed pin semantics drive configurable ERC rules.
- **DC-321 P1 — Symbol graphics and text.** Lines, arcs, rectangles, polygons, circles, text, attributes, layers, and deterministic rendering.
- **DC-322 P1 — Component attributes.** Typed standard/custom fields, requiredness, units, inheritance, and validation.
- **DC-323 P1 — Cross-reference navigation.** Navigate from placed symbol/pin to library definition, gate, and physical mapping across hierarchy and variants.

### Packages, footprints, pads, and 3D
- **DC-324 P0 — Package editor.** Physical package outlines/dimensions with explicit units, origin, tolerance, courtyard, body, and orientation.
- **DC-325 P0 — Footprint editor.** Pads, silkscreen, assembly, fabrication, courtyard, mask/paste, text, and keepout primitives.
- **DC-326 P0 — Pad model.** Through-hole, SMD, thermal, NPTH, and supported custom pad shapes with drill, dimensions, layers, mask/paste, rotation, and rules.
- **DC-327 P0 — Stable pad numbering.** Number/identity independent of visual order; detect duplicates and missing assignments.
- **DC-328 P0 — Pin-to-pad mapping editor.** Explicit mappings; every required pin mapped or intentionally NC; validate per package variant.
- **DC-329 P1 — Footprint rule checks.** Spacing, annular ring, solder mask, paste, courtyard, pin-one marking, and manufacturability by fabrication profile.
- **DC-330 P1 — Footprint/package variants.** Multiple approved packages with independent mappings and compatibility evidence.
- **DC-331 P1 — 3D package models.** STEP/3D alignment, origin, rotation, units, height, source, license, and preview.
- **DC-332 P1 — Footprint comparison.** Highlight changed pads, dimensions, layers, and mappings between revisions.
- **DC-333 P2 — Parametric footprint generation.** Generate from package dimensions and record standard, assumptions, tolerances, and revision.

### Electrical, timing, thermal, and simulation intelligence
- **DC-334 P0 — Typed engineering parameters.** Units/dimensions, min/typ/max, conditions, source; dimensional analysis; unknown is not zero.
- **DC-335 P0 — Absolute maximum ratings.** Keep stress limits distinct from recommended operating conditions; preserve conditions, temperature, duration, and evidence.
- **DC-336 P0 — Recommended operating conditions.** Structured ranges and dependencies drive validation.
- **DC-337 P1 — Electrical characteristic tables.** Voltage/current/power/resistance/capacitance/tolerance/impedance/gain/noise/accuracy/leakage with units and test conditions.
- **DC-338 P1 — Timing characteristic model.** Setup/hold, propagation, rise/fall, pulse width, recovery/removal, clock frequency, skew, and switching data with min/typ/max, load, voltage, temperature, and edge conditions.
- **DC-339 P1 — Timing diagrams and tables.** Link named parameters to datasheet figures/tables/pages; retain extraction confidence and reviewer verification.
- **DC-340 P1 — Thermal characteristics.** Junction limits, thermal resistance, derating curves, power dissipation, and explicit board/environment assumptions.
- **DC-341 P1 — Frequency/signal-integrity data.** Bandwidth, impedance, capacitance, rise-time, jitter, and frequency-dependent data with fixture/load conditions.
- **DC-342 P1 — SPICE model attachment.** Model type/version/license, pins, parameters, source, and compatibility validation.
- **DC-343 P2 — IBIS/behavioral models.** Pin mapping, selectors, corners, model compatibility, and limitations.
- **DC-344 P2 — Datasheet evidence mapping.** Critical specs link to source URL/file hash/revision/page/table/figure and extraction/reviewer provenance.
- **DC-345 P2 — AI datasheet extraction review.** Propose symbol, pin table, electrical, timing, and package data with confidence/evidence; require human review before publication.
- **DC-346 P2 — Parametric comparison.** Compare equivalent conditions/units; distinguish missing, stale, conflicting, and incomparable values.

### Manufacturer identity, sourcing, and purchasing
- **DC-347 P0 — Manufacturer catalog identity.** Normalize manufacturer/MPN while retaining source spelling, aliases, and ambiguity.
- **DC-348 P0 — Orderable packaging variants.** Represent cut tape, reel, tray, tube, bulk, quantity per pack, MOQ, and order increment separately.
- **DC-349 P0 — Supplier product identity.** Map supplier SKUs to manufacturer orderables with provenance and match confidence.
- **DC-350 P1 — Supplier offers.** Price breaks, currency, stock, MOQ, lead time, region, retrieval time, source, quote expiry, and estimated/confirmed status.
- **DC-351 P1 — Supplier comparison.** Normalize comparable packaging, quantity, landed-cost assumptions, stock units, shipping, taxes/duties, and lead time.
- **DC-352 P1 — Approved alternates.** Classify electrical, footprint, thermal, timing, regulatory, lifecycle compatibility with evidence; never silently substitute.
- **DC-353 P1 — Parametric sourcing search.** Search electrical, package, timing, lifecycle, availability, and cost; distinguish verified/inferred/missing/stale values.
- **DC-354 P1 — Lifecycle and PCN/EOL.** Track active/NRND/obsolete/EOL/last-time-buy and notices with source/date/region/evidence; identify affected projects.
- **DC-355 P1 — Supply risk.** Highlight single-source, long-lead, low-stock, and EOL risks with freshness and affected quantities.
- **DC-356 P2 — RFQ preparation.** Build supplier requests from BOM/revision; sending requires approval.
- **DC-357 P2 — Purchase readiness.** Validate exact orderable, pack size, MOQ, lifecycle, and source; require explicit authorization and final total confirmation before order.

### EAGLE and third-party library migration
- **DC-358 P0 — EAGLE compatibility research matrix.** Document versions, constructs, semantics, and edge cases from authoritative references and representative licensed libraries.
- **DC-359 P0 — EAGLE .lbr parser.** Deterministic import with enumerated supported constructs and non-destructive diagnostics.
- **DC-360 P0 — EAGLE symbol migration.** Preserve geometry, pin graphics, text, attributes, and layers; compare to source.
- **DC-361 P0 — EAGLE package migration.** Preserve packages, pads, holes, SMDs, shapes, text, layers, dimensions, numbering, and origins.
- **DC-362 P0 — EAGLE device migration.** Preserve devices, gates, technologies, variants, and connect mappings; validate every mapping.
- **DC-363 P1 — EAGLE metadata migration.** Preserve descriptions, attributes, documentation links, and source metadata.
- **DC-364 P1 — Batch library import.** Folder/collection import with dry-run, deduplication, resumability, progress, cancellation, and per-file results.
- **DC-365 P1 — Migration report.** Every source object receives migrated/transformed/skipped/ambiguous/failed disposition and reason.
- **DC-366 P1 — EAGLE regression corpus.** Licensed representative fixtures and golden tests for symbols/packages/devices/technologies/mappings/edge cases.
- **DC-367 P1 — Round-trip diagnostics.** Compare imported content with source and export where feasible; report semantic loss explicitly.
- **DC-368 P1 — Other EDA library adapters.** KiCad and other documented formats each require independent compatibility matrices and fixtures.
- **DC-369 P1 — Legacy source registry.** Track origin, version, author, URL, retrieval date, checksum, and license.
- **DC-370 P1 — Bulk deduplication.** Cluster exact/probable duplicates across large libraries; reviewable reversible merge.
- **DC-371 P1 — Migration sandbox.** Import into staging; original library/project stays untouched until explicit promotion.
- **DC-372 P2 — Community library intake.** License/provenance checks, validation, review, and attribution before publication.

### Search, discovery, and daily library UX
- **DC-373 P0 — Fast component search.** Search name, MPN, manufacturer, value, symbol, footprint, and attributes; responsive indexed search at scale.
- **DC-374 P0 — Parametric filters.** Unit-aware electrical/timing/package/lifecycle/sourcing ranges with condition and min/typ/max selection.
- **DC-375 P1 — Component detail view.** Unified symbol, pins, mappings, footprint, package, datasheet, models, specs, lifecycle, and sourcing with revision/provenance.
- **DC-376 P1 — Preview before placement.** Non-mutating symbol/gate/footprint/3D preview, variant selection, and warnings.
- **DC-377 P1 — Drag/drop placement from library.** Preview, valid-target feedback, snapping, rotation, cancellation, multi-unit behavior, and undo; PCB placement requires valid footprint.
- **DC-378 P1 — Favorites and collections.** Favorites, recents, project and organization collections with clear ownership/version behavior.
- **DC-379 P1 — Component update impact review.** Summarize pin/mapping/footprint/parameter/lifecycle/model/sourcing impacts; require approval.

## Cross-cutting acceptance requirements

Every library story addresses stable identity, deterministic serialization, schema migration, Git diff/merge policy, revision pinning, provenance, license rights, explicit units and conditions, validation state, security, keyboard/pointer/accessibility behavior, cancellation, recovery, and automated tests.

Data quality labels distinguish manufacturer-published, supplier-reported, community-contributed, AI-extracted, inferred, stale, unknown, conflicting, and independently verified values. AI/community data must never be represented as manufacturer-verified without confirmation.

## Research gates

1. Build EAGLE version/construct compatibility matrix from authoritative references and real licensed fixtures.
2. Distinguish user-local import rights from redistribution/bundling rights; do not redistribute libraries without permission.
3. Prototype parser coverage for symbols, packages, devices, gates, technologies, pin/pad connects, attributes, descriptions, and geometry.
4. Define pin electrical types, swap levels, package variants, hidden/supply pins.
5. Define canonical component schema and unit/condition model before bulk migration.
6. Test scale, deduplication, deterministic conversion, and reproducible Git diffs.
7. Verify manufacturer/supplier provider APIs and terms before promising live catalog/stock/price.
8. Maintain explicit unsupported-feature reports; never silently discard data.

## Exit criteria

A user can stage-import an EAGLE collection, inspect every conversion, and promote validated items without altering source files; supported semantics survive automated regression tests; designs pin exact component revisions; electrical/timing/mechanical/simulation values retain units, conditions, provenance, and confidence; commercial identities remain distinct; large-library search is usable; and license checks prevent unauthorized redistribution.
