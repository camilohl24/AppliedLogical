using Shared;
var answer = string.Empty;
do
{

    int N = ConsoleExtension.GetInt("Ingrese el orden de la matriz: ");

    int[,] matriz = new int[N, N];
    int summation = 0;
    int largerNumber = 0;
    int smallerNumber = 0;



    for (int i = 0; i < N; i++)
    {
        for (int j = 0; j < N; j++)
        {
            matriz[i, j] = (i + 1) - j;
            summation += matriz[i, j];
            if (matriz[i, j] > largerNumber)
            {
                largerNumber = matriz[i, j];
            }

            if (matriz[i, j] < smallerNumber)
            {
                smallerNumber = matriz[i, j];
            }
        }
    }

    for (int i = 0; i < N; i++)
    {
        for (int j = 0; j < N; j++)
        {
            Console.Write($"{matriz[i, j],5}");
        }
        Console.WriteLine();
    }
    Console.WriteLine();
    Console.WriteLine($"La sumatoria es...:{summation,13}");
    Console.WriteLine($"El valor maximo es:{largerNumber,13}");
    Console.WriteLine($"El valor minimo es:{smallerNumber,13}\n");
    answer = ConsoleExtension.GetValidOptions("Desea continuar? (S/N): ", new List<String> { "S", "N" });

} while (answer.ToUpper() == "S");