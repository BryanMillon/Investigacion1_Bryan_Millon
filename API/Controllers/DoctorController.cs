using AppLogic;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorController : ControllerBase
{
    private readonly DoctorsManager _manager;

    public DoctorController(DoctorsManager manager)
    {
        _manager = manager;
    }

    // POST /api/doctor
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DoctorDto dto)
    {
    var created = await _manager.CreateDoctorAsync(dto);
        return Ok(created);
    }

    // GET /api/doctor
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var doctors = await _manager.GetAllDoctorsAsync();
        return Ok(doctors);
    }
}