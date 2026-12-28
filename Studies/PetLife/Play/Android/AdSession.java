package house.suri.pet;

import android.app.Activity;
import android.os.Bundle;
import android.util.Log;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;

import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.ads.AdListener;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.AdValue;
import com.google.android.gms.ads.AdView;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.RequestConfiguration;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.interstitial.InterstitialAd;
import com.google.android.gms.ads.interstitial.InterstitialAdLoadCallback;
import com.google.android.gms.ads.rewarded.RewardedAd;
import com.google.android.gms.ads.rewarded.RewardedAdLoadCallback;
import com.google.android.ump.ConsentInformation;
import com.google.android.ump.ConsentDebugSettings;
import com.google.android.ump.ConsentRequestParameters;
import com.google.android.ump.UserMessagingPlatform;

import static house.suri.pet.Services.main;
import static house.suri.pet.Services.send;

// One generation per adult opt-in. Late callbacks must not resurrect discarded
// creatives, show ads, report impressions or grant rewards after revocation.
final class AdSession {
    private static final int EXPIRY_MS = 55 * 60 * 1000;
    private final Activity activity;
    private ConsentInformation consent;
    private boolean disposed, initialized, privacyBusy, retryConsent;
    private int generation, consentErrors;
    private final int[] failures = new int[3];
    private RewardedAd reward;
    private InterstitialAd inter;
    private int presenting;
    private final Runnable expireReward = () -> {
        reward = null;
        send("reward", 0, 0, "");
        load(generation, true);
    };
    private final Runnable expireInter = () -> {
        inter = null;
        send("inter", 0, 0, "");
        load(generation, false);
    };
    private AdView view;
    private int bannerWidth, bannerBottom, viewWidth;
    private String bannerPage = "";
    private boolean reserved, loaded, backoff;
    private int bannerGeneration;

    AdSession(Activity activity) {
        this.activity = activity;
    }

    private boolean current(int id) {
        return !disposed && id == generation && !activity.isDestroyed() && !activity.isFinishing();
    }

    void requestConsent() {
        if (disposed || privacyBusy) return;
        retryConsent = false;
        int id = ++generation;
        privacyBusy = true;
        try {
            consent = UserMessagingPlatform.getConsentInformation(activity);
            ConsentRequestParameters.Builder params = new ConsentRequestParameters.Builder()
                .setTagForUnderAgeOfConsent(false);
            // javac removes this entire branch from both signed bundle modes.
            // Run explicitly on an isolated QA emulator, never on a real profile.
            if (Units.EMULATOR_QA && "ranchu".equals(android.os.Build.HARDWARE)
                && activity.getIntent().getBooleanExtra("pet_eea_test", false)) {
                activity.getIntent().removeExtra("pet_eea_test");
                consent.reset();
                params.setConsentDebugSettings(new ConsentDebugSettings.Builder(activity)
                    .setDebugGeography(ConsentDebugSettings.DebugGeography.DEBUG_GEOGRAPHY_EEA).build());
            }
            consent.requestConsentInfoUpdate(activity, params.build(), () -> {
                if (!current(id)) return;
                try {
                    UserMessagingPlatform.loadAndShowConsentFormIfRequired(activity, err -> {
                        if (!current(id)) return;
                        if (err == null) afterConsent(id);
                        else unavailable(id, err.getErrorCode());
                    });
                } catch (RuntimeException e) { unavailable(id, -2); }
            }, err -> unavailable(id, err.getErrorCode()));
        } catch (RuntimeException e) { unavailable(id, -1); }
    }

    private void unavailable(int id, int code) {
        if (!current(id)) return;
        privacyBusy = false;
        send("consent", 0, 0, String.valueOf(code));
        // No use of stale permission, no repeated dialogs during gameplay.
        if (++consentErrors < 4) {
            main.postDelayed(() -> {
                if (!current(id)) return;
                // If connectivity returns during play, defer the retry to a
                // menu. Never interrupt a jump with a consent form.
                retryConsent = true;
                retryOnMenu();
            }, 60000L * consentErrors);
        }
    }

    private void retryOnMenu() {
        if (retryConsent && !privacyBusy && presenting == 0 && bannerWidth > 0 &&
            activity.hasWindowFocus()) requestConsent();
    }

