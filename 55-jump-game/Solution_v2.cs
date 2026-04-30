public class Solution_v2
{
    public bool CanJump(int[] nums)
    {
        var maxReach = nums[0];
        for(int i=1; i < nums.Length; i++)
        {
            if(i > maxReach)
            {
                return false;
            }
            maxReach = Math.Max(nums[i] + i, maxReach);
        }

        return true;
    }
}