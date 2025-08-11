namespace Assignment12;

class Program
{
    static void Main(string[] args)
    {

        #region Sum

        int sum=Maths.Sum(5, 10);

        Console.WriteLine($"The sum => {sum}");

        #endregion

        #region Subtract

        int subtract=Maths.Subtract(10,5);

        Console.WriteLine($"The subtract=> {subtract}");

        #endregion
        
        #region Multiply

        int multiply=Maths.Multiply(5, 10);

        Console.WriteLine($"The multiply=> {multiply}");

        #endregion
        
        #region divide

            double divide=Maths.Divide(10, 5);

            Console.WriteLine($"The divide=> {divide}");

         #endregion
         
        #region Power

            double power=Maths.Power(10, 5);

            Console.WriteLine($"The power=> {power}");

         #endregion
        
        #region Average

          int[] arr = { 1, 2, 3, 4, 5, 6, 8 };

          double avg = Maths.Average(arr);

          Console.WriteLine($"The avg=> {avg}");

          #endregion

        #region OperationCount
        
        Maths.ShowOperationCount();

        #endregion  
          

        
        
        
        
    }
}