public class Solution {
    public int MaxProfit(int[] prices) 
    {
        int profit = 0 ;
        int minPrice = prices[0];

        for (int i = 1 ; i < prices.Length  ; i++)
        {
            if(prices[i] < minPrice)
            {
                minPrice = prices[i];
            }
            else
            {
                profit = Math.Max(profit , prices[i] - minPrice);
            }
        }
        return profit;
       
    }
}
