# ADR-0004: Component identity, library architecture, and legacy migration

- **Status:** Proposed
- **Date:** 2026-12-02
- **Related epic:** DC-30 (DC-300 through DC-379)
- **Related domains:** schematic, PCB, simulation, sourcing, inventory, production, AI

## Context

Components are reused across nearly every DragonCAD workflow. The same part participates in schematic symbols and logical pins, device/gate variants, physical packages and footprints, pin-to-pad mappings, electrical/timing/thermal characteristics, simulation and mechanical models, manufacturer identity, purchasable packaging variants, supplier offers, lifecycle records, BOMs, inventory, and manufacturing.

Legacy EAGLE libraries contain meaningful relationships between symbols, packages, devices, technologies, gates, and connect mappings. A migration that imports only graphical symbols or footprints is not a meaningful library migration.

Commercial catalogs add further identity complexity: a logical component is not necessarily one MPN; one MPN may have several orderable packaging variants; distributors assign their own SKUs and publish offers that change over time. These records must not be collapsed into one flat part-number table.

## Decision

Adopt a normalized, linked, versioned component domain model with explicit provenance and stable identities.

### Domain identity
1. Logical component identity is separate from manufacturer identity and orderable commercial identity.
2. Symbols, pins, gates, packages, footprints, pads, and pin-to-pad mappings are individually identifiable entities.
3. A device/technology/package variant explicitly relates logical pins and gates to a physical package and its pads.
4. Manufacturer MPNs, packaging/orderable variants, supplier SKUs, and supplier offers are distinct linked records.
5. Approved alternate relationships are explicit and dimension-specific; DragonCAD never silently substitutes a component.

### Engineering data
1. Electrical, timing, thermal, mechanical, and simulation data are typed and versioned.
2. Measurements use explicit units/dimensions and retain min/typ/max, tolerances, operating conditions, temperature, frequency, load, and test conditions where relevant.
3. Unknown, not applicable, unverified, inferred, stale, and zero are distinct states.
4. Critical specifications link to source evidence such as datasheet revision, page, table, or figure.
5. AI-extracted values remain proposals until reviewed; confidence and provenance are retained.

### Revisions and project usage
1. Library items are immutable revisions once published.
2. Designs pin the exact library revision they use.
3. A library update creates an impact report and requires explicit adoption into a design.
4. Library data uses deterministic serialization and stable IDs for Git diff/review.
5. Each entity defines migration, diff, merge, and deletion/reference semantics.

### Legacy migration
1. Import is staged and non-destructive; source files are never modified.
2. EAGLE migration must preserve symbols, pins, gates, packages, devices, technologies, attributes, and connect mappings to the extent supported by the verified format matrix.
3. Every source object receives an import disposition: migrated, transformed, skipped, ambiguous, or failed.
4. Unsupported constructs and semantic loss are reported; no silent data dropping.
5. Imported libraries retain origin, version, author, retrieval date, checksum, and license/redistribution terms.
6. User-local import rights and rights to redistribute/bundle imported libraries are treated separately.
7. Imported scripts/ULPs/macros are never executed automatically.

### Supplier and lifecycle data
1. Supplier prices, stock, lead time, MOQ, and quotes are timestamped observations with source and validity.
2. Supplier listings are matched to manufacturer orderables with explicit confidence and provenance.
3. Lifecycle and PCN/EOL records retain source, date, region, and affected MPNs.
4. Purchasing workflows verify exact orderable/packaging and require explicit final approval.

## Consequences

### Positive
- One component identity can connect design, verification, procurement, inventory, and production.
- Existing designs remain reproducible when libraries evolve.
- EAGLE migration can be validated semantically rather than judged only by visual similarity.
- AI can reason over real structured engineering data and cite its evidence.
- Supplier and lifecycle information remains auditable and time-aware.

### Costs and risks
- The schema and migration model are substantial foundational work.
- Legacy formats and libraries contain inconsistent conventions and incomplete metadata.
- Datasheet extraction and supplier matching require confidence, evidence, and human review.
- Large catalogs require indexing, caching, deduplication, and update policies.
- Licensing can prevent redistribution even when local user import is permissible.

## Alternatives rejected

- **One flat component record:** rejected because symbol, electrical, physical, commercial, and supplier identities have different cardinality and revision semantics.
- **Symbol/footprint-only library:** rejected because it omits electrical/timing behavior, sourcing, lifecycle, and production relevance.
- **Live supplier data as canonical component data:** rejected because offers are volatile observations, not stable engineering identity.
- **Automatic replacement with a similar part:** rejected because compatibility is multidimensional and requires engineering approval.
- **Unreviewed bulk conversion:** rejected because silent semantic loss and licensing violations are unacceptable.

## Validation before implementation lock

- Define canonical schema and stable-ID policy with real EAGLE fixtures.
- Verify supported EAGLE versions and XML/format semantics against authoritative documentation and representative libraries.
- Prototype deterministic import and semantic comparison for symbols, devices, packages, technologies, and mappings.
- Test library revision pinning and impact analysis in Git.
- Validate unit/condition model with electrical, timing, thermal, and tolerance examples.
- Verify catalog provider terms, rate limits, and permitted storage/use before enabling live sourcing.
- Complete a licensing policy for local import, team sharing, and bundled distribution.
