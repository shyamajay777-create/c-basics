using System.IO.Compression;

class Pro
{
    private int x;
    private int y;
   
    public int x_
    {
        get {return x;}
        set
        {
            if (value <= 0 || value >50)
            {
                throw new ArgumentException("out of range");
            }
            else
            {
               x = value;
               
            }
        }
    }
    

    public int y_
    {
        get
        {
            return y;
        }
        set
        {
            if(value <0 || value >= 50)
            {
                throw new ArgumentException("out of range");
            }

            else
            {
                y= value;
            }
        }
    }

    public void input()
    {
        Console.WriteLine("enter your paper 1 marks");
        x_ = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter your paper 2 marks");
        y_ = Convert.ToInt32(Console.ReadLine());
        show();
        
    }

    public  void show()
    {
        int Z = x_+y_;
        System.Console.WriteLine("your total morks  = " + Z);
    }
    


}




class AgeIndex
{
    private int[] age = new int[3];

    public int this[int index]
    {
        set
        {
            if (index >= 0 && index < age.Length)
            {
                if (value < 18)
                {
                    System.Console.WriteLine("invalid age");
                }
                else
                {
                    age[index] = value;
                }
            }
            else
            {
                System.Console.WriteLine("index mismatch");
            }
        }

        get
        {
            return age[index];
        }
    }
}