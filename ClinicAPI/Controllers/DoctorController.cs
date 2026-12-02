
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Models;
using ClinicAPI.Data;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly ClinicDbContext db;

        public DoctorController(ClinicDbContext context)
        {
            db = context;
        }

        // POST - Add Doctor
        [HttpPost]
        public async Task<IActionResult> AddDoctor(Doctor doctor)
        {
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();

            return Ok("Doctor added successfully");
        }

        // GET - View All Doctors
        [HttpGet]
        public async Task<IActionResult> GetDoctors()
        {
            var doctors = await db.Doctors.ToListAsync();

            return Ok(doctors);
        }

        // GET - View Doctor by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctor(int id)
        {
            var doctor = await db.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            return Ok(doctor);
        }

        // PATCH - Update Doctor
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateDoctor(
            int id, [FromBody] Doctor updatedDoctor)
        {
            var doctor = await db.Doctors.FindAsync(id);

            Console.WriteLine("Old Name: " + doctor?.DoctorName);
            Console.WriteLine("New Name: " + updatedDoctor.DoctorName);

            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            doctor.DoctorName = updatedDoctor.DoctorName;
            doctor.Specialization = updatedDoctor.Specialization;
            doctor.ConsultationFee = updatedDoctor.ConsultationFee;

            await db.SaveChangesAsync();

            return Ok("Doctor updated successfully");
        }

        

        // DELETE - Delete Doctor
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await db.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            bool hasAppointments = await db.Appointments
                .AnyAsync(a => a.DoctorId == id);

            if (hasAppointments)
            {
                return BadRequest(
                    "Cannot delete doctor because appointments exist.");
            }

            db.Doctors.Remove(doctor);
            await db.SaveChangesAsync();

            return Ok("Doctor deleted successfully");
        }
    }
}
