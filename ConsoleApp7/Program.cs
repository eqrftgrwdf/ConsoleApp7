namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 5, 8, 2, 9, 4 };
            Array arr = new Array(nums);

            Console.WriteLine("arr:");
            arr.Print();
            Console.WriteLine("max: " + arr.Max());
            Console.WriteLine("min: " + arr.Min());
            Console.WriteLine("avg: " + arr.Avg());
            Console.WriteLine("search 8: " + arr.Search(8));
            Console.WriteLine("search 10: " + arr.Search(10));

            MenuNext.NextClr();

            Console.WriteLine("arr:");
            arr.Print();

            arr.SortAsc();
            Console.WriteLine("Sort by asc:");
            arr.Print();

            arr.SortDesc();
            Console.WriteLine("Sort by desc:");
            arr.Print();

            arr.SortByParam(true);
            Console.WriteLine("Sort with parametr true:");
            arr.Print();

            arr.SortByParam(false);
            Console.WriteLine("Sort with parametr false:");
            arr.Print();

            MenuNext.NextClr();

            Product mandarin = new Product("mandarin", 5, 50);
            mandarin.Print();

            mandarin.DecreasePrice(2, 75);
            Console.WriteLine("After price reduction:");
            mandarin.Print();
        }
    }
}