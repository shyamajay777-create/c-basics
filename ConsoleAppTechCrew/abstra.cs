abstract class Student {
    public abstract void marks();//abstract class can contains both abstract and not abstract methods
                                 // abstract methods must override 
   public abstract void rollnum();


    public virtual void name() // for overriding you need to use key word virtual for method you want to override
    {
        Console.WriteLine("my name is Shyam");
    }

}

class Info : Student
{
    public override  void marks() //write keyword override in method where you are overitting 
    {
        Console.WriteLine("your marks are 74%");
    }

    public override void rollnum()
    {
        Console.WriteLine("roll number $h0");
    }
}


class H0_info : Info 
{
    public override void name()
    {
        Console.WriteLine("student  name is shyam Ajay");
    }
}

