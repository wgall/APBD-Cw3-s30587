using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Models;

namespace APBD_Cw3_s30587.Mappers;

public class RoomMapping
{
    public static Room ToDomain(RoomDTO room)
    {
        return new Room(room.Name, room.BuildingCode, room.Floor, room.Capacity,room.HasProjector, room.IsActive);
    }

    public static RoomDTO ToDTO(Room room)
    {
        return new RoomDTO()
        {
            Name = room.Name,
            Capacity = room.Capacity,
            BuildingCode = room.BuildingCode,
            Floor = room.Floor,
            HasProjector = room.HasProjector,
            IsActive = room.IsActive
        };
    }
}