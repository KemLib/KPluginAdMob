# KPlugin AdMob

KPlugin AdMob is a Unity package that wraps [Google AdMob](https://admob.google.com/) ads behind the KTool advertisement API. Game code talks to KTool types (`AdAppOpen`, `AdInterstitial`, `AdRewarded`, `AdBanner`) while this package drives AdMob load, show, hide, UMP consent, and callbacks.

| | |
| --- | --- |
| Package | `com.kem.kplugin.admob` |
| Version | `1.0.0` |
| Unity | `6000.6` |
| Namespace | `KPlugin.AdMob` |

## Features

- App open ads
- Interstitial ads
- Rewarded ads
- Banner ads
- UMP consent before Google Mobile Ads init

## Requirements

- Unity 6000.6
- [KTool](https://github.com/KemLib/KTool) (`com.kem.ktool` 1.0.10 or the `develop` branch used by this repo)
- [Google Mobile Ads Unity plugin](https://github.com/googleads/googleads-mobile-unity) `com.google.ads.mobile` 11.8.0. Add the OpenUPM scoped registry for `com.google` so Package Manager can resolve that dependency.
- Android or iOS for live ads. The Editor can run the demo UI with Google test ads.

## Install

1. Open **Window > Package Manager**.
2. Add a scoped registry:
   - Name: `OpenUPM`
   - URL: `https://package.openupm.com`
   - Scope: `com.google`
3. Click **+**.
4. Choose **Add package from git URL...**.
5. Add KTool first:

   `https://github.com/KemLib/KTool.git?path=/Packages/KTool#develop`

6. Then add KPlugin AdMob:

   `https://github.com/KemLib/KPluginAdMob.git?path=/Packages/KPluginAdMob`

7. Click **Add**.

To follow the latest package revision, use:

`https://github.com/KemLib/KPluginAdMob.git?path=/Packages/KPluginAdMob#develop`

`package.json` already depends on `com.google.ads.mobile` 11.8.0. After resolve, let External Dependency Manager finish Android and iOS setup.

## Quick start

1. Add the OpenUPM scoped registry for `com.google` if it is not already in the project.
2. Open **KPlugin > AdMob > Create Setting**. This creates `Assets/KPlugin/Resources/KPlugin/AdMob/AdMobSetting.asset`.
3. Set the Android and iOS App IDs from AdMob. You can edit them on the `AdMobSetting` Inspector or in `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`. **Default ID** writes Google sample App IDs.
4. For each format you use, set **Count**, then paste the Android and iOS ad unit IDs. **Default ID** writes Google sample ad unit IDs.
5. Create the scene objects:
   - **GameObject > KPlugin > Admob > Manager**
   - Child objects from **GameObject > KPlugin > Admob >** Ad AppOpen, Ad Banner, Ad Interstitial, Ad Rewarded
6. Register `AdMobManager` (and each ad if you want the first load to block startup) in the KTool init pipeline.
7. After the ad reports ready, call `Show()` on the KTool ad API. See [Usage](docs/user/usage.md).

If you opened this repository, play `Demo_InitAdMob` first. Details are in [Demo](docs/user/demo.md).

## Documentation

Start at [docs/index.md](docs/index.md).

**Package users** — integrate KPlugin AdMob into a game:

- [Getting started](docs/user/getting-started.md)
- [Configuration](docs/user/configuration.md)
- [Usage](docs/user/usage.md)
- [Demo](docs/user/demo.md)
- [API reference](docs/user/api.md)

**Repository developers** — work on this project:

- [Architecture](docs/developer/architecture.md)
- [Development](docs/developer/development.md)

## License

MIT. See [LICENSE](LICENSE).
