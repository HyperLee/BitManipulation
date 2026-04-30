# 01 — 基礎理論（Fundamentals）

## 學習目標（Learning Objectives）
- 理解二進位、十進位與十六進位之間的轉換。
- 掌握有號整數的原碼、反碼、二補數三種表示法及其差異。
- 區分 C# 中 `int`（有號 32 位）與 `uint`（無號 32 位）在位元運算下的行為差異。
- 能說明溢位與符號擴充對位移運算的影響。

## 理論背景（Theory）
### 進位制
| 進位制 | 字首 | 範例 |
| --- | --- | --- |
| 二進位 (Base 2) | `0b` | `0b1010 == 10` |
| 八進位 (Base 8) | （C# 不支援字首） | — |
| 十進位 (Base 10) | 無 | `42` |
| 十六進位 (Base 16) | `0x` | `0xFF == 255` |

### 二補數（Two's complement）
.NET 的 `int` 為 32 位有號整數，採用 **二補數** 表示：
- 正數：與無號整數相同（最高位為 0）。
- 負數：將正數所有位元反轉後加 1（最高位為 1，代表 `-2^31`）。

範例：`-1` 的二進位為 `1111...1111`（32 個 1）。

### 有號 vs 無號
| 觀察點 | `int` (signed) | `uint` (unsigned) |
| --- | --- | --- |
| 範圍 | `-2^31` ~ `2^31 - 1` | `0` ~ `2^32 - 1` |
| 算術右移 (`>>`) | 保留符號位（高位補符號） | 不存在符號，等同邏輯右移 |
| 邏輯右移 (`>>>`) | 高位補 0 | 同 `>>` |

> 處理可能含 `int.MinValue` 取相反數時，務必使用 `unchecked` 或先轉為 `uint` / `long`，避免溢位例外。

## C# 範例（Examples）
```csharp
using BitManipulation.Core;

int x = -1;
Console.WriteLine(BitwiseOperators.ToBinaryString(x));        // 32 個 1
Console.WriteLine(BitwiseOperators.ArithmeticRightShift(-8, 1)); // -4
Console.WriteLine(BitwiseOperators.LogicalRightShift(-1, 1));    // int.MaxValue
```

## 複雜度分析（Complexity）
所有基礎位元運算皆為 **O(1)** 時間與 O(1) 空間。

## 常見陷阱（Pitfalls）
- 將 `int.MinValue` 直接套用 `Math.Abs` 會丟 `OverflowException`，請改用 `unchecked` 或 `long`。
- 對 `int` 使用 `>>` 並期望高位補 0：須改用 `>>>` 或先 `(uint)` 轉型。
- 位移量 `n` 若 ≥ 32，CLR 會將其與 `0x1F` 取餘；本專案 API 統一在 `n` 超出 [0, 31] 時拋例外避免歧義。

## 延伸閱讀（Further Reading）
- Wikipedia — *Two's complement*：<https://en.wikipedia.org/wiki/Two%27s_complement>
- Microsoft Docs — Bitwise and shift operators：<https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
