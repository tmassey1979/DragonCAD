# Application Workspaces

DragonCAD should feel like one integrated desktop application with workspaces tailored to different stages of product development. These are views over shared project data, not isolated applications with duplicated records.

## 1. Command Center

The starting point for a product or portfolio.

Show:
- Active projects, revisions, and recent activity.
- Engineering health and unresolved checks.
- BOM cost and sourcing risks.
- Prototype/production status.
- Inventory shortages and upcoming work.
- AI recommendations and review requests.

The Command Center should prioritize actionable information over decorative metrics.

## 2. Electronics CAD

The primary schematic and PCB design environment.

Schematic:
- Multi-sheet editing, symbols, nets, labels, buses, and properties.
- Component placement and connectivity inspection.
- Library search and part selection.
- ERC results and navigation to affected objects.

PCB:
- Board outline, layers, stackup, footprints, pads, vias, routing, copper areas, keepouts, and dimensions.
- Airwires and connectivity status.
- Net highlighting and constraint-aware editing.
- DRC results and manufacturing checks.

Schematic and PCB are synchronized views of a shared logical design, not one canvas pretending to be both.

## 3. Product Studio

The system-level product workspace.

Include:
- Product brief and requirements.
- System architecture and subsystem breakdown.
- Mechanical/enclosure context.
- Interfaces and connector definitions.
- Thermal and environmental constraints.
- Engineering decisions and change requests.
- Revision comparisons and release readiness.

## 4. IDE and Firmware

A focused embedded development environment connected to the selected hardware revision.

Include:
- Code editor, navigation, and project tree.
- Toolchain and build profiles.
- Terminal and serial monitor.
- Debugger and flashing integrations.
- Hardware test scripts and logs.
- Firmware-to-board compatibility information.

The IDE should integrate with external compilers and debugging tools through adapters.

## 5. Production

The planning and execution environment.

Planning:
- Work orders and production runs.
- Routings, operations, stations, and capacity.
- Material requirements and availability.
- Scheduling and dependencies.
- Estimated labor, material, and overhead.

Execution:
- Assembly instructions and work steps.
- Operator progress and exceptions.
- Inspection and test results.
- Rework, scrap, and yield.
- Lot/serial traceability when enabled.

A work order must reference the exact released product revision it is intended to build.

## 6. Inventory and Sourcing

The material and supplier workspace.

Include:
- Manufacturer parts and internal part numbers.
- Supplier offers, SKUs, prices, MOQ, and lead times.
- Lifecycle and approved alternate status.
- Stock by location, reserved stock, and available stock.
- Purchase orders and receiving.
- Reorder points, shortage alerts, and replenishment.
- Historical price and availability observations.

Keep manufacturer component identity separate from supplier offer identity.

## 7. Business Studio

The commercial planning workspace.

Include:
- Cost models and landed cost.
- Price and margin scenarios.
- Channel economics.
- Production-run quantity comparisons.
- Cash requirements and inventory exposure.
- Sales and operational actuals.
- Forecasts and assumptions.
- Demand validation and launch planning.

Clearly label estimates, assumptions, forecasts, and actual results.

## 8. Mentors

Context-aware specialist guidance, not disconnected chatbots.

Potential mentor perspectives:
- Electronics engineering.
- PCB layout and signal integrity.
- Embedded firmware.
- Product and mechanical design.
- Manufacturing and quality.
- Sourcing and supply chain.
- Business and product strategy.

Mentors should inspect the same project context, explain recommendations, and identify cross-disciplinary consequences. Their advice should reference evidence and uncertainty.

## 9. Shared interaction patterns

All workspaces should share:
- Project and revision selector.
- Consistent command palette and shortcuts.
- Search across project objects.
- Contextual properties and details.
- Notifications and review queue.
- Undo/redo where applicable.
- AI assistant with selected-object context.
- Clear data provenance and validation status.

## 10. Workspace composition

The desktop shell should support configurable panels and layouts without making the application feel like a collection of unrelated tools. Preserve user layouts, but keep essential workflows discoverable and usable at common window sizes.