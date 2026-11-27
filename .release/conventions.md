# Release conventions

## Why

- `versionFile` is `NoAugerRecoil/ModInfo.xml` because that is the version the game reads and shows.
- `githubReleases` is enabled: every tag also gets a GitHub release.
- No publish target: the mod is distributed as a ZIP asset built from `NoAugerRecoil/`; there is no package registry.

## Gotchas

- Keep `ModInfo.xml` and the DLL at the root of `NoAugerRecoil/`; the game only loads DLLs from that level.
- The first release has no previous tag, so its changelog omits the full-changelog compare link.
- `gh release create --notes-from-tag` uses the annotated tag body; keep the changelog section in the tag.
- Tag creation uses `--cleanup=verbatim`; git's default cleanup strips Markdown headings (lines starting with `#`) from the tag body.
- The release asset is `dist/NoAugerRecoil-vX.Y.Z.zip`; it contains the `NoAugerRecoil/` folder at its root and is not committed.

## Preferences

- Releases run through `scripts/release-wizard.sh`.
- Documentation and release notes are in Spanish.
- Ask before pushing; the local release commit, tag, and branch are created first.
