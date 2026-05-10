using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Enums;
using APBD_Cw3_s30587.Exceptions;
using APBD_Cw3_s30587.Mappers;
using APBD_Cw3_s30587.Models;

namespace APBD_Cw3_s30587.Services;

public class RoomService : IRoomService
{
    public RoomDTO GetRoom(int id)
    {
        Room? result = Room.GetRooms().Where((r) => r.Id == id).FirstOrDefault();
        if (result != null)
            return RoomMapping.ToDTO(result);
        else
            throw new NullReferenceException("Room not found");
    }


    public IEnumerable<RoomDTO> GetRooms()
    {
        return Room.GetRooms().ConvertAll(r => RoomMapping.ToDTO(r));
    }

    public IEnumerable<RoomDTO> GetRooms(string BuildingCode)
    {
        List<Room> result = Room.GetRooms().Where((room => room.BuildingCode.Equals(BuildingCode))).ToList();
        if (result.Count > 0)
        {
            return result.ConvertAll(r => RoomMapping.ToDTO(r));
        }
        else
        {
            throw new NullReferenceException("No rooms found in this building");
        }
    }

    public IEnumerable<RoomDTO> GetRooms(int minCapacity, bool hasProjector, bool activeOnly)
    {
        List<Room> result = Room.GetRooms().Where((room => room.Capacity >= minCapacity &&
                                                           room.HasProjector == hasProjector &&
                                                           room.IsActive == activeOnly)).ToList();
        if (result.Count > 0)
        {
            return result.ConvertAll(r => RoomMapping.ToDTO(r));
        }
        else
        {
            throw new NullReferenceException("No rooms found in this building");
        }
    }

    public void CreateRoom(RoomDTO room)
    {
        try
        {
            RoomMapping.ToDomain(room);
        }
        catch (ArgumentException e)
        {
            throw new ArgumentException(e.Message);
        }
    }

    public void UpdateRoom(RoomDTO room, int id)
    {
        Room? selectedRoom = Room.GetRooms().Where((room) => room.Id == id).FirstOrDefault();
        if (selectedRoom != null )
        {
            selectedRoom.Name = room.Name != null ? room.Name : selectedRoom.Name;
            selectedRoom.BuildingCode = room.BuildingCode != null ? room.BuildingCode : selectedRoom.BuildingCode;
            selectedRoom.Capacity = room.Capacity != 0 ? room.Capacity : selectedRoom.Capacity;
            selectedRoom.Floor = room.Floor != 0 ? room.Floor : selectedRoom.Floor;
            selectedRoom.IsActive = room.IsActive ? true : selectedRoom.IsActive;
            selectedRoom.HasProjector = room.HasProjector ? true : selectedRoom.HasProjector;
        }
        else
        {
            throw new ArgumentException("No room found for provided id");
        }
    }

    public void DeleteRoom(int id)
    {
        Room? selectedRoom = Room.GetRooms().Where((room) => room.Id == id).FirstOrDefault();
        if (selectedRoom != null)
        {
            if (Reservation.GetReservations().Where((reservation) =>
                        reservation.RoomId.Equals(selectedRoom) && reservation.Status != ReservationStatus.CANCELED)
                    .Count() ==
                0)
            {
                Room.RemoveRoom(selectedRoom);
            }
            else
            {
                throw new RoomRemovalException("Cannot remove room with active reservations");
            }
        }
        else
        {
            throw new ArgumentException("No room found for provided id");
        }
    }
}