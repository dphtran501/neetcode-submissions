public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int i = 0;
        int j = 0;
        for (i = 0; i < nums.Length; i++)
        {
            j = Array.IndexOf(nums, target - nums[i]);
            if (j > -1 && i != j)
                break;
        }

        if (i < j)
            return new int[] {i, j};

        return new int[] {j, i};
    }
}
