using System;

namespace Ovn2_FlowControl.Utils;

public static class ConsoleUtils
{
	public static int ReadAndParseInt(string? inputLabel = "Insert a number (int): ", string? errorMsg = "\nInput not suported, try again: ", int? min = 0, int? max = int.MaxValue)
	{
		Console.Write(inputLabel);
		int validInt;

		while (!int.TryParse(Console.ReadLine(), out validInt) || validInt < min || validInt > max)
		{
			Console.Write(errorMsg);
		}

		return validInt;
	}

	public static void PressAnyKeyToContinue()
	{
		Console.WriteLine("\n-------------------------");
		Console.WriteLine("Press any key to continue");
		Console.ReadLine();
	}

	public static string ReadAndParseString(string? inputLabel = "Skriv en text: ", string? errorMsg = "Du måste skriva en mening. Försok igen: ", Func<string, bool>? extraStringCheck = null)
	{
		Console.Write(inputLabel);
		string? textFromInput = Console.ReadLine();


		while (string.IsNullOrWhiteSpace(textFromInput) || (extraStringCheck == null ? false : !extraStringCheck(textFromInput)))
		{
			Console.Write(errorMsg);
			textFromInput = Console.ReadLine();
		}

		return textFromInput!;
	}
}
