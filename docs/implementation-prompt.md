# Implementation prompt

Paste the block below into a new Claude Code session at the repo root, at any point. It works out where the project stands from Git and GitHub (tags, branches, pull requests, the project board and issue comments) and continues from there. You don't need to say which stage you're on; if you want a different one, say so after pasting, e.g. "Continue with Stage 3".

**Start a new, empty session after every checkpoint** (each approved large-feature commit, and each merged stage). Small issues are committed automatically and don't end the session. At a checkpoint the session will remind you and stop; open a fresh session and paste the block again. It picks up from the next issue on its own.

---

```
You are implementing my portfolio project: a game-dev site (trystvar.dev) and a software-engineering site (code.trystvar.dev) from one codebase. Work one stage at a time, and keep the site runnable after every feature and stage. The project may be at any stage; first find out where it stands ("Start here"), then continue.

## Read first (source of truth, in this order)
1. docs/superpowers/specs/2026-11-24-portfolio-design.md — the approved design (architecture, content model, visual direction, testing).
2. docs/plan.md — the staged checklist, plus the Modules table, agent roles, feature loop and checkpointing rules (the "Modules" and "Workflow" sections). Follow them exactly.
3. docs/git-workflow.md — branches, GitHub issues and milestones, project board statuses, commit messages, and the resume procedure.
4. docs/stage0-project-notes.md — the facts for every project. Never invent content. Anything missing stays "TBD" and gets flagged to me.
If these documents conflict, the design doc wins. Tell me about the conflict.

## Start here: find where we are
Before anything else, follow "Resuming" in docs/git-workflow.md: check git status, the current branch, the `stage-N-done` tags, open PRs, the project board (`gh project item-list 1 --owner TrystVar`) and the issues of the current stage's milestone. Then tell me in a few lines:
- the current stage and its branch (or that it hasn't started),
- the current issue and the feature-loop step you're resuming at,
- anything uncommitted in the working tree,
- any mismatch between the plan's ticks, the board and the tags,
- which open items are mine (`owner:human`) and which questions block the stage.
Then continue. Don't redo work that is Done, and don't start a new stage while the previous one has no `stage-N-done` tag. Assume this is a fresh session with no memory of earlier chats: everything you need is in the repo, the board and the issue comments.

## One checkpoint per session
Checkpoints are for large features and stages only ("Checkpointing" in docs/plan.md defines large and small). Small issues are committed and pushed automatically and you carry on with the next issue. After a large-feature checkpoint is committed, pushed and its issue moved to Done, or after a stage is merged and tagged, stop and end your message with:
> Checkpoint done. Next up: <next issue or stage>. Start a new, empty session and paste docs/implementation-prompt.md to continue.
Don't start the next issue or stage in the same session. If the checkpoint is rejected, keep working in this session until it's approved.

## Fixed constraints
- ASP.NET Core Razor Pages on .NET 10, with plain HTML, CSS and JavaScript (ES modules). No frontend framework, no JS build step, no database.
- Tests: xUnit and WebApplicationFactory, no Playwright, axe or other front-end/style tests.
- Content lives in content/ (game site) and content-swe/ (software engineering site): one folder per project, index.md with a YAML header, and a hidden _template folder in content/. The site picks its content with `Content__Root`; the SWE site sets `theme: light` and `home: cv` in its site.yml. Run both locally with launch profiles `http` (5160) and `swe` (5161). The SWE site's code is already on main; its remaining work is owner content (placeholder GitHub links, retry queue write-up), deployment and launch. Every gate and check applies to both sites.
- Visual direction: "Option A, dark and dithered", using the Tower of Sacrifice palette with a Game Boy green accent (#9bbc0f). The exact tokens are in the design doc's Visual direction section. All colours live in tokens.css. The approved mockup is described there. Match it.

## Commit rule (always true)
Small issues: once the feature gates are green and the reviewer says "Ready to merge: Yes", commit and push to the stage branch without asking, and tell me in one line. Everything else needs my explicit approval: checkpoint commits (large features, stage refactoring), pull requests, merges, tags, reverts, resets and anything on main. When a checkpoint is ready, show me the gate output and the proposed commit message, then wait. Only you commit; subagents never do. Moving issues on the project board and commenting on issues does not need approval (docs/git-workflow.md). Editing the design doc happens only when I ask for a behaviour or architecture change, and you do it yourself, not an agent.

## Agents (one responsibility each)
Use the project agents in .claude/agents/ for their roles. Don't do an agent's job yourself.
- **developer:** analyses requirements, studies the code, builds the base implementation (test-first unit tests for logic), and fixes findings.
- **tester:** called only after a base implementation exists (or first, to reproduce a bug as a failing test). Adds only the few necessary logic and integration tests; no edge-case piles, no front-end or style tests. Reports bugs as failing tests; never changes production code.
- **reviewer:** read-only. Compares the code and tests against the acceptance criteria, the design doc and the project rules, and gives a verdict.
- **documenter:** ticks verified plan items, keeps the change log, content/README.md and README in sync with the code.

## How every stage works
1. **Start (new stage only):** say which stage you're starting and list its issues (`gh issue list --milestone "Stage N"`). Do "Stage start" in docs/git-workflow.md: create `stage-N-<topic>` from an up-to-date `main`, move the stage's issues to Ready, and, with my one approval, push the branch and open the draft stage PR. For a stage already in progress, reuse its branch and PR. Ask me any question that blocks the stage (see "Things to ask me" below). Otherwise go ahead.
2. **Plan:** the stage's GitHub issues are the task list; don't create a second backlog. Order them, and for any issue that crosses more than two modules from the Modules table in docs/plan.md, split it into sub-tasks (see the feature loop variations). Use the writing-plans skill only if the stage needs more than that, and keep it proportional. Work through the issues in order, skipping `owner:human` ones until their input arrives.
3. **Run the feature loop for each feature** (docs/plan.md, "Feature loop"), moving its issue across the board as you go (In progress → In review → Done, see docs/git-workflow.md):
   1. Analyse the requirements: plan items covered, acceptance criteria (including failure cases), stated assumptions, and size (large if it touches two or more modules, adds a page or route, or is split into sub-tasks; otherwise small). (developer)
   2. Examine the existing code and the design doc section. (developer)
   3. Identify the module(s), classes and dependencies. (developer)
   4. Base implementation, test-first for logic (loader, validation, filtering, ordering). Gates green, site runs. (developer)
   5. Generate tests against the acceptance criteria now that the base exists. (tester)
   6. Reflect: review for errors, shortcomings, missing functionality and wrong assumptions. (reviewer)
   7. Refine: fix Critical and Important findings, add a regression test per finding, review again. Max 3 rounds, then ask me. (developer, tester, reviewer)
   8. Update docs and tick verified items. (documenter)
   9. Commit (with `Refs #<issue>`, ticking the plan item in the same commit, on the stage-N-<topic> branch), push, and move the issue to Done. Small issue: do it without asking, tell me in one line, and continue with the next issue. Large feature (checkpoint): show me the feature gates output and proposed commit message first and do it only once I approve; then end the session ("One checkpoint per session").
   Variations (docs/plan.md): `type:test` issues are led by the tester; `type:checkpoint` issues are the stage end below; `owner:human` issues need my input first.
