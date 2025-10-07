namespace Topic_5_Part_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //int age;
            //double 

            //Console.WriteLine("Hi there, How old are you?");
            //int.TryParse(Console.ReadLine(),out age);

            //if (age <= 12 || age >= 60)
            //{
            //    Console.WriteLine("Your ticket costs $2.00");
            //}

            //else
            //{
            //    Console.WriteLine("Your ticket costs $3.50");
            //}

            //string animal;

            //Console.WriteLine("Hi there, what is your favorite type of animal?");
            //animal = Console.ReadLine();
            //animal = animal.ToLower();
            //if (animal == "dog" || animal == "cat") 
            //{
            //    Console.WriteLine("Mine too!");
            //}

            //else
            //{
            //    Console.WriteLine("To each their own.");
            //}
            //Console.WriteLine(animal);

            string conditions;
            int tempature;
            Console.WriteLine(" What is the tempature outside and weather conditions today?");
            conditions = Console.ReadLine();
            int.TryParse(Console.ReadLine(), out tempature);
            conditions.ToLower();



            if (conditions == "Sunny" || tempature >= 25)
            {
                Console.WriteLine("Swim Time!");
            }

            else
            {
                Console.WriteLine("Nap time!");
            }

        }
    }
}
