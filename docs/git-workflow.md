# Git workflow

How work moves from a backlog item to `main`. It applies the feature loop and checkpointing rules in `docs/plan.md` ("Workflow") to Git and GitHub. If this file and `plan.md` disagree, `plan.md` wins; report the conflict.

**Commit rule (always true):** checkpoints (large features and stages) are committed and pushed only with explicit approval from the human developer; small issues are committed and pushed to the stage branch without asking once gates and reviewer are green (definitions in `plan.md`, "Checkpointing"). Pull requests, merges, tags, reverts, resets and anything on `main` always need approval. Subagents never commit.

## Where things live

| Thing | Where |
|-------|-------|
| Backlog | GitHub issues in `TrystVar/Game-Dev-Portfolio`, one per `plan.md` checklist item |
| Board | GitHub Project "TrystVar's Game Dev Portfolio Project" |
| Stages | Milestones `Stage 0` … `Stage 8`, plus `Separate tasks` |
| Source of truth for scope | `docs/plan.md` (an issue is a pointer to a plan item, not a second spec) |

### Labels
- **Type:** `type:feature`, `type:test`, `type:infra`, `type:content`, `type:docs`, `type:quality`, `type:checkpoint`.
- **Site:** `site:swe` for items that concern only the software engineering site (default: both sites or the game site).
- **Owner:** `owner:human` for items only the human developer can do (content, CV PDF, domain, manual checks). Unlabelled items are worked by the agents.

## Board statuses and the feature loop

| Status | Meaning | Feature-loop steps | Moved by |
|--------|---------|--------------------|----------|
| **Backlog** | Not in the current stage | | |
| **Ready** | In the current stage and unblocked | | Claude at stage start |
| **In progress** | Being built | 1–5 (analyse, examine, identify, base implementation, tester) | Claude when step 1 starts |
| **In review** | Reviewer reflection and refinement | 6–8 (review, refine, document) | Claude when step 6 starts |
| **Done** | Committed and pushed to the stage branch | 9 (commit or checkpoint) | Claude: small issues right after the commit, large features after the human developer approves |

Blocked items stay in their status and get a comment saying what blocks them and who must act. The issue closes when the stage PR merges into `main`.

## Branches

- `main`: only validated, approved states. Every merge into it is tagged `stage-N-done`.
- `stage-N-<topic>` (e.g. `stage-1-foundation`): one per stage, branched from `main` at stage start. All feature commits for the stage go here.
- No other long-lived branches. Throwaway experiments stay local and are never pushed.
- While a stage branch is open, every change goes on it. With none open, approved docs-only and Stage 0 content commits may go straight to `main`.

| Stage | Branch |
|-------|--------|
| 1 | `stage-1-foundation` |
| 2 | `stage-2-content-model` |
| 3 | `stage-3-projects` |
| 4 | `stage-4-cv` |
| 5 | `stage-5-interactivity` |
| 6 | `stage-6-quality` |
| 7 | `stage-7-deployment` |
| 8 | `stage-8-launch` |

The software engineering site was built on `stage-8-swe-site` and merged into `main` without a stage tag (merge 538f6d1); that branch is merged and can be deleted with approval. `stage-7-deployment` already exists at an old commit with no unique work: at Stage 7 start, `git switch stage-7-deployment && git merge --ff-only main` instead of creating it. Stage 8 is still `stage-8-launch`.

Stage 0 and "Separate tasks" have no branch; they are `owner:human` items. Each stage's issues are found with `gh issue list --milestone "Stage N" --state all`.

## Lifecycle

### Stage start
1. Confirm the previous stage is merged and tagged.
2. `git switch main && git pull`, then `git switch -c stage-N-<topic>`.
3. Move the stage's issues from Backlog to Ready.
4. Open a **draft** PR `stage-N-<topic>` → `main` titled "Stage N: <topic>" so the stage has one place for review notes. Pushing the branch and opening the PR need one approval at stage start. If the branch or PR already exists (a resumed session), reuse it.

