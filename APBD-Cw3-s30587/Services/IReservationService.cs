using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Enums;
using APBD_Cw3_s30587.Models;
namespace APBD_Cw3_s30587.Services;

public interface IReservationService
{
    ReservationDTO GetReservation(int id);
    IEnumerable<ReservationDTO> GetReservations();
    IEnumerable<ReservationDTO> GetReservations(ReservationStatus status, int roomID, DateTime date);
    void CreateReservation(ReservationDTO reservation);
    void UpdateReservation(ReservationDTO reservation, int id);
    void DeleteReservation(int id);
}