    void privacyOptions() {
        if (disposed || privacyBusy || presenting != 0 || consent == null) return;
        retryConsent = false;
        int id = ++generation;
        clearAds();
        privacyBusy = true;
        try {
            UserMessagingPlatform.showPrivacyOptionsForm(activity, err -> {
                if (!current(id)) return;
                if (err == null) afterConsent(id);
                else unavailable(id, err.getErrorCode());
            });
        } catch (RuntimeException e) { unavailable(id, -3); }
    }

    private void afterConsent(int id) {
        privacyBusy = false;
        boolean options = consent.getPrivacyOptionsRequirementStatus() ==
            ConsentInformation.PrivacyOptionsRequirementStatus.REQUIRED;
        send("options", options ? 1 : 0, 0, "");
        if (!consent.canRequestAds()) { send("consent", 0, 0, ""); return; }
        // UMP may permit limited ads after "Do not consent". Pet Life skips
        // them, including preloads. Leave Google privacy options accessible.
        try {
            android.content.SharedPreferences tcf = activity.getSharedPreferences(
                activity.getPackageName() + "_preferences", android.content.Context.MODE_PRIVATE);
            if (AdPrivacy.blocksRequests(tcf.getInt("IABTCF_gdprApplies", -1),
                    tcf.getString("IABTCF_PurposeConsents", null),
                    tcf.getString("IABTCF_VendorConsents", null))) {
                send("consent", 0, 0, "privacy");
                return;
            }
        } catch (RuntimeException unreadable) {
            send("consent", 0, 0, "privacy");
            return;
        }
        send("consent", 1, 0, "");
        try {
            RequestConfiguration config = new RequestConfiguration.Builder()
                .setPublisherPrivacyPersonalizationState(RequestConfiguration.PublisherPrivacyPersonalizationState.DISABLED)
                .setMaxAdContentRating(RequestConfiguration.MAX_AD_CONTENT_RATING_G).build();
            MobileAds.setRequestConfiguration(config);
            MobileAds.initialize(activity.getApplicationContext(), result -> main.post(() -> {
                if (!current(id)) return;
                try {
                    if (!consent.canRequestAds()) return;
                    MobileAds.putPublisherFirstPartyIdEnabled(false);
                    initialized = true;
                    consentErrors = 0;
                    load(id, true);
                    load(id, false);
                    updateBanner();
                } catch (RuntimeException e) {
                    clearAds();
                    unavailable(id, -5);
                }
            }));
        } catch (RuntimeException e) { unavailable(id, -4); }
    }

    private static AdRequest request() {
        Bundle extras = new Bundle();
        extras.putString("npa", "1");
        return new AdRequest.Builder().addNetworkExtrasBundle(AdMobAdapter.class, extras).build();
    }

    private void load(int id, boolean rewarded) {
        if (!current(id) || !initialized || !consent.canRequestAds()) return;
        try {
            if (rewarded) {
                RewardedAd.load(activity, Units.REWARDED, request(), new RewardedAdLoadCallback() {
                    @Override public void onAdLoaded(RewardedAd ad) {
                        if (!current(id)) return;
                        reward = ad;
                        failures[0] = 0;
                        send("reward", 1, 0, "");
                        main.removeCallbacks(expireReward);
                        main.postDelayed(expireReward, EXPIRY_MS);
                    }
                    @Override public void onAdFailedToLoad(LoadAdError err) { retry(id, true, err); }
                });
            } else {
                InterstitialAd.load(activity, Units.INTERSTITIAL, request(), new InterstitialAdLoadCallback() {
                    @Override public void onAdLoaded(InterstitialAd ad) {
                        if (!current(id)) return;
                        inter = ad;
                        failures[1] = 0;
                        send("inter", 1, 0, "");
                        main.removeCallbacks(expireInter);
                        main.postDelayed(expireInter, EXPIRY_MS);
                    }
                    @Override public void onAdFailedToLoad(LoadAdError err) { retry(id, false, err); }
                });
            }
        } catch (RuntimeException e) { retry(id, rewarded, null); }
    }

    private long backoffMs(int slot) {
        int n = failures[slot] = Math.min(5, failures[slot] + 1);
        return 15000L << n;
    }

    private void retry(int id, boolean rewarded, LoadAdError error) {
        if (!current(id)) return;
        loadError(rewarded ? "rewarded" : "interstitial", error);
        send(rewarded ? "reward" : "inter", 0, 0, "");
        main.postDelayed(() -> load(id, rewarded), backoffMs(rewarded ? 0 : 1));
    }

