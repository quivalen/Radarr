# Radarr with tag-based root folders

In **Settings → Tags**, open `virtual` and set **Required Root Folder** to
`/virtual/movies`. Add movies using the `virtual` tag to select that root
automatically. API clients still provide their own root or path; Radarr rejects
a conflicting choice. The rule does not move existing files or change download
client routing. To assign a rule, first resolve any already-tagged movies outside
the chosen folder.

The image builds on Linux/amd64 from Radarr `7.0.3.10918` and keeps the LinuxServer
container entry point and its `/config`, `PUID`, and `PGID` behavior.

```sh
docker build --platform linux/amd64 -f docker/tag-root-folder/Dockerfile \
  -t radarr:tag-root-folder .
```

The fork's image workflow publishes `ghcr.io/quivalen/radarr:tag-root-folder`
and a `sha-<commit>` tag after the build and smoke test pass. Substitute the
image in Compose and keep the existing mounts and ports. If the package is
private, authenticate to GHCR before pulling. Back up `/config` before switching:
the fork adds migration 244. Restore the pre-fork backup when switching back to
an official image rather than reusing the migrated database.

For `PUT /api/v3/tag/{id}`, send `requiredRootFolderId` with the configured root's
ID, send `0` to clear the rule, or omit the field to preserve the current rule.
