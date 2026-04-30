# BitManipulation

以 **C# 14 / .NET 10** 為基礎，聚焦於位元運算學習與實戰的 Console + 類別庫專案。涵蓋六大運算子、實戰技巧、進階演算法與 15 題精選 LeetCode 題庫，搭配完整 xUnit 單元測試與教學文件。

## 特色（Features）
- ✅ **完整位元運算 API**：六大運算子、十大實戰技巧、六大進階演算法。
- ✅ **15 題 LeetCode 解法**：含官方範例測試案例對應。
- ✅ **互動式 Console UI**：依分類選單操作，含二進位視覺化輸出。
- ✅ **xUnit 測試覆蓋率 100%**（核心類別庫，行/分支覆蓋率均達標）。
- ✅ **教學文件完整**：基礎理論 → 運算子 → 技巧 → 進階 → LeetCode。
- ✅ **`TreatWarningsAsErrors` 0 警告**：強型別、Nullable 啟用、XML doc 全覆蓋。

## 快速開始（Quick Start）
```bash
git clone <repo>
cd BitManipulation
dotnet build
dotnet run --project BitManipulation
dotnet test
```

## 目錄結構
```
BitManipulation.sln
├── BitManipulation/                  # 主專案（Console + 類別庫）
│   ├── BitManipulation.csproj
│   ├── Program.cs
│   ├── Core/
│   │   └── BitwiseOperators.cs
│   ├── Algorithms/
│   │   ├── BitTricks.cs
│   │   └── AdvancedBitAlgorithms.cs
│   ├── LeetCode/
│   │   └── Solution{XXXX}.cs         # 15 題
│   └── UI/
│       ├── MenuRunner.cs
│       └── ConsoleHelper.cs
├── BitManipulation.Tests/            # xUnit 測試專案
│   ├── Core/
│   ├── Algorithms/
│   └── LeetCode/
├── docs/
│   ├── 01-fundamentals.md
│   ├── 02-operators.md
│   ├── 03-tricks.md
│   ├── 04-advanced.md
│   └── 05-leetcode.md
└── README.md
```

## 執行範例
```
============================================
  BitManipulation 位元運算示範
============================================
  [1] 核心運算子（Bitwise Operators）
  [2] 實戰技巧（Bit Tricks）
  [3] 進階演算法（Advanced Algorithms）
  [4] LeetCode 題集
  [0] 離開
--------------------------------------------
請選擇：1
...
a    = 00000000000000000000000000001100 (12)
b    = 00000000000000000000000000001010 (10)
AND  = 00000000000000000000000000001000 (8)
```

## 學習路徑（Learning Path）
建議依序閱讀 [`docs/01-fundamentals.md`](docs/01-fundamentals.md) → [`02-operators.md`](docs/02-operators.md) → [`03-tricks.md`](docs/03-tricks.md) → [`04-advanced.md`](docs/04-advanced.md) → [`05-leetcode.md`](docs/05-leetcode.md)。

## 貢獻指南（Contributing）
- **分支策略**：`main` 為穩定分支；功能開發於 `feature/<topic>` 分支。
- **Commit 規範**：建議使用 [Conventional Commits](https://www.conventionalcommits.org/)，例如 `feat(core): add LogicalRightShift`。
- **PR 檢查清單**：
  - [ ] `dotnet build -c Release` 0 警告 0 錯誤
  - [ ] `dotnet test` 全綠燈
  - [ ] 新增 / 變更 API 已附 XML doc 與單元測試
  - [ ] 規格書（`.github/prompts/BitManipulation.prompt.md`）已同步更新

## 授權（License）
MIT License。

## 參考資料
- Wikipedia — [Bitwise operation](https://en.wikipedia.org/wiki/Bitwise_operation)、[Two's complement](https://en.wikipedia.org/wiki/Two%27s_complement)、[Gray code](https://en.wikipedia.org/wiki/Gray_code)
- Henry S. Warren, Jr. — *Hacker's Delight (2nd Edition)*
- LeetCode — [Bit Manipulation tag](https://leetcode.com/tag/bit-manipulation/)
- Microsoft Docs — [`System.Numerics.BitOperations`](https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations)、[Bitwise and shift operators](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators)
