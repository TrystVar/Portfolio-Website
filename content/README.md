# Content guide

Everything the site shows comes from files in this folder. Adding, hiding, removing and reordering projects needs no code change.

The content loads once, when the app starts. After any change, restart the app (`docker compose -f deploy/compose.yaml restart game swe`; `dotnet watch` restarts by itself).

If anything is wrong, the app refuses to start and the log lists every error with the file and the field, for example:

```
Content validation failed with 1 error(s):
  - content/projects/demo/index.md: field 'links[0].url': must be an absolute https:// URL
```

The file path in the message can be longer, or absolute, depending on `Content:Root`.

Fix the named field and start again. A broken entry never reaches visitors.

## Folder layout

```
content/
  README.md          this file
  site.yml           name, tagline, intro, summary, nav, social links
  cv.yml             experience, education, skills, languages
  files/cv.pdf       the CV download (the route is not built yet)
  projects/
    _template/       copy this to add a project (never loaded)
      index.md
      cover.webp
    <slug>/          one folder per project; the folder name is the slug
      index.md       YAML header between '---' lines, then the Markdown write-up
      cover.webp     the cover and any other media files
```

The content folder is `content` by default. The setting `Content:Root` (environment variable `Content__Root`) changes it.

## Add, hide, remove, reorder a project

1. **Add:** copy `content/projects/_template/` to `content/projects/<new-slug>/`. Edit `index.md`. Set `slug` to the folder name. Replace `cover.webp` with a real image (or point `cover` at your own file).
2. **Edit:** change `index.md` or swap files in the folder.
3. **Hide:** set `draft: true`. The project is hidden everywhere and its media is not served. Other fields of a draft are not checked, so a half-written placeholder is fine. The file must still have a valid `---` header and valid YAML.
4. **Remove:** delete the folder.
5. **Reorder:** order is featured first, then `order` (lower first, projects without `order` last), then title (case-insensitive). Set `featured` and `order` to move a project.
6. **Restart** the app.

Every folder under `projects/` must contain an `index.md`, or startup fails. Only folders whose name starts with `_` are skipped completely: not loaded, not validated, not served. Use that for templates or notes. A folder starting with `.` is not skipped and also needs an `index.md`.

## Project `index.md`

A YAML header between two `---` lines, then the Markdown write-up. Use `## Overview`, `## My role` and `## What I learned` as the sections. The Markdown is rendered on the project page (`/projects/<slug>`). Raw HTML in the body is not rendered; it is escaped and shown as text. Links in it may only use `http`, `https`, `mailto` or a relative path; `//` links are neutralised. A `#` heading in the body is shown as `##`.

**What I learned:** the page shows this as its own section. It starts at a line `## What I learned` (ATX style, exactly level 2, any letter case) and runs to the next level-2 heading or the end. Setext headings (a line underlined with `---`) are not recognised. Headings inside that section are shown one level lower. Without that heading there is no such section.

### Header fields

Media standard: covers are 16:9, 1280x720, lossy WebP (quality about 80, under 150 KB). Gameplay clips are MP4 (H.264, 1280x720, no audio) listed as `kind: video`, not GIFs. Write alt text as one short sentence describing what the image shows (no "image of", no game title).

Field names are case-sensitive (`coverAlt`, not `coveralt`). Blank values count as missing.

| Field | Required | Type | Meaning |
|---|---|---|---|
| `title` | yes | text | Project name. |
| `slug` | yes | text | Must equal the folder name exactly, and be unique. Used in the URL `/projects/<slug>`. |
| `tagline` | yes | text | One line. |
| `roles` | yes | list of text | Your roles, at least one, for example `Programmer`. Roles feed the role filters through a fixed role-to-group map (design doc); a role not in the map still shows on cards but makes no chip. Matching ignores letter case and surrounding spaces. |
| `team` | yes | `solo` or whole number | Team size. `solo` (lower-case only, compared case-sensitively), or a whole number of 1 or more. |
| `engine` | yes | text | Free text, for example `Godot`. |
| `context` | yes | text | Where it was made, for example a jam or course name. |
| `type` | yes | one of `team`, `solo`, `mod`, `thesis` | Used for the type filter (chips Solo, Team, Mod, Thesis; a chip appears only if a published project has that type, so Thesis shows once the thesis is no longer a draft). Shared links can repeat a parameter (for example `?role=audio&role=art`) to match any of those values. Any letter case is accepted. `solo` requires `team: solo`. |
| `size` | no | `full` or `mini` | Default `full`. A `mini` project has no cover or media: it shows as a small capsule below the card grid and links to a detail page without images. Any other value fails startup. |
| `cover` | yes for `full` | file name | Cover image, a file inside the project folder (see Media files). Optional for `mini`, where it is never shown; if set, the file must still exist. |
| `coverAlt` | yes for `full` | text | Alt text for the cover. Optional for `mini`. |
| `year` | no | whole number | Year of the project. |
| `order` | no | whole number | Lower numbers come first. Ties sort by title. |
| `featured` | no | `true` / `false` | Featured projects come first. Default `false`. |
| `draft` | no | `true` / `false` | `true` hides the project. Default `false`. |
| `tags` | no | list of text | For example `Playtesting`. |
| `highlights` | no | list of text | Short notable facts, for example an award. |
| `media` | no | list | See below. Optional for `mini`, where it is never shown; each file must still exist. |
| `links` | no | list | See below. |

Unknown extra fields are not rejected by the parser.

### `media[]`

Each item has three required fields:

