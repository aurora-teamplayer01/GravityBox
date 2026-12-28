package house.suri.pet;

import android.app.Activity;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;

import com.google.firebase.FirebaseApp;
import com.google.firebase.analytics.FirebaseAnalytics;
import com.google.android.gms.common.GoogleApiAvailabilityLight;
import com.unity3d.player.UnityPlayer;

import org.json.JSONObject;

import java.util.EnumMap;
import java.util.Iterator;

// All mutable state belongs to the main looper. No Firebase or GMA startup
// providers are present in the merged manifest. Consent defaults to denied.
public final class Services {
    static final Handler main = new Handler(Looper.getMainLooper());
    private static FirebaseAnalytics analytics;
    private static boolean measuring;
    private static int revision;
    private static boolean preparing;
    private static final java.util.ArrayDeque<Runnable> pending = new java.util.ArrayDeque<>();
    private static AdSession ads;

    private Services() {}

    static void send(String kind, int value, int serial, String text) {
        try {
            JSONObject msg = new JSONObject();
            msg.put("kind", kind);
            msg.put("value", value);
            msg.put("serial", serial);
            msg.put("revision", revision);
            msg.put("text", text == null ? "" : text);
            if (Units.TEST) Log.i("PetLive", kind + "=" + value + " " + text + " #" + serial);
            UnityPlayer.UnitySendMessage("PetLive", "Receive", msg.toString());
        } catch (Exception ignored) {
            Log.w("PetLive","Unable to deliver service callback");
        }
    }

    public static void configure(final int token, final boolean adult, final boolean measure, final boolean advertise) {
        main.post(() -> {
            revision = token;
            if (ads != null) {
                ads.dispose();
                ads = null;
            }
            Activity activity = UnityPlayer.currentActivity;
            boolean valid = adult && activity != null && !activity.isFinishing() && !activity.isDestroyed();
            pending.clear();
            boolean enabled = valid && measure;
            boolean requestAds = valid && advertise;
            boolean wasMeasuring = measuring || preparing;
            preparing = measuring = false;
            // GMA may load the measurement library for its own ad impressions.
            // A prior opt-in can outlive the process and overrides the manifest.
            // Explicitly close collection before touching UMP/GMA in ads-only mode.
            if (analytics == null && !enabled && !requestAds) {
                send("analytics", 0, 0, "");
                return;
            }
            try {
                if (enabled && FirebaseApp.initializeApp(activity.getApplicationContext()) == null) {
                    send("analytics", 0, 0, "");
                    return;
                }
                if (analytics == null) analytics = FirebaseAnalytics.getInstance(activity.getApplicationContext());
                if (!enabled) {
                    analytics.setAnalyticsCollectionEnabled(false);
                    if (wasMeasuring) analytics.resetAnalyticsData();
                }
                preparing = enabled;
                // Wait until the measurement worker has created its components
                // before setting high-priority consent. No ID is read or exported.
                analytics.getSessionId().addOnCompleteListener(ignored -> {
                    if (revision == token) applyConsent(activity, enabled, requestAds);
                });
            } catch (RuntimeException e) {
                failedStart(e);
            }
        });
    }

    private static void failedStart(RuntimeException e) {
        preparing = measuring = false;
        pending.clear();
        send("analytics", 0, 0, "");
        Log.w("PetLive", "Services unavailable: " + e.getClass().getSimpleName());
    }

    private static void applyConsent(Activity activity, boolean enabled, boolean requestAds) {
        try {
            EnumMap<FirebaseAnalytics.ConsentType, FirebaseAnalytics.ConsentStatus> flags =
                new EnumMap<>(FirebaseAnalytics.ConsentType.class);
            for (FirebaseAnalytics.ConsentType type : FirebaseAnalytics.ConsentType.values())
                flags.put(type, FirebaseAnalytics.ConsentStatus.DENIED);
            if (enabled) flags.put(FirebaseAnalytics.ConsentType.ANALYTICS_STORAGE,
                                   FirebaseAnalytics.ConsentStatus.GRANTED);
            analytics.setConsent(flags);
            analytics.setAnalyticsCollectionEnabled(enabled);
            if (enabled) analytics.setUserProperty("build_channel", Units.TEST ? "test" : "store");
            preparing = false;
            measuring = enabled;
            send("analytics", enabled ? 1 : 0, 0, "");
            // On the legacy 20.18 image the SDK rejects even a granted
            // analytics_storage choice with ad_storage denied. Offer help in
            // Settings only. Do not grant more scopes or block gameplay.
            if (enabled) {
                try {
                    int version = GoogleApiAvailabilityLight.getInstance().getApkVersion(activity);
                    if (version > 0 && version / 1000 <= 201817) send("update", 1, 0, "");
                } catch (RuntimeException ignored) { /* This hint is optional. */ }
            }
            while (!pending.isEmpty()) pending.removeFirst().run();
            if (requestAds && !activity.isFinishing() && !activity.isDestroyed()) {
                ads = new AdSession(activity);
                ads.requestConsent();
            }
        } catch (RuntimeException e) {
            failedStart(e);
        }
    }

    public static void event(final int token, final String name, final String fields) {
        main.post(() -> {
            if (revision != token) return;
            if (preparing && pending.size() < 24) {
                pending.add(() -> event(token, name, fields));
                return;
            }
            if (!measuring) return;
            try {
                JSONObject json = new JSONObject(fields);
                Bundle values = new Bundle();
                Iterator<String> keys = json.keys();
                while (keys.hasNext()) {
                    String key = keys.next();
                    Object v = json.get(key);
                    if (v instanceof Integer || v instanceof Long) values.putLong(key, ((Number)v).longValue());
                    else if (v instanceof Number) values.putDouble(key, ((Number)v).doubleValue());
                    else if (v instanceof String) values.putString(key, (String)v);
                }
                log(name, values);
            } catch (Exception ignored) {
                Log.w("PetLive","Invalid event parameters");
            }
        });
    }

    static void log(String name, Bundle values) {
        if (!measuring) return;
        try {
            analytics.logEvent(name, values);
            if (Units.TEST) Log.i("PetLive", "event " + name);
        } catch (RuntimeException ignored) {
            Log.w("PetLive", "Event unavailable");
        }
    }

    public static void privacy(final int token) {
        main.post(() -> { if (token == revision && ads != null) ads.privacyOptions(); });
    }

    public static void banner(final int token, final int width, final int bottom, final String placement,
                              final boolean reserved) {
        main.post(() -> {
            if (token == revision && ads != null) ads.banner(width, bottom, placement, reserved);
        });
    }

    public static void show(final int token, final int serial, final boolean reward, final String placement) {
        main.post(() -> {
            if (token != revision) return;
            if (ads != null) ads.show(serial, reward, placement);
            else send("closed", 0, serial, "");
        });
    }

    public static void recover(final int token, final int serial, final boolean reward) {
        main.post(() -> {
            if (token == revision && ads != null) ads.recover(serial, reward);
        });
    }
}
