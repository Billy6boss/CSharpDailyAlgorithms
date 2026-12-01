namespace DailyAlgorithms;

/// <summary>
/// Day 006: Merge Intervals / 合併區間。
/// </summary>
public static class Day006MergeIntervals
{
    /// <summary>
    /// 將重疊的閉區間 [start, end] 合併，依起點遞增回傳。
    /// 相同端點算重疊，例如 [1,4] + [4,5] = [1,5]。
    /// null 外層陣列擲出 ArgumentNullException；
    /// 內層為 null、長度不是 2 或 start > end 擲出 ArgumentException。
    /// 不得修改輸入（包括內層陣列）；輸出不可共用輸入的內層陣列。
    /// 挑戰：O(n log n) 時間、O(n) 額外空間。
    /// </summary>
    /// <exception cref="ArgumentNullException"></exception>
    public static int[][] Merge(int[][] intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);
        if (intervals.Length <= 0)
        {
            return intervals;
        }
        
        if (intervals[0] is null || intervals[0].Length != 2  || intervals.Any(x => x is null))
        {
            throw new ArgumentException();
        }
        
        var ordersByFirst = intervals.OrderBy(x => x[0]).ToArray();
        if (intervals[0][0] > intervals[0][1] || intervals[0].Length != 2)
        {
            throw new ArgumentException();
        }
        

        var ans = new List<int[]> { ordersByFirst[0].ToArray() };
        var targetAns = 0;

        for (int x = 1; x < ordersByFirst.Length; x++)
        {
            var item = ordersByFirst[x];
            if (item is null || item.Length != 2 || item[0] > item[1])
            {
                throw new ArgumentException();
            }

            var ansItem = ans[targetAns];

            if (item[0].IsInBetween(ansItem[0], ansItem[1]) == false)
            {
                ans.Add([item[0], item[1]]);
                targetAns++;
            }
            else
            {
                if (item[0] <= ansItem[0])
                {
                    ansItem[0] = item[0];
                }

                if (item[1] >= ansItem[1])
                {
                    ansItem[1] = item[1];
                }
            }
        }

        return [.. ans];
    }
}