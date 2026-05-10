namespace APBD_Cw3_s30587.DTOs;

public class RoomDTO
{
    public string? Name { get; set; }
    public string? BuildingCode { get; set; }
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
}