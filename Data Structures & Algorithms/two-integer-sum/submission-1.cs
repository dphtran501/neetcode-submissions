public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> seenNums = new();
        for(int i = 0; i < nums.Length; i++)
        {
            int diff = target - nums[i];
            if (seenNums.TryGetValue(diff, out var j))
            {
                return [j, i];
            }

            seenNums.Add(nums[i], i);
        }

        return new int[] {0, 0};
    }
}
