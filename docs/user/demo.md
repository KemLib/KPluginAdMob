# Demo

This guide is for anyone running the example scenes in this repository.

The demo lives under `Assets/KPlugin/Admob/Example`. It is outside the UPM package in `Packages/KPluginAdMob`. Installing the package from git does not add these scenes to a game project.

## Scenes

Both scenes are in Build Settings:

1. `Assets/KPlugin/Admob/Example/Demo_InitAdMob.unity`
2. `Assets/KPlugin/Admob/Example/Demo_AdMob.unity`

Play from `Demo_InitAdMob`. `ExampleAdMob.Start` on `Demo_AdMob` does not load the init scene when `AdMobManager.Instance` is null. Opening `Demo_AdMob` first leaves the panels empty.

The demo `AdMobSetting` and `GoogleMobileAdsSettings` already store Google sample App IDs and ad unit IDs. See [Configuration](configuration.md).

## Init scene

`Demo_InitAdMob` uses KTool init:

- `InitManager` with **autoInit** enabled
- `InitContainer` steps:
  1. **Init** — `AdMobManager` (`KPlugin_Admob_Manager`)
  2. **Load ad AppOpen** — App Open ad
  3. **Load ad Banner** — Banner
  4. **Load ad Inter, Reward** — Interstitial and Rewarded
- `nextSceneName`: `Demo_AdMob`
- `onEnd` calls `LoadScene.NextScene()`, which loads `Demo_AdMob`

`LoadUi` follows `InitManager.Progress` and shows a loading overlay while init runs. `AdMobManager` uses `DontDestroyOnLoad`, so the ads stay alive in the next scene.

Demo ads use **Auto Reload**, **Index Ad** 0, and **Init Indispensable** off. **Set Instance** is off on every demo ad. Panels look ads up through `AdMobManager`.

The demo manager GameObject is named `KPlugin_Admob_Manager`. The create menu uses `KPlugin_AdMob_Manager`.

## Demo scene

`Demo_AdMob` hosts `ExampleAdMob` and one panel per format, plus a log panel.

On start, the example initializes every panel from `AdMobManager` counts and names, then opens the App Open panel.

Each panel:

- Fills a dropdown from `*_Count` / `*_Get`
- Calls `Load()` when the selected ad is not loaded
- Calls `Show()` and logs tracking success or `ErrorMessage`
- Banner also calls `Hide()`
- Subscribes to `OnAdLoaded`, `OnAdDisplayed`, `OnAdClicked`, `OnAdHidden`, `OnAdRevenuePaid`, and `OnAdDestroy`
- Banner also subscribes to `OnAdExpanded`
- Rewarded also subscribes to `OnAdReceivedReward`

The log panel prints those events so you can confirm AdMob callbacks.

`OnClick_RewardedInterstitial` hides the four format panels. The package has no Rewarded Interstitial runtime.

## What the demo does not cover

- Play Mode tests
- Shipping the example scenes inside the UPM package
- Native ads and Rewarded Interstitial ads
