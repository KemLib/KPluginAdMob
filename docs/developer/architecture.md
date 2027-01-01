# Architecture

This document is for developers who maintain KPlugin AdMob or need to change package behavior.

## Repository layout

| Path | Role |
| --- | --- |
| `Packages/KPluginAdMob` | UPM package: runtime, Editor, `package.json` |
| `Assets/KPlugin/Admob/Example` | Demo scenes and UI. Outside the package. |
| `Assets/KPlugin/Resources/KPlugin/AdMob/AdMobSetting.asset` | Demo setting loaded at runtime |
| `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` | Demo Google App IDs and GMA flags |
| `Assets/Plugins/Android` | Gradle templates patched by External Dependency Manager for the demo project |
| `Packages/manifest.json` | OpenUPM scoped registry for `com.google`, KTool git dependency, Google Mobile Ads 11.8.0 |

This Unity project embeds the package as `file:KPluginAdMob`. Consumers outside the repo install `https://github.com/KemLib/KPluginAdMob.git?path=/Packages/KPluginAdMob`.

`package.json`:

- name `com.kem.kplugin.admob`
- version `1.0.0`
- Unity `6000.6`
- dependency `com.kem.ktool` `1.0.10`
- dependency `com.google.ads.mobile` `11.8.0`

Google Mobile Ads is a UPM dependency. Native `.aar` and `.xcframework` files come from that package and External Dependency Manager. This repository does not vendor the Google Mobile Ads plugin under `Assets/`.

## Assemblies

**KPluginAdMob** (`Runtime/Assembly_KPluginAdMob.asmdef`)

- References `AssemblyKTool`
- Runtime
- Google Mobile Ads types resolve through the GMA package auto-reference

**KPluginAdMobEditor** (`Editor/Assembly_KPluginAdMobEditor.asmdef`)

- Editor platform
- References `AssemblyKTool`, `AssemblyKToolEditor`, `KPluginAdMob`

## Runtime types

All runtime types live in namespace `KPlugin.AdMob`.

```
AdMobManager          IIniter, owns UMP + GMA init, looks up child ads
AdMobAppOpen          AdAppOpen + IIniter
AdMobInterstitial     AdInterstitial + IIniter
AdMobRewarded         AdRewarded + IIniter
AdMobBanner           AdBanner + IIniter
AdMobSetting          Resources ScriptableObject of ad unit IDs
AdMobSettingAdId      Android/iOS ID pair
AdMobAdType           Format enum used by settings and SelectAdId
SelectAdIdAttribute   Inspector popup for ad ID index
Utility               Unity <-> AdMob layout conversion, main-thread marshal
```

KTool supplies init (`IIniter`, `InitTrackingSource`), cron waits and retries (`CronObject`), advertisement bases, and the `[GetComponent]` attribute that fills the manager's ad arrays.

## Init flow

```mermaid
flowchart TD
  initManager[KTool InitManager]
  adMobManager[AdMobManager.InitBegin]
  umpUpdate[ConsentInformation.Update]
  umpForm[ConsentForm.LoadAndShowConsentFormIfRequired]
  canRequest{CanRequestAds}
  gmaInit[MobileAds.Initialize]
  ready[AdMobManager.IsReady]
  adInit[Ad.InitBegin / Load]
  waitReady[Wait until manager ready or init finished]
  gmaLoad[GMA Load or Create BannerView]
  initManager --> adMobManager
  adMobManager --> umpUpdate
  umpUpdate --> canRequest
  canRequest -->|yes| gmaInit
  canRequest -->|no| umpForm
  umpForm --> canRequest
  gmaInit --> ready
  initManager --> adInit
  adInit --> waitReady
  waitReady --> gmaLoad
  ready --> waitReady
```

`AdMobManager.InitBegin`:

