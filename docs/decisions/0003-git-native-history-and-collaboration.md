# ADR-0003: Git-native project history and collaboration

- **Status:** Proposed
- **Date:** 2026-12-02
- **Decision owners:** DragonCAD product and architecture
- **Related epic:** DC-29 (DC-260 through DC-299)

## Context

DragonCAD spans structured engineering data: schematic connectivity, PCB geometry, component libraries, firmware, mechanical assets, BOMs, production plans, and business records. Users need trustworthy revision history, recovery, review, sharing, and collaboration across the full product lifecycle.

Version control must be foundational, but most electronics makers, product engineers, and manufacturing users should not need to understand Git. At the same time, experienced developers must retain interoperability with ordinary Git tools and hosting services.

Cloud-only project storage would compromise offline use and portability. Provider-specific project storage would create lock-in. Treating every project as one opaque binary would make meaningful diffs, merges, review, and selective restore impractical.

## Decision

Adopt a local-first, standard Git repository as the canonical revision-history mechanism for DragonCAD projects.

1. Every native project has a local repository, initialized and managed automatically by DragonCAD.
2. DragonCAD exposes simple concepts by default: Save, History, Compare, Restore, Share, Sync, and Review.
3. Git terminology and repository controls are progressively disclosed in an advanced view.
4. GitHub, GitLab.com, self-hosted GitLab, and generic Git remotes are integrations over standard Git transport and refs. Provider APIs add conveniences such as repository creation, pull/merge requests, checks, review metadata, and collaborator information.
5. Local history, editing, and recovery work without a cloud account or network.
6. Autosave is separate from immutable, named Git history points. Automatic checkpoints protect risky operations and recovery; named milestones capture intentional states.
7. Project content uses stable object identifiers and deterministic, versioned, diff-friendly serialization wherever practical. Domain-aware adapters provide meaningful comparison and merge for structured CAD entities.
8. All incoming remote changes are fetched and previewed before integration. Conflicts are surfaced in engineering context. No silent overwrite, force-push, or history rewrite.
9. Released/manufacturing-baselined revisions are immutable by normal workflows and retain validation evidence and provenance.
10. Secrets and machine-specific state are excluded from project history by default, with scanning and explicit safeguards before publishing.

## User-facing behavior

- **Save:** persist the current working state safely.
- **History:** view named milestones and recovery checkpoints.
- **Compare:** inspect domain-aware differences between revisions.
- **Restore:** recover selected content after a safety checkpoint and preview.
- **Share:** connect a remote provider or generic Git server and choose what to publish.
- **Sync:** fetch and preview incoming/outgoing work, then integrate safely.
- **Review:** request and receive review through supported GitHub/GitLab workflows.
- **Advanced Git:** optionally expose branches, commits, refs, remotes, tags, repository path, and interoperability guidance.

The product must not conceal consequential operations behind friendly labels. For example, Restore previews what changes; Share shows the destination and outgoing content; Sync explains divergence; and any history rewrite is advanced-only and explicitly confirmed.

## Architecture boundaries

- **Project domain:** versioned engineering objects and schema migrations.
- **Repository service:** local repository lifecycle, commits, refs, tags, diffs, merges, integrity, and recovery.
- **Git transport:** fetch/push/clone and credential-helper integration.
- **Provider adapters:** GitHub, GitLab, and future provider-specific APIs.
- **Collaboration domain:** contributors, review requests, comments, approvals, and policy metadata.
- **UI workflows:** provider-neutral user experiences and progressive disclosure.

Provider APIs must never become the sole source of engineering data. When a provider API is unavailable, standard Git operations and provider web links should continue to work where possible.

## Consequences

### Positive

- Offline-first editing and local recovery.
- Standard interoperability and reduced vendor lock-in.
- Unified revision history for engineering and product lifecycle artifacts.
- Familiar workflows for novice users and full Git access for experts.
- Remote collaboration through existing Git hosting ecosystems.

### Costs and risks

- Git alone cannot semantically merge every CAD object or binary asset.
- Domain-aware diff/merge, stable IDs, and deterministic serialization are substantial foundational work.
- Large assets may require Git LFS or another explicitly versioned asset strategy.
- Credentials, SSH host verification, secret scanning, and provider scopes require careful security design.
- Provider APIs and capabilities differ and will evolve; capability discovery and graceful degradation are required.
- Local repository corruption and backup/restore require dedicated testing.

## Alternatives considered

- **Cloud-only project history:** rejected because it blocks offline use and increases vendor dependence.
- **Custom proprietary revision engine:** rejected as the primary mechanism because it sacrifices Git interoperability and duplicates mature repository functionality.
- **Git as an optional developer mode:** rejected because revision history, provenance, and collaboration are core product capabilities, not merely IDE conveniences.
- **One opaque binary project file:** rejected as the universal representation because it impedes diffs, merges, reviews, selective restore, and long-term auditability.
- **Provider-specific project databases:** rejected as canonical storage because GitHub/GitLab should be replaceable remotes, not required runtimes.

## Validation required before implementation lock

1. Prototype local Git operations across Windows, Linux, and macOS.
2. Compare managed Git library versus invoking a supported Git executable; validate licensing, packaging, security, and platform maintenance.
3. Define canonical project serialization and object identity for schematic, PCB, libraries, firmware, and production records.
4. Prototype schematic and PCB domain-aware diff/merge with realistic conflict cases.
5. Validate Git LFS and large-file policy.
6. Verify GitHub and GitLab authentication, scopes, API limits, self-hosted support, and provider capabilities.
7. Threat-model secret scanning, credentials, untrusted repositories, hooks, filters, submodules, and malicious project content.
8. Conduct novice usability tests for save/history/compare/restore/share/sync without Git terminology.

## Implementation rule

No CAD or business feature may assume that revision history is an afterthought. New persistent project entities must define stable identity, serialization/versioning, diff semantics, merge behavior (or an explicit conflict-only policy), and migration/recovery tests before being considered complete.
