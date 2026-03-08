using DataAccess.Context;
using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Crud;

public class DoctorCrud
{
    private readonly ClinicDbContext _context;

    // Contiene todos los métodos CRUD usando EF Core
    public DoctorCrud(ClinicDbContext context)
    {
        _context = context;
    }

    //Por lo que entiendo remplaza los stored procedures de la base de datos porque EF los hace automaticamente
    public async Task<Doctor> CreateAsync(Doctor doctor)
    {
        doctor.CreatedAt = DateTime.UtcNow;
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        return doctor;
    }

    public async Task<List<Doctor>> GetAllAsync()
    {
        return await _context.Doctors
            .Where(d => d.IsActive)
            .OrderBy(d => d.LastName)
            .ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        return await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Doctor?> UpdateAsync(int id, Doctor updatedDoctor)
    {
        var existing = await _context.Doctors.FindAsync(id);
        if (existing == null) return null;

        existing.FirstName = updatedDoctor.FirstName;
        existing.LastName = updatedDoctor.LastName;
        existing.Specialty = updatedDoctor.Specialty;
        existing.Phone = updatedDoctor.Phone;
        existing.Email = updatedDoctor.Email;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null) return false;

        doctor.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}