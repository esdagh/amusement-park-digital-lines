using AmusementParkDigitalLines;
using AmusementParkDigitalLines.CLI;

// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 

Console.WriteLine("--------------<| Welcome to the Amusement Park digital line system! |>--------------");
Console.WriteLine("Type command (help for list of commands) to begin");

Boolean getNewInput = true;
AmusementPark park = new AmusementPark();
CommandHandler cmdHandler = new CommandHandler(park);


while (getNewInput)
{
    Console.Write(" > ");
    String? input = Console.ReadLine();

    if (input == null || input.Trim().Equals(""))
        continue;
    
    var inputList = input.Split(" ");

    String cmd = inputList[0];

    Dictionary<String, String>? parameters = null;

    if (inputList.Length >= 3)
    {
        parameters = new Dictionary<string, string>();
        for (int i = 1; i < inputList.Length - 1; i += 2)
        {
            parameters[inputList[i].Replace("-", "")] = inputList[i + 1];
        }
    }
    
    switch (cmd)
    {
        case "exit":
            getNewInput = false;
            break;
        default:
            cmdHandler.Handle(cmd, parameters);
            break;
    }
}