### Each feature (one issue)
1. Move the issue to **In progress**. The developer agent writes the acceptance criteria as an issue comment (feature-loop step 1), including "Size: large" or "Size: small" and why.
2. Steps 2–5 happen locally. Nothing is committed. An issue that crosses more than two modules is split into sub-tasks (checklist in an issue comment); each sub-task is its own loop and commit, all with `Refs` to the issue, and the issue moves to Done after the last one. `type:test`, `type:checkpoint` and `owner:human` issues follow the variations in `plan.md`.
3. Move to **In review** for steps 6–8. Post the reviewer's verdict as an issue comment.
4. **Small issue:** with the feature gates (defined in `plan.md`) green and the reviewer at Yes, commit (ticking the plan item in the same commit), push the stage branch, move the issue to **Done**, and report it in one line (commit hash and summary). Continue with the next issue in the same session.
5. **Large feature, checkpoint:** show the human developer the feature gates output and the proposed commit message. On approval: commit, push the stage branch, tick the plan item (same commit), move the issue to **Done**. Then **end the session**: tell the human developer the checkpoint is done, name the next issue, and remind them to start a new, empty session and paste `docs/implementation-prompt.md`. Don't start the next issue in this session.

Gates must be green before any commit (tests are logic and integration only; no front-end or style tests). Never commit a red state. Board moves, issue comments and small-issue commits and pushes to the stage branch do not need approval; checkpoint commits, PRs, merges, tags, reverts and resets do.

### Stage end
1. Refactoring pass, then the stage gates (one approved commit if anything changed). From Stage 1 on, CI must be green on the PR.
2. Reviewer reviews `git diff main...HEAD`; post the verdict on the PR.
3. Mark the PR ready for review, with `Closes #…` for every issue in the stage.
4. On the human developer's approval: merge with a **merge commit** (not squash, so per-feature commits stay as rollback points), then `git tag stage-N-done` on `main` and push the tag.
5. Move the stage's `type:checkpoint` issue to **Done**, confirm the PR closed the stage's other issues, and delete the stage branch.
6. **End the session** and remind the human developer to start a new, empty session and paste `docs/implementation-prompt.md` for the next stage.

## Commit messages

```
<area>: <imperative summary, ≤ 72 chars>

<why, if not obvious>

Refs #<issue>
```

`<area>` is a module from `plan.md` (e.g. `content`, `filtering`, `pages`, `css`, `js`, `deploy`, `tests`, `docs`, `ci`). Use `Refs`, not `Closes`, on stage-branch commits; the stage PR closes the issues. Commits made by an agent end with the `Co-Authored-By` trailer the tool requires.

## Resuming (any session, any stage)
The state lives in Git and GitHub, not in the chat. A new, empty session starts after every checkpoint (large feature or stage), so this procedure is how every session begins. To pick up where work stopped:
1. `git status`, `git branch --show-current`, `git tag -l 'stage-*-done'`, `git log --oneline -5`.
2. `gh pr list` and `gh project item-list 1 --owner TrystVar` (statuses), then `gh issue list --milestone "Stage N" --state all`.
3. **Current stage** = the lowest stage without a `stage-N-done` tag (or the one the human developer names, after checking it is consistent).
4. **Current issue** = the lowest-numbered issue in that stage with status In progress or In review, otherwise the next Ready one. Read its comments for the acceptance criteria and any reviewer verdict.
5. **Resume at the loop step the evidence shows:**
   - In progress, no criteria comment → step 1.
   - Criteria comment, uncommitted changes in the working tree → read `git diff`, then continue at step 4 or 5.
   - In review, reviewer comment with findings → step 7; verdict Yes → step 8, then 9.
   - Done and pushed → move to the next issue.
6. Report what was found (stage, branch, issue, step) and any mismatch between plan ticks, board and tags before continuing. On a mismatch the tags win, then the board, then the plan ticks; fix the others after approval.
7. If `gh` fails with a missing scope, tell the human developer which one (`gh auth refresh -s project`).

## Rollback

- **One feature:** `git revert <commit>` on the stage branch, approved like any commit. Move the issue back to In progress.
- **Whole stage:** reset the stage branch to the last `stage-N-done` tag. Needs explicit approval, and a force-push of the stage branch only (never `main`).
- **After merge to `main`:** `git revert -m 1 <merge commit>`, never a force-push.
- Every rollback gets a row in the `plan.md` change log.

## Plan changes

A new or changed requirement is a change to `plan.md` first (with a change-log row), then a new or edited issue that points to it. Removing a plan item closes its issue as "not planned" with a link to the change-log row.