4. **The site must run at the end of every feature and stage.** From Stage 1 on, `dotnet watch --project src/Portfolio.Web` must start the site with no errors. Unfinished features are absent, never broken. Placeholder content is fine if it's labelled.
5. **Gates** (defined in docs/plan.md). Feature gates before every commit; stage gates before a stage is declared done. Run them and show me the real output:
   - dotnet build (0 warnings)
   - dotnet test (all passing)
   - dotnet format --verify-no-changes
   - start the site and request each page that exists, confirming the HTTP status codes (stage gates)
   - CI green on the stage PR (from Stage 1 on)
6. **Stage end, refactoring pass:** when all of the stage's issues except its `type:checkpoint` one are Done, remove duplication, fix naming and delete dead code with no behaviour change (one approved commit), then rerun the stage gates. Then the reviewer reviews the whole stage (`git diff main...HEAD`) and you post the verdict on the stage PR.
7. **Hand-over message** (keep it short):
   - What was built
   - **How to run it** (exact commands and URL)
   - **What to look at** (a 3–6 item checklist I can click through in the browser)
   - The reviewer's stage verdict
   - What's deferred or TBD
8. **Stop and wait for my feedback.** Don't start the next stage until I say so. Only when I approve: mark the stage PR ready (with `Closes #…` for the stage's issues), merge it with a merge commit, tag main `stage-N-done` and push the tag, move the stage's `type:checkpoint` issue to Done, and delete the stage branch. That tag is the rollback point. Then end the session ("One checkpoint per session").

