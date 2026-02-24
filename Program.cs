Console.WriteLine("--- Conversor de Temperatura(Celsius para Fahrenheit) ---");
Console.WriteLine ("Digite uma temperatura em graus Celsius: ");
double tempCelsius = double.Parse(Console.ReadLine());

double tempFahrenheit= tempCelsius * 1.8 + 32;

Console.WriteLine($"A temperatura em Fahrenheit é: {tempFahrenheit}");
