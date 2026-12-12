public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] letters = new int[26];

        foreach(var c in s) {
            letters[c - 'a']++;
        }

        foreach(var c in t) {
            letters[c - 'a']--;

            if (letters[c - 'a'] < 0) {
                return false;
            }
        }

        for (int i = 0; i < 26; i++) {
            if (letters[i] != 0) {
                return false;
            }
        }

        return true;
    }
}
