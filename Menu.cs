using System;
using System.Collections.Generic;
using Ovn2_FlowControl.Utils;

namespace Ovn2_FlowControl;

public class Menu
{
	private static bool running = true;

	private static Dictionary<MenuSelections, (string label, Action handler)> MenuWithHandlers = new()
	{
		{MenuSelections.Avsluta, (label: "Avsluta", handler: CloseApp)},
		{MenuSelections.UngdomEllerPensinar, (label: "Ungdom eller pensionär", handler: UngdomEllerPensionar)},
		{MenuSelections.PrisForSallskap, (label: "Pris för sällskap", handler: PrisForSallskap)},
		{MenuSelections.UpprepaTioGanger, (label: "Upprepa tio gånger", handler: UpprepaTioGanger)},
		{MenuSelections.DetTredjeOrder, (label: "Det tredje ordet", handler: DetTredjeOrdet)},
	};

	public static void Run()
	{
		while (running)
		{
			Console.Clear();
			DisplayMenu();

			int userTypedValue = ConsoleUtils.ReadAndParseInt(inputLabel: "Ditt val: ", errorMsg: $"Felaktig input, välj 0-{MenuWithHandlers.Count - 1}: ", min: 0, max: MenuWithHandlers.Count - 1);

			MenuSelections option = (MenuSelections)userTypedValue;

			if (MenuWithHandlers.ContainsKey(option))
			{
				MenuWithHandlers[option].handler();
			}
			else
			{
				Console.WriteLine($"Something went wrong!");
				ConsoleUtils.PressAnyKeyToContinue();
			}
		}
	}

	static void DisplayMenu()
	{
		Console.WriteLine("Välkommen till huvudmenyn.");
		Console.WriteLine("Skriv en siffra för att välja funktion.");
		for (int i = 0; i < MenuWithHandlers.Count; i++)
		{
			Console.WriteLine($"{i} - {MenuWithHandlers[(MenuSelections)i].label}");
		}
	}

	static void UngdomEllerPensionar()
	{
		(int price, string description) = TicketByAge.ReadAndGet();

		Console.WriteLine($"Your price is {price}Kr, for a {description} ticket.");
		ConsoleUtils.PressAnyKeyToContinue();
	}

	static void CloseApp()
	{
		running = false;
		Console.WriteLine("Programmet avslutas.");
	}
	static void PrisForSallskap()
	{

		int antalPersoner = ConsoleUtils.ReadAndParseInt(min: 2, max: 10, errorMsg: "Ogiltigt antal personer, gärna uppge en int mellan 2-10: ", inputLabel: "Hur många personer är ni? ");

		int totalPrice = 0;

		for (int i = 1; i <= antalPersoner; i++)
		{
			totalPrice += TicketByAge.ReadAndGet($"Ange ålder för person {i}: ", $"Ogiltig ålder för person {i}, försok igen: ").price;
		}

		Console.WriteLine("\n-------------------------");
		Console.WriteLine($"Antal personer: {antalPersoner}");
		Console.WriteLine($"Totalkostnad: {totalPrice} kr");
		Console.WriteLine("-------------------------\n");
		ConsoleUtils.PressAnyKeyToContinue();
	}

	static void UpprepaTioGanger()
	{
		string text = ConsoleUtils.ReadAndParseString(inputLabel: "Skriv en text: ", errorMsg: "Det kan inte vara tomt, försok igen: ");

		for (int i = 1; i <= 10; i++)
		{
			Console.Write($"{i}. {text} ");
		}

		Console.WriteLine();
		ConsoleUtils.PressAnyKeyToContinue();
	}

	static void DetTredjeOrdet()
	{
		static bool TextHasThreeWords(string text)
		{
			return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 3;
		}

		string mening = ConsoleUtils.ReadAndParseString(inputLabel: "Skriv en mening med minst 3 ord: ", errorMsg: "Du måste skriva en mening med minst 3 ord: ", extraStringCheck: TextHasThreeWords);

		Console.WriteLine($"Det tredje ordet är: {mening.Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]}");
		ConsoleUtils.PressAnyKeyToContinue();
	}

	enum MenuSelections
	{
		Avsluta,
		UngdomEllerPensinar,
		PrisForSallskap,
		UpprepaTioGanger,
		DetTredjeOrder,
	}

}
