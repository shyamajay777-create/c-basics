using System.Reflection;

using System;
using System.ComponentModel;

class First
{
    public void Display()
    {
        Console.WriteLine("shyam ajay");
    }
}

class Program
{
    static void Main(string[] args)
    {
        //First obj = new First();
        //obj.Display();
        
        
        //Class2 obj2 = new Class2();
        //obj2.add(8,8);
        //obj2.sub(9,9);
        //Convert obj= new Convert();
        //obj.welcome();
        //Condition   obj = new Condition();
        //obj.marks_check();
        //obj.month();
   
    //    four obj = new four();
    //    obj.add(223,334);
    //    obj.sub(29343,3093);
    //    obj.mul(232,4453);
    //    obj.div(20002,30);

    //  H0_info obj = new H0_info();
    //  obj.marks();
    //  obj.rollnum();
    //  obj.name();
    //  Hot obj = new Hot();
    //  obj.add(3,3);
    //  obj.mul(3,5);
    //  obj.sub(3,3);
    //  obj.div(25,5);

// Evp obj = new Evp();
// obj.div();
 
//  Genric obj = new Genric();
// //  obj.print<String>("shyam");
// //  obj.print<int>(33);
// //  obj.print<bool>(true);
// obj.add<int,int>(3,4);
// obj.add<int,string>(55,"shyam");
// obj.add<int,bool>(3,false);
// Pro obj = new Pro();
// obj.input();
//  Child obj = new Child();
//  obj.display();
// OverLoad obj = new OverLoad();
// obj.mul(8,9);


 //LinqExample obj = new  LinqExample();

//  LinqExample.Basic();
//  DelegateExample obj = new DelegateExample();
//  DelegateExample.frist_delegate del = obj.add;
//  del(3,4);
// DelegateExample.frist_delegate obj = DelegateExample.add;
//   obj(3,4); 

//  DelegateExample.frist_delegate obj = DelegateExample.add;
//  obj(5,5);
//  obj += DelegateExample.sub;
//  int result = obj(10,5);
//  System.Console.WriteLine("the result is "+result);
DelegateExample sin = new DelegateExample();
DelegateExample.frist_delegate obj = sin.add;

        obj(5, 5);

        obj += sin.sub;// multiple deligate

        obj(10,5);
Action<string> welcome = (string name) => System.Console.WriteLine("welcome to tech crew "+name);
 welcome("shyam");

 Action hi=()=>System.Console.WriteLine("hi welcome to tech crew");
 hi();
    }
}
