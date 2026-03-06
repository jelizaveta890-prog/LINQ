namespace LINQ
{
    internal class Program
    {
        public Program()
        {
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Kutsume esile LINQ meetodi.");
            Console.WriteLine("1. Kõik tooted, mille hind on üle 50 Euro. ");
            Console.WriteLine("2. Sorteerib kliendi linna ja seejärel nime järgi. ");
            Console.WriteLine("3. Väljasta ainult toote nimed.");
            Console.WriteLine("4. Võtta hinnalt järjestatud toodetest 3 esimest ja kuvab ülejäänud.");
            Console.WriteLine("5. Võtan hinnalt järjestatud toodest seni, kuni hind on alla 100 Eurot ");
            Console.WriteLine("6. Leia esimene toode kategooriast valige ise andmetest üks kategooria");
            Console.WriteLine("7. Arvutan toode keskmine hind. Leiab kallima toode.  ");
            Console.WriteLine("8. kontrollin kas mõni toode maksab üle 500 Eurot ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Where();
                    break;

                case 2:
                    ThenbyLINQ();
                    break;

                case 3:
                    Select();
                    break;

                case 4:
                    Skip();
                    break;

                case 5:
                    TakeWhile();
                    break;

                case 6:
                    FirstOrDefault();
                    break;

                case 7:
                    AvarageLINQ();
                    break;
                
                case 8:
                    AnyLinq();
                    break;



                default:
                    Console.WriteLine("vale valik");
                    break;

            }
        }

        public static void Where()
        {

            Console.WriteLine("------------Where------------");

            var Where = Product2.Products.Where(x => x.Price > 50);

            foreach (var item in Where)
            {
                Console.WriteLine(item.Id + " " + item.Name + " " + item.Price);
            }
            //Where jätab loendis nii kaua vahele ridu kuni vastab tingimustele
        }


        public static void ThenbyLINQ()
        {

            Console.WriteLine("------------Thenby------------");

            var thenByResult = Client2.client
            .OrderBy(x => x.City)
            .ThenBy(x => x.Name);

            foreach (var item in thenByResult)
            {
                Console.WriteLine(item.City + " " + item.Name);
            }
        }

        public static void Select()
        {

            string firstLongName = Product2.Products
           .FirstOrDefault(x => x.Name.Length >= 2).Name;

            Console.WriteLine("The first long name is: '{0}'.", firstLongName);

        }

        public static void Skip()
        {

            Console.WriteLine("------------Skip------------");
            //kasuta skip ja jätta kolm tükki vahele
            var skip = Product2.Products.Skip(3);

            foreach (var item in skip)
            {
                Console.WriteLine(item.Name);
            }
        }

        public static void TakeWhile()
        {
            Console.WriteLine("------------TakeWhile------------");

            var takeWhileResult = Product2.Products.TakeWhile(x => x.Price > 100);

            foreach (var item in takeWhileResult)
            {
                Console.WriteLine(item.Id + " " + item.Name + " " + item.Price);
            }
            //TakeWhile näitab isikud kuni vastab tingimustele
            //e antud juhul näitab andmeid kuni  leiab alla 100 euro isiku ja
            //peale seda enam ei näita andmeid 
        }

        public static void FirstOrDefault()
        {


            string firstLongName = Product2.Products.First().Name;

            Console.WriteLine("The first long name is: " + "'" + firstLongName + "'");
        }
        public static void AvarageLINQ()
        {
            Console.WriteLine("-------[ Average ]--------");

            var average = Product2.Products
                .Average(x => x.Price);

            Console.WriteLine("Keskmine hinne on: " + average);


            var oldestPerson = Product2.Products
                .Max(x => x.Price);

            Console.WriteLine("Kõige kallim toode on: " + oldestPerson);
        }

        public static void AnyLinq()
        {
            bool result = Product2.Products.Any(x => x.Price > 500);
            Console.WriteLine(result);
        }
    }
}
