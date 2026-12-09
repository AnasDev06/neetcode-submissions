public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        // 1. عد تكرار كل رقم
        var freq = new Dictionary<int, int>();
        foreach (int num in nums) {
            if (freq.ContainsKey(num))
                freq[num]++;
            else
                freq[num] = 1;
        }

        // 2. Bucket Sort: الفهرس = عدد التكرارات، والقيمة = قائمة بالأرقام اللي تكررتده عدد المرات
        var buckets = new List<int>[nums.Length + 1];
        for (int i = 0; i <= nums.Length; i++) {
            buckets[i] = new List<int>();
        }

        foreach (var pair in freq) {
            buckets[pair.Value].Add(pair.Key);
        }

        // 3. جمع أكثر k رقم تكرارًا بدءًا من الأعلى تكرارًا
        var result = new List<int>();
        for (int i = nums.Length; i >= 0 && result.Count < k; i--) {
            foreach (int num in buckets[i]) {
                result.Add(num);
                if (result.Count == k) break;
            }
        }

        return result.ToArray();
    }
}