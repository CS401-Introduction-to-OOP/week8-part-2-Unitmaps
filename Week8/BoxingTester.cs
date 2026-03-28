namespace Task;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
        object b = a;
        int c = (int)b;
        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
        // Ми створили змінну а value type, зробили boxing в reference type змінну b, а потім зробили unboxing у змінну c 
    }
}