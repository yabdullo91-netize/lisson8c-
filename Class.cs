using System;
using System.Linq.Expressions;

namespace lisson_7;
//task1---------------------------------------------
// public class Rectangle 
// {
//    public int Width ;
//    public int Height;
//    public string Color;

//    public int GetArea()
//     {
//         return Width*Height;
//     }
//     public int GetPerimeter()
//     {
//         return 2*(Height+Height);   
//     }
// }
//task2--------------------------------------------------
// public class User
// {
//     public string FirstName;
//     public string LastName;
//     public string Username;
//     public string Password;
//     public bool IsLoggedIn;


//     public void Login(string username, string password)
//     {
//         if (Username == username && Password==password)
//         {   IsLoggedIn=true;
//             System.Console.WriteLine("Пользователь успешно зарегистрирован");
           
//         }
//         else
//         {
//             System.Console.WriteLine("Ваш пароль или имя пользователя неверны");
//         }
//     }
//     public void Logout()
//     {
//         IsLoggedIn=false;
//     }
//     public string GetFullInfo()
//     {
//         return ($"{FirstName} {LastName} - {IsLoggedIn}");
//     }
// }
//task3------------------------------------------------------
// public class Author
// {
//   private string Name;
//   private int Age;
//   private string Nationality;

//   public Author()
//     {
        
//     }
//      public Author(string name,int age)
//     {
//         Name=name;
//         Age=age;
//     }
//      public Author(string name,int age,string nationality)
//     {
//         Name=name;
//         Age=age;
//         Nationality=nationality;
//     }
//   public string name
//     {
//         get
//         {
//             return Name;
//         }
//         set
//         {
//             Name=value;
//         }
//     }
//     public int age
//     {
//         get
//         {
//             return Age;
//         }
//         set
//         {
//             Age=value;
//         }
//     }
//     public string nationality
//     {
//         get
//         {
//             return Nationality;
//         }
//         set
//         {
//             Nationality=value;
//         }
//     }
//     public void Introduce()
//     {
//         Console.WriteLine($"Меня зовут {name}. Мне {age} лет. Я из {nationality}.");
//     }
//     public void CelebrateBirthday()
//     {
//         Age++;
//         System.Console.WriteLine(Age);
//     }
// }
