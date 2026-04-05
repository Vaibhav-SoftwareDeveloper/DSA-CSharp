public class Solution {
    public int MaxProfit(int[] prices) {
     int MaxProfit=0; int minPrice=int.MaxValue;
     foreach(int price in prices)
     {
        if(price<minPrice)
        {
            minPrice=price;
        }
        else
        {
            int profit=price-minPrice;
            MaxProfit=Math.Max(MaxProfit,profit);
        }
     }
     return MaxProfit;
}
}
