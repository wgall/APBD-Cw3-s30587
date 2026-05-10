using APBD_Cw3_s30587.Enums;

namespace APBD_Cw3_s30587.Models;

public class Reservation
{

    private static List<Reservation> _reservations = new List<Reservation>();
    
    public int Id;
    public Room RoomId { get; set;  }
    public string  OrganizerName { get; set; }
    public string Topic { get; set; }
    public DateTime Date { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public ReservationStatus Status { get; set; }

    public Reservation(Room room, string organizerName, string topic, DateTime date, DateTime startTime, DateTime endTime, ReservationStatus status)
    {
        try
        {
            this.Id = _reservations.Count + 1;
            this.RoomId = room;
            this.OrganizerName = organizerName;
            this.Topic = topic;
            this.Date = date;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.Status = status;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }

        _reservations.Add(this);
        
    }

    public void setEndTime(DateTime endTime)
    {
        if (endTime > this.StartTime)
        {
            this.EndTime = endTime;
        }
        else
        {
            throw new ArgumentException("EndTime must be after StartTime");
        }
    }
    
    public static List<Reservation> GetReservations()
    {
        return new List<Reservation>(_reservations);
    }

    public void SetStatus(ReservationStatus status)
    {
        this.Status = status;
    }
    
    public static void deleteReservation(Reservation reservation)
    {
        _reservations.Remove(reservation);
    }
}