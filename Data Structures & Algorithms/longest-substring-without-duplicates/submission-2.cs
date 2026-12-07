public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int longest = 0;
        string longestSubstring = "";
        foreach(char c in s)
        {
            int idx = longestSubstring.IndexOf(c);
            if (idx > -1)
            {
                longestSubstring = longestSubstring.Substring(idx + 1) + c;
            }
            else
            {
                longestSubstring += c;
            }

            if (longestSubstring.Length > longest)
            {
                longest = longestSubstring.Length;
            }
        }
        return longest;
    }
}
