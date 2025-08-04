namespace Assignment_5._1._3
{
    //Given an integer array nums, return true if any value appears at least twice in the array,
    //and return false if every element is distinct.
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums1 = { 1, 2, 3, 4 };
            int[] nums2 = { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 };
            PrintArray(nums1);
            Console.WriteLine($"Output: {CheckElementsInArray(nums1)}");
            PrintArray(nums2);
            Console.WriteLine($"Output: {CheckElementsInArray(nums2)}");

        }
        static bool CheckElementsInArray(int[] input)
        {
            Dictionary<int, int> countDictionary = new();
            foreach (int element in input)
            {
                if (countDictionary.ContainsKey(element))
                {
                    return true;
                }
                else
                {
                    countDictionary.Add(element, 1);
                }
            }
            return false;
        }

        static void PrintArray(int[] arr)
        {
            Console.Write("Input: [ ");
            foreach(int element in arr)
            { 
                Console.Write(element + " "); 
            }
            Console.WriteLine("]");
        }
    }
}
