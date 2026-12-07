# SMAPI Log Uploader

Adds **Upload SMAPI Log** to the vanilla Options menu. Uploads occur only when the player presses the button; there are no automatic uploads.

## Configurable destination

The source repository is not the upload destination. Set the destination owner, repository, branch, and token in the mod's local `config.json`:

```json
{
  "GitHubToken": "YOUR_TOKEN_HERE",
  "RepositoryOwner": "your-account",
  "RepositoryName": "your-log-repository",
  "Branch": "main",
  "RedactSensitivePaths": true
}
```

The config is generated on first load. Edit it while the game is closed, then restart. Never paste the token into chat or commit/share the local config. The token needs **Contents: Read and write** permission for the destination repository; restrict a fine-grained token to that repository.

Each upload creates a new file in `SMAPI-logs/` with a UTC timestamp and random GUID. Existing files are never overwritten. The mod reads `SMAPI-latest.txt` from SMAPI's log directory. Common GitHub token formats and common user/device path prefixes are redacted by default.

## Privacy

A public destination makes uploaded logs publicly readable. Logs may contain device paths, mod names, and diagnostic details. Use a private destination repository if you don't want the logs public. This public source repository does not determine the destination's visibility.

## Build and validation

GitHub Actions builds the mod and validates that the generated ZIP has exactly one top-level `SMAPI-Log-Uploader/` folder containing `manifest.json` and `SMAPI-Log-Uploader.dll`.