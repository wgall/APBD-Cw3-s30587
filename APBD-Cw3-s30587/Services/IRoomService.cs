using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Models;

namespace APBD_Cw3_s30587.Services;

public interface IRoomService
{
    RoomDTO GetRoom(int id);
    IEnumerable<RoomDTO> GetRooms();
    IEnumerable<RoomDTO> GetRooms(string BuildingCode);
    IEnumerable<RoomDTO> GetRooms(int minCapacity, bool hasProjector, bool activeOnly);
    void CreateRoom(RoomDTO room);
    void UpdateRoom(RoomDTO room, int id);
    void DeleteRoom(int id);
}