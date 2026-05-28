class Condition
{
    public void marks_check()
    {
       Console.WriteLine("please enter your marks :");
       string y = Console.ReadLine();
       //int x = Convert.ToInt32(y);
        int x =  int.Parse(y);
        if (x>= 90)

        {
            Console.WriteLine("your grade is A");
        }
        else if (x>=60 && x <= 89)
        {
            Console.WriteLine("your grade  is B");
        }
        else
        {
            Console.WriteLine("Better luck next time");
        }

  
    }

   public void month()
    {
        Console.WriteLine("enter your num ");
        string num = Console.ReadLine();
        int x = Convert.ToInt32(num);
        switch (x)
        {
            case 1:
            Console.WriteLine("jan");
            break;

            case 2:
            Console.WriteLine("feb");
            break;
            case 3:
            Console.WriteLine("march");
            break;
            default :
            Console.WriteLine("no yet started");
            break;


        }
    }


}



