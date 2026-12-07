# SMAPI Log Uploader

Adds an **Upload SMAPI Log** button to the vanilla Options menu. Uploads happen only when the player presses that button; there are no automatic uploads.

## Configure the destination

The installable ZIP includes a starter `config.json`. After installing the mod and launching the game once, close the game and edit the config in the mod's folder, then restart:

```json
{
  "GitHubToken": "",
  "RepositoryOwner": "",
  "RepositoryName": "",
  "Branch": "main",
  "RedactSensitivePaths": true
}
```

- **GitHubToken:** a fine-grained token with Contents read/write permission for the destination repository. Add it locally; keep it private and never commit or share the config file.
- **RepositoryOwner:** optional. Leave it blank to use the GitHub account associated with the configured token. The mod resolves that account through GitHub's authenticated-user API. If supplied, this overrides the token account.
- **RepositoryName:** required; enter the destination repository name.
- **Branch:** destination branch; defaults to `main` when blank.
- **RedactSensitivePaths:** redacts common device/user paths and common GitHub token formats before upload.

The token's account must have write access to the destination repository. A public destination makes uploaded logs publicly readable. Use a private destination if the logs shouldn't be public. The visibility of this source repository does not determine the destination repository's visibility.

Each upload creates a new file under `SMAPI-logs/` with a UTC timestamp and random identifier. Existing files are not overwritten. The mod reads `SMAPI-latest.txt` from SMAPI's log directory.

## Build

GitHub Actions restores the SMAPI reference assemblies, builds the .NET 6 mod, creates a ZIP with exactly one top-level `SMAPI-Log-Uploader/` folder containing the manifest, DLL, and starter config, and validates the archive before publishing the direct installable ZIP release asset.
