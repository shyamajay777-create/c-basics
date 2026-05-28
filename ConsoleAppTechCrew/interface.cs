interface Inter1
{
   public  void add(int a ,int b);
    void div(int a, int b);
}

interface Inter2
{
    void sub(int a ,int b);
}

class Cal 
{
    public void mul(int a , int b)
    {
        Console.WriteLine(a*b);
    }

}
class Hot: Cal , Inter1 ,Inter2
{
   public void add(int a ,int b)
    {
        Console.WriteLine(a+b);
    } 

 public void sub(int a ,int b)
    {
        Console.WriteLine(a+b);
    }

         public void mul(int a ,int b)
    {
        Console.WriteLine("this is overrided");
    }
   
     public void div(int a , int b)
    {
        Console.WriteLine(a/b);
    }





}
   