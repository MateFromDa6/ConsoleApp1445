namespace ConsoleApp1445
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Friend!");

            Console.WriteLine("-----------------------------------");
            List<Participarion> list = FileManager.ReadFile("trip_data (1).txt");
            foreach (var x in list)
            {
                Console.WriteLine(x);
            }
            Console.WriteLine("-----------------------------------");
            Trip trip = new Trip(list, "Barcelona", 20, 500);
            Console.WriteLine(list.Count);
            Console.WriteLine(trip.CountStudents());
            Console.WriteLine(trip.countTeachers());
            Console.WriteLine(trip.GetTotalIncome());
            Console.WriteLine("-----------------------------------");
            Participarion legidosebb = list.First();
            foreach (var x in list)
            {
                if (x.Age > legidosebb.Age)
                {
                    legidosebb = x;
                }
            }
            Console.WriteLine(legidosebb);
            Console.WriteLine("-----------------------------------");
            int sum = 0;
            foreach (var item in list)
            {
                sum += item.Age;
            }
            Console.WriteLine(sum/list.Count());
            Console.WriteLine("-----------------------------------");
            var diakok = list.Where(p => p.role == "diák").ToList();
            var tanarok = list.Where(p => p.role == "tanár").ToList();
            Console.WriteLine("-----------------------------------");
            Console.WriteLine(trip.FindByEmail("imre@gmail.com"));
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("-----------------------------------");
        }
    }
}
