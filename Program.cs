namespace D11416214_03
using System;

namespace D11416214_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 整數型別
            int a1 = 1, a2 = 2, a3 = 3, a4 = 4, a5 = 5;
            int a6 = 6, a7 = 7, a8 = 8, a9 = 9, a10 = 10;
            long b1 = 10000000000L, b2 = 20000000000L;
            short c1 = 100, c2 = 200;
            byte d1 = 10, d2 = 20;

            // 浮點數型別
            float e1 = 1.1f, e2 = 2.2f, e3 = 3.3f;
            double f1 = 1.234567, f2 = 2.345678, f3 = 3.456789;
            decimal g1 = 123.45m, g2 = 678.90m;

            // 字元型別
            char h1 = 'A', h2 = 'B', h3 = 'C', h4 = 'D', h5 = 'E';

            // 字串型別
            string i1 = "Hello", i2 = "World", i3 = "C#", i4 = "資管系", i5 = "學生";
            string i6 = "變數", i7 = "資料型別", i8 = "學習", i9 = "程式設計", i10 = "範例";

            // 布林型別
            bool j1 = true, j2 = false, j3 = true, j4 = false, j5 = true;

            // 陣列型別
            int[] k1 = { 1, 2, 3 }, k2 = new int[3] { 4, 5, 6 };
            string[] k3 = { "A", "B", "C" };
            bool[] k4 = { true, false, true };

            // 物件型別
            object l1 = 123, l2 = "物件", l3 = 3.14;

            // Nullable 型別
            int? m1 = null, m2 = 100;

            // DateTime 型別
            DateTime n1 = DateTime.Now, n2 = new DateTime(2024, 6, 1);

            // 輸出部分變數
            Console.WriteLine($"a1: {a1}, a2: {a2}, a3: {a3}, a4: {a4}, a5: {a5}");
            Console.WriteLine($"a6: {a6}, a7: {a7}, a8: {a8}, a9: {a9}, a10: {a10}");
            Console.WriteLine($"b1: {b1}, b2: {b2}");
            Console.WriteLine($"c1: {c1}, c2: {c2}");
            Console.WriteLine($"d1: {d1}, d2: {d2}");
            Console.WriteLine($"e1: {e1}, e2: {e2}, e3: {e3}");
            Console.WriteLine($"f1: {f1}, f2: {f2}, f3: {f3}");
            Console.WriteLine($"g1: {g1}, g2: {g2}");
            Console.WriteLine($"h1: {h1}, h2: {h2}, h3: {h3}, h4: {h4}, h5: {h5}");
            Console.WriteLine($"i1: {i1}, i2: {i2}, i3: {i3}, i4: {i4}, i5: {i5}");
            Console.WriteLine($"i6: {i6}, i7: {i7}, i8: {i8}, i9: {i9}, i10: {i10}");
            Console.WriteLine($"j1: {j1}, j2: {j2}, j3: {j3}, j4: {j4}, j5: {j5}");
            Console.WriteLine($"k1: {string.Join(",", k1)}, k2: {string.Join(",", k2)}");
            Console.WriteLine($"k3: {string.Join(",", k3)}");
            Console.WriteLine($"k4: {string.Join(",", k4)}");
            Console.WriteLine($"l1: {l1}, l2: {l2}, l3: {l3}");
            Console.WriteLine($"m1: {m1}, m2: {m2}");
            Console.WriteLine($"n1: {n1}, n2: {n2}");
        }
    }
}