namespace BitManipulation.Algorithms;

/// <summary>
/// 進階位元演算法：Single Number 系列、Subsets 枚舉、Gray Code、Bit Compression。
/// </summary>
public static class AdvancedBitAlgorithms
{
    private const int MaxSubsetsLength = 20;
    private const int MaxCompressBits = 64;

    /// <summary>
    /// LeetCode 136 風格:陣列中除了一個元素外其餘皆出現兩次,回傳該唯一元素。
    /// </summary>
    /// <param name="nums">輸入陣列;不得為 <see langword="null"/> 或空。</param>
    /// <returns>只出現一次的元素。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 <see langword="null"/>。</exception>
    /// <exception cref="ArgumentException"><paramref name="nums"/> 為空。</exception>
    public static int SingleNumber(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        if (nums.Length == 0)
        {
            throw new ArgumentException("陣列不得為空。", nameof(nums));
        }

        int result = 0;
        foreach (int n in nums)
        {
            result ^= n;
        }

        return result;
    }

    /// <summary>
    /// LeetCode 137 風格:除了一個元素外其餘皆出現三次,使用每位元 mod 3 計數。
    /// </summary>
    /// <param name="nums">輸入陣列;不得為 <see langword="null"/> 或空。</param>
    /// <returns>只出現一次的元素。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 <see langword="null"/>。</exception>
    /// <exception cref="ArgumentException"><paramref name="nums"/> 為空。</exception>
    public static int SingleNumberII(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        if (nums.Length == 0)
        {
            throw new ArgumentException("陣列不得為空。", nameof(nums));
        }

        int ones = 0, twos = 0;
        foreach (int n in nums)
        {
            ones = (ones ^ n) & ~twos;
            twos = (twos ^ n) & ~ones;
        }

        return ones;
    }

    /// <summary>
    /// LeetCode 260 風格:恰有兩個元素出現一次其餘出現兩次,回傳那兩個元素。
    /// </summary>
    /// <param name="nums">輸入陣列;不得為 <see langword="null"/>,長度需 ≥ 2。</param>
    /// <returns>長度為 2 的陣列,順序不保證。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 <see langword="null"/>。</exception>
    /// <exception cref="ArgumentException"><paramref name="nums"/> 長度小於 2。</exception>
    public static int[] SingleNumberIII(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        if (nums.Length < 2)
        {
            throw new ArgumentException("陣列長度必須 ≥ 2。", nameof(nums));
        }

        int xorAll = 0;
        foreach (int n in nums)
        {
            xorAll ^= n;
        }

        // 取出 xorAll 的最低位 1，作為兩個唯一數的分組依據；
        // 使用 unchecked 避免 int.MinValue 取負時的溢位例外。
        int diffBit = unchecked(xorAll & -xorAll);

        int a = 0, b = 0;
        foreach (int n in nums)
        {
            if ((n & diffBit) == 0)
            {
                a ^= n;
            }
            else
            {
                b ^= n;
            }
        }

        return [a, b];
    }

    /// <summary>
    /// 以位元枚舉產生 <paramref name="nums"/> 的所有子集。
    /// </summary>
    /// <param name="nums">輸入陣列;不得為 <see langword="null"/>,長度 ≤ 20。</param>
    /// <returns>所有子集(總數 <c>2^n</c>)。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="nums"/> 為 <see langword="null"/>。</exception>
    /// <exception cref="ArgumentException"><paramref name="nums"/> 長度超過 20。</exception>
    public static IList<IList<int>> Subsets(int[] nums)
    {
        ArgumentNullException.ThrowIfNull(nums);
        if (nums.Length > MaxSubsetsLength)
        {
            throw new ArgumentException($"nums 長度不得超過 {MaxSubsetsLength}。", nameof(nums));
        }

        int n = nums.Length;
        int total = 1 << n;
        List<IList<int>> result = new(total);
        for (int mask = 0; mask < total; mask++)
        {
            List<int> subset = [];
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    subset.Add(nums[i]);
                }
            }

            result.Add(subset);
        }

        return result;
    }

    /// <summary>
    /// 產生 <paramref name="n"/> 位元的反射格雷碼序列(公式 <c>i ^ (i &gt;&gt; 1)</c>)。
    /// </summary>
    /// <param name="n">位元數,範圍 [0, 16]。</param>
    /// <returns>長度為 <c>2^n</c> 的格雷碼序列。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="n"/> 超出 [0, 16]。</exception>
    public static IList<int> GrayCode(int n)
    {
        if (n is < 0 or > 16)
        {
            throw new ArgumentOutOfRangeException(nameof(n), n, "n 需介於 0 至 16。");
        }

        int total = 1 << n;
        List<int> result = new(total);
        for (int i = 0; i < total; i++)
        {
            result.Add(i ^ (i >> 1));
        }

        return result;
    }

    /// <summary>
    /// 將布林序列壓縮為 <see cref="long"/>,序列首個元素對應第 0 位。最多 64 位元。
    /// </summary>
    /// <param name="bits">布林序列,不得為 <see langword="null"/>。</param>
    /// <returns>壓縮後的 64 位整數。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bits"/> 為 <see langword="null"/>。</exception>
    /// <exception cref="ArgumentException">序列長度超過 64。</exception>
    public static long Compress(IEnumerable<bool> bits)
    {
        ArgumentNullException.ThrowIfNull(bits);

        long result = 0;
        int index = 0;
        foreach (bool bit in bits)
        {
            if (index >= MaxCompressBits)
            {
                throw new ArgumentException($"bits 長度不得超過 {MaxCompressBits}。", nameof(bits));
            }

            if (bit)
            {
                result |= 1L << index;
            }

            index++;
        }

        return result;
    }
}
