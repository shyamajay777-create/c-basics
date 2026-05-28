class Conv
{
   public void welcome()
    {
        Console.WriteLine("please enter your name :");
        //Console.ReadLine();
        string name = Console.ReadLine();
        Console.WriteLine("welcome " + name);
    }
    public void con()
    {
        Console.WriteLine("please enter your num one");
        string x = Console.ReadLine();
        int num = Convert.ToInt32(x);
        //int y = int.Parse(x);
        Console.WriteLine("your number is " + num);
       

    }



}