| Field | Meaning |
|---|---|
| `kind` | One of `image`, `gif`, `video`, `youtube`. |
| `src` | A file inside the project folder (see Media files). For `youtube`, `src` is the full external video URL (for example `https://www.youtube.com/watch?v=...`), not a file and not a video ID. It must be an absolute `https://` URL; `http://`, relative values and other schemes are refused (no file check). The page shows it as a plain link that opens in a new tab, with `alt` as the label; there is no embedded player. |
| `alt` | Alt text. |

### `links[]`

Each item has three required fields:

| Field | Meaning |
|---|---|
| `label` | The link text. |
| `url` | An absolute `https://` URL. `http://`, relative and other schemes are refused. |
| `kind` | One of `itch`, `steam`, `github`, `video`, `press`, `website`, `other`. |

### Media files

`cover` and each non-`youtube` `media[].src` must:

- be a path inside the project folder (subfolders allowed, written with `/`; no `..`, no absolute paths);
- have no path segment starting with `.` or `_`, and no `\` or `:` in it;
- end in one of `.webp .jpg .jpeg .png .gif .mp4` (any letter case);
- exist;
- match the field: `kind: video` needs an `.mp4` file; `kind: image`, `kind: gif` and `cover` must not be `.mp4`;
- not be, or sit inside, a symbolic link or junction.

Media is served at `/media/<slug>/<file>` with a 30-day cache. Only those file types are served; `index.md`, drafts, `_` folders and hidden files are not.

### Validation rules at a glance

Startup fails on: a missing or blank required field; a wrong type (not a whole number, not `true`/`false`); an unknown `type`, `size` or link/media `kind`; a missing `cover` or `coverAlt` on a `full` project; a non-https link `url` or `youtube` media `src`; `slug` different from the folder name; a duplicate `slug`; `type: solo` without `team: solo`; `team` that is neither `solo` nor a whole number of 1 or more; a missing, unsafe or disallowed-extension `cover` or media file, a `video` item that is not `.mp4`, or an `.mp4` used as `cover` or as an `image`/`gif` item (also on a `mini` project that sets one); a folder without `index.md`; a missing `content/projects` folder; a missing `site.yml` or `cv.yml`; invalid YAML.

Not enforced by the code: unknown `roles` are accepted and make no filter chip. The design's log warning for them is not implemented yet.

### Copy-paste template

The same text lives in `content/projects/_template/index.md`.

```markdown
---
title: Project Title
slug: your-project-slug
tagline: One line that says what the project is.
roles:
  - Programmer
team: solo
engine: Engine or tool name
context: Where this project was made (jam, course, personal project)
type: solo
cover: cover.webp   # full projects only; omit for size: mini
coverAlt: Describe the cover image for screen readers.

# Optional
year: 2026
order: 10
featured: false
draft: false
size: full   # full (default) or mini; a mini needs no cover, coverAlt or media
tags:
  - Playtesting
highlights:
  - Short notable fact (award, result)
media:
  - kind: image
    src: cover.webp
    alt: Describe the media.
links:
  - label: Play on itch.io
    url: https://example.com/
    kind: itch
---

## Overview

What the project is and what it does.

## My role

What you personally did.

## What I learned

What you took away from it.
```

## `site.yml`

| Field | Required | Meaning |
|---|---|---|
| `name` | yes | Your name, shown as the site title. |
| `tagline` | yes | Secondary line under the name. |
| `intro` | yes | Intro text for the home page. Write it as one paragraph; inline Markdown is allowed (`**bold**`, `*italic*`, `[label](https://example.com)`), while raw HTML and any block markup (headings, lists, blank lines) show as plain text. The meta description uses the same text with the markup stripped. |
| `url` | no | Public base URL of this site (absolute http or https, e.g. `https://example.com`); used for canonical, `og:url` and `og:image`, which are left out when absent. |
| `summary` | no | Longer text shown as the home intro banner. Blank or absent means no banner: the `intro` shows as a plain paragraph instead. Do not put an email or phone number here. |
| `nav` | no | List of `{label, path}`, both required. |
| `social` | no | List of links with the same fields as `links[]` (`label`, `url` https only, `kind`). A LinkedIn link uses kind `website`. |

```yaml
name: Your Name
tagline: Game developer
intro: A short paragraph about you, with **one phrase** in bold.
summary: Optional longer text for the home intro banner.
nav:
  - label: Projects
    path: /
  - label: CV
    path: /cv
social:
  - label: itch.io
    url: https://example.com/
    kind: itch
```

## `cv.yml`

All four sections are optional, but the file must exist and be a YAML mapping. Entries show in the order written, so write them newest first; nothing is re-sorted. Do not put an email address or phone number in `cv.yml` or in the PDF.

| Section | Item fields |
|---|---|
| `experience`, `education` | Required: `title`, `organisation`, `place`, `start`, `end`. Optional: `note` (text, for example a status line), `points` (list of text), `tags` (list of text). |
| `skills` | Required: `group`. Optional: `items` (list of text). |
| `languages` | Required: `name`, `level`. |

`start` and `end` are plain text and are not checked. Use `YYYY`, `YYYY-MM`, or `Present`.
```yaml
experience:
  - title: Job title
    organisation: Company
    place: City, Country
    start: "2024-01"
    end: Present
    note: Optional status line
    points:
      - What you did
    tags:
      - Unity
education:
  - title: Degree
    organisation: University
    place: City, Country
    start: "2020"
    end: "2024"
skills:
  - group: Game development
    items:
      - Level design
languages:
  - name: English
    level: Fluent
```

## CV PDF

Put the PDF at `content/files/cv.pdf`. It is served at `/files/cv.pdf`. It must not contain your email address or phone number. Replace the file and restart to update it.
