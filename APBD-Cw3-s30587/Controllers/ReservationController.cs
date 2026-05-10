using APBD_Cw3_s30587.Enums;
using APBD_Cw3_s30587.Models;
using APBD_Cw3_s30587.Services;
using Microsoft.AspNetCore.Mvc;
using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Exceptions;

namespace APBD_Cw3_s30587.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationController(IReservationService reservationService): ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations([FromQuery] String? date , [FromQuery] int roomId, [FromQuery] String? status)
    
    {
        if (roomId != 0)
        {
            try
            {
                return Ok(reservationService.GetReservations(ReservationService.CastStatus(status), 
                    roomId, ReservationService.CastDate(date)));
            }catch(ArgumentException e)
            {
                return NotFound(e.Message);
            }
        }
        else
        {
            return Ok(reservationService.GetReservations());
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetRoom([FromRoute] int id)
    {
        try
        {
            return Ok(reservationService.GetReservation(id));
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] ReservationDTO reservation)
    {
        try
        {
            reservationService.CreateReservation(reservation);
            return Created();
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
        catch (InvalidRoomException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation([FromRoute] int id, [FromBody] ReservationDTO reservation)
    {
        try
        {
            reservationService.UpdateReservation(reservation, id);
            return NoContent();
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
        catch (InvalidRoomException e)
        {
            return Conflict(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation([FromRoute] int id)
    {
        try
        {
            reservationService.DeleteReservation(id);
            return NoContent();
        }catch(ArgumentException e)
        {
            return NotFound(e.Message);
        }
    }
}