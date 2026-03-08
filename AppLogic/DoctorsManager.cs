using DataAccess.Crud;
using DataAccess.Entities;
using DTO;

namespace AppLogic;

public class DoctorsManager
{
    private readonly DoctorCrud _doctorCrud;

    public DoctorsManager(DoctorCrud doctorCrud)
    {
        _doctorCrud = doctorCrud;
    }

    public async Task<DoctorDto> CreateDoctorAsync(DoctorDto dto)
    {
        var entity = new Doctor
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Specialty = dto.Specialty,
            Phone = dto.Phone,
            Email = dto.Email
        };

        var created = await _doctorCrud.CreateAsync(entity);
        dto.Id = created.Id;
        return dto;
    }

    public async Task<List<DoctorDto>> GetAllDoctorsAsync()
    {
        var doctors = await _doctorCrud.GetAllAsync();

        return doctors.Select(d => new DoctorDto
        {
            Id = d.Id,
            FirstName = d.FirstName,
            LastName = d.LastName,
            Specialty = d.Specialty,
            Phone = d.Phone,
            Email = d.Email,
            Active = d.IsActive
        }).ToList();
    }
}