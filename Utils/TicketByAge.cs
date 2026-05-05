using System;

namespace Ovn2_FlowControl.Utils;

public static class TicketByAge
{
	public static (int price, string description) ReadAndGet(string? inputLabel = "Ange ålder: ", string? errorMsg = "\nWrong input, try again (Ange ålder): ")
	{
		int alder = ConsoleUtils.ReadAndParseInt(inputLabel, errorMsg);

		return alder switch
		{
			< 20 => (price: 80, description: "Ungdomspris"),
			> 64 => (price: 90, description: "Pensionärspris"),
			_ => (price: 120, description: "Standardpris"),

		};
	}
}
