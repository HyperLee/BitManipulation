# 02 — 六大位元運算子（Operators）

## 學習目標（Learning Objectives）
- 熟悉 C# 中的六大位元運算子：`&`、`|`、`^`、`~`、`<<`、`>>`、`>>>`。
- 掌握每個運算子的真值表。
- 能在 `BitManipulation.Core.BitwiseOperators` 中找到對應 API 並繪製二進位視覺化。

## 理論背景（Theory）
### 真值表
| a | b | a & b | a \| b | a ^ b | ~a |
| - | - | ----- | ------ | ----- | -- |
| 0 | 0 | 0 | 0 | 0 | 1 |
| 0 | 1 | 0 | 1 | 1 | — |
| 1 | 0 | 0 | 1 | 1 | 0 |
| 1 | 1 | 1 | 1 | 0 | — |

### 位移運算子
| 運算子 | 名稱 | 行為 |
| --- | --- | --- |
| `a << n` | 左移 | 高位丟棄，低位補 0；等同 `a * 2^n`（不考慮溢位） |
| `a >> n` | 算術右移 | 低位丟棄，高位補符號位；等同 `floor(a / 2^n)` |
| `a >>> n` | 邏輯右移 | 低位丟棄，高位補 0（C# 11+） |

## C# 範例（Examples）
```csharp
using BitManipulation.Core;

BitwiseOperators.And(0b1100, 0b1010);  // 0b1000
BitwiseOperators.Or(0b1100, 0b1010);   // 0b1110
BitwiseOperators.Xor(0b1100, 0b1010);  // 0b0110
BitwiseOperators.Not(0);               // -1
BitwiseOperators.LeftShift(1, 3);      // 8
BitwiseOperators.ArithmeticRightShift(-8, 1); // -4
BitwiseOperators.LogicalRightShift(-1, 1);    // int.MaxValue
```

### 視覺化
```
a    = 00000000 00000000 00000000 00001100
b    = 00000000 00000000 00000000 00001010
AND  = 00000000 00000000 00000000 00001000
OR   = 00000000 00000000 00000000 00001110
XOR  = 00000000 00000000 00000000 00000110
```

## 複雜度分析（Complexity）
所有位元運算 O(1)。

## 常見陷阱（Pitfalls）
- 位移量超出 [0, 31] 在 CLR 預設會被截斷（`n & 0x1F`），本專案統一拋 `ArgumentOutOfRangeException`。
- `~a` 與 `-a` 不同：`~a == -a - 1`（二補數性質）。
- 對 `bool` 使用 `&` / `|` 會直接執行（非短路），請使用 `&&` / `||`。

## 延伸閱讀（Further Reading）
- Microsoft Docs — Bitwise and shift operators：<https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
- Wikipedia — *Bitwise operation*：<https://en.wikipedia.org/wiki/Bitwise_operation>
