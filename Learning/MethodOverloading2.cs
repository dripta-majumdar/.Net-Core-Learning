using System;

public class MethodOverloading2
{
    static int Plus1(int a, int b)
    {
        return a + b;
    }
    static float Plus1(float a, float b)
    {
        return a + b;
    }
    public static void Main(string[] args)
    {
        int sum1 = Plus1(10, 20);
        float sum2 = Plus1(11.50f, 13.12f);
        Console.WriteLine("Integer sum:" + sum1);
        Console.WriteLine("Float sum: " + sum2);
    }
}