namespace APBD_Cw3_s30587.Models;

public class Room
{
    private static List<Room> _rooms = new List<Room>();
    
    public int Id;
    public string Name { get; set; }
    public string BuildingCode  { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }

    public Room(string Name, string BuildingCode, int Floor, int Capacity, bool HasProjector, bool IsActive)
    {
        Id = _rooms.Count + 1;
        this.Name = Name;
        this.BuildingCode = BuildingCode;   
        this.Floor = Floor;
        setCapacity(Capacity);
        this.HasProjector = HasProjector;
        this.IsActive = IsActive;
        _rooms.Add(this);
    }

    private void setCapacity(int Capacity)
    {
        if (Capacity > 0)
        {
            this.Capacity = Capacity;
        }
        else
        {
            throw new ArgumentException("Capacity must be greater than 0");
        }
    }
    public static List<Room> GetRooms()
    {
        return new List<Room>(_rooms);
    }

    public static void RemoveRoom(Room room)
    {
        _rooms.Remove(_rooms.Find(x => x.Id == room.Id));
    }
}