    private static Bundle info(String format, String placement) {
        Bundle b = new Bundle();
        b.putString("type", format);
        b.putString("placement", placement);
        return b;
    }

    private void loadError(String type, LoadAdError error) {
        Bundle b = info(type, "load");
        b.putLong("code", error == null ? -1 : error.getCode());
        b.putString("error_domain", error == null ? "unknown" : error.getDomain());
        if (Units.TEST) Log.w("PetLive","load_failed " + type + " " + b.getLong("code") +
            (error == null ? "" : " " + error.getMessage()));
        Services.log("ad_load_fail", b);
    }

    // The linked AdMob app can generate ad_impression automatically. Keep
    // ad_revenue as a diagnostic event. Test impressions are never revenue.
    private void paid(int id, AdValue value, String format, String placement, String unit, ResponseInfo response) {
        if (!current(id) || value == null) return;
        if (Units.TEST) {
            Log.i("PetLive","test_paid " + format + " suppressed");
            return;
        }
        Bundle b = info(format, placement);
        b.putString("ad_unit_id", unit);
        b.putDouble("value", value.getValueMicros() / 1000000.0);
        b.putString("currency", value.getCurrencyCode());
        b.putString("precision", String.valueOf(value.getPrecisionType()));
        b.putString("ad_source", response == null ? "unknown" : response.getMediationAdapterClassName());
        Services.log("ad_revenue", b);
    }

    void show(int serial, boolean rewarded, String placement) {
        final int id = generation;
        if (!current(id) || !initialized || !consent.canRequestAds() || presenting != 0 ||
            (rewarded ? reward == null : inter == null) || !activity.hasWindowFocus()) {
            send("closed", 0, serial, "");
            // Unity consumes its ready flag before requesting the show. If
            // focus changed in transit, the cached ad is still available.
            if (current(id) && initialized && presenting == 0 && consent.canRequestAds()) {
                if (rewarded && reward != null) send("reward", 1, 0, "");
                if (!rewarded && inter != null) send("inter", 1, 0, "");
            }
            return;
        }
        presenting = serial;
        hideBanner();
        String type = rewarded ? "rewarded" : "interstitial";
        class Callback extends FullScreenContentCallback {
            boolean shown, earned;
            boolean valid() { return current(id) && presenting == serial; }
            @Override public void onAdShowedFullScreenContent() {
                if (!valid() || shown) return;
                shown = true;
                send("shown", 1, serial, type);
                Services.log("ad_show", info(type, placement));
            }
            @Override public void onAdClicked() {
                if (valid()) Services.log("ad_tap", info(type, placement));
            }
            void earn() {
                if (!valid() || earned) return;
                onAdShowedFullScreenContent();
                earned = true;
                send("earned", 1, serial, type);
            }
            void finish(boolean ok) {
                if (!valid()) return;
                presenting = 0;
                send("closed", ok && shown ? 1 : 0, serial, type);
                main.post(() -> load(id, rewarded));
            }
            @Override public void onAdFailedToShowFullScreenContent(AdError error) { finish(false); }
            @Override public void onAdDismissedFullScreenContent() { finish(true); }
        }
        Callback cb = new Callback();
        try {
            if (rewarded) {
                RewardedAd ad = reward;
                main.removeCallbacks(expireReward);
                reward = null;
                send("reward", 0, 0, "");
                ad.setFullScreenContentCallback(cb);
                ResponseInfo source = ad.getResponseInfo();
                ad.setOnPaidEventListener(v -> paid(id, v, type, placement, Units.REWARDED, source));
                ad.show(activity, item -> cb.earn());
            } else {
                InterstitialAd ad = inter;
                main.removeCallbacks(expireInter);
                inter = null;
                send("inter", 0, 0, "");
                ad.setFullScreenContentCallback(cb);
                ResponseInfo source = ad.getResponseInfo();
                ad.setOnPaidEventListener(v -> paid(id, v, type, placement, Units.INTERSTITIAL, source));
                ad.show(activity);
            }
        } catch (RuntimeException e) { cb.finish(false); }
    }

    void recover(int serial, boolean rewarded) {
        if (serial == 0 || presenting != serial || disposed) return;
        presenting = 0;
        load(generation, rewarded);
    }

