using System;

class Program
{
    static void Main()
    {
        // 1
        Console.WriteLine("1. Print Hello and Name");
        Console.WriteLine("Hello: Alexandra Abramov");

        // 2
        Console.WriteLine("2. Sum of Two Numbers");
        Console.WriteLine(5 + 7 + "\n");

        // 3
        Console.WriteLine("3. Divide Two Numbers");
        Console.WriteLine(10 / 2 + "\n");

        // 4
        Console.WriteLine("4. Specified Operations");
        Console.WriteLine(-1 + 4 * 6);
        Console.WriteLine((35 + 5) % 7);
        Console.WriteLine(14 + -4 * 6 / 11);
        Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
        Console.WriteLine();

        // 5
        Console.WriteLine("5. Swap Two Numbers");
        int a = 5, b = 6;
        int temp = a;
        a = b;
        b = temp;
        Console.WriteLine($"First: {a}, Second: {b}\n");

        // 6
        Console.WriteLine("6. Multiply Three Numbers");
        int x = 2, y = 3, z = 6;
        Console.WriteLine($"{x} x {y} x {z} = {x * y * z}\n");

        // 7
        Console.WriteLine("7. Arithmetic Operations");
        int n1 = 25, n2 = 4;
        Console.WriteLine($"{n1} + {n2} = {n1 + n2}");
        Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
        Console.WriteLine($"{n1} * {n2} = {n1 * n2}");
        Console.WriteLine($"{n1} / {n2} = {n1 / n2}");
        Console.WriteLine($"{n1} % {n2} = {n1 % n2}\n");

        // 8
        Console.WriteLine("8. Multiplication Table");
        int num = 5;
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"{num} * {i} = {num * i}");
        Console.WriteLine();

        // 9
        Console.WriteLine("9. Average of Four Numbers");
        int s1 = 10, s2 = 15, s3 = 20, s4 = 30;
        Console.WriteLine((s1 + s2 + s3 + s4) / 4 + "\n");

        // 10
        Console.WriteLine("10. Specified Formula");
        int x1 = 5, y1 = 6, z1 = 7;
        Console.WriteLine((x1 + y1) * z1);
        Console.WriteLine(x1 * y1 + y1 * z1);
        Console.WriteLine();

        // 11
        Console.WriteLine("11. Age Message");
        int age = 25;
        Console.WriteLine($"You look older than {age}\n");

        // 12
        Console.WriteLine("12. Repeat Number");
        string str = "25";
        Console.WriteLine($"{str} {str} {str} {str}");
        Console.WriteLine($"{str}{str}{str}{str}");
        Console.WriteLine($"{str} {str} {str} {str}");
        Console.WriteLine($"{str}{str}{str}{str}\n");

        // 13
        Console.WriteLine("13. Rectangle Pattern");
        string n = "5";
        Console.WriteLine(n + n + n);
        Console.WriteLine(n + " " + n);
        Console.WriteLine(n + " " + n);
        Console.WriteLine(n + " " + n);
        Console.WriteLine(n + n + n);
        Console.WriteLine();

        // 14
        Console.WriteLine("14. Celsius Conversion");
        double c = 30;
        Console.WriteLine("Kelvin = " + (c + 273));
        Console.WriteLine("Fahrenheit = " + (c * 9 / 5 + 32));
        Console.WriteLine();

        // 15
        Console.WriteLine("15. Remove Character");
        string s = "w3resource";
        Console.WriteLine(s.Remove(1, 1));
        Console.WriteLine(s.Remove(s.Length - 1));
        Console.WriteLine(s.Remove(0, 1));
        Console.WriteLine();

        // 16
        Console.WriteLine("16. Swap First & Last");
        string st = "w3resource";
        char first = st[0];
        char last = st[st.Length - 1];
        string result = last + st.Substring(1, st.Length - 2) + first;
        Console.WriteLine(result + "\n");

        // 17
        Console.WriteLine("17. Add First Char Front & Back");
        string input = "The quick brown fox jumps over the lazy dog.";
        char ch = input[0];
        Console.WriteLine(ch + input + ch + "\n");

        // 18
        Console.WriteLine("18. Check Positive & Negative");
        int p = -5, q = 25;
        Console.WriteLine((p < 0 && q > 0) || (p > 0 && q < 0));
        Console.WriteLine();

        // 19
        Console.WriteLine("19. Sum or Triple");
        int m = 5, n3 = 5;
        int sum = m + n3;
        Console.WriteLine(m == n3 ? sum * 3 : sum);
        Console.WriteLine();

        // 20
        Console.WriteLine("20. Absolute Difference");
        int aa = 10, bb = 5;
        int diff = Math.Abs(aa - bb);
        Console.WriteLine(aa > bb ? diff * 2 : diff);
    }
}
