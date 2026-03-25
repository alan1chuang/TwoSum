using TwoSum;

namespace TwoSumTest
{
    public class Tests
    {
        Class1 sut;
        Class2 sut2;

        [SetUp]
        public void Setup()
        {
            sut = new Class1();
            sut2 = new Class2();
        }

        [TestCase(new int[] { 2, 7, 11, 15 }, 9, new int[] {0, 1})]
        [TestCase(new int[] { 3, 2, 4 }, 6, new int[] { 1, 2 })]
        [TestCase(new int[] { 3, 3 }, 6, new int[] { 0, 1 })]
        public void Test1(int[] nums, int target, int[] expected)
        {
            var output = sut.TwoSum(nums, target);
            Assert.That(output, Is.EqualTo(expected));
        }

        [TestCase(new int[] { 2, 7, 11, 15 }, 9, new int[] { 0, 1 })]
        [TestCase(new int[] { 3, 2, 4 }, 6, new int[] { 1, 2 })]
        [TestCase(new int[] { 3, 3 }, 6, new int[] { 0, 1 })]
        public void Test2(int[] nums, int target, int[] expected)
        {
            var output = sut2.TwoSum(nums, target);
            Assert.That(output, Is.EqualTo(expected));
        }
    }
}