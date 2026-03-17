namespace ConsoleApp1
{
    public class Book
    {
        public string author;
        public string title;
        public decimal price;
        public int pageCount;
        public int publishedYear;

        public Book()
        {
            System.Console.WriteLine("Parameterless constructor worked");
        }
        public Book(string author, string title)
        {
            this.author = author;
            this.title = title;
            System.Console.WriteLine("Parameterized constructor worked");
        }

        public void GetInfo()
        {

            System.Console.WriteLine($"Author: {author},\nTitle: {title},\nPrice: {price},\nPage Count: {pageCount},\nPublished: {publishedYear}");
            System.Console.WriteLine("----------");
        }

    }
}