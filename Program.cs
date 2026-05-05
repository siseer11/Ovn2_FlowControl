
using Ovn2_FlowControl;

namespace FlowControl
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Menu.Run();
			// 		bool running = true;


			// 		Dictionary<MenuSelections, (string label, Action handler)> x = new()
			// 		{
			// 			{MenuSelections.Avsluta, (label: "Avsluta", handler: UngdomEllerPensionar)},
			// 		};

			// 		while (running)
			// 		{
			// 			Console.Clear();
			// 			DisplayMenu();

			// 			string? input = Console.ReadLine();

			// 			switch (input)
			// 			{
			// 				case "0":

			// 					break;
			// 				case "1":
			// 					UngdomEllerPensionar();
			// 					break;
			// 				case "2":
			// 					PrisForSallskap();
			// 					break;
			// 				case "3":
			// 					UpprepaTioGanger();
			// 					break;
			// 				case "4":
			// 					DetTredjeOrdet();
			// 					break;
			// 				default:
			// 					Console.WriteLine("Felaktig input, välj 0-4.");
			// 					ConsoleUtils.PressAnyKeyToContinue();
			// 					break;
			// 			}

			// 			Console.WriteLine();
			// 		}
			// 	}

			// 	static void DisplayMenu()
			// 	{
			// 		Console.WriteLine("Välkommen till huvudmenyn.");
			// 		Console.WriteLine("Skriv en siffra för att välja funktion.");
			// 		Console.WriteLine("0 = Avsluta");
			// 		Console.WriteLine("1 = Ungdom eller pensionär");
			// 		Console.WriteLine("2 = Pris för sällskap");
			// 		Console.WriteLine("3 = Upprepa tio gånger");
			// 		Console.WriteLine("4 = Det tredje ordet");
			// 		Console.Write("Ditt val: ");
			// 	}

			// 	static void UngdomEllerPensionar()
			// 	{
			// 		(int price, string description) = TicketByAge.ReadAndGet();

			// 		Console.WriteLine($"Your price is {price}Kr, for a {description} ticket.");
			// 		ConsoleUtils.PressAnyKeyToContinue();
			// 	}

			// 	public void CloseApp()
			// 	{
			// 		running = false;
			// 		Console.WriteLine("Programmet avslutas.");
			// 	}
			// 	static void PrisForSallskap()
			// 	{

			// 		int antalPersoner = ConsoleUtils.ReadAndParseInt(min: 2, max: 10, errorMsg: "Ogiltigt antal personer, gärna uppge en int mellan 2-10: ", inputLabel: "Hur många personer är ni? ");

			// 		int totalPrice = 0;

			// 		for (int i = 1; i <= antalPersoner; i++)
			// 		{
			// 			totalPrice += TicketByAge.ReadAndGet($"Ange ålder för person {i}: ", $"Ogiltig ålder för person {i}, försok igen: ").price;
			// 		}

			// 		Console.WriteLine("\n-------------------------");
			// 		Console.WriteLine($"Antal personer: {antalPersoner}");
			// 		Console.WriteLine($"Totalkostnad: {totalPrice} kr");
			// 		Console.WriteLine("-------------------------\n");
			// 		ConsoleUtils.PressAnyKeyToContinue();
			// 	}

			// 	static void UpprepaTioGanger()
			// 	{
			// 		string text = ConsoleUtils.ReadAndParseString(inputLabel: "Skriv en text: ", errorMsg: "Det kan inte vara tomt, försok igen: ");

			// 		for (int i = 1; i <= 10; i++)
			// 		{
			// 			Console.Write($"{i}. {text} ");
			// 		}

			// 		Console.WriteLine();
			// 		ConsoleUtils.PressAnyKeyToContinue();
			// 	}

			// 	static void DetTredjeOrdet()
			// 	{
			// 		static bool TextHasThreeWords(string text)
			// 		{
			// 			return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 3;
			// 		}

			// 		string mening = ConsoleUtils.ReadAndParseString(inputLabel: "Skriv en mening med minst 3 ord: ", errorMsg: "Du måste skriva en mening med minst 3 ord: ", extraStringCheck: TextHasThreeWords);

			// 		Console.WriteLine($"Det tredje ordet är: {mening.Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]}");
			// 		ConsoleUtils.PressAnyKeyToContinue();
			// 	}

			// 	enum MenuSelections
			// 	{
			// 		Avsluta = 0,
			// 		UngdomEllerPensinar = 1,
			// 		PrisForSallskap = 2,
			// 		UpprepaTioGanger = 3,
			// 		DetTredjeOrder = 4,
			// 	}

		}
	}
}

