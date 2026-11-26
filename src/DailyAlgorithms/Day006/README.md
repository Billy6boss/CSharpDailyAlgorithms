# Day 006｜Merge Intervals（合併區間）
日期：2026-10-13｜難度：Medium｜建議時間：25～35 分鐘

## 題目
給定一組整數閉區間 `int[][] intervals`，每筆資料都是 `[start, end]`。
合併所有重疊的區間，回傳依照起點升冪排序的**新陣列**。
注意共同端點也算重疊：`[1,4]` + `[4,5]` → `[1,5]`，
但 `[1,2]` 和 `[3,4]` 不重疊。

```csharp
Day006MergeIntervals.Merge([[1,3], [2,6], [8,10], [15,18]]);
// [[1,6], [8,10], [15,18]]

Day006MergeIntervals.Merge([[1,4], [4,5]]); // [[1,5]]
Day006MergeIntervals.Merge([[1,10], [2,3]]); // [[1,10]]
Day006MergeIntervals.Merge([]);              // []
```

## 輸入契約
- 外層為 `null`：擲出 `ArgumentNullException`，參數名稱 `intervals`。
- 任一內層為 `null`、長度不是 2，或 `start > end`：擲出 `ArgumentException`。
- 空輸入應回傳空陣列。
- 不可修改輸入外層陣列或內層資料；輸出內層陣列也不能與輸入共用。
- 必須處理重複、包含、連鎖重疊、負數與極端整數。

## 挑戰
- 主題：Sorting + Greedy（排序 + 貪婪法）。
- 目標時間複雜度：**O(n log n)**。
- 目標額外空間複雜度：**O(n)**。
- 提示：讓可能重疊的區間彼此相鄰，並維護已合併區間的最右端點。
- 排序比較器不要用相減，極端 `int` 值相減可能溢位。

## 測試
本題提供 32 組資料驅動案例及 7 個額外測試（共 **39 個 xUnit 測試案例**），包括 50,000 個分離區間及 350 組隨機案例。

2026-11-26 使用者實作最新複查：**39/39 既有測試全部通過**，只比較最後一筆已合併區間後，總時間 **O(n log n)**、額外空間 **O(n)**，已達效能目標。仍有排序前取值及排序後第一筆漏驗證的缺口；最新 6 個補充直接呼叫案例中，1 個符合例外契約、5 個仍不符。可重現短案例與提示請見 [Day006Review_2026-11-26.md](../../../mentor/Day006Review_2026-11-26.md)。

```powershell
dotnet test .\CSharpDailyAlgorithms.sln --filter "FullyQualifiedName~Day006" --nologo
```

---

## 本題檔案

- **C# 練習程式**：[`Day006MergeIntervals.cs`](./Day006MergeIntervals.cs)
- **xUnit 單元測試**：[Day006MergeIntervalsTests.cs](../../../tests/DailyAlgorithms.Tests/Day006MergeIntervalsTests.cs)
- **參考解答（請完成後再看）**：[Day006MergeIntervalsReference.cs](../../../mentor/Day006MergeIntervalsReference.cs)
- **解題檢討**：[Day006Review.md](../../../mentor/Day006Review.md)
- **本次實作檢查（僅提示）**：[Day006Review_2026-11-26.md](../../../mentor/Day006Review_2026-11-26.md)
- **前次實作檢查**：[Day006Review_2026-11-25.md](../../../mentor/Day006Review_2026-11-25.md)
- **進度與測試紀錄**：[PROGRESS.md](../../../PROGRESS.md)

在 **Repository 根目錄** 執行本題測試：

```powershell
dotnet test .\CSharpDailyAlgorithms.sln --filter "FullyQualifiedName~Day006"
```

> 練習程式保留你自己的實作或 TODO；參考解答不編入 Solution。未完成 TODO 前的測試失敗屬於預期，請以實際執行結果為準。