1. First instance becomes the singleton and is marked `DontDestroyOnLoad`.
2. A duplicate manager destroys itself and returns the original tracking object, success, or fail.
3. Sets `MobileAds.SetiOSAppPauseOnBackground(true)` and applies `testDeviceIds`.
4. Calls `ConsentInformation.Update` with `TagForUnderAgeOfConsent`.
5. If ads still cannot be requested, shows the UMP form when required.
6. Calls `MobileAds.Initialize` only when `ConsentInformation.CanRequestAds()` is true.
7. Success sets `IsInit` and completes tracking.
8. Consent failure, a remaining `CanRequestAds()` false, or a null `InitializationStatus` sets `IsInitFailed` and completes tracking with fail.

Each ad `Load()` waits on `AdMobManager.IsReady()` or `IsInitFinished()` before calling Google Mobile Ads. If init finished without success, the ad raises `OnAdLoaded(false)`. Fullscreen ads apply exponential backoff after load failure when auto reload is on. Banner always retries load failure.

## Google Mobile Ads callback mapping

Each ad registers GMA events, then pushes KTool events on the main thread through `Utility.ExecuteOnMainThread`.

| GMA callback | KTool event |
| --- | --- |
| Loaded | `OnAdLoaded(true)` |
| Load failed | `OnAdLoaded(false)` |
| Full screen content opened | `OnAdDisplayed(true)` on fullscreen ads; `OnAdExpanded(true)` on banner |
| Full screen content failed | `OnAdDisplayed(false)` |
| Full screen content closed | `OnAdHidden` on fullscreen ads; `OnAdExpanded(false)` on banner |
| Clicked | `OnAdClicked` |
| Paid | `OnAdRevenuePaid` with source `ADMOB_SCOURCE`, country `ADMOB_COUNTRY_CODE`, value `/ VALUE_SCALE` |
| Impression recorded | `OnAdImpressionRecorded` |
| Rewarded user earned reward | `OnAdReceivedReward` |

Banner `Show` calls `PushEvent_Displayed(true)` immediately after `BannerView.Show()`. Fullscreen formats wait for the opened callback.

Fullscreen ads expire 4 hours after a successful load. Banner recreates the native view after a scene load if the view is gone.

`Destroy()` unregisters callbacks and destroys the GMA object.

On quit and destroy in the Editor, the manager destroys child ads, then removes leftover `AdBehaviour` placeholder objects so scene close stays clean.

## Settings load

`AdMobSetting.Instance` lazy-loads `Resources.Load<AdMobSetting>("KPlugin/AdMob/AdMobSetting")`. Ads resolve `AdId` on each read through `GetAdId(type, indexAd)`.

`AdMobSettingAdId.AdID` is compile-time platform switched: Editor fallback, Android, iOS, else Android then iOS.

`rewardedInterstitialIds` remains serialized on `AdMobSetting`. `Ad_GetArray` returns null for any type outside the four supported formats. The setting Inspector draws App Open, Banner, Interstitial, and Rewarded only.

## Editor tools

| Menu or Inspector | File | Behavior |
| --- | --- | --- |
| **KPlugin > AdMob > Create Setting** | `CreateAdmobSetting.cs` | Creates the Resources asset if missing and selects it |
| **GameObject > KPlugin > Admob > ...** | `CreateGameObject.cs` | Creates the named GameObject, adds the component, parents to the selection |
| `AdMobSetting` Inspector | `AdMobSettingEditor.cs` | Google Mobile Ads settings block plus four ID lists |
| Google AdMob block | `GoogleAdMobSettingEditor.cs` | Edits `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` |
| Ad Inspectors | `AdMob*Editor.cs` | Init, instance, name, auto reload, index; banner position and size |
| `SelectAdId` drawer | `SelectAdIdDrawer.cs` | Popup of IDs from `AdMobSetting.Instance` |

There is no `[CreateAssetMenu]` on `AdMobSetting`. Creation goes through the KPlugin menu.

## Demo init

`Demo_InitAdMob` runs KTool `InitManager` with `autoInit`. The container initializes the manager, then App Open, then Banner, then Interstitial and Rewarded, then loads `Demo_AdMob`. See [Demo](../user/demo.md).
