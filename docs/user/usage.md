# Usage

This guide is for game developers who call KPlugin AdMob from C#.

Use namespaces `KPlugin.AdMob` and `KTool.Advertisement`. Drive ads through KTool methods (`Load`, `Show`, `Hide`, events). Keep Google Mobile Ads calls inside this package.

## Find ads

After init, `AdMobManager.Instance` is the live manager.

```csharp
AdMobManager manager = AdMobManager.Instance;

int rewardedCount = manager.Rewarded_Count();
AdMobRewarded byIndex = manager.Rewarded_Get(0);
AdMobRewarded byName = manager.Rewarded_Get("KPlugin_AdMob_Rewarded");
```

The same pattern exists for App Open, Banner, and Interstitial:

- `AppOpen_Count` / `AppOpen_Get`
- `Banner_Count` / `Banner_Get`
- `Interstitial_Count` / `Interstitial_Get`
- `Rewarded_Count` / `Rewarded_Get`

Each `*_Get` overload accepts an index or an ad name. Invalid lookups return `null`. Names come from **Ad Name**, or from the GameObject name when **Ad Name** is empty.

If **Set Instance** is enabled, you can also use `AdRewarded.Instance` and the matching KTool static properties after the first `Load()`.

## Manager helpers

```csharp
if (!AdMobManager.IsReady())
    return;
```

- `IsReady()` is true when the singleton exists and Google Mobile Ads init succeeded.
- `IsInitFinished()` is true when the singleton exists and init either succeeded or failed.
- `Instance.IsInit` and `Instance.IsInitFailed` report the same states on the manager object.

## Fullscreen ads

App Open, Interstitial, and Rewarded share this flow.

1. `Load()` waits until `AdMobManager.IsReady()` or `IsInitFinished()`, then requests an ad. If init finished without success, load raises `OnAdLoaded(false)`.
2. Failed loads increase a retry counter capped at 6 and delay the next attempt by `2^attempt` seconds when **Auto Reload** is on.
3. `IsReady` is true when KTool reports ready and the AdMob object reports `CanShowAd()`.
4. `Show(placement)` returns tracking. An empty placement becomes `unknown_placement`.
5. The user closes the ad. Fullscreen formats have no `Hide()`.
6. If **Auto Reload** is on, the ad loads again after hide, display failure, or load failure.
7. A loaded fullscreen ad expires after 4 hours. The component then clears `IsLoaded` and calls `Load()`.

```csharp
AdMobInterstitial interstitial = AdMobManager.Instance.Interstitial_Get(0);
interstitial.OnAdLoaded += (ad, success) =>
{
    if (success && ad.IsReady)
        ad.Show("between_levels");
};
interstitial.Load();
```

`Show` returns `IAdTracking` for App Open and Interstitial, and `IAdRewardedTracking` for Rewarded. Check `IsComplete` and `ErrorMessage` when `Show` fails immediately because the ad is not ready or is already showing.

Rewarded ads also raise `OnAdReceivedReward`:

```csharp
rewarded.OnAdReceivedReward += (ad, reward, placement) =>
{
    if (reward.IsReward)
        GrantReward(reward.Label, reward.Value);
};
```

This package maps a Google reward to `AdRewardReceived` with an empty `Label`, `IsReward` true, and `Value` equal to `Reward.Amount`.

## Banner

Banner is an ad view. It supports `Hide()`.

1. `Load()` creates the AdMob `BannerView` if needed, then loads.
2. **Auto Reload** stays on. Load failure always retries with backoff.
3. `Show(placement)` shows the view and immediately raises `OnAdDisplayed` with success. Fullscreen ads wait for the AdMob opened callback.
4. `Hide()` hides the view and raises `OnAdHidden`.
5. Full-screen content opened and closed on the banner raise `OnAdExpanded`.
6. After a scene load, the banner recreates the native view if that view is gone, then loads again.

```csharp
AdMobBanner banner = AdMobManager.Instance.Banner_Get(0);
banner.OnAdLoaded += (ad, success) =>
{
    if (success)
        banner.Show("main_menu");
};
banner.Load();

// later
banner.Hide();
```

Position updates apply after the view is created. `AdPosition.Custom` uses the Unity **Position** converted to AdMob coordinates. Size is applied when the banner view is created.

## Events

All formats raise these KTool events from `AdBase`:

| Event | When |
| --- | --- |
| `OnAdLoaded` | Load succeeded or failed |
| `OnAdDisplayed` | Show succeeded or failed |
| `OnAdHidden` | Ad closed or banner hidden |
| `OnAdClicked` | User clicked the ad |
| `OnAdRevenuePaid` | AdMob paid revenue |
| `OnAdDestroy` | `Destroy()` finished |

Banner also raises `OnAdExpanded`. Rewarded also raises `OnAdReceivedReward`. Every format also raises `OnAdImpressionRecorded`.

Revenue payloads use:

- `Source` and network name: `AdMobManager.ADMOB_SCOURCE` (`"GoogleAdMob"`)
- `CountryCode`: `AdMobManager.ADMOB_COUNTRY_CODE` (`"UnknownCountry"`)
- `Value`: AdMob `AdValue.Value` divided by `AdMobManager.VALUE_SCALE` (`1000000`)
- `Currency`: AdMob `AdValue.CurrencyCode`
- Banner placement on the revenue payload is empty. Fullscreen ads use the placement from `Show`.

## Destroy

Call `Destroy()` on the ad component when you no longer need it. Banner hides if showing, then destroys the native view. Fullscreen ads destroy the AdMob object and raise `OnAdDestroy`.

## Checklist

- OpenUPM scoped registry for `com.google` is present, and Google Mobile Ads 11.8.0 resolved.
- `AdMobSetting` exists at the Resources path and IDs are real or Google sample ad unit IDs.
- App IDs are set on `GoogleMobileAdsSettings`.
- Ads are children of `AdMobManager`.
- Consent and Google Mobile Ads init ran through KTool before you expect `IsReady`.
- You subscribed to events before `Load` if you need the first load result.
- You grant rewarded items from `OnAdReceivedReward`.
