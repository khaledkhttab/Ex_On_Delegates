#region first

//public class program
//{
//    delegate bool ISEvenDelegate(int number);
//    //static void Main(string[] args)
//    //{
//    //    List<int> numbers = new() { 1, 2, 3, 4, 5, 6 };

//    //    ISEvenDelegate isEven = IsEven;

//    //    foreach (var n in numbers)
//    //    {

//    //        if (isEven(n))
//    //        {
//    //            Console.WriteLine(n);
//    //        }
//    //    }

//    //}
//    static void Main(string[] args)
//    {
//        List<int> numbers = new() { 1, 2, 3, 4, 5, 6 };

//        ISEvenDelegate isEven = x => x % 2 == 0;

//        foreach (var n in numbers)
//        {

//            if (isEven(n))
//            {
//                Console.WriteLine(n);
//            }
//        }
//        Console.ReadLine();

//    }
//    // static bool IsEven(int number)
//    //{
//    //    return number % 2 == 0;
//    //}
//} 
#endregion

#region Second
//public class Program
//{
//    delegate bool IsPriceGreaterThan200Delegate(Product product);
//    public class Product
//    {
//        public string Name { get; set; }
//        public int Price { get; set; }
//    }

//    static void Main(string[] args)
//    {
//        List<Product> products = new()
//        {
//            new Product { Name = "A", Price = 100 },
//            new Product { Name = "B", Price = 500 },
//            new Product { Name = "C", Price = 300 }
//        };

//        IsPriceGreaterThan200Delegate isPriceGreaterThan200 = x => x.Price > 200;
//        IsPriceGreaterThan200Delegate isPriceLessThan200 = x => x.Price < 200;
//        foreach (var p in products)
//        {

//            if(isPriceGreaterThan200(p))
//                Console.WriteLine(p.Name);
//        }
//        foreach (var p in products)
//        {
//            if (isPriceLessThan200(p))
//                Console.WriteLine(p.Name);
//        }

//    }
//} 
#endregion

#region thierd


//public class program
//{ 
//    delegate int CalculateDelegate(int a, int b);
//    static void Main(string[] args)
//    {
//        int a = 10, b = 20;
//        CalculateDelegate addDelegate = add;
//        calculateWithDelegate(a, b, addDelegate);

//        calculateWithDelegate(a,b,(x,y) => x/y);
//        calculateWithDelegate(a, b, (x, y) => ((x + y)-x)/2 );
//        Console.ReadLine();
//    }

//    static void calculateWithDelegate(int a, int b, CalculateDelegate calculate)
//    {
//        int result = calculate(a, b);
//        Console.WriteLine(result);
//    }


//    /*int Calculate(int a, int b, string op)
//    {
//        if (op == "+")
//            return a + b;
//        else if (op == "*")
//            return a * b;
//        else
//            return 0;
//    }
//    */

//    static int add(int a, int b)
//    {
//        return a + b;
//    }
//    static int multiply(int a, int b)
//    {
//        return a * b;
//    }
//}


#endregion

#region fourth
//public class Program
//{
//    delegate bool checkDeletable(string name);
//    static void Main(string[] args)
//    {
//        List<string> names = new() { "Ali", "Ahmed", "Omar", "Hassan" };

//        checkDeletable withFirstLitterAndMoreThan3char = x => x.StartsWith("A") && x.Length > 3;
//        checkDeletable withFirstLitterA = x => x.StartsWith("A");
//        checkDeletable withFirstLitterOORHAndMoreThan3char = x => (x.StartsWith("O") || x.StartsWith("H")) && x.Length > 3;
//        checkDeletable withFirstLatterK = x => x.StartsWith("K");
//        foreach (var name in names)
//        {
//            //if (name.StartsWith("A") && name.Length > 3)
//            //{
//            //    Console.WriteLine(name);
//            //}

//            if (withFirstLitterAndMoreThan3char(name))
//            {
//                Console.WriteLine(name);
//            }

//            Console.WriteLine("-------------");

//            if (withFirstLitterOORHAndMoreThan3char(name))
//            {
//                Console.WriteLine(name);
//            }
//            Console.WriteLine("-------------");
//            if (withFirstLatterK(name))
//            {
//                Console.WriteLine(name);
//            }
//            Console.WriteLine("-------------");

//        }

//        Console.ReadLine();

//    }
//} 
#endregion

#region Fifth
//public class Program
//{
//    delegate bool CheckDeletable(Order order);
//    public class Order
//    {
//        public int Id { get; set; }

//        public int Total { get; set; }
//    }


//    static void Main(string[] args)
//    {

//        CheckDeletable TotalMoreThan200 = order => order.Total > 200;
//        CheckDeletable TotalMoreThan500 = order => order.Total > 500;
//        List<Order> orders = new();
//        for (int i = 1; i < 51; i++)
//        {
//            orders.Add(new Order 
//            { 
//                Id = i,
//                Total = Random.Shared.Next(99, 1001)
//            });

//        }
//        foreach (Order order in orders)
//        {
//            if (TotalMoreThan500(order))
//            {
//                Console.Write($"order.Total: {order.Total}, ");
//                Console.WriteLine($"order.Id: {order.Id}");
//            }
//            //if (TotalMoreThan200(order))
//            //{
//            //    Console.Write($"order.Total: {order.Total}, ");
//            //    Console.WriteLine($"order.Id: {order.Id}");
//        }
//        Console.ReadLine();
//    }

//    }

#endregion