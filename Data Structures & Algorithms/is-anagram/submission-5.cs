public class Solution {
    public bool IsAnagram(string s, string t) {
        var dict_s = new Dictionary<int, int>();

        foreach (var c in s) {
            int key = c - 'a';
            if (!dict_s.ContainsKey(key)) {
                dict_s[key] = 1;
            }
            else {
                dict_s[key]++;
            }
        }

        foreach (var c in t) {
            int key = c - 'a';
            if (!dict_s.ContainsKey(key)) {
                return false;
            }

            dict_s[key]--;
        }

        foreach (var kvp in dict_s) {
            if (kvp.Value != 0) {
                return false;
            }
        }

        return true;
    }
}
