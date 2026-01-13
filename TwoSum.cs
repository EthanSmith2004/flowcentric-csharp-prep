using System.Collections.Generic;

public class TwoSumSolution
{
    public static int[] TwoSum(int[] nums, int target)
    {
        var map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int needed = target - nums[i];
            if (map.ContainsKey(needed))
                return new int[] { map[needed], i };

            map[nums[i]] = i;
        }

        return new int[] { -1, -1 };
    }
}
