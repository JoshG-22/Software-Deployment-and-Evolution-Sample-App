using System;
using System.IO;
using MathNet.Numerics.Statistics;
using Newtonsoft.Json;

namespace SampleApp {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Sample Calculator");
            Console.WriteLine();

            Console.Write("Enter first number: ");
            double firstNumber = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            double secondNumber = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine();
            Console.WriteLine("Choose operation:");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Average");
            Console.WriteLine();

            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            double result;
            string operation;

            try {
                switch (choice) {
                    case "1":
                        result = firstNumber + secondNumber;
                        operation = "+";
                        break;

                    case "2":
                        result = firstNumber - secondNumber;
                        operation = "-";
                        break;

                    case "3":
                        result = firstNumber * secondNumber;
                        operation = "*";
                        break;

                    case "4":
                        if (secondNumber == 0) {Console.WriteLine("Cannot divide by zero.");
                            return;
                        }

                        result = firstNumber / secondNumber;
                        operation = "/";
                        break;

                    case "5":
                        result = Statistics.Mean(new double[] {firstNumber, secondNumber});
                        operation = "average";
                        break;

                    default:
                        Console.WriteLine("Invalid operation.");
                        return;
                }

                Console.WriteLine();
                Console.WriteLine("Result: " + firstNumber + " " + operation + " " + secondNumber + " = " + result);

                var calculation = new {FirstNumber = firstNumber, SecondNumber = secondNumber, Operation = operation, Result = result, Time = DateTime.Now};

                string json = JsonConvert.SerializeObject(calculation, Formatting.Indented);

                string appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SampleApp");
                Directory.CreateDirectory(appDataFolder);
                string logFile = Path.Combine(appDataFolder, "calculation.json");
 
                File.WriteAllText(logFile, json);

                Console.WriteLine();
                Console.WriteLine("Calculation saved to calculation.json");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex) {
                Console.WriteLine();
                Console.WriteLine("Error: " + ex.Message);
                Console.ReadKey();
            }
        }
    }
}