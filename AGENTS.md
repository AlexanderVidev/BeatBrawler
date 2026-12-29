# Beat Brawler — engineering operating rules

## Mission and navigation
Finish the original Unity/C# rhythm fighter as a reproducible, independently expanded portfolio project. The historical group project and credits are protected. Prefer one polished fight and demonstrated technical outcomes over feature count.

- `docs/ROADMAP.md`: current consolidated product scope and phase gates (V3.1; governs conflicts with historical plans).
- `docs/PROJECT_PLAN.md`: historical V2.0 scope and prior decisions, with supersession link.
- `docs/ENGINEERING_PROTOCOL.md`: V3.1 operating implementation and task contract.
- `docs/PHASE_SCHEDULE.md`: V3.1 task/phase assignments, acceptance and user-facing model choices.
- `docs/PROJECT_STATE.md`: authoritative current progress, blockers and next task.
- `docs/ARCHITECTURE.md`: current architecture and intended boundaries.
- `docs/BUGS.md`: issue IDs, static findings vs reproduction evidence, acceptance.
- `docs/DECISIONS.md`: short, append-only decisions.
- `docs/ASSET_PROVENANCE.md`: rights and release inventory.
- `docs/TEST_MATRIX.md`: tests, commands, evidence and release gates.

## Workflow
1. Read state and relevant files only. Scope each task to an issue/phase and define observable acceptance before changing code.
2. Reproduce or state why reproduction is unavailable; prefer a failing regression test before fixing. Keep the smallest coherent change and maintain established project conventions.
3. Work in an isolated branch; use separate worktrees/paths for independent parallel workers when available. Never modify the historical checkout. Use the standing default-branch authorization below for `main`; request approval for operations outside it. One coordinator owns integration; delegate only independent tasks or material review.
4. Run the most relevant deterministic tests first, then integration/Unity checks. Report exact commands, results, assumptions and incomplete checks. A static inspection is not a successful playtest. Never fabricate evidence, measurements, compatibility or rights.
5. At each phase handoff, summarize in chat the current phase, what remains, completion evidence, recommended tool/model category and reasoning level; do not require the owner to read the repo to know what to do next.
6. Review diffs, update state/backlog/test matrix, and commit small verified checkpoints. Keep generated logs/results out of source unless intentionally selected reproducible evidence. Use progressively higher reasoning only for difficult design/debugging; automate repeatable checks.

7. **Standing default-branch authorization (owner, 2026-12-29):** after each independently tested and reviewed phase or coherent checkpoint, integrate it into `main` promptly, without asking for a separate approval. Prefer non-squash fast-forward or merge commits so original commit history and authorship are preserved. Verify the branch base/head, relevant test results and required CI checks for the exact revision; do not bypass protections, force-push or merge failing work. Documentation-only edits require exact diff review and verification that no runtime files changed. Push and verify `main`, report the commit link and any remaining acceptance gates in chat. A tested checkpoint merged to `main` does not imply full release acceptance; keep integrated physical testing, asset rights and Phase 5G.8 exit gates open until actually satisfied. Retain side branches as needed; start future work from the latest verified `main`.

## Constraints
- Unity 6000.7.1f1 with URP 17.7.0; C# gameplay and Python music analysis. Do not migrate engine or add major features without a measured need.
- Preserve original contributions. No public exposure, visibility change, purchases, or redistribution of uncleared assets/music; no unapproved external source downloads of protected music. Keep source licenses and third-party attribution with approved assets.
- Core rules: shared beat clock and match lifecycle, one legal committed combat action per beat, robust reset, fair AI (no future/hidden player inputs), measure timing rather than claim sample accuracy.
- Stop and report any failing gate or access/licensing blocker, with the smallest practical next step. Escalate design decisions only when consequential or not recoverable.
