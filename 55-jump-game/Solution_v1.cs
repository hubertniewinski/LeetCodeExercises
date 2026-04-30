public class Solution_v1
{
    private HashSet<int> _jumps = new HashSet<int>();

    public bool CanJump(int[] nums)
    {
        return Jump(0, nums);
    }

    private bool Jump(int index, int[] nums)
    {
        if (index == nums.Length - 1)
        {
            return true;
        }

        _jumps.Add(index);

        for (var i = nums[index]; i > 0; i--)
        {
            if (index + i < nums.Length && !_jumps.Contains(index + i) && Jump(index + i, nums))
            {
                return true;
            }
        }

        return false;
    }
}