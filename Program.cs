namespace MrGod
{

        internal class Program
        {
            static void Main(string[] args)
            {

                Human adam = new Human("Adam", Gender.Male, "Garden of Eden", true);
                Human eve = new Human("Eve", Gender.Female, "Gardedn of Eden", true);

                adam.Age = 35;
                eve.Age = 33;

                List<Human> Society = new List<Human>();


                Console.WriteLine("The begining of humanity....");
                Society.Add(adam);
                Society.Add(eve);
                Society.Add(adam.MakeChild(eve));
                Society.Add(adam.MakeChild(eve));
                Society.Add(adam.MakeChild(eve));
                Society.Add(adam.MakeChild(eve));
                Society.Add(adam.MakeChild(eve));
                Society.Add(adam.MakeChild(eve));
                Society.Add(adam.MakeChild(eve));

                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();
                Society[2].GetOlder();

            }
        }
    
}
