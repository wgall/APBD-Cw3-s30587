namespace APBD_Cw3_s30587.Mappers;
using APBD_Cw3_s30587.Models;
using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Services;

public class ReservationMapping
{
    public static Reservation ToDomain(ReservationDTO Reservation)
    {
        return new Reservation(Room.GetRooms().Where(room => room.Id == Reservation.RoomId ).FirstOrDefault(), 
            Reservation.OrganizerName, Reservation.Topic, Reservation.Date ,Reservation.StartTime,
            Reservation.EndTime,  ReservationService.CastStatus(Reservation.Status));
    }

    public static ReservationDTO ToDTO(Reservation Reservation)
    {
        return new ReservationDTO()
        {
            RoomId =  Reservation.RoomId.Id,
            OrganizerName = Reservation.OrganizerName,
            Topic = Reservation.Topic,
            Date = Reservation.Date,
            StartTime = Reservation.StartTime,
            EndTime = Reservation.EndTime,
            Status = Reservation.Status.ToString(),
        };
    }
}