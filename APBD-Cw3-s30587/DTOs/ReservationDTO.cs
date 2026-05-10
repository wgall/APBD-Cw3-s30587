namespace APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Models;
using APBD_Cw3_s30587.Enums;


public class ReservationDTO
{
    
    public int RoomId { get; set;  }
    public string  OrganizerName { get; set; }
    public string Topic { get; set; }
    public DateTime Date { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public String Status { get; set; }
}