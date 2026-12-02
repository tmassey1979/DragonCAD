# Design Principles

These principles guide product, architecture, interaction design, and implementation decisions.

## 1. Precision is foundational

DragonCAD is an engineering tool. Geometry, connectivity, units, constraints, and manufacturing data must be represented precisely. CAD interactions should be predictable, measurable, and repeatable.

## 2. AI is a collaborator, not the authority

AI may interpret intent, plan operations, and propose changes. The project model, domain validators, and engineer remain authoritative.

AI must not silently change a design, waive a rule, or label an unverified result as validated.

## 3. One project, connected disciplines

Electronics, firmware, mechanical context, BOM, sourcing, production, and business analysis should share stable product and revision identities. Avoid duplicate sources of truth.

## 4. Manual workflows remain first-class

Every important AI-assisted operation should have a corresponding understandable manual workflow. Power users need direct manipulation, shortcuts, command access, precise properties, and predictable editing.

## 5. Explainability and evidence

Recommendations should identify:
- The facts and constraints used.
- The assumptions made.
- The source and freshness of external data.
- The checks performed and not performed.
- The expected consequences and risks.

## 6. Review before consequential changes

Show a preview or diff for meaningful modifications. Let users inspect affected objects, validation results, cost impact, and downstream consequences before approval.

Purchases, supplier orders, manufacturing releases, destructive operations, and other consequential external actions require explicit authorization.

## 7. Clear status and provenance

Distinguish:
- Verified project data.
- Calculated results.
- Live external data.
- Cached external data.
- Estimates and forecasts.
- User-entered assumptions.
- Unknown or unavailable information.

Never blur a quote estimate into a confirmed quote or a forecast into an actual.

## 8. Cross-platform by design

Windows, Linux, and macOS are core targets. Avoid platform-specific assumptions in domain code. Isolate OS integrations and validate the actual user experience on all supported systems.

## 9. Progressive complexity

The default experience should be approachable, while detailed controls remain discoverable. Use contextual panels and workspaces instead of forcing every capability onto one screen.

## 10. Traceability and reproducibility

A production result should be traceable to its product revision, BOM, firmware, process instructions, and recorded quality results. Users should be able to understand what changed and why.

## 11. Extensibility with boundaries

Provide future extension points for scripts, commands, plugins, libraries, and integrations. Extensions must use documented contracts and respect project validation and permissions.

## 12. Protect engineering history

Do not overwrite released definitions or historical actuals when current design assumptions, supplier data, or forecasts change. Preserve the context in which decisions were made.

## 13. Accessibility and usability

Support keyboard-driven workflows, readable contrast, scalable UI, clear focus states, and consistent interaction patterns. Dense technical interfaces still need excellent usability.

## 14. Measure quality by outcomes

Success is not the number of AI features or screens. Measure whether users can produce correct designs, find errors earlier, reduce handoff friction, make informed sourcing decisions, and execute repeatable builds.