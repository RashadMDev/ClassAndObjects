namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {




        // string author = "Plato";
        // string title = "Republic";
        // decimal price = 13.50m;
        // int pageCount = 360;
        // int publishedYear = -350;

        // var book1 = new
        // {
        //     Author = "Plato",
        //     Title = "Republic",
        //     Price = 13.50m,
        //     pageCount = 360,
        //     publishedYear = -350,
        // };

        // var book2 = new
        // {
        //     Author = "Rashad",
        //     Title = "Republic",
        //     Price = 13.50m,
        //     pageCount = 360,
        //     publishedYear = -350,
        // };

        // Book republic = new Book(author: "Plato", title: "Republic")
        // {
        //     price = 13.50m,
        //     pageCount = 350,
        //     publishedYear = -350
        // };
        // republic.GetInfo();


        // Book kimetsuNaYaiba = new Book(author: "Plato", title: "Kimetsu Na Yaiba")
        // {
        //     price = 13.50m,
        //     pageCount = 100,
        //     publishedYear = 2015
        // };
        // kimetsuNaYaiba.GetInfo();

        // Book book = new Book(author: "", title: "");
        // book.GetInfo();

        // Book book1 = new Book();
        // book1.GetInfo();

        // Greet();

        Sum(1, 2, 3, 4, 5, 6, 7, 8, 100, 9, 55, 312, 312, 5, 6, 1, 8, 9, 6, 3, 4, 7, 8, 9, 5, 3, 1, 1, 1, 1, 2, 3, 5, 6, 4, 3, 2, 3, 2, 32);

    }
    public static void Greet(string name = "Aytaj")
    {
        System.Console.WriteLine($"Hello {name}");
    }
    public static int Sum(params int[] numbers)
    {
        int sum = default;
        foreach (var item in numbers)
        {
            sum += item;
        }
        System.Console.WriteLine(sum);
        return sum;
    }

    public static void Print(params string[] messages)
    {
        foreach (var item in messages)
        {
            System.Console.WriteLine(item);
        }
    }


}
