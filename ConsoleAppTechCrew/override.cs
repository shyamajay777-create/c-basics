class Parent
{
    public virtual void display()
    {
        System.Console.WriteLine("this is from parent class");
    }
}

class Child :Parent
{
    public override void display()
    {
                System.Console.WriteLine("this is from child class");

    }
}