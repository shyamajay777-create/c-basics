class Evp
{
   public void div()
    {
        a:
        try
        {
        Console.WriteLine("please Enter your number one ");
       string x = Console.ReadLine();
       Int32 j = int.Parse(x);
        Console.WriteLine("please Enter your number two");
        string y =Console.ReadLine();
        Int32 k = int.Parse(y);

        Console.WriteLine("your answer is "+j/k);
 
        }

        catch (System.FormatException ex)
        {
          Console.WriteLine(ex);
          goto a;
        }
        catch (System.DivideByZeroException ex)
        {
            Console.WriteLine(ex);
            goto a;
        }

        catch (System.IndexOutOfRangeException ex)
        {
            Console.WriteLine(ex);
            goto a;
        }

       finally
        {
            Console.WriteLine("done with division");
            
        }


    }
}

// int age = -1;

// if(age < 0)
// {
//     throw new Exception("Age cannot be negative");
// }