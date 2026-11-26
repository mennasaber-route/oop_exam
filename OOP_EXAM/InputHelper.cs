using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_EXAM
{
    internal static class InputHelper
    {
            public static int ReadInt(string text, int min, int max = int.MaxValue)
            {
                if (!string.IsNullOrEmpty(text))
                    Console.WriteLine(text);

                while (true)
                {
                    string? input = Console.ReadLine();

                    if (int.TryParse(input, out int value) && value >= min && value <= max)
                        return value;

                    if (max == int.MaxValue)
                        Console.WriteLine($"Invalid input. Please enter a whole number of {min} or more:");
                    else
                        Console.WriteLine($"Invalid input. Please enter a whole number from {min} to {max}:");
                }
            }
        public static string ReadNonEmpty(string text)
        {
            if (!string.IsNullOrEmpty(text))
                Console.WriteLine(text);

            while (true)
            {
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("This field cannot be empty. Please try again:");
            }
        }
            public static bool ReadYesNo(string prompt)
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.WriteLine(prompt);

                while (true)
                {
                    string? input = Console.ReadLine()?.Trim();

                    if (string.Equals(input, "Y", StringComparison.OrdinalIgnoreCase)) return true;
                    if (string.Equals(input, "N", StringComparison.OrdinalIgnoreCase)) return false;

                    Console.WriteLine("Invalid input. Please enter Y or N:");
                }
            }
        }
    }

