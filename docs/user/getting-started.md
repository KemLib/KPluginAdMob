# Getting started

This guide is for game developers who want to add KPlugin AdMob to a Unity project.

KPlugin AdMob sits on top of KTool. Your game calls the KTool ad API. This package implements that API with Google AdMob.

## 1. Install dependencies

Add the OpenUPM scoped registry, then install KTool and KPlugin AdMob from Package Manager. The git URLs are in the [README](../../README.md#install).

KPlugin AdMob depends on `com.google.ads.mobile` 11.8.0. Package Manager can resolve that package only when the project has:

- Name: `OpenUPM`
- URL: `https://package.openupm.com`
- Scope: `com.google`

This repository already has that registry in `Packages/manifest.json`. A consuming game project must add it as well.

After packages resolve, External Dependency Manager downloads the Android and iOS native libraries used by Google Mobile Ads.

## 2. Create AdMobSetting

In the Unity menu, choose **KPlugin > AdMob > Create Setting**.

The Editor creates or selects:

`Assets/KPlugin/Resources/KPlugin/AdMob/AdMobSetting.asset`

Runtime code loads that asset with:

```csharp
Resources.Load<AdMobSetting>("KPlugin/AdMob/AdMobSetting");
```

If the asset is missing, each ad reports an empty `AdId` and AdMob cannot load.

## 3. Set the App IDs and ad unit IDs

On the `AdMobSetting` Inspector:

1. Open **GoogleAd Mob Setting** and set **Android App Id** and **IOS App Id** from the AdMob console. **Default ID** writes the Google sample App IDs.
2. For each format you use, set **Count**, then paste the Android and iOS ad unit IDs. **Default ID** writes the Google sample ad unit IDs for that format.

Replace sample IDs with your production IDs before you ship. The demo asset in this repository already stores Google sample IDs.

## 4. Build the scene hierarchy

Create the manager, then create ads as children of that manager:

| Menu | GameObject | Component |
| --- | --- | --- |
| **GameObject > KPlugin > Admob > Manager** | `KPlugin_AdMob_Manager` | `AdMobManager` |
| **GameObject > KPlugin > Admob > Ad AppOpen** | `KPlugin_AdMob_AppOpen` | `AdMobAppOpen` |
| **GameObject > KPlugin > Admob > Ad Banner** | `KPlugin_AdMob_Banner` | `AdMobBanner` |
| **GameObject > KPlugin > Admob > Ad Interstitial** | `KPlugin_AdMob_Interstitial` | `AdMobInterstitial` |
| **GameObject > KPlugin > Admob > Ad Rewarded** | `KPlugin_AdMob_Rewarded` | `AdMobRewarded` |

`AdMobManager` collects ads with KTool `[GetComponent(InGameObject_AllChildren)]`. Lookup methods such as `Rewarded_Get` only see ads on the manager object and its children.

On each ad, set **Index Ad** to the matching entry in `AdMobSetting`. Enable **Set Instance** on one ad per format if game code uses `AdAppOpen.Instance`, `AdInterstitial.Instance`, `AdRewarded.Instance`, or `AdBanner.Instance`.

## 5. Initialize through KTool

`AdMobManager` implements `KTool.Init.IIniter`. Put it in a KTool `InitContainer` step so consent and Google Mobile Ads initialize before gameplay.

Each ad component also implements `IIniter`. Its `InitBegin()` calls `Load()` and completes when the first load succeeds or fails. Enable **Init Indispensable** only if startup must fail when that step fails.

Ads wait until `AdMobManager.IsReady()` or `AdMobManager.IsInitFinished()` is true before they call AdMob. Initialize the manager before, or in an earlier step than, the ads.

`AdMobManager.InitBegin()`:

1. Updates UMP consent information.
2. Shows the consent form when ads cannot be requested yet.
3. Calls `MobileAds.Initialize` only when `ConsentInformation.CanRequestAds()` is true.

If consent gathering fails, or ads still cannot be requested after the form, init tracking fails.

`AdMobManager` uses `DontDestroyOnLoad`. A second manager in a later scene destroys itself and reuses the first instance.

## 6. Show an ad

Wait until the ad is ready, then call the KTool `Show` method. Keep Google Mobile Ads calls inside this package.

```csharp
using KPlugin.AdMob;
using KTool.Advertisement;

AdMobRewarded rewarded = AdMobManager.Instance.Rewarded_Get("KPlugin_AdMob_Rewarded");
if (rewarded != null && rewarded.IsReady)
{
    IAdRewardedTracking tracking = rewarded.Show("level_complete");
    if (!tracking.IsComplete)
        Debug.LogWarning(tracking.ErrorMessage);
}
```

`Show` fails immediately if the ad is already showing or `IsReady` is false. Fullscreen ads become ready after a successful load and `CanShowAd()`. Banner `IsReady` follows the KTool base rule: loaded and not currently shown, and the native banner view is still alive.

## Next steps

- [Configuration](configuration.md) for Inspector fields
- [Usage](usage.md) for load, show, hide, and events
- [Demo](demo.md) if you are running this repository
