namespace ExamenSys
{
    internal class Program
    {
        static async void Main(string[] args)
        {
            var api = new ArticleService("http://localhost:3000");

            var all = await api.GetAll();
            var one = await api.GetById(1);
            var search = await api.Search("author", "Alex");

            Console.WriteLine(all.Count);
            Console.WriteLine(one.Title);
            Console.WriteLine(search.Count);
        }
    }
}
