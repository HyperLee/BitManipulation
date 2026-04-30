# 04 — 進階位元演算法（Advanced Algorithms）

## 學習目標（Learning Objectives）
- 掌握 Single Number 系列三個經典變化的位元解法。
- 學會以位元枚舉（bitmask enumeration）產生子集。
- 推導格雷碼公式 `i ^ (i >> 1)`。
- 認識 Bit Compression 與 64 位限制。

## 理論背景（Theory）
### Single Number I（136）
`a ^ a == 0`，全 XOR 後留下唯一只出現一次的數，O(n) 時間 O(1) 空間。

### Single Number II（137）
每位元出現次數對 3 取餘，使用 `ones`、`twos` 兩變數模擬 3 進位狀態機：
```
ones = (ones ^ n) & ~twos;
twos = (twos ^ n) & ~ones;
```

### Single Number III（260）
全 XOR 得 `a ^ b`，取最低位 1 (`xor & -xor`) 將陣列依該位元分組，分別 XOR 即得 `a` 與 `b`。

### Subsets（位元枚舉）
長度 `n` 共有 `2^n` 個子集，以 0 ~ `2^n - 1` 的每個 mask 對應一個子集。

### Gray Code
反射格雷碼：`G(i) = i ^ (i >> 1)`，相鄰碼差恰一位。

### Bit Compression
將 64 個布林值壓縮為一個 `long`，常用於狀態壓縮 DP。

## C# 範例（Examples）
```csharp
using BitManipulation.Algorithms;

AdvancedBitAlgorithms.SingleNumber([4, 1, 2, 1, 2]);          // 4
AdvancedBitAlgorithms.SingleNumberII([0, 1, 0, 1, 0, 1, 99]); // 99
AdvancedBitAlgorithms.SingleNumberIII([1, 2, 1, 3, 2, 5]);    // [3, 5]
AdvancedBitAlgorithms.Subsets([1, 2, 3]);                     // 8 個子集
AdvancedBitAlgorithms.GrayCode(2);                            // [0, 1, 3, 2]
AdvancedBitAlgorithms.Compress([true, false, true]);          // 0b101
```

## 複雜度分析（Complexity）
| 演算法 | 時間 | 空間 |
| --- | --- | --- |
| SingleNumber | O(n) | O(1) |
| SingleNumberII | O(n) | O(1) |
| SingleNumberIII | O(n) | O(1) |
| Subsets | O(n · 2^n) | O(n · 2^n) |
| GrayCode | O(2^n) | O(2^n) |
| Compress | O(k) | O(1)，k ≤ 64 |

## 常見陷阱（Pitfalls）
- `Subsets` 受限於 `2^n` 增長，本專案上限為 20。
- `GrayCode` 參數 `n` 過大時 `1 << n` 會溢位，本專案上限為 16。
- `Compress` 超過 64 位元拋 `ArgumentException`。
- `SingleNumberIII` 在計算 `xor & -xor` 時，若所有元素相同會導致 `xor == 0`，本專案要求至少兩個唯一元素，呼叫者須確保前提。

## 延伸閱讀（Further Reading）
- Wikipedia — *Gray code*：<https://en.wikipedia.org/wiki/Gray_code>
- LeetCode — Single Number 系列：<https://leetcode.com/tag/bit-manipulation/>
