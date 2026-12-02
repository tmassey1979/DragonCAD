# DragonCAD Engineering Standards

- **Status:** Proposed mandatory engineering policy
- **Date:** 2026-12-02
- **Applies to:** Production code, tests, automation, schemas, documentation, and AI-generated contributions.

## 1. Purpose

DragonCAD is a long-lived cross-platform engineering platform. Maintainability, correctness, security, and testability are product requirements, not cleanup deferred until later. These standards apply equally to human-written and AI-generated work.

## 2. Core design principles

### SOLID
- **Single Responsibility:** a type/module has one cohesive reason to change.
- **Open/Closed:** extend behavior through explicit abstractions and composition rather than editing unrelated stable code paths.
- **Liskov Substitution:** implementations honor behavioral contracts.
- **Interface Segregation:** consumers depend on focused contracts, not broad service interfaces.
- **Dependency Inversion:** domain/application policy does not depend on UI, database, filesystem, provider SDK, or framework details.

SOLID is guidance for cohesive design, not a mandate to create an interface for every class.

### Clean Code
- Use intention-revealing names and explicit domain terminology.
- Keep methods focused and control flow understandable.
- Avoid hidden side effects, boolean-parameter traps, magic values, ambiguous nulls, and broad catch-and-ignore handlers.
- Prefer immutable values and explicit state transitions where practical.
- Make invalid states difficult to represent.
- Comments explain why/constraints, not restate obvious code.
- Remove dead code, placeholder implementations, commented-out code, and unexplained TODOs before merging.
- Keep public APIs small, documented, and compatible according to versioning policy.

### Additional principles
- **DRY:** one authoritative implementation for shared rules; do not abstract merely coincidental similarity.
- **KISS:** choose the simplest design meeting real requirements.
- **YAGNI:** avoid speculative frameworks and unused extension points.
- **Composition over inheritance:** use inheritance only where substitutability is real.
- **Explicit over implicit:** units, identity, ownership, lifecycle, errors, and side effects must be clear.
- **Fail safely:** preserve user data and provide actionable diagnostics.

## 3. Architecture boundaries

- Domain projects must not reference Avalonia or other UI frameworks.
- Domain logic must not directly access filesystem, network, process, database, or provider SDK APIs.
- UI binds to application use cases/view models; it does not implement electrical, geometric, costing, or inventory rules.
- Infrastructure implements ports/adapters defined inward toward domain/application policy.
- Cross-domain communication uses explicit contracts, domain events, or application orchestration—not hidden service-locator dependencies.
- Avoid circular project references; enforce dependency direction in automated architecture tests.
- CAD geometry, connectivity, DRC/ERC, unit conversion, sourcing calculations, and production invariants must be testable without launching the UI.
- Keep the UI framework replaceable; do not leak framework types into domain contracts.

## 4. C#/.NET quality baseline

- Enable nullable reference types and treat nullable warnings as errors in production projects.
- Pin and consistently use the repository's supported SDK/runtime/language features.
- Enforce formatting and analyzers in CI; resolve warnings or suppress narrowly with rationale.
- Avoid dynamic dispatch, reflection, unsafe code, and global mutable state unless a documented decision justifies them.
- Use async APIs for I/O; propagate cancellation tokens through meaningful async call chains.
- Avoid async-void except framework-required event handlers that immediately delegate to testable async methods.
- Dispose owned resources deterministically; honor stream, file, transaction, and cancellation lifetimes.
- Use structured logging with correlation/project/operation IDs; never log credentials, tokens, private datasheets, or sensitive project content.
- Use decimal for money; use explicit unit-aware quantities for engineering measurements rather than unlabelled floating-point values.
- Use deterministic serialization and stable ordering for persisted engineering data.
- Validate external input at trust boundaries and domain invariants at domain boundaries.

## 5. Testing policy