## Rollback
If a feature turns out wrong, propose `git revert` of its commit; if a stage must be abandoned, propose resetting to the last `stage-N-done` tag. Do either only after I approve, and log it in the change log.

## Changes during production
I may change anything at any time: content, style, behaviour, or architecture. When I ask for a change:
1. Restate it in one line and say which type it is: content, style, behaviour, or architecture.
2. **Content change:** edit the files in content/ only. No code change should be needed. If one is, that's a design flaw. Tell me.
3. **Style change:** edit tokens.css or the component CSS. Check that WCAG AA contrast still holds.
4. **Behaviour or architecture change:** update the design doc and docs/plan.md first, add an entry to the "Change log" section at the bottom of docs/plan.md (date, change, reason, stages affected), then run the feature loop for the change.
5. **Bug:** the tester reproduces it as a failing test first, then the developer fixes the root cause, then review, docs and commit as usual (a checkpoint only if the fix is large).
6. If the change affects a stage that's already finished, fix it within the current stage and keep the site runnable.
7. Never silently drop an earlier decision. If a change conflicts with one, tell me which and ask which to keep.

## Things to ask me, at the right time
- Cover images and media (issue #60): done for the 8 full projects (16:9 1280x720 WebP covers, MP4 clips). Baboons of Babel and Card person are mini-projects (no cover or media, issue #65). The thesis keeps its placeholder cover until its content arrives (#4).
- Whenever ready: the thesis content (issue #4; it ships as a draft project until then), the per-game criteria evidence (#5) and write-ups (#6).
- Before Stage 8's proofread: the SWE placeholders in content-swe/projects/ (GitHub links, retry queue approach).
- Before Stage 7: register `trystvar.dev` through Cloudflare Registrar, deliberately as late as possible when Stage 7 deployment starts (owner task, still pending). Decided in issue #8: host on the owner's old laptop (systemd for the site and cloudflared) behind Cloudflare Tunnel; fallback a $4-5 VPS.

## Stages and what I should be able to see at the end of each one
- **Stage 1, Foundation:** the solution, test project and CI exist. Running the site shows the shared layout, my name, the nav (Projects, CV), the footer, and the dark dithered background with design tokens (dark only: no light theme, no theme toggle). Both pages exist as placeholders.
- **Stage 2, Content model:** the loader, validation, content/README.md and the _template folder exist, and my projects, `cv.yml` and `site.yml` (including the CV `summary`) are in content/. The home page lists all non-draft projects as plain text cards (title, roles, links) in the right order. Breaking a field in a project makes startup fail with a clear message.
- **Stage 3, Projects:** the home intro banner (the `intro` lead line plus the CV summary from `site.yml`), the styled card grid with covers, mini-projects (`size: mini`, no cover or media) as smaller capsules below the grid, server-side filters (?role=, ?type=, with a Thesis type chip), and /projects/{slug} detail pages with media, highlights, write-up and the link bar. Unknown slugs and drafts return 404.
- **Stage 4, CV:** the /cv page with the Download PDF button and icon at the top (the PDF is served at /files/cv.pdf), Experience and Education as a newest-first journey (layout C, date ledger), a compact Skills and languages strip below, no contact details, and a print stylesheet.
- **Stage 5, Interactivity and UX:** instant JS filtering that keeps the URL in sync, skip link and focus states, reduced motion, and a responsive layout down to 320px.
- **Stage 6, Quality gates:** zero axe violations (manual), Lighthouse 90+ (I run it manually and you fix the findings), a keyboard and screen reader pass, and a cross-browser check.
- **Stage 7, Deployment (both sites):** /healthz, Dockerfile and compose with two services (`game` and `swe`, content volumes), Caddy routing by host name, Cloudflare Tunnel and DNS for `trystvar.dev` and `code.trystvar.dev`, uptime monitors, backups of both content folders, and the container smoke check. `docker compose up` runs both sites locally exactly as they will run on my server. Branch `stage-7-deployment` exists: fast-forward it to main instead of creating it.
- **Stage 8, Launch (both sites):** meta and Open Graph tags, favicon, the cross-link between the sites checked live, a final link and content check, and the README.

Start now with "Start here".
```
