# Development

This guide is for developers who open and change this repository.

## Open the project

1. Install Unity `6000.6.12f1` (see `ProjectSettings/ProjectVersion.txt`).
2. Open `E:\Project\KemLib\KPlugin Ad Mob` or your clone of this repo.
3. Wait for Package Manager to resolve `Packages/manifest.json`.

Local package wiring:

- `com.kem.kplugin.admob` resolves to `file:KPluginAdMob` (`Packages/KPluginAdMob`)
- `com.kem.ktool` resolves from `https://github.com/KemLib/KTool.git?path=/Packages/KTool#develop`
- `com.google.ads.mobile` `11.8.0` resolves from OpenUPM (`https://package.openupm.com`, scope `com.google`)

Google Mobile Ads native libraries arrive through that UPM package and External Dependency Manager. After a GMA or resolver change, force resolve Android and iOS, then commit demo Gradle templates and `ProjectSettings/AndroidResolverDependencies.xml` if the demo project needs a reproducible resolve.

The demo App IDs and ad unit IDs in source control are Google sample IDs. Replace them locally before a production device build. Keep production IDs out of commits unless the repository policy says otherwise.

## Run the demo

Play `Assets/KPlugin/Admob/Example/Demo_InitAdMob.unity`. Details: [Demo](../user/demo.md).

The demo setting already stores Google sample IDs, so a device run can request test ads without extra ID edits.

## Tests

This repository has no Edit Mode or Play Mode test assemblies. Verify changes with the demo scenes on a device or in the Editor Game view.

## Create objects while iterating

Use the same menus package users use:

- **KPlugin > AdMob > Create Setting**
- **GameObject > KPlugin > Admob > Manager** and each ad format

When you add a new ad format, update runtime, Editor menus, `AdMobSetting` arrays, `AdMobAdType`, `SelectAdId` usage, demo panels, and these docs.

## Change map

| Work | Files |
| --- | --- |
| SDK init, UMP, test devices, singleton, ad lookup | `Packages/KPluginAdMob/Runtime/AdMobManager.cs` |
| Banner, Interstitial, Rewarded, App Open load/show/destroy | `AdMobBanner.cs`, `AdMobInterstitial.cs`, `AdMobRewarded.cs`, `AdMobAppOpen.cs` |
| Banner size and position mapping | `Packages/KPluginAdMob/Runtime/Utility.cs` |
| Ad unit ID catalog | `AdMobSetting.cs`, `AdMobSettingAdId.cs`, Resources asset |
| Format enum | `AdMobAdType.cs` |
| Inspectors, create menus | `Packages/KPluginAdMob/Editor/*.cs` |
| Demo UI flow | `Assets/KPlugin/Admob/Example/*.cs` |

## Version bump

1. Edit `"version"` in `Packages/KPluginAdMob/package.json` (currently `1.0.0`).
2. If a dependency version changes, edit `"com.kem.ktool"` or `"com.google.ads.mobile"` in the same file, and sync `Packages/manifest.json` when the demo project needs the same pin.
3. Tag the git revision if the release process uses tags. This repo currently has no tags.

`package.json` currently points `documentationUrl` at `README.md`, `changelogUrl` at `CHANGELOG.md`, and `licensesUrl` at `LICENSE.md`. The license file in the repo is `LICENSE`. `CHANGELOG.md` is not in the tree.

## Conventions

- Ad unit IDs live in `AdMobSetting`. Ad components store `indexAd`, not the raw ID.
- Game-facing control goes through KTool `Load` / `Show` / `Hide` / events. Google Mobile Ads calls stay inside the package.
- Keep ads as children of `AdMobManager` so `[GetComponent(InGameObject_AllChildren)]` can collect them.
- Public names stay as they are in code, including `AdMobManager.ADMOB_SCOURCE`.
- Package consumers install only `Packages/KPluginAdMob`. Keep demo scenes and demo Gradle templates out of that folder.
- Marshal GMA callbacks onto the Unity main thread with `Utility.ExecuteOnMainThread`.

## Related docs

- [Architecture](architecture.md)
- [API reference](../user/api.md)
- [README](../../README.md)
