package house.suri.pet;

// An additional veto, never a substitute for the adult choice or UMP.
// Google Advertising Products is vendor 755 in the IAB Global Vendor List.
final class AdPrivacy {
    private static final int GOOGLE = 755;

    private AdPrivacy() {}

    static boolean blocksRequests(int applies, String purposes, String vendors) {
        if (applies == 0) return false;
        if (applies == -1 && purposes == null && vendors == null) return false;
        return applies != 1 || purposes == null || !purposes.startsWith("1") ||
            vendors == null || vendors.length() < GOOGLE || vendors.charAt(GOOGLE - 1) != '1';
    }
}
