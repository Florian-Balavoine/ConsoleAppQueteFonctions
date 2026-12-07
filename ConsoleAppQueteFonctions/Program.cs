namespace ConsoleAppQueteFonctions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Entrez un niveau : ");
            int niveauSaisi = int.Parse(Console.ReadLine());
            int xpRequis = ExperienceRequise(niveauSaisi);
           
            Console.WriteLine($"Pour atteindre le niveau {niveauSaisi}, il faut {xpRequis} XP.");

            Console.WriteLine("\n--- Phase de tests ---");
            Console.WriteLine($"Niveau 1  -> Requis : {ExperienceRequise(1)} XP (Attendu : 100 XP)");
            Console.WriteLine($"Niveau 3  -> Requis : {ExperienceRequise(3)} XP (Attendu : 320 XP)");
            Console.WriteLine($"Niveau 10 -> Requis : {ExperienceRequise(10)} XP (Attendu : 2350 XP)");
            
        }
        static int ExperienceRequise(int niveau)
        {
            return (20 * niveau * niveau) + (30 * niveau) + 50;
        }


    }
}   