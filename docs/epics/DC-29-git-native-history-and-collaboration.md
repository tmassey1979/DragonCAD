# DC-29 — Git-native project history and collaboration

- Priority: P0 foundation
- Status: Proposed
- Story range: DC-260–DC-299
- Architecture decision: [ADR-0003](../decisions/0003-git-native-history-and-collaboration.md)

## Product rules

Git is the canonical local revision-history mechanism, not an optional developer add-on. DragonCAD initializes and manages repositories automatically. Default vocabulary: Save, History, Compare, Restore, Share, Sync, Review. Git terminology is progressively disclosed in an advanced view. Projects work offline and without accounts. GitHub, GitLab.com, self-hosted GitLab, and generic Git servers are remotes, not separate project stores. Autosave is distinct from named immutable history points. No silent overwrite, force-push, or history rewrite. Stable IDs and domain-aware diffs/merges are required for engineering objects. Provider API limitations must degrade gracefully to standard Git operations.

## Local repository and history

| ID | User story | Acceptance criteria |
|---|---|---|
| DC-260 | As a maker, initialize local history automatically for every new project. | Initialize and health-check repository; no network/account required; show status; safe opt-out only if supported. |
| DC-261 | As an engineer, open an existing compatible Git project. | Detect root/state; preserve branches, remotes, tags, ignore rules and dirty work; explain unsupported formats. |
| DC-262 | As a user, autosave edits locally. | Durable/debounced writes; visible state; recover after restart; do not create a named milestone for every keystroke. |
| DC-263 | As a user, create a named history point. | Editable summary; author/time/revision/affected areas; immutable commit; validation warnings shown. |
| DC-264 | As a user, have automatic recovery checkpoints around risky actions. | Checkpoint before migrations, bulk edits, AI changes, imports and destructive actions; retention never removes only recovery copy. |
| DC-265 | As a user, browse a project history timeline. | Show title, author, time, summary, affected workspaces, validation and local/remote state; filter/search; distinguish checkpoint from milestone. |
| DC-266 | As an engineer, compare any two revisions. | File and domain-aware diffs for schematic, connectivity, PCB, components, constraints, firmware, BOM and docs; raw diff fallback. |
| DC-267 | As a user, restore a prior state safely. | Preview; create safety checkpoint; selective restore; preserve unrelated changes; validate and report conflicts. |
| DC-268 | As a user, recover from crash, corruption or interrupted save. | Atomic/journaled writes; integrity checks; discover recovery points; preserve originals; explain repair. |
| DC-269 | As an engineer, search and annotate history. | Search by text/date/author/component/net/board/workspace; annotations/tags do not mutate old history. |
| DC-270 | As a user, create and switch experiment branches without Git knowledge. | Friendly naming; branch from selected milestone; dirty-work safeguards; explain current line of work. |
| DC-271 | As a collaborator, merge parallel project work. | Three-way merge; domain-aware handlers; contextual conflicts; abort/defer/resolve; post-merge validation; preserve both parents. |
| DC-272 | As an engineer, resolve conflicts in the relevant design editor. | Show base/local/incoming object values and geometry; show consequences; never guess conflicting engineering values. |
| DC-273 | As a product owner, protect released/manufacturing revisions. | Attributable immutable tags, metadata and validation evidence; normal UI blocks accidental mutation/deletion; explicit supersession. |
| DC-274 | As an admin, control ignored/generated files. | Safe defaults; configurable rules; warn if source is ignored; secret scanning; never silently omit engineering source. |
| DC-275 | As a team, version large assets efficiently. | Detect large files; optional Git LFS; verify LFS before checkout/pull; preserve pointer integrity; configurable policy. |
| DC-276 | As an advanced user, use the repository with standard Git tools. | Standard interoperable repo; expose location/export; document supported versions/conventions; no proprietary server requirement. |

## Remote providers and collaboration

