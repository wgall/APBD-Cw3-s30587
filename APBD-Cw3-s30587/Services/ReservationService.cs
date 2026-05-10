using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Enums;
using APBD_Cw3_s30587.Exceptions;
using APBD_Cw3_s30587.Models;
using APBD_Cw3_s30587.Mappers;

namespace APBD_Cw3_s30587.Services;

public class ReservationService : IReservationService
{
    public ReservationDTO GetReservation(int id)
    {
        Reservation? result = Reservation.GetReservations().Where((r) => r.Id == id).FirstOrDefault();
        if (result != null)
            return ReservationMapping.ToDTO(result);
        else
            throw new NullReferenceException("Room not found");
    }

    public IEnumerable<ReservationDTO> GetReservations()
    {
        return Reservation.GetReservations().ConvertAll(r => ReservationMapping.ToDTO(r));
    }

    public IEnumerable<ReservationDTO> GetReservations(ReservationStatus status, int roomID, DateTime date)
    {
        List <ReservationDTO> result =  Reservation.GetReservations().Where((r) => r.Status == status &&
                                                                           r.RoomId.Equals(Room.GetRooms()
                                                                               .Find((room) => room.Id == roomID)))
                                                                                .ToList()
                                                                                .ConvertAll((res) => ReservationMapping.ToDTO(res));
        
        if (result.Count > 0)
        {
            return result;
        }
        else
        {
            throw new ArgumentException("Reservation not found for provided criteria");
        }
    }

    public void CreateReservation(ReservationDTO reservation)
    {

        Room room = GetRoom(reservation);
        if (room != null)
        {
            if (GetConcurrentReservation(room, reservation) == null)
            {
                ReservationMapping.ToDomain(reservation);
            }
            else
            {
                throw new InvalidRoomException("Selected Room is either inactive or is already booked for provided time range");
            }
        }
        else
        {
            throw new ArgumentException("Room not found");
        }
    }

    public void UpdateReservation(ReservationDTO reservation, int id)
    {
        Reservation? result = Reservation.GetReservations().Where(r => r.Id == id).FirstOrDefault();
        if (result != null)
        {
            if (GetConcurrentReservation(GetRoom(reservation), reservation) == null)
            {
                result.RoomId = reservation.RoomId != null
                    ? Room.GetRooms().Find((room) => room.Id == reservation.RoomId)
                    : result.RoomId;
                result.Date = reservation.Date != null ? reservation.Date : result.Date;
                result.StartTime = reservation.StartTime != null ? reservation.StartTime : result.StartTime;
                result.EndTime = reservation.EndTime != null ? reservation.EndTime : result.EndTime;
                result.Status = reservation.Status != null
                    ? ReservationService.CastStatus(reservation.Status)
                    : result.Status;
                result.OrganizerName =
                    reservation.OrganizerName != null ? reservation.OrganizerName : result.OrganizerName;
            }
            else
            {
                throw new InvalidRoomException("Room is unavailable in provided timerange");
            }
        }
        else
        {
            throw new ArgumentException("Reservation not found");
        }
    }

    private Room GetRoom(ReservationDTO reservation)
    {
        return Room.GetRooms().FirstOrDefault(r => r.Id == reservation.RoomId);
    }

    public void DeleteReservation(int id)
    {
        Reservation? result = Reservation.GetReservations().Where(r => r.Id == id).FirstOrDefault();
        if (result != null)
        {
            Reservation.deleteReservation(result);
        }
        else
        {
            throw new ArgumentException("Reservation not found");
        }
    }

    private Reservation? GetConcurrentReservation(Room room, ReservationDTO reservation)
    {
        if (!room.IsActive)
        {
            throw new InvalidRoomException("Room is inactive");
        }
        
        return Reservation.GetReservations()
            .FirstOrDefault(r =>
                {
                    return r.RoomId.Id == room.Id &&
                           r.Date.Equals(reservation.Date) &&
                           r.StartTime >= reservation.StartTime &&
                           r.EndTime <= reservation.EndTime;
                }
            );
    }
    public static ReservationStatus CastStatus(String status)
    {
        return status.ToUpper() switch
        {
            "PLANNED" => ReservationStatus.PLANNED,
            "CANCELED" => ReservationStatus.CANCELED,
            "CONFIRMED" => ReservationStatus.CONFIRMED
        };
    }

    public static DateTime CastDate(String date)
    {
        Console.WriteLine(date);
        return DateTime.Parse(date);
    }
}