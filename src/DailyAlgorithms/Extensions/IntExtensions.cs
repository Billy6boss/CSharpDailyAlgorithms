namespace DailyAlgorithms;

public static class IntExtensions
{
    /// <summary>
    /// 判斷數值是否位於閉區間 [min, max] 內，包含兩端點。
    /// </summary>
    public static bool IsInBetween(this int value, int min, int max)
    {
        return value >= min && value <= max;
    }
}
