# Game Dev Portfolio: Design

Date: 2026-11-24
Status: approved 2026-11-24 (visual direction: option 2, Tower of Sacrifice palette with Game Boy green accent)
Companion docs: `docs/plan.md` (staged checklist), `docs/stage0-project-notes.md` (content source), `docs/git-workflow.md` (branches, issues, commits), `docs/implementation-prompt.md` (session prompt)

## Intent

A personal portfolio site for a game developer. It shows their games, their role on each, and their CV. The immediate use is a PhD application (information technology / game development, Sweden), and the site will stay in use after that. Reviewers should be able to check, within a minute or two, the experience the position asks for: interdisciplinary teamwork, external stakeholders, playtesting, communication across disciplines, and breadth of roles. The site should not read as written for one application.

## Goals
- Projects page (home) with an intro banner (the CV summary), featured projects first, and filtering by role and team type.
- A detail page per project that can be linked directly: media, roles, team, engine, context, highlights, write-up, what was learned, and links to external sites.
- A CV page with a Download PDF button and icon at the top.
- Adding, removing, hiding and reordering projects by editing content files only, with no code changes.
- Arbitrary external links per project (itch.io, Steam, GitHub, video, press, other) and site-wide social links.
- Accessible (WCAG AA), responsive from 320px, fast, and usable without JavaScript.
- Self-hosted on the developer's home server.

