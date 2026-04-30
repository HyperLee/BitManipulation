# 03 — 實戰技巧（Bit Tricks）

## 學習目標（Learning Objectives）
- 掌握奇偶判斷、2 的冪次、變數交換、漢明重量、位元遮罩等常見模式。
- 推導每個技巧背後的數學原理。

## 理論背景（Theory）
### 奇偶判斷
`n & 1` 取最低位元；最低位為 1 即為奇數。

### 判斷 2 的冪次
2 的冪次在二進位中只有一個 1，故 `n & (n-1) == 0`；同時要求 `n > 0`，因為 `0 & -1 == 0`。

### XOR 變數交換
利用 `a ^ a == 0` 與 `a ^ 0 == a`：
```
a ^= b;  // a = a ^ b
b ^= a;  // b = b ^ (a ^ b) = a
a ^= b;  // a = (a ^ b) ^ a = b
```

### 漢明重量（Hamming Weight）
**Brian Kernighan 演算法**：每次 `n &= n - 1` 會清除最低位的 1，迭代次數即為 1 的個數，時間 O(k)。

### 位元遮罩
| 操作 | 公式 |
| --- | --- |
| 設定第 i 位 | `value | (1 << i)` |
| 清除第 i 位 | `value & ~(1 << i)` |
| 翻轉第 i 位 | `value ^ (1 << i)` |
| 取得第 i 位 | `(value >> i) & 1` |
| 取最低位 1 | `n & -n` |
| 清除最低位 1 | `n & (n - 1)` |

## C# 範例（Examples）
```csharp
using BitManipulation.Algorithms;

BitTricks.IsOdd(7);                // true
BitTricks.IsPowerOfTwo(1024);      // true
var (a, b) = BitTricks.Swap(1, 2); // a == 2, b == 1
BitTricks.HammingWeight(0b1011u);  // 3
BitTricks.SetBit(0, 3);            // 8
BitTricks.LowestSetBit(0b1010);    // 0b0010
```

## 複雜度分析（Complexity）
- `IsOdd`、`IsPowerOfTwo`、`Swap`、`Set/Clear/Toggle/GetBit`、`LowestSetBit`、`ClearLowestSetBit`：**O(1)**。
- `HammingWeight`：**O(k)**，k 為 1 的個數。

## 常見陷阱（Pitfalls）
- `IsPowerOfTwo(0)` 必須回傳 `false`，因 0 不被視為 2 的冪次。
- `n & -n` 對 `int.MinValue` 在 checked 模式會溢位，本專案以 `unchecked` 包裝。
- XOR 交換對 **同一變數** 自我交換時會清零 (`a ^= a` ⇒ 0)，使用前須確認非同一引用（值型別 tuple 不會發生）。

## 延伸閱讀（Further Reading）
- Henry S. Warren, Jr. — *Hacker's Delight (2nd Edition)*
- Microsoft Docs — `System.Numerics.BitOperations`：<https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations>