| ID | User story | Acceptance criteria |
|---|---|---|
| DC-277 | As a user, connect GitHub securely. | Least-privilege OAuth/device flow; explain scopes; OS credential vault; revoke/disconnect; handle expiry. |
| DC-278 | As a user, connect GitLab.com or self-hosted GitLab. | OAuth/token flow; configurable trusted host; TLS validation; capability discovery; secure credential storage. |
| DC-279 | As an advanced user, connect a generic Git remote. | Standard supported HTTPS/SSH transport; credential helpers; SSH host verification; provider-neutral fetch/push. |
| DC-280 | As a user, create or link a shared remote project. | Select provider/namespace/name/visibility/branch; preview upload; honor policy; scan secrets/large files; confirm first upload. |
| DC-281 | As a user, synchronize with a clear one-step workflow. | Plain-language ahead/behind/diverged/offline states; fetch before integration; preview; cancellation/retry; no overwrite. |
| DC-282 | As a user, configure background remote checks. | Configurable interval/network/battery policy; fetch-only default; no unattended merge/push by default; show last check. |
| DC-283 | As a user, review outgoing changes before publishing. | Domain diff, untracked/ignored files, secrets scan, generated files and destination; selective inclusion; explicit confirmation. |
| DC-284 | As a user, preview incoming work before integrating. | Show contributors/affected objects; checkpoint; preview merge/conflicts; defer/abort; validate after integration. |
| DC-285 | As a collaborator, create and review GitHub PRs/GitLab MRs. | Create from branch with summary; show status/reviews/checks; provider link; apply approved changes safely. |
| DC-286 | As a reviewer, comment on engineering objects. | Anchor to stable IDs for symbols/nets/footprints/routes/BOM/requirements; revision-aware stale anchors; resolve threads. |
| DC-287 | As an owner, understand collaborator access. | Show provider roles when authorized; link to provider controls otherwise; explain permission effects; no false enforcement claims. |
| DC-288 | As a user, recover from provider/auth/network failures. | Classify auth/permission/network/rate/quota/host-key/server errors; preserve local work; retry/re-auth; redact secrets. |
| DC-289 | As a user, continue working offline. | Local history/editing always works; stale remote state detected before push; explain divergence; never claim remote backup offline. |
| DC-290 | As an admin, migrate or mirror remotes. | Preserve reachable refs/tags; verify object integrity; report LFS/submodule caveats; verify destination; retain source unless asked. |

## Domain-aware revision intelligence and governance

| ID | User story | Acceptance criteria |
|---|---|---|
| DC-291 | As a reviewer, read engineering-aware change summaries. | Summarize components, values, nets, constraints, placements, routes, firmware, BOM and requirements; link stable IDs; label AI text separately from facts. |
| DC-292 | As an owner, validate a revision before release/share. | Configurable deterministic checks; retain tool versions/results; documented waivers with approver/reason; missing checks never shown as passed. |
| DC-293 | As an engineer, reproduce outputs from a released revision. | Retain source revision, toolchain/config/dependency locks and checksums; disclose nondeterministic inputs; distinguish reproducible from archived. |
| DC-294 | As an admin, audit consequential actions. | Record actor/time/action/target/result/approval for release, merge, restore, permission and publish; protect audit data; minimize personal data. |
| DC-295 | As a team owner, configure branch and release policies. | Map to provider protections; show effective policy; local warnings only where server enforcement unavailable. |
| DC-296 | As an engineer, manage submodules and external project dependencies. | Detect linked repos; pin revisions; consent for init/update; detect missing credentials/refs; document recursive clone behavior. |
| DC-297 | As an owner, prevent secrets and sensitive data entering history/remotes. | Scan before commit/push; configurable rules/false positives; block known secrets by default; safe remediation; no automatic rewrite of published history. |
| DC-298 | As an admin, configure retention, backup and repair. | Backup/restore local repo; optional remote mirror; integrity verification; preserve released tags/legal holds; preview repair; no unsafe GC. |
| DC-299 | As a novice, use version control without learning Git. | Default UI uses familiar terms; contextual explanations; advanced Git view optional; accessible workflows; consequential actions remain explicit. |

## Exit criteria

- Local history, autosave, checkpoints and recovery verified on Windows, Linux and macOS.
- Compare and restore tested on representative schematic, PCB, firmware and BOM projects.
- Branch/merge conflict handling tested with realistic concurrent edits.
- GitHub, GitLab.com, self-hosted GitLab and generic remote paths tested to the extent supported.
- Offline editing, credential revocation, secret scanning, LFS and repository repair tested.
- Novice usability testing demonstrates Save, History, Compare, Restore, Share and Sync without issuing Git commands.

## Implementation constraints

1. Separate project domain, repository service, Git transport, provider adapters and UI workflows.
2. Standard Git is the interoperability contract; provider APIs supply optional conveniences.
3. Prefer deterministic, diffable project serialization. Avoid one opaque binary for all project state.
4. Every persisted domain object defines stable identity, serialization/schema version, diff semantics, merge behavior or explicit conflict-only behavior, and migration/recovery tests.
5. Never store credentials, machine-specific paths or transient caches in project history by default.
6. Force-push, history rewrite, remote deletion and destructive restore require explicit confirmation; protect released history by default.
7. Provider capability gaps must be explained and must not block ordinary local Git workflows.