## Non-goals
- No CMS or admin UI. Content is edited as files.
- No database, user accounts, comments, or contact form, and no email address is published (the footer shows the text "email hidden due to spam bots :(" instead; developer's decision, 2026-11-25).
- No analytics or cookies.
- No generated CV PDF. The developer uploads the file.
- No separate research page. The thesis is a project entry (see below).

## Anti-goals (would count as failure even if it works)
- A link that's dead when a reviewer clicks it.
- Reading as a PhD-specific site, or describing the developer as Godot-only (the thesis was made in Unreal).
- Flashy interaction that slows the page down or gets in the way of reading.
- Needing a code change to add a game.

## Constraints
- Stack: ASP.NET Core Razor Pages on .NET 10, with plain HTML, CSS and JavaScript. No frontend framework or JS build step.
- Hosting: home server, Docker. The domain and how the server is exposed are placeholders (`example.com`, Cloudflare Tunnel assumed).
- Content is written by the developer. Nothing is invented. Facts come from `stage0-project-notes.md`.

## Approaches considered

1. **Razor Pages + Markdown/YAML content folders (chosen).** Server-rendered pages, with content in one folder per project. It keeps adding a project to dropping in a folder, needs no database, can be tested with `WebApplicationFactory`, and matches the requested stack.
2. **Razor Pages + a single `content.json`.** Simpler to load, but long prose in JSON strings is painful to write and review, and images live apart from their project.
3. **Blazor (WebAssembly or Server).** Richer interactivity, but heavier than a content site needs, worse first load and SEO (WASM), and it moves away from plain HTML, CSS and JS.

The developer chose Razor Pages, and agreed to Markdown folders over JSON after the trade-offs were discussed.

## Decisions made with the developer
- Razor Pages on .NET 10, hosted at home in Docker.
- Pages: `/`, `/projects/{slug}`, `/cv`. The CV is its own page, with a Download PDF button and icon at the top. The CV page shows Experience and Education as a journey, plus a Skills and languages strip (see "CV page").
- Detail pages are their own URLs, not modals.
- The home page opens with this intro:
  > I'm a game developer who is confident with design, programming, 3D art and sound. I care about how games feel to play. I value the communication of every aspect of video games and I aim to learn what plays well in the hands of players.
- The home page also shows an **intro banner** built from the CV summary (owner decision, 2026-11-26; see "Home intro banner"). The summary text lives in `site.yml` (`summary`), not in `cv.yml`.
- Filters by role (Design, Programming, Art, Audio, Management) and by type (Solo, Team, Mod, Thesis). The Thesis chip shows the `type: thesis` project (owner decision, 2026-11-26).
- A general portfolio that takes the PhD criteria into account through tags and highlights, not PhD wording.
- Playtesting is described as qualitative (player experience and game feel). Quantitative methods will come from the thesis, which is added later.
- One folder per project. External links are a list of `{label, url, kind}`.
- Cover images and media are a separate task, done 2026-11-26 for the 8 full projects (see "Left to the builder" for the media standard).
- Hosting details are placeholders.
- The site shows the developer's real name, Parsa Fadaeikhedmat, with the `tagline` from `site.yml` ("Game developer") as a secondary line. The itch.io profile stays in the footer social links.
- The thesis is a project like the games (`type: thesis`), with the same card, detail page and links. Its engine is Unreal Engine.
- A template project ships with the content and is never shown on the site. It's the starting point for new entries.

## Architecture

### Projects
- `Portfolio.Web`: Razor Pages app.
- `Portfolio.Tests`: xUnit unit and integration tests (`WebApplicationFactory`); no front-end, style, Playwright or axe tests.

### Content layout
```
content/
  README.md            field docs and a copy-paste template
  site.yml             name, tagline, intro, summary, nav (`{label, path}`), social links (LinkedIn uses kind `website`)
  cv.yml               CV: experience[], education[], skills[], languages[]
  files/cv.pdf         uploaded CV
  projects/
    _template/         copy this to add a project (folders starting with "_" are never loaded)
      index.md
      cover.webp       placeholder image
    thesis/            the thesis, same format as a game
    essomenic/
      index.md         YAML header + Markdown write-up
      cover.webp
      clip.mp4
    ...
```

### Project header fields
| Field | Required | Notes |
|---|---|---|
| `title`, `slug` | yes | `slug` must match the folder name and be unique |
| `tagline` | yes | one line |
| `roles[]` | yes | mapped to filter groups (see below) |
| `team` | yes | an integer, or `solo` |
| `engine` | yes | free text (Godot, Unreal, Caves of Qud modding…) |
| `context` | yes | e.g. "Global Game Jam 2026", "Agile Development course", "Personal project" |
| `year` | no | |
| `order` | no | lower numbers come first. Ties are sorted by title |
| `featured` | no | featured projects appear first |
| `draft` | no | `true` hides the project everywhere (404 on the detail page) |
| `type` | yes | `team`, `solo`, `mod` or `thesis` |
| `tags[]`, `highlights[]` | no | e.g. Playtesting, Stakeholders, Award: "SGA 2025 nominee" |
| `size` | no | `full` (default) or `mini`. A mini-project has every other field but no cover or media (see "Mini-projects") |
| `cover`, `coverAlt` | yes for `full`; not used for `mini` | a file in the project folder |
| `media[]` | no; not used for `mini` | `{kind: image\|gif\|video\|youtube, src, alt}` |
| `links[]` | no | `{label, url, kind: itch\|steam\|github\|video\|press\|website\|other}` |

The Markdown body uses `## Overview`, `## My role` and `## What I learned` as its sections.

### Adding, editing and removing content
1. **Add:** copy `content/projects/_template/` to `content/projects/<new-slug>/`, fill in `index.md`, and replace the cover.
2. **Edit:** change any text in `index.md` or swap a file in the folder.
3. **Hide:** set `draft: true`. **Remove:** delete the folder.
4. **Publish:** restart the app (`docker compose restart web`). Locally, `dotnet watch` restarts it automatically.
5. If something is wrong (e.g. a typo in a link), the app refuses to start and the log names the file and field, so a broken entry never reaches visitors.

`content/README.md` repeats these steps and documents every field.

### Home intro banner
- **Content:** the CV summary, verbatim from the owner's CV, in `site.yml` as `summary` (optional text; the banner is omitted when it is empty, and the `intro` then shows as a plain paragraph with no panel). The existing approved `intro` stays as the banner's lead line. Owner decision (2026-11-26, option B): the banner is on the home page only, with the `intro` as its lead line above the `summary`. It does not replace `intro` and does not appear on `/cv`.
- **Layout:** a full-width panel between the header and the project grid. A small Pixelta label ("ABOUT") on top, the `intro` as a Source Serif 4 lead line in `--bone` (capped at 40ch), and the `summary` as body text below it (max line length about 70 characters). On narrow screens it stacks and keeps the same order.
- **Style:** `--night-2` fill, 2px border (`--border`, which is `--dusk`), the hard offset shadow of the cards (`--shadow-hard`) (no hover lift, it is not a link), and a 4px `--accent` bar on the left edge. Text is `--bone` on `--night-2` (AA). No new colour tokens. Reduced motion: nothing animates.
- **Semantics:** a `<section>` with an accessible name (the label), the lead line as a paragraph, not a second `<h1>`. No images, no buttons.
- **Not in the banner:** contact details, links to the PDF (the CV page has it).

### CV page
- **Sections:** **Experience** and **Education**, each drawn as a journey, newest first, followed by a compact **Skills and languages** strip (owner decision, 2026-11-25). The summary is not on this page (it is the home intro banner); projects and publications are not on the page, and neither are contact details. The first entry of each journey is marked as the latest.
- **Layout ("C, date ledger"):** a date gutter on the left (large end year, "FROM <start year>" below), a vertical spine with square pixel nodes, and an entry card on the right. The latest entry's node is filled with `--accent`. On narrow screens the date moves above the card and the spine stays on the left. The Download PDF button and icon sit at the top.
- **Skills and languages strip:** below Education, two plain blocks side by side (stacked on narrow screens). Skills are grouped (Game development, Player experience, Programming), each group a label with its items as tags. Languages are a short list of name and level (for example English, IELTS 8.5). No progress bars or star ratings.
- **Entry card:** role or degree, organisation and place, an optional status line (for example "Graduating Dec 2026"), one or more bullet points, and small tags in the tag style defined above.
- **Data (`cv.yml`):** `experience[]`, `education[]`, `skills[]` (`group`, `items[]`) and `languages[]` (`name`, `level`). Each experience or education entry with `title`, `organisation`, `place`, `start`, `end`, optional `note`, `points[]` and `tags[]`. Entries are shown in the order given in the file, newest first. Order is the editor's job, and the loader does not re-sort.
- **Contact details:** the uploaded PDF must not contain the email address or phone number either, because the site hides the email (owner's decision).

### Loading and validation
- Content loads once at startup into an in-memory, read-only `IContentStore`. To change content, the app is restarted.
- Validation fails startup with messages that name the file and field when it finds: a missing required field, a non-`https` URL, an unknown link or media `kind`, a slug that doesn't match its folder, `type: solo` without `team: solo`, a duplicate slug, or a missing cover or media file.
- Markdown is rendered with Markdig, with raw HTML disabled.

### Mini-projects
- **Decision (owner, 2026-11-26):** a project with `size: mini` has all the fields of a project (title, slug, tagline, roles, team, engine, context, type, tags, highlights, links, body) except `cover`, `coverAlt` and `media[]`, which are optional and never shown. It lives in `content/projects/<slug>/` like any other project.
- **Home page:** mini-projects do not appear in the card grid. They show below all full projects as smaller capsules (title, roles, a few tags), in the same order rules (featured, `order`, title). Each capsule links to `/projects/{slug}`, which shows facts, highlights, write-up and the link bar, with no cover or media.
- **Filters:** `?role=` and `?type=` apply to both the card grid and the capsule row. An empty group is hidden.
- **Validation:** `cover` and `media` are not required for `mini`. If one is set, its file must still exist (a missing file fails startup); it is just never shown. An unknown `size` value fails startup.

### Roles to filter groups
A fixed map in code: Design (game designer, concept artist), Programming (programmer, developer), Art (3D artist, artist), Audio (sound designer, composer), Management (project manager). Unknown roles are still shown on cards but don't produce a filter. The validator logs a warning for them.

### Filtering
`GET /?role=audio&type=team` (type values: `solo`, `team`, `mod`, `thesis`) filters on the server, so it works without JS and the links can be shared. A parameter can be repeated (`?role=audio&role=art`): values within one group combine with OR (a project matches if it fits any of them), and the two groups (role, type) combine with AND. Chips toggle: an inactive chip adds its value, an active chip removes only its own value. Unknown values are ignored. A JS module intercepts the chip clicks, filters on the client using the same rules. For that the server renders every visible project on every request and marks the non-matching ones `hidden` (cards and capsules carry `data-roles` and `data-type`, chips carry `data-group` and `data-value`, `#project-view` carries the active values), so the no-JS result is unchanged and JS only reveals or hides them, and keeps the URL in sync. The server-side filter logic is a pure function with unit tests.

### Visual direction (chosen: "A, dark and dithered")
- **Base:** mockup A's layout and restraint (clean grid, calm hierarchy, a serif display name, muted UI chrome), but dark by default.
- **Background:** a subtle ordered-dither texture (Bayer-style 2×2/4×4 pattern) in two near-black tones. It's a tiny tiling image or CSS pattern, rendered with `image-rendering: pixelated` and low contrast, so it reads as texture, not noise. Text always sits on solid or near-solid panels to keep WCAG AA contrast.
- **Palette (final, chosen from mockups as "option 2"):** sampled from the Tower of Sacrifice cover, plus a Game Boy accent.
  | Token | Hex | Use |
  |---|---|---|
  | `--night` | `#171a24` | page background, card background |
  | `--night-2` | `#1d2030` | background dither tone |
  | `--dusk` | `#4f485e` | borders (including the 2px border on tags and chips), top dither fade, hard card shadow. Never a fill behind text: text on `--dusk` fails WCAG AA |
  | `--moss` | `#6f8b6c` | secondary accent (placeholder covers, subtle details) |
  | `--bone` | `#bebc99` | name, headings, primary text |
  | `--mist` | `#95919e` | secondary text (roles, nav links) |
  | `--accent` | `#9bbc0f` | Game Boy DMG green: active chip, current nav item, links, highlight tags, buttons, focus ring |
  Dark text (`--night`) on `--accent` and `--accent` on `--night` both pass WCAG AA. The accent is used sparingly.
- **Signature details (from the approved mockup):** a 2px checker dither over the whole background, a denser `--dusk` dither fading down from the top like the cover's sky, 2px solid borders, a hard offset shadow and a 2px "pixel step" lift on card hover, and a dashed or solid pixel-style Download PDF button with an inline SVG icon.
- **Tags and chips:** `--night-2` fill with a 2px `--dusk` border, and `--bone` or `--accent` text (8.33:1 and 7.37:1). Decided by the developer on 2026-11-25.
- **Single theme:** the site has one dark theme, with no theme toggle and no `prefers-color-scheme` handling (developer's decision, 2026-11-25).
- **Type:** Source Serif 4 for the name and headings, a system sans for body text, and Pixelta (pixel font) only for small labels, tags, chips and buttons, never for body copy (personal-use licence accepted by the owner, see `wwwroot/fonts/LICENSE-Pixelta.txt`). Fonts are self-hosted in `wwwroot/fonts/` (no Google Fonts requests, consistent with no third-party tracking).
- **Motion:** minimal, e.g. a 1–2px "pixel step" lift on card hover. Off when `prefers-reduced-motion` is set.
- All colours live in `tokens.css`, so the palette can change without touching anything else. Tokens that nothing uses are not kept: `--moss` and the like are added to `tokens.css` when a feature first needs them (decided 2026-11-25).

### Frontend
- CSS: `tokens.css` (colours, type and spacing), `base.css`, `components.css`, `pages.css`. No preprocessor.
- JS: one ES module, `filter.js`.
- Icons: inline SVG partials, one per link `kind`, plus the download and external-link icons.
- Media: lazy-loaded with fixed `width`/`height`. GIFs and videos respect `prefers-reduced-motion`. `youtube` media is shown as a plain external link; nothing is embedded or loaded from YouTube.
- External links use `target="_blank" rel="noopener noreferrer"`, with an external icon and screen-reader text.

### Serving content assets
Project media is served from `content/projects/<slug>/` under `/media/<slug>/…` through a `PhysicalFileProvider`, with long cache headers. `files/cv.pdf` is served at `/files/cv.pdf`.

### Hosting
- Docker image of the published app. `content/` is mounted as a volume, so content changes need only a container restart, not a rebuild.
- Caddy in front handles HTTPS, compression, and security headers (CSP without `unsafe-inline` scripts, HSTS, `X-Content-Type-Options`, `Referrer-Policy`).
- Cloudflare Tunnel with edge caching for static assets and HTML.
- `/healthz` endpoint for the container health check and uptime monitoring.

## Testing
- **Unit:** the content parser and validator (every failure case), the role-to-group map, filtering, and ordering, featured and draft handling.
- **Integration (`WebApplicationFactory`, with a fixture content folder):** 200 and 404 responses, cards rendered, query-string filters, CV page and PDF content type, adding or removing a fixture folder changes the output, and the security headers are present.
- **No front-end tests:** CSS, markup, JS and accessibility are checked by hand (axe and Lighthouse manually); keep automated tests to the few necessary logic and integration cases.
- **CI:** build, test, and `dotnet format --verify-no-changes` on every push.
- A short refactoring pass ends each stage. Lighthouse is a manual check before launch.

## Left to the builder (Claude's calls, open to review)
- The CSS class naming scheme and exact token values, within the visual direction once it's decided.
- The YAML library configuration, and the exact wording of validation messages.
- Image formats: accept `webp/jpg/png/gif/mp4` as provided, with no image processing pipeline. Media standard (owner, 2026-11-26): covers are 16:9, 1280x720, lossy WebP (quality about 80, under 150 KB); gameplay clips are MP4 (H.264, 1280x720, no audio, kind `video`) instead of GIFs, which are far too large. Mini-projects have no covers or media.
- The thesis entry ships as a placeholder with `draft: true` until its content is supplied.

## Open decisions (the developer's)
- Thesis content: title, write-up and link (supplied later).
- Cover images and media for the 8 full projects, the CV content for `cv.yml` (#22) and the contact-free CV PDF (#62) are done. Still open: the thesis cover (with the thesis content), and the per-game write-ups and criteria evidence (#5, #6).
- Domain and exposure: before Stage 7.
