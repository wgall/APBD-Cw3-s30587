using APBD_Cw3_s30587.DTOs;
using APBD_Cw3_s30587.Exceptions;
using APBD_Cw3_s30587.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Cw3_s30587.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomController(IRoomService roomService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetRooms([FromQuery] int minCapacity, [FromQuery] bool hasProjector,
        [FromQuery] bool activeOnly)
    {
        if (minCapacity != 0)
        {
            try{
                return Ok(roomService.GetRooms(minCapacity, hasProjector, activeOnly));
            }catch(NullReferenceException e)
            {
                return NotFound(e.Message);
            }
        }
        else
        {
            return Ok(roomService.GetRooms());
        }
    }
    [HttpGet("{id:int}")]
    public IActionResult GetRoom([FromRoute] int id)
    {
        try
        {
            return Ok(roomService.GetRoom(id));
        }
        catch (NullReferenceException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpGet("building/{buildingCode:required}")]
    public IActionResult GetBuildings([FromRoute] string buildingCode)
    {
        try
        {
            return Ok(roomService.GetRooms(buildingCode));
        }catch(NullReferenceException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] RoomDTO room)
    {
        try
        {
            roomService.CreateRoom(room);
            return Created();
        }
        catch (ArgumentException e)
        {
            return BadRequest(e.Message);
        }
    }
    
    [HttpPut("{id:int}")]
    public IActionResult UpdateRoom([FromRoute] int id, [FromBody] RoomDTO room)
    {
        try
        {
            roomService.UpdateRoom(room,id);
            return Created();
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        try
        {
            roomService.DeleteRoom(id);
            return NoContent();
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
        catch (RoomRemovalException e)
        {
            return Conflict(e.Message);
        }
    }
}