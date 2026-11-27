# Commit conventions

## Why

- `CHANGELOG.md` exists, but its sections are generated at release time by `scripts/release-wizard.sh`, not on every commit. Ordinary commits do not edit it; the release commit adds the generated section.
- Release conventions live in `.release/` and are followed by the wizard.

## Gotchas

- Do not add per-commit changelog entries; the wizard builds the section from the commits and the annotated tag body feeds the GitHub release.
- The mod must keep `ModInfo.xml` and the DLL at the root of `NoAugerRecoil/`; the game only loads DLLs from that level.

## Preferences

- Documentation is in Spanish.
- Ask before pushing; the release wizard creates the local commit, tag, and branch first.
