namespace AmusementParkDigitalLines.CLI;

// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 
// DENNE KLASSEN BURDE DU IKKE TRENGE Å ENDRE. 

public interface ICommand
{
    String CommandName { get; }
    List<String> Parameters { get; }
    AmusementPark? Park { get; set; }

    void Execute(Dictionary<String, String>? parameterDictionary = null);
}