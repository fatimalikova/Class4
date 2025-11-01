namespace Class4_Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ne qeder film elave etmek isteyiriniz?");
            int n = int.Parse(Console.ReadLine());


            ActionMovie[] actionMovies = new ActionMovie[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Enter the title: ");
                string title = Console.ReadLine();

                Console.WriteLine("Enter the name of director: ");
                string director = Console.ReadLine();

                Console.WriteLine("Enter the duration: ");
                int duration = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter the stunts count: ");
                int stuntsCount = int.Parse(Console.ReadLine());
            
                actionMovies[i] = new ActionMovie(title, director, duration, stuntsCount);

            }

            while (true)
            {
                Console.WriteLine("   MENU   ");
                Console.WriteLine("1 ---> Fimleri muddete gore filterle");
                Console.WriteLine("2 ---> Butun filmleri goster");
                Console.WriteLine("0 ---> Proqrami bagla");

                Console.WriteLine("Seciminzi: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter rhe min duration: ");
                        int minDuration = int.Parse(Console.ReadLine());
                        Console.Write("Enter rhe max duration: ");
                        int maxDuration = int.Parse(Console.ReadLine());

                        Console.WriteLine("\nFilter nəticəsi:");

                        foreach (var movie in actionMovies)
                        {
                            if (movie.duration >= minDuration && movie.duration <= maxDuration)
                            {
                                Console.WriteLine(movie.Detail());

                            }
                        }
                        break;


                    case 2:
                        Console.WriteLine("\nBütün filmler:");
                        foreach (var movie in actionMovies)
                        {
                            Console.WriteLine(movie.Detail());

                        }
                        break;

                    case 0:
                        Console.WriteLine("Proqram bağlanır...");
                        return;


                    default:
                        Console.WriteLine("Yanlış seçim etdiniz!");
                        break;

                }


            }

        }

    }


    class movie
    {
        public string title;
        public string director;
        public int duration;

        public movie(string title, string director, int duration)
        {
            this.title = title;
            this.director = director;
            this.duration = duration;

        }

        public string Detail()
        {
            return $"Title: {title}\nDirector: {director}\nDuration: {duration}";
        }

        public static int ShortenDuration(int duration)
        {
            int minute = duration % 10;
            if (minute > 5)
            {
                duration -= minute + 10;
            }
            else
            {
                duration -= minute;
            }

            return duration;
        }
    }



    class ActionMovie : movie
    {
        public int StuntsCount;


        public ActionMovie(string title, string director, int duration, int stuntsCount) : base(title, director, duration)
        {
            if (stuntsCount == 0) Console.WriteLine("Bos qala bilmez");
            StuntsCount = stuntsCount;

        }
    }
}
