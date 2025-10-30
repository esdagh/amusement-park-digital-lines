namespace AmusementParkDigitalLines.CLI;
using Commands;

// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE.

public class CommandHandler
{
    private List<ICommand> _commands;
    private AmusementPark _park;

    public CommandHandler(AmusementPark park)
    {
        _park = park;
        _commands = new List<ICommand>();
        var commandTypes = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => typeof(ICommand).IsAssignableFrom(p) && p.IsClass && !p.IsAbstract);
        foreach (var cmdType in commandTypes)
        {
            ICommand? cmd = (ICommand?) Activator.CreateInstance(cmdType);
            if (cmd != null)
            {
                cmd.Park = _park;
                _commands.Add(cmd);
            }
            else
            {
                // TODO: Remove
                Console.WriteLine("cmd was null when adding T_T");
            }
        }
    }

    public void Handle(String? cmd, Dictionary<String, String>? parameters = null)
    {
        foreach (ICommand c in _commands)
        {
            if(c.CommandName.Equals(cmd))
                c.Execute(parameters);
        }
    }
}