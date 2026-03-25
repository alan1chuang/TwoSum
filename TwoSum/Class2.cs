using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwoSum
{
    public class Class2
    {
        public int[] TwoSum(int[] nums, int target)
        {
            var numHash = new Hashtable();
            for (int i = 0; i< nums.Length; i++)
            {
                var diff = target - nums[i];
                if (numHash.ContainsKey(diff))
                {
                    return new int[] { (int)numHash[diff], i };
                }
                else
                {
                    numHash.Add(nums[i], i);
                }
                
            }




            return [];
        }
    }
}
