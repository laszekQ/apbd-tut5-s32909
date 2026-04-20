using apbd_tutorial5_s32909.Models;
using apbd_tutorial5_s32909.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace apbd_tutorial5_s32909.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    [Route("{id:int}")]
    public IActionResult GetRoom(int id)
    {
        Room? r = Repository.Rooms.FirstOrDefault(r => r.Id == id);
        if (r == null)
            return NotFound();
        
        string output = $"{r.Id}\t{r.Name}\t{r.BuildingCode}\t{r.Floor}\t{r.Capacity}\t{r.HasProjector}\t{r.IsActive}";
        return Ok(output);
    }

    [HttpGet]
    public IActionResult GetRooms()
    {
        string output = string.Join("\n",Repository.Rooms.Select(r => 
            $"{r.Id}\t{r.Name}\t{r.BuildingCode}\t{r.Floor}\t{r.Capacity}\t{r.HasProjector}\t{r.IsActive}").ToList());
        return Ok(output);
    }

    [HttpGet]
    [Route("building/{buildingCode:int}")]
    public IActionResult GetRoomsFromBuildings(int buildingCode)
    {
        string output = string.Join("\n", Repository.Rooms.
            Where(r => r.BuildingCode == buildingCode).
            Select(r => 
            $"{r.Id}\t{r.Name}\t{r.BuildingCode}\t{r.Floor}\t{r.Capacity}\t{r.HasProjector}\t{r.IsActive}").ToList());
        return Ok(output);
    }
}