//First Class, the Player, identifying details the player has in the game, including name and where they are.
public class Player
{
    //metadata
    private string _Name;
    private string _Location;

    public Player(string Name, string Location)
    {
        _Name = Name;
        _Location = Location;
    }

    public string Name
    {
        get { return _Name; }
        set { _Name = value; }
    }

    public string Location
    {
        get { return _Location; }
        set { _Location = value; }
    }

    //methods
    public void Info()
    {
        Console.WriteLine($"Your name is {Name}, and you are in {Location}.");
    }
}    
    
//Second Class - POLYMORPHISM -, the Mansion, idetifying details of the game's setting, the location, and what rooms the player is in.
public class Mansion
{
    //metadata
    public string[] RoomName;
    
    //TODO: Constructers of the 3 rooms
    
    //methods
    public void Info()
    {
        Console.WriteLine($"The various rooms of the mansion include {RoomName}.");
    }
}

//Third Class, the Key
public class Key
{
    //metadata
    private string _Location;
    private string _Room;

    public Key(string Location, string Room)
    {
        _Location = Location;
        _Room = Room;
    }

    public string Location
    {
        get { return _Location; }
        set { _Location = value; }
    }

    public string Room
    {
        get { return _Room; }
        set { _Room = value; }
        }

    //methods
    public void Info()
    {
        Console.WriteLine($"The Key is found at {Location} Location, in the {Room}.");
    }
}

//Fourth Class, the Butler, an NPC that will give hints to the player on how to escape the room.
public class Butler
{
    //metadata
    private string _Name;
    private string _Location;

    public Butler(string Name, string Location)
    {
        _Name = Name;
        _Location = Location;
    }

    public string Name
    {
        get { return _Name; }
        set { _Name = value; }
    }

    public string Location
    {
        get { return _Location; }
        set { _Location = value; }
    }
    
    //methods
    public void Info()
    {
        Console.WriteLine($"{Name}, the Butler, is found at {Location}.");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("==Welcome to the Spooky Mansion==");

        //Player Object
        Player player = new Player("Kyle", "the foyer");
        
        //Mansion Object
        Mansion mansion = new Mansion();
        mansion.RoomName = ["the foyer", "the kitchen", "the garden"];
        
        //Key Object
        Key key = new Key("the table", "the foyer");
        
        //The Butler Object
        Butler butler = new Butler("Dimitri", "the foyer");
        
        player.Info();
        mansion.Info();
        key.Info();
        butler.Info();
        Console.WriteLine("==You must find the key, and use it on the front door to escape==");
    }
}