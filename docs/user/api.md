# API reference

This reference is for game developers who need the public runtime surface of KPlugin AdMob.

Namespace: `KPlugin.AdMob`. Ad components inherit KTool types in `KTool.Advertisement`.

## AdMobManager

`MonoBehaviour`, `KTool.Init.IIniter`.

| Member | Description |
| --- | --- |
| `ADMOB_SCOURCE` | Revenue source string `"GoogleAdMob"` |
| `ADMOB_COUNTRY_CODE` | Revenue country string `"UnknownCountry"` |
| `VALUE_SCALE` | `1000000`. Paid events divide AdMob micros by this value. |
| `Instance` | Singleton set during `InitBegin` |
| `IsInit` | Google Mobile Ads init succeeded |
| `IsInitFailed` | Consent or Google Mobile Ads init failed |
| `InitBegin()` | Creates the singleton, `DontDestroyOnLoad`, starts UMP then Google Mobile Ads init |
| `InitEnd()` | Empty |
| `IsReady()` | `Instance != null` and init succeeded |
| `IsInitFinished()` | `Instance != null` and init succeeded or failed |
| `AppOpen_Count()` / `AppOpen_Get(int)` / `AppOpen_Get(string)` | App Open ads collected from this object and children |
| `Banner_*` | Same pattern for banners |
| `Interstitial_*` | Same pattern for interstitials |
| `Rewarded_*` | Same pattern for rewarded ads |

Init updates UMP consent, shows the consent form when needed, and calls `MobileAds.Initialize` only when `CanRequestAds()` is true. Failure completes tracking with the consent error or `"Google Mobile Ads initialization failed."`.

## Shared ad members

Every format exposes `AdId`, resolved from `AdMobSetting` and **Index Ad**. Missing settings yield `""`.

Every format also exposes `OnAdImpressionRecorded`.

Inherited from KTool `AdBase`:

| Member | Description |
| --- | --- |
| `Name` | Ad Name, or the GameObject name |
| `AdType` | KTool ad type |
| `IsAutoReload` | Auto reload flag. Banner always reports true. |
| `IsLoaded` | Last load succeeded and the ad is still loaded |
| `IsDestroy` | `Destroy()` has been called |
| `IsReady` | Loaded and not showing; fullscreen formats also require `CanShowAd()` |
| `IsShow` | Currently showing |
| `Load()` | Start load or create |
| `Destroy()` | Tear down the ad |
| `OnAdLoaded` | `(AdBase source, bool isSuccess)` |
| `OnAdDisplayed` | `(AdBase source, bool isSuccess, string placement)` |
| `OnAdHidden` | `(AdBase source, string placement)` |
| `OnAdClicked` | `(AdBase source, string placement)` |
| `OnAdRevenuePaid` | `(AdBase source, AdRevenuePaid revenuePaid, string placement)` |
| `OnAdDestroy` | `(AdBase source)` |

Each ad implements `IIniter`. `InitBegin()` calls `Load()` and completes on the first `OnAdLoaded` result.

## AdMobAppOpen

Extends `AdAppOpen`.

| Member | Description |
| --- | --- |
| `Show(string placement = "")` | Returns `IAdTracking` |
| `Placement` | Placement used by the last `Show` |
| `AdAppOpen.Instance` | This component when **Set Instance** is on and `Load()` has run |

`IsReady` also requires a live `AppOpenAd` with `CanShowAd()`. Loaded ads expire after 4 hours.

## AdMobInterstitial

Extends `AdInterstitial`. Same show/tracking shape as App Open. `IsReady` also requires a live `InterstitialAd` with `CanShowAd()`. Loaded ads expire after 4 hours.

## AdMobRewarded

Extends `AdRewarded`.

| Member | Description |
| --- | --- |
| `Show(string placement = "")` | Returns `IAdRewardedTracking` |
| `OnAdReceivedReward` | `(AdRewarded source, AdRewardReceived rewardReceived, string placement)` |
| `AdRewarded.Instance` | This component when **Set Instance** is on and `Load()` has run |

`IsReady` also requires a live `RewardedAd` with `CanShowAd()`. Loaded ads expire after 4 hours.

The reward callback builds `AdRewardReceived` with `Label` `""`, `IsReward` true, and `Value` from Google `Reward.Amount`.

