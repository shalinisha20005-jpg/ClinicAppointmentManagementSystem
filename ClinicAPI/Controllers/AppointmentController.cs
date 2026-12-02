using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Models;
using ClinicAPI.Data;

namespace ClinicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly ClinicDbContext db;

        public AppointmentController(ClinicDbContext context)
        {
            db = context;
        }

        // POST - Book Appointment
        [HttpPost]
        public async Task<IActionResult> BookAppointment(Appointment appointment)
        {
            var patient = await db.Patients.FindAsync(appointment.PatientId);

            if (patient == null)
            {
                return NotFound("Patient not found");
            }

            var doctor = await db.Doctors.FindAsync(appointment.DoctorId);

            if (doctor == null)
            {
                return NotFound("Doctor not found");
            }

            bool isBooked = await db.Appointments.AnyAsync(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate.Date == appointment.AppointmentDate.Date &&
                a.AppointmentTime == appointment.AppointmentTime &&
                a.Status != "Cancelled");

            if (isBooked)
            {
                return BadRequest("Doctor is not available at this time");
            }

            appointment.Fee = doctor.ConsultationFee;

            appointment.Status = "Booked";

            db.Appointments.Add(appointment);
            await db.SaveChangesAsync();

            return Ok("Appointment booked successfully");
        }

        // GET - View All Appointments
        [HttpGet]
        public async Task<IActionResult> GetAppointments()
        {
            var appointments = await db.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ToListAsync();

            return Ok(appointments);
        }

        // GET - Search Appointment by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppointment(int id)
        {
            var appointment = await db.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound("Appointment not found");
            }

            return Ok(appointment);
        }

        // PATCH - Update Appointment Status
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStatus(
            int id, [FromBody] string status)
        {
            var appointment = await db.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound("Appointment not found");
            }

            appointment.Status = status;

            await db.SaveChangesAsync();

            return Ok("Appointment status updated successfully");
        }

        // DELETE - Cancel Appointment
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var appointment = await db.Appointments.FindAsync(id);

            if (appointment == null)
            {
                return NotFound("Appointment not found");
            }

            appointment.Status = "Cancelled";

            await db.SaveChangesAsync();

            return Ok("Appointment cancelled successfully");
        }
    }
}