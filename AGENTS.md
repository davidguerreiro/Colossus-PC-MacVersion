# Colossus — Agent Instructions

Colossus is a single-player, top-down 3D action-adventure game for Windows,
developed with Unity 6.3 LTS and URP. It focuses on exploration, dungeons,
puzzles and combat.

## Project context

Before implementing a task, read the applicable documentation:

- `Docs/Project/Overview.md` — game vision, scope and technical baseline.
- `Docs/Engineering/CodingStandards.md` — mandatory coding conventions.
- `Docs/Engineering/Architecture.md` — technical architecture and system boundaries.
- `Docs/Gameplay/README.md` — index of gameplay specifications; read the relevant mechanics only.
- `Docs/Planning/MVP.md` — current milestone, scope and acceptance criteria.
- `Docs/Decisions/README.md` — approved architectural decisions, when relevant.

Some documents may not exist yet or may be marked Draft.
Do not treat drafts or missing specifications as approved requirements.

## Development rules

- Use Rewired for player input. Do not introduce Unity Input System as an alternative.
- Prefer simple, reusable components and prefabs; apply SOLID pragmatically.
- Focus on component-oriented development and component/prefabs reusability.
- Use interfaces for meaningful contracts. Do not build a generic game framework.
- Keep gameplay code and project tooling compatible with Windows and macOS development environments.
- Preserve Unity asset GUIDs and `.meta` files. Do not edit generated files.
- Do not change packages, project-wide settings or shared contracts without approval.
- Do not modify any scene or gameobject in the editor unless approved by the user.

## Working on tasks

- Inspect existing code and relevant documentation before making changes.
- Stay within the requested scope. Reuse existing implementations where appropriate.
- Ask before making consequential decisions not covered by approved requirements.
- Validate changes with appropriate compilation checks and tests. Report anything not verified.
- Summarize changes, validation results and any outstanding issues.
- Do not commit, push or merge changes unless explicitly requested.