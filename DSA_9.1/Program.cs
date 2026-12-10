using System;
using System.Collections.Generic;

    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> translator = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Hello", "Kablaaw" },
                { "Good morning", "Naimbag a bigat" },
                { "Good afternoon", "Naimbag a malem" },
                { "Good evening", "Naimbag a rabii" },
                { "Thank you", "Agyamanak" },
                { "Yes", "Wen" },
                { "No", "Saan" },
                { "Water", "Danum" },
                { "Food", "Makan" },
                { "How are you", "Kumusta ka" }
            };

            string choice = "Y";

            while (choice.ToUpper() == "Y")
            {
                Console.Clear();
                Console.WriteLine("ENGLISH TO ILOKANO TRANSLATOR");
                Console.WriteLine("\nAVAILABLE WORDS:");

                foreach (string word in translator.Keys)
                {
                    Console.WriteLine("- " + word);
                }

                Console.Write("\nEnter the English word to translate: ");
                string input = Console.ReadLine().Trim();

                if (translator.ContainsKey(input))
                {
                    Console.WriteLine("\nTranslation: " + translator[input]);
                }
                else
                {
                    Console.WriteLine("\nSorry, that word is not in the dictionary.");
                }

                Console.Write("\nDo you want to translate another word? (Y/N): ");
                choice = Console.ReadLine().Trim();
            }

            Console.WriteLine("\nThank you for using the translator! Goodbye.");
        }
    }
