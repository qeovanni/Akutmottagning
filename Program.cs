using System.Diagnostics;

namespace Akutmottagning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Välkommen till akutmottagningens incheckning ---");


            // Patient information
            Console.Write("\nVänligen, mata in patientens namn: ");
            string fullName = Console.ReadLine();

            Console.Write("\nAnge patients ålder: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("\nMata in patients nuvarande temperatur i Celcius: ");
            double temperature = double.Parse(Console.ReadLine());


            // Symptoms
            Console.Write("\nHar patienten andningssvårigheter? (ja / nej): ");
            string breathingDifficulty = Console.ReadLine().ToLower();

            Console.Write("\nHar patienten bröstsmärta? (ja / nej): ");
            string chestPain = Console.ReadLine().ToLower();

            Console.Write("\nHar patienten en större blödning? (ja / nej): ");
            string bleeding = Console.ReadLine().ToLower();

            Console.Write("\nHur stark är smärtan (0–10)? (heltal): ");
            int painLevel = int.Parse(Console.ReadLine());

            // Priority
            string priority = "";
            string reason = "";

            if (breathingDifficulty == "ja" || chestPain == "ja" || bleeding == "ja")
            {
                priority = "RÖD";
                reason = "Patient har akuta symptom. Akut vård behövs.\nPersonal är nu tillkallad.";
            }

            else if (temperature > 40 && (age < 1 || age > 75))
            {
                priority = "RÖD";
                reason = "Patient har hög feber och är i riskgrupp.\nAkut vård behövs. Personal är nu tillkallad.";
            }

            else if (temperature >= 38.5 || painLevel >= 7)
            {
                priority = "GUL";
                reason = $"Patient har hög temperatur ({temperature}°C) eller hög smärta (skala 1-10: {painLevel}/10)." +
                    $"\nInvänta din tur. Meddela personal om symptom blir värre.";
            }

            else
            {
                priority = "GRÖN";
                reason = "Patient är har inga akuta symptom. Vänligen, Invänta din tur.";
            }


            Console.WriteLine($"\nPatient: {fullName}");
            Console.WriteLine($"Du har prioritet: {priority}");
            Console.WriteLine($"Motivering: {reason}");
        }
    }
}
