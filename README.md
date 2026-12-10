# SMAPI Log Uploader

<p align="center">
  <img src="https://img.shields.io/badge/BentleyPlayz-Creator-8B5CF6?style=for-the-badge" alt="BentleyPlayz Creator" />
  <img src="https://img.shields.io/badge/Stardew%20Valley-1.6-2EA44F?style=for-the-badge" alt="Stardew Valley 1.6" />
  <img src="https://img.shields.io/badge/SMAPI-4.x-2563EB?style=for-the-badge" alt="SMAPI 4.x" />
  <img src="https://img.shields.io/github/actions/workflow/status/bentleyplayz59-creator/SMAPI-Log-Uploader/build.yml?branch=main&style=for-the-badge&label=build" alt="Build status" />
</p>

<p align="center">
  <a href="https://nightly.link/bentleyplayz59-creator/SMAPI-Log-Uploader/workflows/build/main/SMAPI-Log-Uploader.zip"><img src="https://img.shields.io/badge/DOWNLOAD-Latest%20Build-16A34A?style=for-the-badge&logo=githubactions" alt="Download latest successful build artifact" /></a>
  <a href="https://github.com/bentleyplayz59-creator/SMAPI-Log-Uploader/releases"><img src="https://img.shields.io/badge/DOWNLOAD-GitHub%20Releases-7C3AED?style=for-the-badge&logo=github" alt="Download releases" /></a>
  &nbsp; <a href="https://discord.gg/g88sJZpdq9">Discord Support</a>
</p>


Adds an **Upload SMAPI Log** button to the vanilla Options menu. Uploads happen only when the player presses that button; there are no automatic uploads.

## Download and install

1. Open the [GitHub Releases page](https://github.com/bentleyplayz59-creator/SMAPI-Log-Uploader/releases).
2. Download `SMAPI-Log-Uploader.zip`.
3. Extract it so the `SMAPI-Log-Uploader/` folder is directly inside your SMAPI `Mods/` folder.
4. Launch the game through SMAPI and close it after the first launch so the config file is created.
5. Configure your private GitHub destination as described below.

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

## Support

For setup help, join the [BentleyPlayz Discord Support Server](https://discord.gg/g88sJZpdq9). Never post your GitHub token or an unredacted log publicly.
