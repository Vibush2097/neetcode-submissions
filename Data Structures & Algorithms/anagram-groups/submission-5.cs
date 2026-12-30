public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();

        foreach (var s in strs) {
            var key = BuildKey(s);

            if (!groups.ContainsKey(key)) {
                groups[key] = new List<string>();
            }

            groups[key].Add(s);
        }

        return groups.Values.ToList();
    }

    private string BuildKey(string s) {
        int[] chars = new int[26];

        for (int i = 0; i < s.Length; i++) {
            int ch = s[i] - 'a';
            chars[ch]++;
        }

        StringBuilder sb = new StringBuilder("");

        for (int i = 0; i < 26; i++) {
            sb.Append($"{(char)('a' + i)}#{chars[i]}");
        }

        return sb.ToString();
    }
}
