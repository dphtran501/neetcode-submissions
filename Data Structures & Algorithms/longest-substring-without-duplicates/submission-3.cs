public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int longest = 0;
        HashSet<char> seen = new();
        int left = 0;
        
        for (int right = 0; right < s.Length; right++)
        {
            while (seen.Contains(s[right]))
            {
                seen.Remove(s[left]);
                left++;
            }

            seen.Add(s[right]);

            if (right - left + 1 > longest)
                longest = right - left + 1;
        }

        return longest;
    }
}
