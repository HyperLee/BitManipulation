# 05 — LeetCode 精選 15 題

## 學習目標（Learning Objectives）
- 在 LeetCode 題目中辨識並套用位元運算優化。
- 對每題建立「題意 → 思路 → 公式 → 程式 → 複雜度 → 陷阱」六步分析框架。

## 理論背景（Theory）
位元運算之所以能在演算法中發揮威力，主要源於三大特性：
1. **常數時間運算**：CPU 對單一機器字 (word) 的 AND / OR / XOR / 位移皆為 1 cycle。
2. **代數性質**：XOR 滿足交換律、結合律與自反性 (`a ^ a == 0`)。
3. **空間壓縮**：以位元為單位儲存布林狀態，可將 32 個布林壓入一個 `int`。

## 題目對照表（Examples）

| # | 題號 | 難度 | 對應檔案 | 核心技巧 |
| - | ---- | ---- | -------- | -------- |
| 1 | 136 | Easy | `Solution0136.cs` | 全 XOR |
| 2 | 137 | Medium | `Solution0137.cs` | 位元計數 mod 3 |
| 3 | 260 | Medium | `Solution0260.cs` | XOR + 最低位 1 分組 |
| 4 | 191 | Easy | `Solution0191.cs` | Brian Kernighan |
| 5 | 231 | Easy | `Solution0231.cs` | `n & (n-1) == 0` |
| 6 | 338 | Easy | `Solution0338.cs` | DP：`dp[i] = dp[i>>1] + (i & 1)` |
| 7 | 389 | Easy | `Solution0389.cs` | XOR 累加字元 |
| 8 | 371 | Medium | `Solution0371.cs` | XOR + 進位 |
| 9 | 461 | Easy | `Solution0461.cs` | `HammingWeight(x ^ y)` |
| 10 | 477 | Medium | `Solution0477.cs` | 對每位元計數貢獻 |
| 11 | 201 | Medium | `Solution0201.cs` | 共同前綴 |
| 12 | 693 | Easy | `Solution0693.cs` | `(x & (x+1)) == 0` |
| 13 | 762 | Easy | `Solution0762.cs` | popcount + 質數遮罩 |
| 14 | 1009 | Easy | `Solution1009.cs` | 取最高位後建構遮罩 |
| 15 | 78 | Medium | `Solution0078.cs` | 子集位元枚舉 |

## 解題模板

### 模板 A：XOR 抵消
```csharp
int xor = 0;
foreach (int n in nums) xor ^= n;
```

### 模板 B：popcount（Brian Kernighan）
```csharp
int count = 0;
while (n != 0) { n &= n - 1; count++; }
```

### 模板 C：子集枚舉
```csharp
int total = 1 << n;
for (int mask = 0; mask < total; mask++)
{
    for (int i = 0; i < n; i++)
        if ((mask & (1 << i)) != 0) /* 處理 nums[i] */ ;
}
```

## 複雜度對照
| 題號 | 時間 | 空間 |
| --- | --- | --- |
| 136 / 137 / 191 / 231 / 461 / 693 / 1009 | O(n) 或 O(1) | O(1) |
| 260 / 338 / 389 / 371 / 477 / 201 / 762 | O(n) 或 O(log n) | O(1) 或 O(n) |
| 78 | O(n · 2^n) | O(n · 2^n) |

## 常見陷阱（Pitfalls）
- 371 不可使用 `+` / `-`，且須以 `unchecked` 包裝避免 .NET 在 checked 模式下溢位。
- 201 直接以迴圈 AND 會 TLE，必須用「共同前綴」優化。
- 762 題目限制 `right ≤ 10^6`，popcount 最大 19，因此質數遮罩只需涵蓋 [2, 19]。
- 1009 在 `n == 0` 時須回傳 1（不是 0）。
- 260 的回傳順序不固定，測試時需排序後比較。

## 延伸閱讀（Further Reading）
- LeetCode — Bit Manipulation tag：<https://leetcode.com/tag/bit-manipulation/>
- Microsoft Docs — `System.Numerics.BitOperations`：<https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations>
