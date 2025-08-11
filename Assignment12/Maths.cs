namespace Assignment12;

public static class Maths
{

    private static int operationCount = 0;

    public static int Sum(int x,int y)
    {
        operationCount++;
        return x + y;
    }
    
    public static int Subtract(int x,int y)
    {
        operationCount++;
        return x - y;
    }
     public static int Multiply(int x,int y)
    {
        operationCount++;
        return x * y;
    }
      public static double Divide(int x,int y)
    {
        operationCount++;
        if (y==0)
        {
            return -1;
        }
        return x / y;
    }
      
    public static double Power(int x,int y)
    {
        operationCount++;

        double res = 1;
        for (int i = 0; i < y; i++)
        {
            res *= x;
        }
        return res;
    }
    
    public static double Average(int []arr)
    {
        operationCount++;

        int sum = 0;
        if (arr is not null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum / arr.Length;
        }
        return -1;
    }
    
    public static void ShowOperationCount()
    {
        Console.WriteLine($"Total operations => {operationCount}");
    }
    
    
    
    
}