# DragonCAD Product Vision

## 1. The problem

Developing a physical electronics product is fragmented across tools and disciplines. Engineers may design a schematic in one application, lay out a PCB in another workspace, write firmware in an IDE, maintain a BOM in a spreadsheet, check stock on supplier websites, and plan production somewhere else.

The result is duplicated information, stale data, manual handoffs, and decisions made without the full product context.

DragonCAD aims to connect these activities around one product definition and its revision history.

## 2. The vision

DragonCAD is a cross-platform, AI-native engineering and product realization environment. It combines:

- The precision, direct manipulation, and mature workflow expectations of traditional EDA/CAD.
- The conversational design assistance and AI hardware-engineering direction demonstrated by Flux.
- The practical planning and execution systems needed to source, manufacture, test, cost, and ship real products.
- An integrated IDE for firmware and hardware/software development.

It is not intended to be a chat interface wrapped around a CAD application. AI is a participant in the engineering workflow, working against the same structured model as the engineer.

## 3. Product pillars

### 3.1 Electronics design

Provide professional schematic and PCB workflows:

- Multi-sheet schematic capture and editing.
- Logical components, symbols, devices, pins, gates, nets, and net classes.
- Reusable libraries and project-specific component revisions.
- PCB footprints, placement, routing, vias, copper areas, layers, stackups, and constraints.
- Electrical Rule Checks (ERC) and Design Rule Checks (DRC).
- Design variants and controlled engineering changes.
- Manufacturing outputs such as Gerber, Excellon, BOM, and assembly documentation.

Traditional tools must remain available. Engineers must be able to work precisely without AI and inspect every AI-generated modification.

### 3.2 AI-native engineering

An engineering agent should understand project intent, constraints, components, schematic connectivity, PCB geometry, firmware, and manufacturing implications.

Example requests:

- "Create a power input stage for this product using these voltage and current requirements."
- "Find a lower-cost regulator, but preserve thermal margin and use an approved footprint."
- "Route these nets while keeping the switching node away from the analog input."
- "Explain why this ERC warning matters."
- "Prepare a production BOM and identify parts with lifecycle or lead-time risk."

The agent must explain its reasoning, cite relevant project facts or external evidence, identify uncertainty, and present changes for review.

### 3.3 Product engineering

Connect requirements to implementation:

- Product brief, use cases, constraints, and acceptance criteria.
- System architecture and subsystem allocation.
- Mechanical enclosure and mounting considerations.
- Thermal, power, signal-integrity, and environmental constraints.
- Revision history, decisions, and engineering change records.
- Product documentation and release packages.

### 3.4 Integrated firmware IDE

Provide a focused embedded development environment:

- Code editing and navigation.
- Toolchain and build configuration.
- Serial monitor and terminal.
- Debugging and flashing integrations.
- Hardware test scripts and automated validation.
- Linkage between firmware revisions and hardware revisions.

The IDE should integrate with established toolchains rather than attempting to replace every general-purpose development environment.

### 3.5 Production planning and execution

Carry an engineering definition into a repeatable build:

- BOM normalization and approved alternates.
- Work orders, operations, routings, and assembly instructions.
- Capacity planning and scheduling.
- Material requirements, stock reservations, and shortages.
- Quality gates, inspection, test results, rework, and yield.
- Lot and serial traceability where appropriate.
- Actual production costs compared with estimates.

### 3.6 Sourcing and inventory

Treat component identity and purchasing offers as separate concepts.

Track manufacturer part number, electrical specifications, package, footprint, lifecycle, approved alternatives, supplier SKU, price, currency, MOQ, stock, lead time, and retrieval timestamp.

Supplier information must be presented with provenance. An estimated price must never be presented as a live quote.

### 3.7 Business and product operations

Connect technical decisions to commercial consequences:

- Unit cost, landed cost, gross margin, contribution margin, and channel economics.
- Production-run comparisons across quantities.
- Cash tied up in inventory and expected replenishment.
- Pricing scenarios and sensitivity analysis.
- Demand validation, launch planning, and operational metrics.
- Investor or business-plan materials based only on supported facts.

Forecasts must remain distinct from actuals.

## 4. A coherent product lifecycle

The central workflow is:

1. Define the product and its requirements.
2. Architect the system and allocate requirements.
3. Design electronics and mechanics.
4. Develop and validate firmware.
5. Check electrical, mechanical, thermal, and manufacturing constraints.
6. Create a revision-controlled BOM and sourcing plan.
7. Plan a prototype or production run.
8. Execute work orders, assembly, and quality checks.
9. Record actual costs, yield, defects, and test results.
10. Feed production learning into the next engineering revision.

All stages should reference the same product identity and explicit revisions.

## 5. Prototype mode and production mode

The product should support two distinct planning contexts.

**Prototype mode** emphasizes quick iteration, small quantities, readily available parts, hand assembly, and fast feedback.

**Production mode** emphasizes lifecycle status, approved alternates, supplier qualification, MOQ, packaging, lead time, assembly process, quality controls, and traceability.

The same design may move between these modes, but the assumptions and constraints must be explicit.

## 6. Target users

- Electronics hobbyists and independent hardware developers.
- Professional electrical and embedded engineers.
- Small hardware startups.
- Product development teams.
- Contract manufacturers and small production operations.
- Founders who need to connect engineering choices to cost and business viability.

The interface should scale from a single engineer's project to a coordinated team without forcing enterprise complexity on an individual.

## 7. What success looks like

A user can move from a product idea to a manufacturable, costed, revision-controlled product with fewer disconnected tools and less duplicated data.

An engineer can still perform every important design operation manually. AI can accelerate work, but cannot silently compromise correctness, traceability, or user control.

## 8. Non-goals and boundaries

- Do not claim full EAGLE compatibility or feature parity until verified by a documented test matrix.
- Do not treat AI-generated designs as electrically or mechanically validated by default.
- Do not fabricate supplier prices, inventory, certifications, or manufacturing quotes.
- Do not silently substitute components or alter released production definitions.
- Do not build every business feature before the CAD and product data foundations are sound.