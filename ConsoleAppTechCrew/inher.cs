class one
{
    public void add(int a , int b)
    {
        Console.WriteLine(a+b);
    }
}

class two : one
{
    public  void sub(int a ,int b){
       Console.WriteLine(a-b); 
    }

}


class three : two
{
    public  void mul(int a ,int b){
       Console.WriteLine(a*b); 
    }

}
class  four:three
{
    public  void div(int a ,int b){
       Console.WriteLine(a/b); 
    }

}