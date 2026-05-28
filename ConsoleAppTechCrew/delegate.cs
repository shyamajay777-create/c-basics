using System.Reflection;

class DelegateExample
{
    public delegate void frist_delegate(int a, int b);

   public   void add(int a, int b)
    {
        System.Console.WriteLine(a+b);
    }
    public  void sub(int a, int b)
    {
        System.Console.WriteLine( a-b);
    }  
}


class Some
{
   public delegate int second_delegate(int a, int b);

   public static int sub(int a, int b)
    {
        return a-b;
    }  
}