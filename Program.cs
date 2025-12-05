using System.Drawing;
using Week6;

namespace Week6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task-1");
            Rectangle rect = new Rectangle();
            rect.Length = 8;
            rect.Breadth = 18;

            Console.WriteLine(rect.ShowDetails());
            Console.WriteLine();



            Console.WriteLine("Task-2");
            //Make delegate instance to Add.
            Calculator.Calculate mathDelegate = Calculator.Add;
            int result1 = mathDelegate(5, 5);
            Console.WriteLine($"Result: {result1}");

            //Point to Subtract Change delegate to.
            mathDelegate = Calculator.Subtract;
            int result2 = mathDelegate(20, 5);
            Console.WriteLine($"Result: {result2}");
            Console.WriteLine();

            Console.WriteLine("Task-2.1");
            double price = 100.00;

            // Naming of strategies in call method.
            double festivalPrice = DiscountManager.CalculateFinalPrice(price, DiscountManager.FestivalDiscount);
            Console.WriteLine($"Original: {price}, Festival (10% off): {festivalPrice}");

            double seasonalPrice = DiscountManager.CalculateFinalPrice(price, DiscountManager.SeasonalDiscount);
            Console.WriteLine($"Original: {price}, Seasonal (20% off): {seasonalPrice}");

            double noDiscPrice = DiscountManager.CalculateFinalPrice(price, DiscountManager.NoDiscount);
            Console.WriteLine($"Original: {price}, No Discount: {noDiscPrice}");

            // Call with 30 percent Discount with Lambda Expression.
            // Logic: Price - (Price * 0.30) OR Price * 0.70
            double lambdaPrice = DiscountManager.CalculateFinalPrice(price, (p) => p * 0.70);
            Console.WriteLine($"Original: {price}, Lambda (30% off): {lambdaPrice}");
            Console.WriteLine();


            Console.WriteLine("Task3");
            int[] myNumbers = { 2, 5, 8, 12, 15, 20, 1, 4 };

            // Print only even numbers
            // Lambda: x mod2=0 checks whether remainder=0.
            Console.WriteLine("Printing Even Numbers:");
            NumberProcessor.ProcessNumbers(myNumbers, x => x % 2 == 0);

            // Print numbers greater than 10
            // Lambda: x > 10
            Console.WriteLine("Printing Numbers > 10:");
            NumberProcessor.ProcessNumbers(myNumbers, x => x > 10);




            Console.WriteLine("Task-4");
            List<int> values = new List<int> { 6, 7, 8, 9, 10 };

            // Square each number
            var squaredValues = values.Select(x => x * x).ToList();

            foreach (var v in squaredValues)
            {
                Console.Write(v + " ");
            }
            Console.WriteLine("\n");


            // BOOK FILTERING
            Console.WriteLine("Premium Books above Rs. 1500:");
            List<Book> libraryBooks = new List<Book>
{
             new Book { Title = "Atomic Habits", Price = 1800 },
             new Book { Title = "The Psychology of Money", Price = 1200 },
             new Book { Title = "Rich Dad Poor Dad", Price = 900 },
             new Book { Title = "Think and Grow Rich", Price = 1600 }
};

            var highValueBooks = libraryBooks.Where(book => book.Price > 1500).ToList();

            foreach (var bk in highValueBooks)
            {
                Console.WriteLine($"- {bk.Title}: Rs. {bk.Price}");
            }
            Console.WriteLine();


            // STUDENT SORTING
            Console.WriteLine("Scholarship Student List (Sorted):");
            List<Student> scholars = new List<Student>
{
            new Student { Name = "Kritika" },
            new Student { Name = "Roshan" },
            new Student { Name = "Bibek" },
            new Student { Name = "Sneha" },
            new Student { Name = "Kiran" },
            new Student { Name = "Milan" },
            new Student { Name = "Asmita" },
            new Student { Name = "Sanjay" },
            new Student { Name = "Dikshya" },
            new Student { Name = "Nischal" }
};

            var sortedScholars = scholars.OrderBy(s => s.Name).ToList();

            foreach (var st in sortedScholars)
            {
                Console.WriteLine($"- {st.Name}");
            }
            Console.WriteLine();

            Console.WriteLine("Task-5");

            List<CashierSales> salesData = new List<CashierSales>
            {
                new CashierSales { CashierID = "CA01", SalesAmount = 9200 },
                new CashierSales { CashierID = "CA02", SalesAmount = 3100 },
                new CashierSales { CashierID = "CA03", SalesAmount = 14250 },
                new CashierSales { CashierID = "CA04", SalesAmount = 16780 }
            };

            // Aggregate Operations
            int totalCashiers = salesData.Count;
            double totalSales = salesData.Sum(s => s.SalesAmount);
            double maxSales = salesData.Max(s => s.SalesAmount);
            double minSales = salesData.Min(s => s.SalesAmount);
            double avgSales = salesData.Average(s => s.SalesAmount);

            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: {totalSales}");
            Console.WriteLine($"Highest: {maxSales}, Lowest: {minSales}, Average: {avgSales}");
            Console.WriteLine();


            // Quantifier Operators
            Console.WriteLine("Election Commission Office");

            List<Applicant> applicants = new List<Applicant>
           {
            new Applicant { Name = "Ritika", Age = 21 },
            new Applicant { Name = "Prakash", Age = 23 },
            new Applicant { Name = "Kushal", Age = 18 },
            new Applicant { Name = "Nikita", Age = 17 }
           };

            bool applicantunder18 = applicants.Any(a => a.Age < 18);
            bool applicantOver16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Are there any applicants under 18? {applicantunder18}");
            Console.WriteLine($"Are all applicants above 16? {applicantOver16}");
            Console.WriteLine();


            // Element Operators
            Console.WriteLine("Music App");

            List<Song> playlist = new List<Song>
            {
                new Song { Title = "Euphoria by BTS", DurationInSeconds = 230 },
                new Song { Title = "Pink Venom by BLACKPINK", DurationInSeconds = 189 },
                new Song { Title = "Hype Boy by NewJeans", DurationInSeconds = 210 },
                new Song { Title = "Love Dive by Ive", DurationInSeconds = 204 },
                new Song { Title = "OMG by NewJeans", DurationInSeconds = 228 },
                new Song { Title = "Butter by BTS", DurationInSeconds = 242 }
            };

            var firstSong = playlist.First();
            var lastSong = playlist.Last();
            var firstLongSong = playlist.First(s => s.DurationInSeconds > 240);

            var tenMinSong = playlist.FirstOrDefault(s => s.DurationInSeconds > 600);

            Console.WriteLine($"First: {firstSong.Title}, Last: {lastSong.Title}");
            Console.WriteLine($"First > 4min: {firstLongSong.Title}");

            if (tenMinSong == null)
                Console.WriteLine("First > 10min: None found (Result is null)");
            else
                Console.WriteLine($"First > 10min: {tenMinSong.Title}");

            Console.WriteLine();




            Console.WriteLine("Task-6");

            List<TourBooking> bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Kritika", Destination = "Paris", Price = 520000, DurationInDay = 6, IsInternational = true },
                new TourBooking { CustomerName = "Roshan", Destination = "Pokhara", Price = 45000, DurationInDay = 5, IsInternational = false },
                new TourBooking { CustomerName = "Asmita", Destination = "Lumbini", Price = 18000, DurationInDay = 6, IsInternational = false },
                new TourBooking { CustomerName = "Sandeep", Destination = "Thailand", Price = 95000, DurationInDay = 8, IsInternational = true },
                new TourBooking { CustomerName = "Milan", Destination = "Japan", Price = 175000, DurationInDay = 10, IsInternational = true },
                new TourBooking { CustomerName = "Nischal", Destination = "Rara Lake", Price = 55000, DurationInDay = 7, IsInternational = false }
            };

            // Execute Query Pipeline
            var report = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4)   

                .Select(b => new
                {
                    CustomName = b.CustomerName,
                    Destination = b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    Price = b.Price
                })

                .OrderBy(x => x.Category)     
                .ThenBy(x => x.Price)        
                .ToList();

            Console.WriteLine("{0,-15} | {1,-15} | {2,-15} | {3,-10}", "Name", "Destination", "Category", "Price");
            Console.WriteLine(new string('-', 60));

            foreach (var item in report)
            {
                Console.WriteLine($"{item.CustomName,-15} | {item.Destination,-15} | {item.Category,-15} | {item.Price,-10}");
            }



        }
    }
}