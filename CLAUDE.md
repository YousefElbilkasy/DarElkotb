## Agent skills

### Issue tracker

Issues and specs are tracked in GitHub Issues on `YousefElbilkasy/DarElkotb`, using the `gh` CLI. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default labels: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `CONTEXT.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.

## Git workflow

- Start every change from a GitHub issue. Never commit to `main` directly.
- Branch from an up-to-date `main`: `feature/<issue>-<short-name>`, `fix/<issue>-<short-name>`, or `chore/<short-name>` for upkeep.
- Open a pull request that says `Closes #<issue>`, and review it with `/code-review` before merging.
- Squash-merge, then delete the branch.
- Never commit build output, publish profiles or passwords. Local secrets belong in .NET user secrets.
