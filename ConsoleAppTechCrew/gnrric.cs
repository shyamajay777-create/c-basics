class Genric
{
    public void print<t1>(t1 x)
    {
        Console.WriteLine("your number is "+ x);
    }
  public void add<t1,t2>(t1 x , t2 y)
    {
       dynamic a =  x;
       dynamic b = y;

        Console.WriteLine("add ition of your number is "+a+b);
    }


}