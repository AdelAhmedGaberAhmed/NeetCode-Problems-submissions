public class Solution {
    public int[] TopKFrequent(int[] nums, int k)
    {
        Dictionary<int,int> freq = new Dictionary<int, int>();

        for (int i = 0 ; i < nums.Length ; i++)
        {
            freq[nums[i]] = freq.GetValueOrDefault(nums[i])+1 ;
        }


        // Convert to a list of pairs and sort by frequency (Value) instead of Key
        var sortedList = new List<KeyValuePair<int, int>>(freq);
        sortedList.Sort((a, b) => a.Value.CompareTo(b.Value));

        int [] arr = new int[k];
        int index = 0 ;
        for (int j = sortedList.Count-1 ; j >= sortedList.Count- k ; j--)
        {
            arr[index] = sortedList[j].Key;
            index++;
        }
        return arr;
        
    }
}
