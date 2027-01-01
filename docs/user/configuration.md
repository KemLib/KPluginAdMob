# Configuration

This guide is for game developers who need to fill KPlugin AdMob settings and Inspector fields.

## AdMobSetting

`AdMobSetting` is a `ScriptableObject` that stores ad unit IDs. Runtime loads it from any `Resources` folder at:

`KPlugin/AdMob/AdMobSetting`

The Editor menu **KPlugin > AdMob > Create Setting** writes the asset to:

`Assets/KPlugin/Resources/KPlugin/AdMob/AdMobSetting.asset`

The asset holds arrays of `AdMobSettingAdId`:

| Array | `AdMobAdType` | Used at runtime |
| --- | --- | --- |
| App Open | `AppOpen` | Yes |
| Banner | `Banner` | Yes |
| Interstitial | `Interstitial` | Yes |
| Rewarded | `Rewarded` | Yes |
| Rewarded Interstitial | none | Serialized leftover. The Inspector and `Ad_GetArray` skip this array. |

Each entry stores an Android ID and an iOS ID. `AdMobSettingAdId.AdID` returns:

- In the Editor: the Android ID if it is not empty, else the iOS ID, else `""`
- Android ID when `UNITY_ANDROID` is defined
- iOS ID when `UNITY_IOS` is defined
- Otherwise the Android ID if it is not empty, else the iOS ID, else `""`

`AdMobSetting.GetAdId(adType, index)` returns `""` when the setting asset is missing or the index is out of range.

The demo asset in this repository has one Google sample entry per supported format.

## AdMobSetting Inspector

The custom Inspector has two blocks.

### GoogleAd Mob Setting

This block edits `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`. If that asset is missing, **Create Setting** creates it.

Fields:

- Android App Id / IOS App Id, each with **Default ID**
- Enable KotlinX Coroutines Packaging Option
- Disable Optimize Initialization
- Disable Optimize Ad Loading
- User Tracking Usage Description (iOS ATT)
- User Language (read-only)

**Default ID** writes the Google sample App IDs:

- Android: `ca-app-pub-3940256099942544~3347511713`
- iOS: `ca-app-pub-3940256099942544~1458002511`

Set your production App IDs before an Android or iOS store build.

### Per-format ID lists

Each supported format has **Count**, **Show** / **Hide**, Android Id, Ios Id, and **Default ID**.

**Default ID** writes the Google sample ad unit ID for that format and platform. Empty values make `AdId` empty, so the ad cannot load.

## AdMobManager Inspector

`AdMobManager` uses the default Inspector:

| Inspector label | Role |
| --- | --- |
| Init Indispensable | Passed to KTool init tracking. If true, a failed init step fails the whole init. |
| Tag For Under Age Of Consent | Passed to UMP `ConsentRequestParameters`. |
| Test Device Ids | Non-empty IDs are copied into `RequestConfiguration.TestDeviceIds` before consent. |

## Ad component Inspector

Fullscreen ads (`AdMobAppOpen`, `AdMobInterstitial`, `AdMobRewarded`) share these fields:

| Inspector label | Role |
| --- | --- |
| Init Indispensable | Passed to KTool init tracking. If true, a failed init step fails the whole init. |
| Set Instance | Assigns this component to the KTool static `Instance` for that format. |
| Ad Name | Lookup name used by `AdMobManager.*_Get(string)`. Empty names fall back to the GameObject name. |
| Auto Reload | Reloads after load failure, display failure, hide, or the 4-hour expire. Turning it on also calls `Load()`. |
| Index Ad | Index into the matching `AdMobSetting` array. The drawer lists current ad unit IDs. |

Banner adds:

| Inspector label | Role |
| --- | --- |
| Ad Position | Custom, TopLeft, Top, TopRight, Center, BottomLeft, Bottom, BottomRight. `Custom` exposes a Unity **Position** field. |
| Ad Size | Custom, Banner, Medium Rectangle, IABBanner, Leaderboard. `Custom` exposes a Unity **Size** field. |
| Auto Reload | Always on. The Inspector shows the field disabled. |

## Set Instance

KTool exposes:

- `AdAppOpen.Instance`
- `AdInterstitial.Instance`
- `AdRewarded.Instance`
- `AdBanner.Instance`

If no KPlugin AdMob component sets the instance, KTool falls back to its demo ad objects. Enable **Set Instance** on exactly one component per format you want that static property to return.

The assignment happens on the first `Load()`, not in `Awake`.

## SelectAdId

`[SelectAdId(AdMobAdType)]` draws an int field as a popup of IDs from `AdMobSetting.Instance`. Package ad components use it on `indexAd`. You can put the same attribute on your own `int` fields. Non-int fields show an error label. If the setting asset is missing or the matching array is empty, the drawer shows **No Ad Id**.

## Platform notes

- Live fill needs an Android or iOS player. The Editor uses Google Mobile Ads placeholder ads.
- `AdMobManager` calls `MobileAds.SetiOSAppPauseOnBackground(true)` during init.
- Init fails when UMP reports that ads cannot be requested after consent gathering.
- Banner custom size and position convert Unity pixels to AdMob density units through `Utility`.
- KTool `MidLeft` and `MidRight` map to AdMob `Center`. The banner Inspector lists Center and omits MidLeft and MidRight.