    void banner(int width, int bottom, String placement, boolean hasSpace) {
        if (disposed) return;
        bannerPage = placement;
        bannerWidth = width;
        bannerBottom = Math.max(0, bottom);
        reserved = hasSpace;
        retryOnMenu();
        updateBanner();
    }

    private void hideBanner() {
        if (view == null) return;
        view.setVisibility(View.GONE);
        view.pause();
    }

    private void destroyBanner() {
        ++bannerGeneration;
        if (view != null) {
            if (view.getParent() instanceof ViewGroup) ((ViewGroup)view.getParent()).removeView(view);
            view.destroy();
        }
        view = null;
        loaded = false;
        viewWidth = 0;
    }

    private void updateBanner() {
        if (!initialized || disposed || presenting != 0 || bannerWidth <= 0 || !consent.canRequestAds()) {
            hideBanner();
            return;
        }
        if (viewWidth != 0 && viewWidth != bannerWidth) {
            destroyBanner();
            reserved = false;
            send("banner", 0, 0, "");
        }
        if (view == null && !backoff) createBanner();
        if (view == null || !loaded || !reserved) return;
        FrameLayout.LayoutParams lp = (FrameLayout.LayoutParams)view.getLayoutParams();
        if (lp.bottomMargin != bannerBottom) {
            lp.bottomMargin = bannerBottom;
            view.setLayoutParams(lp);
        }
        view.setVisibility(View.VISIBLE);
        view.resume();
    }

    private void createBanner() {
        final int id = generation;
        final int number = ++bannerGeneration;
        try {
            ViewGroup root = activity.findViewById(android.R.id.content);
            if (!(root instanceof FrameLayout)) return;
            float density = activity.getResources().getDisplayMetrics().density;
            int dp = (int)(Math.min(root.getWidth(), bannerWidth) / density);
            if (dp < 320) return;
            AdSize size = AdSize.getCurrentOrientationAnchoredAdaptiveBannerAdSize(activity, dp);
            int height = size.getHeightInPixels(activity);
            if (height <= 0 || height > root.getHeight() / 5) return;
            AdView ad = new AdView(activity);
            view = ad;
            viewWidth = bannerWidth;
            ad.setAdUnitId(Units.BANNER);
            ad.setAdSize(size);
            ad.setAdListener(new AdListener() {
                boolean valid() { return current(id) && bannerGeneration == number && view == ad; }
                @Override public void onAdLoaded() {
                    if (!valid()) return;
                    failures[2] = 0;
                    loaded = true;
                    send("banner", height, 0, "");
                    updateBanner();
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (valid()) bannerError(id, error);
                }
                @Override public void onAdImpression() {
                    if (valid()) Services.log("ad_show", info("banner", bannerPage));
                }
                @Override public void onAdClicked() {
                    if (valid()) Services.log("ad_tap", info("banner", bannerPage));
                }
            });
            ad.setOnPaidEventListener(v -> {
                if (view == ad) paid(id, v, "banner", bannerPage, Units.BANNER, ad.getResponseInfo());
            });
            FrameLayout.LayoutParams p = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.WRAP_CONTENT, ViewGroup.LayoutParams.WRAP_CONTENT,
                Gravity.CENTER_HORIZONTAL | Gravity.BOTTOM);
            p.bottomMargin = bannerBottom;
            ad.setVisibility(View.INVISIBLE);
            root.addView(ad, p);
            ad.loadAd(request());
        } catch (RuntimeException e) { bannerError(id, null); }
    }

    private void bannerError(int id, LoadAdError error) {
        loadError("banner", error);
        destroyBanner();
        backoff = true;
        reserved = false;
        send("banner", 0, 0, "");
        main.postDelayed(() -> {
            if (current(id)) {
                backoff = false;
                updateBanner();
            }
        }, backoffMs(2));
    }

    private void clearAds() {
        destroyBanner();
        main.removeCallbacks(expireReward);
        main.removeCallbacks(expireInter);
        initialized = false;
        reward = null;
        inter = null;
        backoff = false;
        reserved = false;
        send("reward", 0, 0, "");
        send("inter", 0, 0, "");
        send("banner", 0, 0, "");
    }

    void dispose() {
        disposed = true;
        ++generation;
        clearAds();
    }
}
