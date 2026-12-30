public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var numCounts = new Dictionary<int, int>();

        foreach (var num in nums) {
            if (!numCounts.ContainsKey(num)) {
                numCounts[num] = 0;
            }
            numCounts[num]++;
        }

        var pq = new PriorityQueue<int, int>();

        foreach (var kvp in numCounts) {
            pq.Enqueue(kvp.Key, kvp.Value);

            if (pq.Count > k) {
                pq.Dequeue();
            }
        }

        int[] result = new int[k];
        int i = 0;

        while (pq.Count > 0) {
            var top = pq.Dequeue();
            result[i++] = top;
        }

        return result;
    }
}
