# AI Project Engineering Protocol V3.0 — Beat Brawler implementation

Recovered principles and lifecycle from prior V3.0 discussion; detailed weights recovered from the career project adaptation, not verified verbatim against the original protocol. The weights are priorities, not literal time budgets. V2.0 already covers the product goals; this document operationalizes execution rather than replanning the game.

| Practice | Weight | Operational implementation |
|---|---:|---|
| Objectives and acceptance | 14% | Release definition and exit gates in PROJECT_PLAN; issue-level testable criteria. |
| Evaluation and verification | 13% | Test-first fixes, baseline/failure evidence, regression suite, measured AI/timing results, review gates. |
| Context engineering | 13% | Short AGENTS.md, state, architecture, decision/backlog and focused file references. |
| Harness and tools | 10% | Unity batch/editor, Python scripts, smoke/logic tests and structured benchmarks. |
| Evidence and data quality | 9% | Repro steps, actual test/log outcomes, machine/track/run settings, explicit limitations/provenance. |
| Prompting and output | 7% | Task contract below; concise handoffs with exact paths and verification. |
| Planning and decomposition | 6% | V2.0 phases and issue priorities; scope lock, incremental dependency-aware tasks. |
| Security, permissions, autonomy | 5% | Private isolated copy; no release or unlicensed assets; minimal privileges. |
| Continuous improvement | 5% | Log regressions and tooling blockers; improve harness before repeating manual steps. |
| Continuity and version control | 5% | Baseline SHA, dedicated branch; small commits, state and decision records. |
| Model/resource optimization | 5% | Standard model for routine edits, stronger reasoning for difficult design; no needless full scans. |
| Persistent instructions | 4% | AGENTS.md as concise entry point, deeper docs on demand. |
| Multi-agent orchestration | 2% | Single coordinator normally; independent work/review only when justified; isolated paths and no concurrent shared writes. |
| Reusable skills/automation | 2% | Baseline audit, later test/benchmark and release checks; add reusable harnesses rather than duplicate prompts. |

## Task contract (copy into a task brief)
Issue ID / objective; relevant paths and baseline; allowed scope and constraints; expected changes; failing or target test; exact verification commands and acceptance criteria; stop condition; handoff (changed files, results, limitations, risks). Do not pass unrelated project history to a worker.

## Phase gate
Current status, independently checkable evidence, remaining risks, unresolved blockers, scope changes and decision log. Mark a gate complete only if required tests and checks actually passed; disclose unavailable runtime tests rather than substitute static observations. One coordinator integrates the final output.

## V3.1 additions - 2026-12-25
- Every project has an explicitly identified repository, isolated working branch, and source-of-truth plan and state. Preserve the historical group repository and contributor attribution; never push work back to it accidentally.
- Keep a phase schedule in version control and summarize the full phase/tool/model map in chat at kickoff or whenever the schedule changes. Each handoff includes current phase, remaining tasks, gate evidence, and the next recommended tool/model.
- Prefer durable capability categories over specific product/model names: coding agent with repository and terminal access (currently Codex); general-purpose reasoning/research/creative assistant (currently ChatGPT). Use low reasoning for routine tasks, medium for normal engineering, and high only for hard design, correctness or diagnosis. Check capability availability before recommending any tool.
- Consolidate related changes and verification; use deterministic tests, concise outputs, and targeted file inspection instead of repeated screenshots or whole-repo context loads. Changing tools does not guarantee lower usage; optimize measured workflow, not product name.
- Do not publish uncleared assets or group source without appropriate permission. New private development repo may host authorized code but must not be opened to the public until release provenance checks pass.
- This adds the user's V3.1 requirements to the existing V3.0 weights; it is the project-specific implementation, not a verbatim recovered generic protocol.
