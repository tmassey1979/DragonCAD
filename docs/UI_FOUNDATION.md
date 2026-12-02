# DragonCAD UI Foundation

- **Status:** Initial implementation scaffold
- **Date:** 2026-12-02
- **Application:** Avalonia desktop shell

## 1. Purpose

Establish the first executable desktop application foundation for DragonCAD. The shell gives the product a consistent visual language and navigation structure while the engineering domain and CAD workflows are built incrementally.

The shell is not a CAD implementation. It does not yet provide schematic editing, PCB geometry, project persistence, docking, or a functioning AI agent.

## 2. Platform and technology

- C# and .NET 10 target.
- Avalonia UI 11.3 package baseline.
- Fluent theme foundation with DragonCAD resource overrides.
- Platform detection through Avalonia desktop lifetime.

Target operating systems:
- Windows
- Linux
- macOS

The same application project should be buildable for all three. Platform packaging, signing, installers, and automated CI validation remain follow-up work.

## 3. Visual direction

The first visual direction is a focused engineering workstation:

- Deep graphite background rather than pure black.
- Layered charcoal surfaces to separate navigation, work area, and context.
- Restrained teal accent for primary engineering actions and active state.
- Cool neutral text and subdued secondary information.
- Thin borders and compact status labels.
- Information density appropriate for desktop engineering without turning the shell into a wall of panels.

The visual identity should feel technical and durable, not like a game HUD or generic analytics dashboard.

### Initial resource palette

| Token | Value | Use |
|---|---|---|
| Background | `#10151C` | Main application surface |
| Surface | `#171F29` | Cards and work panels |
| Raised surface | `#202B38` | Secondary emphasis |
| Border | `#2C3948` | Panel separation |
| Primary text | `#E8EEF5` | Main content |
| Muted text | `#91A0B2` | Labels and supporting text |
| Accent | `#39C6B0` | Active/primary engineering accent |
| Blue | `#63A9F5` | Secondary information |
| Warning | `#E9B86A` | Caution and planned-state emphasis |

These values are starting tokens, not a finalized design system. Contrast, accessibility, and light-theme behavior need formal validation.

## 4. Shell layout

The initial window uses three primary columns beneath a shared application header.

### Application header
- Product identity.
- Active project selector placeholder.
- Local workspace state.
- Search affordance.
- Help and user/profile affordances.

### Left navigation
- Command Center.
- Electronics CAD.
- Product Studio.
- IDE & Firmware.
- Production.
- Inventory & Sourcing.
- Business Studio.
- Mentors.
- Settings.

Navigation is a shell-level concern. Workspaces should be independently composed and should not duplicate the project context.

### Central work surface
The initial Command Center includes:
- Product welcome and primary call to action.
- Engineering, AI, and lifecycle status summaries.
- Recent activity.
- Next milestone list.

The current activity and status content is illustrative scaffold data. It must be replaced with real project-backed state before being treated as operational information.

### Right context panel
The initial Engineering Agent panel demonstrates where contextual AI guidance and project health can appear.

The panel is explicitly labeled as concept state. It does not yet connect to an AI provider or run project checks.

## 5. Workspace composition and docking

The long-term shell should support configurable, dockable panels, including:
- Document tabs for schematic, PCB, firmware, and product documents.
- Tool panels such as libraries, layers, properties, design rules, and messages.
- Contextual AI and validation panels.
- Saveable workspace layouts and reset-to-default behavior.

The current scaffold uses a fixed three-column layout. A docking library or custom docking host should be selected only after a focused prototype validates:
- Drag/drop behavior.
- Tabbed documents and panel docking.
- Floating windows and multi-monitor behavior.
- Layout persistence and recovery.
- Keyboard navigation and accessibility.
- Cross-platform consistency.

Do not couple the CAD domain model to the docking implementation.

## 6. Interaction principles

- Navigation should preserve project context.
- Important actions should be available by keyboard as well as pointer.
- Selected objects should drive contextual properties and agent context.
- Panels should have clear ownership and predictable placement.
- Status should distinguish real, calculated, cached, estimated, and placeholder data.
- The application should remain usable when AI services are unavailable.

## 7. First implementation scope

Included:
- Solution and desktop app project.
- .NET SDK baseline.
- Avalonia application startup.
- Dark Fluent theme with DragonCAD resource tokens.
- Main window and three-column shell.
- Workspace navigation affordances.
- Command Center scaffold.
- Contextual Engineering Agent placeholder.

Not included:
- Docking system.
- Persistent project selector.
- User authentication or cloud sync.
- Real project model or project file format.
- Schematic and PCB canvas.
- AI provider integration.
- Production, inventory, or supplier data services.
- Installer or release pipeline.

## 8. Next UI milestones

1. Compile and run the shell on Windows, Linux, and macOS.
2. Add theme switching and validate contrast/accessibility.
3. Introduce a real workspace/navigation model and command palette.
4. Prototype dockable document and tool panels.
5. Implement project create/open/save and project context.
6. Build the first schematic editor viewport and editing tools.

## 9. Quality gate

The shell is ready to serve as the application foundation when it builds on all target operating systems, launches reliably, supports navigation and keyboard focus, and has no CAD/domain dependencies in its presentation code.