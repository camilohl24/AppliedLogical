using Shared;
var answer = string.Empty;
do
{
    int number = ConsoleExtension.GetInt("Ingrese el numero a descomponer: ");
    int total = number;
    Console.Write($"{number} =");
    for (int i = 2; i <= number; i++)
    {
        if (total % i == 0)
        {

            while (total % i == 0)
            {
                total /= i;
                if (total == 1)
                {
                    Console.WriteLine($" {i}");
                }
                else
                {
                    Console.Write($" {i} x");
                }
            }
        }
    }
    answer = ConsoleExtension.GetValidOptions("Desea ingresar otro numero? (S/N): ", new List<String> { "S", "N" });

} while (answer.ToUpper() == "S");
