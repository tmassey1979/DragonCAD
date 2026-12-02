# ADR 0002: Initial desktop shell and workspace composition

- **Status:** Accepted for initial implementation
- **Date:** 2026-12-02

## Context

DragonCAD needs a coherent desktop environment for multiple engineering and product lifecycle workspaces. It must provide a stable application identity without forcing CAD domain logic into UI components.

## Decision

Start with an Avalonia desktop application using:
- A shared application header.
- Left-side workspace navigation.
- A central workspace surface.
- A right-side contextual information/agent panel.
- A restrained dark engineering theme with reusable resource tokens.

The first Command Center is a scaffold to validate the layout and visual direction.

Docking is a planned capability, not part of this initial implementation. A docking solution will be selected after a cross-platform interaction prototype.

## Consequences

- The app can establish navigation and visual identity before the CAD engine is complete.
- Workspace content can evolve independently while sharing project context.
- Placeholder metrics and status must be clearly identified and replaced by real model-backed data.
- Fixed columns are a temporary shell layout.
- The CAD model, commands, and validation services must remain independent of Avalonia controls.

## Follow-up

Validate builds on Windows, Linux, and macOS; test docking options; establish theme/accessibility tokens; and implement the first schematic viewport.