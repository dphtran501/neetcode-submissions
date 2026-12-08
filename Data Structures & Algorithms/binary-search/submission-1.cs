public class Solution {
    public int Search(int[] nums, int target) {
        if (nums.Length == 0)
            return -1;
        else if (nums.Length == 1) 
        {
            return nums[0] == target ? 0 : -1;
        }
        else
        {
            int midIdx = nums.Length / 2;
            if (nums[midIdx] == target)
            {
                return midIdx;
            }
            else if (nums[midIdx] < target)
            {
                int targetIdx = Search(nums[(midIdx + 1)..], target);
                return (targetIdx == -1 ? -1 : targetIdx + midIdx + 1);
            }
            else 
            {
                int targetIdx = Search(nums[..midIdx], target);
                return (targetIdx == -1 ? -1 : targetIdx);
            }
        }
    }
}
