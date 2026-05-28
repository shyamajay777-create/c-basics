using System.ComponentModel.Design;
using System.Dynamic;
using System.Globalization;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

class Myinfo{

        public int ID{ get; set; }
        public string Fname { get; set; }
        public string lname { get; set; }
        public int Age { get; set; }
        public string gender { get; set; }

}


class LinqExample
{
    public static void Basic()
    {
        List<Myinfo> info = new List<Myinfo>()
        {
           new Myinfo {ID=1,Fname="shyam",lname="ajay",Age=23,gender="male"} ,
           new Myinfo {ID=2,Fname="akdhjdng",lname="jkednhccchwd",Age=33,gender="female"},
           new Myinfo {ID=3,Fname="djchbe",lname="jcbek",Age=77,gender="male"},
           new Myinfo {ID=3,Fname="ahgkj",lname="hccckejdnhwd",Age=44,gender="male"},
           new Myinfo {ID=4,Fname="kejdhahg",lname="hccjednchwd",Age=23,gender="male"},
           new Myinfo {ID=5,Fname="kjedahg",lname="wkjedhccchwd",Age=33,gender="female"},
           new Myinfo {ID=6,Fname="wjkedahg",lname="hwkjendccchwd",Age=40,gender="female"},
        };
    
    
    int[] arr1= {3,2,33,4,5,6,77,3,4,5,53,63,77,1001,888,34,77,77,99,99,77,875};
    int[] arr2={2,33,4,5,234,234,545,66,33,55,77,88,134,134,2456,34,1345};

    var res1 =  from s in arr1 select s;//prints all the elements in arr1
    var res2 = from s in arr2 where s>200 select s;//prints all the elements in arr2 which are greater than 200
    var res3 = from s in arr2 where s%2==0 select s;//prints all the even numbers in arr2
    var res5 = from s in info where s.gender =="male" select s;
    //var new = from s in arr2 where (X=>X>100) select s;
    //prints all the info of the male
    var selected_row = from s in info select new
    {
        s.Fname,
        s.lname,
    };
     foreach(var item in selected_row )
        {
            System.Console.WriteLine(item.Fname+" "+item.lname);
        }

    var res6 = from s in info where s.ID== 1 select new
    
    {
        s.Fname,
        s.lname,
    };

    var res4 = from s in arr1  where (s<10 || s >100) select s;//prints all the numbers in arr1 which are less than 10 or greater than 100;
    // foreach (var item in res5)
    //     {
    //         System.Console.WriteLine("based on gender "+item.Fname+" "+item.lname+" "+item.Age+" "+item.gender);
    //     }

   foreach (var item in res6)
        {
            System.Console.WriteLine(item.Fname+" "+item.lname);
        }



    // foreach (var item in res1)
    // {
    //     System.Console.WriteLine(item);
    // }
    var res20= (from s in info select s).DistinctBy(x=>x.ID);
    foreach(var item in res20)
        {
            System.Console.WriteLine("in"+item.ID+" "+item.Fname+" "+item.lname+" "+item.Age+" "+item.gender);
        }

   var res7 = (from s in arr1 select s).Max();
var res8= (from s in arr1 select s).Min();
var res9 = (from s in arr1 select s).Average();
var res87 = (from s in arr1 select s).Average();
var res12 = (from s in arr1 select s).Distinct();//removes the duplicate values in arr1 and prints only the unique values in arr1
var res10 = (from s in arr1 select s).Distinct().Count();//removes the duplicate values in arr1 and prints only the unique values in arr1
var res11 = (from s in arr1 select s).Count();
var res13= (from s in arr2 select s).DistinctBy(x=> x<100);


//    System.Console.WriteLine("max value in arr1 is "+res7);
//    System.Console.WriteLine("min value in arr1 is "+res8);
 //System.Console.WriteLine(res10);
//    foreach(var item in res14)
//         {
//             System.Console.WriteLine(item);
//         }


var res14 = (from s in arr1 .Union(arr2) select s);//givees all the unique elements from both arr1 and arr2
var res16 = from s in arr1.Concat(arr2) select s;//gives all the elements from both arr1 and arr2 including the duplicate values    
//var res15= from s in arr1.UnionBy(arr2,x=>x==10) select s;//gives all the unique elements from both arr1 and arr2 based on the condition x==10
 var res17 = from s in arr1.Intersect(arr2) select s; //gives all the unique elements that are present in both arr1 and arr2
  var res18 = from s in arr1.Except(arr2) select s;//gives all the unique elements that are present in arr1 but not in arr2
  var res19 = (from s in arr2 select s).Reverse();//reverses the order of the elements in arr2
  
  var res21 = arr1.OrderBy(x=>x);//sorts the elements in arr1 in ascending order
  var res22= arr2.OrderByDescending(x=>x);//sorts the elements in arr2 in descending order  
// for obj class
var res23= info .OrderBy(x=>x.Age);//sorts the info based on age in ascending order and if there are multiple people with the same age then it sorts them based on their first name in ascending order

  foreach(var item in res23)
        {
            System.Console.WriteLine(item.ID+" "+item.Fname+" "+item.lname+" "+item.Age+" "+item.gender);
        }

    



}
}
