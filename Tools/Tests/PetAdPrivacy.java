package house.suri.pet;

public final class PetAdPrivacy {
    private static int checks;

    private static void check(boolean blocked, int applies, String purposes, String vendors) {
        if (AdPrivacy.blocksRequests(applies, purposes, vendors) != blocked)
            throw new AssertionError("TCF check " + checks);
        checks++;
    }

    public static void main(String[] args) {
        String noVendor = "0".repeat(754);
        String google = noVendor + "1";
        check(false, -1, null, null);
        check(false, 0, null, null);
        check(false, 0, "0", noVendor);
        check(false, 1, "10000000", google);
        check(false, 1, "1", google + "0");
        check(true, -1, "1", google);
        check(true, 2, "1", google);
        check(true, 1, "1", "1".repeat(754));
        check(true, 1, "1", noVendor + "01");
        check(true, 1, "1", noVendor + "x");
        for (String reason : new String[]{null,"","0","01","01111111","x"}) {
            check(true, 1, reason, google);
            check(true, 1, reason, null);
        }
        for (int size=0; size<755; size++) check(true,1,"1","1".repeat(size));
        System.out.println("PET_AD_PRIVACY_PASS " + checks + " checks");
    }
}
