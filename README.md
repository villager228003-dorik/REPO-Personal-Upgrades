# REPO Personal Upgrades

A BepInEx plugin project for R.E.P.O. (Steam), with GitHub Actions build packaging.

## Intended behavior
- Strength: level 1000
- Crouch Rest: level 1000
- Death Head Battery: level 1000
- Local player only; reapply when a new round starts / after respawn, once the game's storage is confirmed.

## Important status
The first build is intentionally a **diagnostic scaffold**. It loads as a plugin and logs upgrade-related game types, but does not change player stats yet. R.E.P.O. stores/synchronizes player upgrade state in game-specific structures; guessing those fields could cause crashes or accidentally affect other players. The next step is to use the BepInEx log from your exact game build to target the local player's actual upgrade data.

## Build with GitHub Actions
1. Create a new GitHub repository and upload these files.
2. Open **Actions** and enable workflows if prompted.
3. Run **Build R.E.P.O. Personal Upgrades** with **Run workflow**, or push a commit.
4. Open the completed run and download the `RepoPersonalUpgrades` artifact.
5. Extract `RepoPersonalUpgrades.zip` into the R.E.P.O. game folder. It contains `BepInEx/plugins/RepoPersonalUpgrades/RepoPersonalUpgrades.dll`.

## Get the diagnostic log
Launch the game once with the plugin, then find `BepInEx/LogOutput.log`. Search for `[API scan]` and share those lines. They help us implement the local-only upgrade setter against the actual game version.

## Build dependencies
Uses the community R.E.P.O. modding SDK and Steam game library NuGet packages. No proprietary game DLLs are committed to this repository.