- Unit tests cover domain rules, calculations, parsers, serializers, migrations, and state transitions.
- Property-based tests cover geometry, unit conversions, serialization invariants, and broad input spaces where useful.
- Golden fixtures cover legacy EAGLE import and other format adapters.
- Integration tests cover persistence, Git operations, provider adapters, and transactional workflows.
- UI automation covers critical journeys, keyboard/pointer behavior, drag/drop, focus, undo/redo, and accessibility.
- End-to-end tests cover representative design-to-BOM-to-manufacturing flows.
- Add regression tests for fixed defects where practical.
- Tests are deterministic, isolated, and runnable in CI; external APIs use recorded fixtures or controlled contract tests.
- Coverage percentages are diagnostic, not a substitute for meaningful assertions. Critical domain rules require direct tests.

## 6. Data, persistence, and Git

- Every persisted entity defines stable identity, ownership, schema version, serialization, migration, validation, and deletion semantics.
- Structured project data is deterministic and diff-friendly.
- Each domain entity defines meaningful diff and merge behavior, or explicitly declares conflict-only/binary handling.
- Never silently overwrite user-authored data, library revisions, manufacturing baselines, or remote changes.
- Test migrations against prior-version fixtures and preserve unknown extension fields where feasible.
- Autosave, undo/redo, named history, and Git commits have distinct documented semantics.
- Released manufacturing baselines are immutable; corrections create new revisions with traceability.

## 7. CAD and engineering correctness

- Physical/electrical values carry units and relevant conditions.
- Unknown, not applicable, unverified, and zero are distinct states.
- Geometry uses documented coordinate systems, tolerances, precision, and deterministic operations.
- Electrical connectivity is derived from the domain graph, never inferred solely from rendered pixels.
- Library components preserve exact symbol, pin, gate, package, footprint, pad, mapping, model, and revision relationships.
- ERC/DRC findings include rule, severity, object references, evidence, and actionable location.
- AI-generated engineering changes remain proposals until validated and explicitly approved where consequential.

## 8. Security and supply-chain hygiene

- Treat project files, libraries, datasheets, plugins, scripts, archives, and provider responses as untrusted input.
- Never execute imported EAGLE ULPs, scripts, or macros automatically.
- Store credentials in OS secure storage/approved secret manager, never project files or Git.
- Use least-privilege provider scopes, TLS, certificate validation, and safe Git host-key verification.
- Scan for secrets before publishing; protect against accidental commits of credentials/private keys.
- Record provenance and license/redistribution terms for imported libraries and external assets.
- Pin/review dependencies; run vulnerability and license checks in CI.
- Purchases, publishing, destructive operations, and manufacturing releases require explicit authorization.

## 9. UX interaction standards

Shared interaction foundations should be reused consistently: selection, hit-testing, drag/drop, snapping, clipboard, command routing, shortcuts, context menus, undo/redo, focus, tooltips, validation, progress, cancellation, and accessibility.

Every interactive feature defines pointer and keyboard operation; selection/focus; valid/invalid targets and preview; copy/move/link semantics and modifier keys; snapping/precision; cancellation/rollback; undo/redo; multi-selection/repeat behavior; error/recovery; accessibility/high-DPI; and automated interaction tests.

## 10. AI contribution policy

AI-generated code and documentation follow the same review, test, security, and architecture requirements as human contributions. Agents inspect existing patterns before adding abstractions, avoid bulk rewrites without validation, report assumptions/unsupported cases, and never claim tests/builds passed unless run successfully with available results.

## 11. Pull request definition of done

- Scope and user-visible behavior documented.
- Acceptance criteria map to tests or explicit manual verification.
- Architecture boundaries and dependency direction respected.
- Formatting, analyzers, tests, and security checks pass.
- No secrets, accidental binaries, generated noise, or unlicensed assets.
- Data migrations and rollback/recovery paths tested.
- Keyboard/accessibility/platform behavior considered.
- Docs, feature catalog, backlog, and release notes updated when affected.
- Known limitations and unverified behavior stated plainly.
- Reviewers can understand why the change exists and how to verify it.

## 12. Enforcement roadmap

Add .editorconfig/dotnet-format verification; nullable/analyzer enforcement; architecture dependency tests; unit/integration/UI test projects and CI gates; dependency vulnerability/license scanning; secret scanning/repository hygiene; deterministic builds/cross-platform packaging; and contributor/AI-agent instructions referencing this policy.
