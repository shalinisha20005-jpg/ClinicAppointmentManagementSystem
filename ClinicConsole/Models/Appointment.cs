
using System;

namespace ClinicConsole.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string AppointmentTime { get; set; }

        public string Status { get; set; }

        public decimal Fee { get; set; }

        public Patient Patient { get; set; }

        public Doctor Doctor { get; set; }
    }
}
