public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        int l = 1, r = 0, m;

        for (int i = 0; i < piles.Length; i++) {
            r = Math.Max(piles[i], r);
        }

        while (l < r) {
            m = (l + r) / 2;
            int cost = Cost(piles, m);
            Console.WriteLine($"m: {m} cost: {cost}");

            if (cost > h) {
                l = m + 1;
            }
            else {
                r = m;
            }
        }

        return l;
    }

    private int Cost(int[] piles, int k) {
        int cost = 0;

        for (int i = 0; i < piles.Length; i++) {
            cost = cost + (int)Math.Ceiling((double)piles[i] / k);
        }

        return cost;
    }
}

/*
C[13] = 6
l = 14
C[19] = 6
l = 20
C[22] = 6
C[23] = 5
*/