## AdMobBanner

Extends `AdBanner`.

| Member | Description |
| --- | --- |
| `Show(string placement = "")` | Returns `IAdBannerTracking`; raises displayed immediately on success |
| `Hide()` | Hides the AdMob banner |
| `OnAdExpanded` | `(AdBanner source, bool isExpanded, string placement)` |
| `PositionType` / `Position` | Applied to AdMob after the view exists |
| `SizeType` / `Size` | Used when the banner view is created |
| `AdBanner.Instance` | This component when **Set Instance** is on and `Load()` has run |

`IsAutoReload` always returns true. `IsReady` also requires the native banner view to still be alive.

## AdMobSetting

| Member | Description |
| --- | --- |
| `RESOURCES_PATH_FOLDER` | `"KPlugin/AdMob"` |
| `RESOURCES_PATH_FILE` | `"AdMobSetting"` |
| `Instance` | `Resources.Load` of the setting asset |
| `GetAdId(AdMobAdType, int)` | Platform ID or `""` |
| `Ad_Count(AdMobAdType)` | Array length, or 0 |
| `Ad_Get(AdMobAdType, int)` | Entry or `null` |

`Ad_Count` and `Ad_Get` handle `AppOpen`, `Banner`, `Interstitial`, and `Rewarded`.

## AdMobSettingAdId

| Member | Description |
| --- | --- |
| `AdID` | Android ID, iOS ID, or Editor fallback |

## AdMobAdType

`AppOpen`, `Banner`, `Interstitial`, `Rewarded`.

## SelectAdIdAttribute

```csharp
[SelectAdId(AdMobAdType.Rewarded)]
private int indexAd;
```

Applies to a field. The Editor drawer expects `int` or `int[]`.

## Utility

Helpers for banner layout and main-thread callbacks. Game code rarely needs these; the ad components call them.

| Member | Description |
| --- | --- |
| `DensityScreen` | Editor: `Screen.height / 800`; player: `MobileAds.Utils.GetDeviceScale()` |
| `ExecuteOnMainThread(Action)` | Runs the action through `MobileAdsEventExecutor` |
| `Unity_GetScreen()` | `Screen.width` x `Screen.height` |
| `Unity_GetSize(AdSize)` | AdMob size converted to Unity pixels |
| `Unity_GetPosition(AdPosition, Vector2)` | Preset position in Unity pixels |
| `Convert_UnityToAdMob` / `Convert_AdMobToUnity` | Scale by `DensityScreen` |
| `ConvertSize(AdSize)` | Maps KTool sizes to Google `AdSize` |
| `ConvertPosition(AdPosition)` | Maps KTool positions to Google `AdPosition` (`Mid*` becomes `Center`) |
| `Create_AdBanner(...)` | Builds a `BannerView` for preset or custom size and position |
| `AdMob_GetScreen()` | Screen size in AdMob units |
| `AdMob_GetSize(AdSize)` | AdMob size in density units |
| `AdMob_GetPosition(AdPosition, Vector2)` | Preset position in AdMob units |

KTool size mapping used by `ConvertSize` and `AdMob_GetSize`:

| KTool `AdSize` | Google size | Density size |
| --- | --- | --- |
| `Standard` | `Banner` | 320 x 50 |
| `Large` | `MediumRectangle` | 300 x 250 |
| `Medium` | `IABBanner` | 468 x 60 |
| `FullSize` / `Leaderboard` | `Leaderboard` | 728 x 90 |
| `Smart` | unused by `ConvertSize` | full width; height 32, 50, or 90 from screen height |
| `Custom` | created from Unity **Size** | converted Unity size |

Unknown `AdSize` values map to Google `Banner` and 320 x 50. Unknown `AdPosition` values map to Google `Bottom` in `ConvertPosition`, and to `(0, 0)` in `AdMob_GetPosition`.

## KTool tracking

`Show` returns tracking you can inspect immediately:

- `IAdTracking`: `IsComplete`, `ErrorMessage`, `IsDisplayed`, `IsHided`, plus displayed/hidden/clicked/revenue events
- `IAdRewardedTracking`: adds `OnAdReceivedReward`
- `IAdBannerTracking`: banner show tracking

`IsComplete` is false when `Show` fails before the ad is presented, for example `"Ad Rewarded show fail: ad not ready"`.
