# ADR 0001: Cross-platform desktop UI framework

- **Status:** Proposed
- **Date:** 2026-12-02

## Context

DragonCAD is intended to run as a desktop application on Windows, Linux, and macOS. It requires complex interactive CAD viewports, dense engineering panels, keyboard-driven workflows, and long-term maintainability.

.NET MAUI supports Windows and macOS desktop scenarios but does not provide an official Linux desktop target. Linux is a core requirement, not an optional future port.

## Decision

Use **C#/.NET with Avalonia UI** as the preferred initial desktop direction.

Keep domain, application, geometry, persistence, and validation code independent of Avalonia. Treat the UI framework as a replaceable presentation layer.

## Consequences

Positive:
- A shared .NET desktop codebase can target all three required operating systems.
- C# can be used across UI, domain services, and engineering tooling.
- CAD correctness can be tested independently of the UI.

Tradeoffs and validation:
- Prototype high-performance schematic and PCB rendering early.
- Validate native packaging, file dialogs, input devices, accessibility, and platform integration on all targets.
- Evaluate rendering technology based on measured requirements rather than assuming the UI framework should own CAD rendering.
- Revisit this decision if a proof of concept reveals unacceptable limitations.

## Alternatives considered

- **.NET MAUI:** not selected because the official platform target set does not meet the Linux requirement.
- **Uno Platform:** a possible alternative; should be evaluated if it offers material advantages for the required desktop workflows.
- **Separate native applications:** rejected for the initial direction because it would multiply UI implementation and maintenance.