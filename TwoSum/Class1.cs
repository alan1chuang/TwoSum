using System.Numerics;

namespace TwoSum
{
    public class Class1
    {
        public int[] TwoSum(int[] nums, int target)
        {
            int[] result = new int[2];
            for(int i = 0; i<nums.Length; i++)
            {
                if (nums[i] > target)
                {
                    break;
                }
                for(int j = 0; j<nums.Length; j++)
                {
                    if(i== j)
                    {
                        continue;
                    }
                    else if (nums[j] > target)
                    {
                        continue;
                    }
                    else if(nums[i] + nums[j] == target) 
                    {
                        result[0] = i;
                        result[1] = j;
                        return result;
                    }
                }
            }

            return result;
        }
    }
}
