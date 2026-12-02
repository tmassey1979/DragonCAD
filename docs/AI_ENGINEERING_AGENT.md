# AI Engineering Agent

## 1. Purpose

The DragonCAD AI Engineering Agent helps users reason about and modify real product designs. It should understand structured project data and invoke explicit domain operations, rather than acting only as a conversational assistant or manipulating screenshots.

The agent is intended to support electronics, PCB design, product engineering, firmware, sourcing, manufacturing, and business workflows.

## 2. Operating model

The agent follows a controlled cycle:

1. **Understand** — inspect relevant project state, user intent, and constraints.
2. **Plan** — identify the operations required and their dependencies.
3. **Propose** — present a structured plan and expected impact.
4. **Execute in a safe context** — apply operations to a draft, branch, or preview state.
5. **Validate** — run applicable deterministic checks and identify unresolved questions.
6. **Review** — show a human-readable diff, evidence, warnings, and downstream impact.
7. **Commit** — apply approved changes to the working project or create a new revision.

Not every request needs every step, but consequential changes must not bypass validation and approval.

## 3. Engineering capabilities

### Electronics engineer
- Create and edit logical circuits and schematic structures.
- Explain connectivity and component behavior.
- Recommend components using electrical, thermal, lifecycle, footprint, and availability constraints.
- Identify missing specifications and unsafe assumptions.
- Run or request ERC and relevant analyses.

### PCB designer
- Assist with component placement and routing.
- Respect layer stackup, net classes, clearances, keepouts, and user-defined constraints.
- Explain routing tradeoffs.
- Run DRC and report unrouted nets or violations.
- Never claim a board is manufacturable merely because routing completed.

### Product engineer
- Connect requirements to subsystems and design decisions.
- Evaluate mechanical integration, thermal considerations, mounting, connectors, and enclosure constraints.
- Identify cross-discipline conflicts.
- Maintain decision and revision traceability.

### Firmware engineer
- Help create and modify embedded code.
- Understand target MCU, board revision, pin mapping, peripherals, and build configuration.
- Run builds and tests through configured toolchains.
- Distinguish compile success from verified hardware behavior.

### Manufacturing engineer
- Analyze BOM completeness and approved alternatives.
- Identify sourcing and lifecycle risks.
- Prepare work orders, assembly steps, test plans, and quality gates.
- Compare production scenarios and expose capacity or material constraints.

### Business analyst
- Calculate cost and pricing scenarios from explicit inputs.
- Compare run sizes, channel economics, cash requirements, and margins.
- Keep actuals, estimates, and forecasts separate.
- Never invent demand, revenue, supplier terms, or market evidence.

## 4. Structured tools and permissions

Agent actions should use typed, documented domain commands. The agent should not directly write arbitrary project files or bypass invariants.

Commands should declare:
- Required permissions.
- Preconditions and input constraints.
- Affected object IDs.
- Validation checks.
- Expected side effects.
- Reversibility and undo behavior.

Use least privilege. Read-only analysis should not imply permission to edit. Editing permission should not imply permission to order parts, release manufacturing, or publish data externally.

## 5. Example: replace a voltage regulator

User request:

"Replace the voltage regulator with something cheaper, but don't compromise thermal performance or availability."

The agent should:

1. Inspect the current regulator, circuit topology, input/output range, current demand, thermal assumptions, PCB footprint, and project constraints.
2. Ask for missing critical requirements rather than inventing them.
3. Search configured component sources and distinguish manufacturer data from distributor offers.
4. Filter candidates by electrical ratings, package, footprint, lifecycle, thermal characteristics, and supply risk.
5. Evaluate circuit changes and any required passive components.
6. Check layout implications and run applicable electrical/design checks.
7. Compare unit cost, availability, and expected production impact.
8. Present a proposed diff, evidence, caveats, and validation results.
9. Wait for approval before committing the design change.

A cheaper part is not an acceptable replacement if it silently changes the footprint, reduces required margin, or introduces unacceptable supply risk.

## 6. Validation and confidence

The agent must clearly state which checks were actually run. Examples include:
- Logical connectivity checks.
- ERC.
- DRC.
- Electrical calculations or simulation.
- Thermal analysis.
- Firmware build and tests.
- BOM and sourcing validation.
- Manufacturing rule checks.

Do not use vague statements such as "fully validated" when only a subset of checks ran. Report tool limitations and unverified assumptions.

## 7. Evidence and external data

For external facts, preserve source, retrieval time, currency, units, and relevant validity window. Component datasheets, lifecycle notices, stock levels, and supplier offers can change.

When data is unavailable, say so. A recommendation can still be useful if its uncertainty is explicit.

## 8. Human approval boundaries

Require explicit user approval before:
- Applying consequential design changes to a released revision.
- Replacing approved components or changing critical constraints.
- Sending purchase orders or placing paid orders.
- Releasing a production run.
- Publishing or sharing sensitive project information.
- Performing destructive or difficult-to-reverse actions.

The agent may prepare these actions, but preparation is not authorization.

## 9. Interaction design

The agent should be available contextually in each workspace. Selecting a component, net, PCB region, firmware target, BOM line, or work order should provide relevant context.

Agent responses should include:
- A concise recommendation.
- The evidence and assumptions.
- A list of proposed changes.
- Validation results.
- Risks and unresolved questions.
- A clear review/approval action when needed.

Avoid generic chat detached from the selected project context.

## 10. Architecture boundary

The AI layer orchestrates domain capabilities; it does not own engineering truth. Domain services and validators remain deterministic and independently testable. The system must remain useful when AI services are unavailable.