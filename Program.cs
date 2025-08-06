public class MyClass
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the calculator App");

        try
        {
            Console.Write("Enter Number 1:");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Number 2:");
            int num2 = Convert.ToInt32(Console.ReadLine());

            if (num2 > 1000)
            {
                throw new ArgumentException("Num2 can not be greater than 1000");
            }

            int result = num1 / num2;
            Console.WriteLine($"Result is {result}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Number was too small or too big for Int32");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invailed input! please enter a valid integer");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Can not divided by zero");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Exception: {e.Message}");
        }

        Console.WriteLine("Goodbye!!");
       
    }
}