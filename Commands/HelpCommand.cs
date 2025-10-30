namespace AmusementParkDigitalLines.Commands;

using CLI;

// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE.

public class HelpCommand() : ICommand
{
    public String CommandName { get; private set; } = "help";
    public List<string> Parameters { get; private set; } = new();
    public AmusementPark? Park { get; set; }
    
    public void Execute(Dictionary<string, string>? parameterDictionary = null)
    {
        Console.WriteLine($"Usage:");
        var commandTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => typeof(ICommand).IsAssignableFrom(p) && p.IsClass && !p.IsAbstract);
        foreach (var cmdType in commandTypes)
        {
            ICommand? cmd = (ICommand?) Activator.CreateInstance(cmdType);
            if (cmd != null)
            {
                String parameters = "";
                if (cmd.Parameters.Count > 0)
                {
                    parameters = $"-{string.Join(" <value> -", cmd.Parameters)} <value>";
                }
                Console.WriteLine($"  {cmd.CommandName} {parameters}");
            }
        }
        Console.WriteLine($"  exit");
    }
}