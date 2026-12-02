
using Microsoft.AspNetCore.Mvc;
using ClinicAPI.Models;
using ClinicAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly ClinicDbContext db;

        public PatientController(ClinicDbContext context)
        {
            db = context;
        }

    
        [HttpPost]
        public async Task<IActionResult> AddPatient(Patient patient)
        {
            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            return Ok("Patient added successfully");
        }

        
        [HttpGet]
        public async Task<IActionResult> GetPatients()
        {
            var patients = await db.Patients.ToListAsync();

            return Ok(patients);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatient(int id)
        {
            var patient = await db.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            return Ok(patient);
        }

        // PATCH - Update Patient
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdatePatient(
            int id, [FromBody] Patient updatedPatient)
        {
            var patient = await db.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            patient.PatientName = updatedPatient.PatientName;
            patient.ContactNumber = updatedPatient.ContactNumber;
            patient.Age = updatedPatient.Age;
            patient.Email = updatedPatient.Email;

            await db.SaveChangesAsync();

            return Ok("Patient updated successfully");
        }

        // DELETE - Delete Patient
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var patient = await db.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            bool hasAppointments = await db.Appointments
                .AnyAsync(a => a.PatientId == id);

            if (hasAppointments)
            {
                return BadRequest(
                    "Cannot delete patient because appointments exist.");
            }

            db.Patients.Remove(patient);
            await db.SaveChangesAsync();

            return Ok("Patient deleted successfully");
        }
    }
}
