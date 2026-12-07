public class Solution {
    public bool hasDuplicate(int[] nums) {
        if (nums.Length <= 1)
            return false;

        HashSet<int> foundNums = new HashSet<int>();
        foreach (int i in nums)
        {
            if (foundNums.Contains(i))
                return true;

            foundNums.Add(i);
        }

        return false;
    }
}