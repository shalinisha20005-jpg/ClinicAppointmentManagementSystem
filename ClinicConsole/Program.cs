using ClinicConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace ClinicConsole
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var http = new HttpClient();

            http.BaseAddress = new Uri("http://localhost:5226/");

            int choice;

            do
            {
                Console.WriteLine("\n================================");
                Console.WriteLine(" CLINIC APPOINTMENT MANAGEMENT");
                Console.WriteLine("================================");
                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. View Patients");
                Console.WriteLine("3. Add Doctor");
                Console.WriteLine("4. View Doctors");
                Console.WriteLine("5. Update Doctor");
                Console.WriteLine("6. Book Appointment");
                Console.WriteLine("7. Update Appointment Status");
                Console.WriteLine("8. View Appointments");
                Console.WriteLine("9. Search Appointments");
                Console.WriteLine("10. Reports");
                Console.WriteLine("11. Cancel Appointment");
                Console.WriteLine("12. Update Patient");
                Console.WriteLine("13. Delete Patient");
                Console.WriteLine("14. Delete Doctor");
                Console.WriteLine("15. Exit");

                Console.Write("\nEnter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {

                    case 1:
                        Patient patient = new Patient();

                        Console.Write("Enter Patient Name: ");
                        patient.PatientName = Console.ReadLine();

                        Console.Write("Enter Contact Number: ");
                        patient.ContactNumber = Console.ReadLine();

                        Console.Write("Enter Age: ");
                        patient.Age = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Email: ");
                        patient.Email = Console.ReadLine();

                        var response = await http.PostAsJsonAsync(
                            "api/Patient", patient);

                        if (response.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Patient added successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add patient");
                            Console.WriteLine(await response.Content.ReadAsStringAsync());
                        }

                        break;



                    case 2:
                        var patientResponse = await http.GetAsync("api/Patient");

                        if (patientResponse.IsSuccessStatusCode)
                        {
                            var patients = await patientResponse.Content
                                .ReadFromJsonAsync<List<Patient>>();

                            Console.WriteLine("\n========== PATIENT DETAILS ==========");

                            if (patients != null && patients.Count > 0)
                            {
                                foreach (var p in patients)
                                {
                                    Console.WriteLine("Patient ID: " + p.PatientId);
                                    Console.WriteLine("Name: " + p.PatientName);
                                    Console.WriteLine("Contact: " + p.ContactNumber);
                                    Console.WriteLine("Age: " + p.Age);
                                    Console.WriteLine("Email: " + p.Email);
                                    Console.WriteLine("--------------------------------");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No patients found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Unable to retrieve patients.");
                        }

                        break;



                    case 3:
                        Doctor doctor = new Doctor();

                        Console.Write("\nEnter Doctor Name: ");
                        doctor.DoctorName = Console.ReadLine();

                        Console.Write("Enter Specialization: ");
                        doctor.Specialization = Console.ReadLine();

                        Console.Write("Enter Consultation Fee: ");
                        doctor.ConsultationFee =
                            Convert.ToDecimal(Console.ReadLine());

                        var doctorResponse = await http.PostAsJsonAsync(
                            "api/Doctor", doctor);

                        if (doctorResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Doctor added successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add doctor");
                            Console.WriteLine(
                                await doctorResponse.Content.ReadAsStringAsync());
                        }

                        break;


                    case 4:
                        var doctorResponseList = await http.GetAsync("api/Doctor");

                        if (doctorResponseList.IsSuccessStatusCode)
                        {
                            var doctors = await doctorResponseList.Content
                                .ReadFromJsonAsync<List<Doctor>>();

                            Console.WriteLine("\n========== DOCTOR DETAILS ==========");

                            if (doctors != null && doctors.Count > 0)
                            {
                                foreach (var d in doctors)
                                {
                                    Console.WriteLine("Doctor ID: " + d.DoctorId);
                                    Console.WriteLine("Name: " + d.DoctorName);
                                    Console.WriteLine("Specialization: " + d.Specialization);
                                    Console.WriteLine("Consultation Fee: " + d.ConsultationFee);
                                    Console.WriteLine("--------------------------------");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No doctors found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Unable to retrieve doctors.");
                        }

                        break;

                    case 5:
                        Console.Write("Enter Doctor ID to update: ");
                        int doctorId = Convert.ToInt32(Console.ReadLine());

                        Doctor updatedDoctor = new Doctor();

                        Console.Write("Enter Doctor Name: ");
                        updatedDoctor.DoctorName = Console.ReadLine();

                        Console.Write("Enter new Specialization: ");
                        updatedDoctor.Specialization = Console.ReadLine();

                        Console.Write("Enter new Consultation Fee: ");
                        updatedDoctor.ConsultationFee =
                            Convert.ToDecimal(Console.ReadLine());

                        var updateResponse = await http.PatchAsJsonAsync(
                            $"api/Doctor/{doctorId}", updatedDoctor);

                        if (updateResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Doctor updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to update doctor.");
                            Console.WriteLine(
                                await updateResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 6:
                        Appointment appointment = new Appointment();

                        Console.Write("Enter Patient ID: ");
                        appointment.PatientId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Doctor ID: ");
                        appointment.DoctorId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Appointment Date (yyyy-MM-dd): ");
                        appointment.AppointmentDate =
                            Convert.ToDateTime(Console.ReadLine());

                        Console.Write("Enter Appointment Time (HH:mm): ");
                        appointment.AppointmentTime = Console.ReadLine();

                        appointment.Status = "Booked";

                        var appointmentResponse = await http.PostAsJsonAsync(
                            "api/Appointment", appointment);

                        if (appointmentResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Appointment booked successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to book appointment.");
                            Console.WriteLine(
                                await appointmentResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 7:
                        Console.Write("Enter Appointment ID: ");
                        int appointmentId = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter New Status (Booked/Completed/Cancelled): ");
                        string newStatus = Console.ReadLine();

                        var statusResponse = await http.PatchAsJsonAsync(
                            $"api/Appointment/{appointmentId}", newStatus);

                        if (statusResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Appointment status updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to update appointment status.");
                            Console.WriteLine(
                                await statusResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 8:
                        var appointmentListResponse =
                            await http.GetAsync("api/Appointment");

                        if (appointmentListResponse.IsSuccessStatusCode)
                        {
                            var appointments = await appointmentListResponse.Content
                                .ReadFromJsonAsync<List<Appointment>>();

                            Console.WriteLine("\n========== APPOINTMENT DETAILS ==========");

                            if (appointments != null && appointments.Count > 0)
                            {
                                foreach (var a in appointments)
                                {
                                    Console.WriteLine("Appointment ID: " + a.AppointmentId);
                                    Console.WriteLine("Patient ID: " + a.PatientId);
                                    Console.WriteLine("Doctor ID: " + a.DoctorId);
                                    Console.WriteLine("Date: " + a.AppointmentDate);
                                    Console.WriteLine("Time: " + a.AppointmentTime);
                                    Console.WriteLine("Status: " + a.Status);
                                    Console.WriteLine("--------------------------------");
                                }
                            }
                            else
                            {
                                Console.WriteLine("No appointments found.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Unable to retrieve appointments.");
                        }

                        break;

                    case 9:
                        Console.Write("Enter Appointment ID to search: ");
                        int searchId = Convert.ToInt32(Console.ReadLine());

                        var searchResponse = await http.GetAsync(
                            $"api/Appointment/{searchId}");

                        if (searchResponse.IsSuccessStatusCode)
                        {
                            var appointmentDetails = await searchResponse.Content
                                .ReadFromJsonAsync<Appointment>();

                            Console.WriteLine("\n========== APPOINTMENT FOUND ==========");
                            Console.WriteLine("Appointment ID: " + appointmentDetails.AppointmentId);
                            Console.WriteLine("Patient ID: " + appointmentDetails.PatientId);
                            Console.WriteLine("Doctor ID: " + appointmentDetails.DoctorId);
                            Console.WriteLine("Date: " + appointmentDetails.AppointmentDate);
                            Console.WriteLine("Time: " + appointmentDetails.AppointmentTime);
                            Console.WriteLine("Status: " + appointmentDetails.Status);
                        }
                        else
                        {
                            Console.WriteLine("Appointment not found.");
                        }

                        break;

                    case 10:
                        var reportResponse = await http.GetAsync("api/Appointment");

                        if (reportResponse.IsSuccessStatusCode)
                        {
                            var reportAppointments = await reportResponse.Content
                                .ReadFromJsonAsync<List<Appointment>>();

                            if (reportAppointments != null)
                            {
                                int total = reportAppointments.Count;
                                int booked = reportAppointments.Count(a => string.Equals(a.Status?.Trim(), "Booked",
                                                                      StringComparison.OrdinalIgnoreCase));


                                int completed = reportAppointments.Count(a =>
                                    string.Equals(a.Status?.Trim(), "Completed",
                                    StringComparison.OrdinalIgnoreCase));

                                int cancelled = reportAppointments.Count(a =>
                                    string.Equals(a.Status?.Trim(), "Cancelled",
                                    StringComparison.OrdinalIgnoreCase));

                                Console.WriteLine("\n========== APPOINTMENT REPORT ==========");
                                Console.WriteLine("Total Appointments: " + total);
                                Console.WriteLine("Booked Appointments: " + booked);
                                Console.WriteLine("Completed Appointments: " + completed);
                                Console.WriteLine("Cancelled Appointments: " + cancelled);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Unable to generate report.");
                        }

                        break;

                    case 11:
                        Console.Write("Enter Appointment ID to cancel: ");
                        int cancelId = Convert.ToInt32(Console.ReadLine());

                        var cancelResponse = await http.DeleteAsync(
                            $"api/Appointment/{cancelId}");

                        if (cancelResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Appointment cancelled successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to cancel appointment.");
                            Console.WriteLine(
                                await cancelResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 12:
                        Console.Write("Enter Patient ID to update: ");
                        int patientId = Convert.ToInt32(Console.ReadLine());

                        Patient updatedPatient = new Patient();

                        Console.Write("Enter new Patient Name: ");
                        updatedPatient.PatientName = Console.ReadLine();

                        Console.Write("Enter new Contact Number: ");
                        updatedPatient.ContactNumber = Console.ReadLine();

                        Console.Write("Enter new Age: ");
                        updatedPatient.Age = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter new Email: ");
                        updatedPatient.Email = Console.ReadLine();

                        var patientUpdateResponse = await http.PatchAsJsonAsync(
                            $"api/Patient/{patientId}", updatedPatient);

                        if (patientUpdateResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Patient updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to update patient.");
                            Console.WriteLine(
                                await patientUpdateResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 13:
                        Console.Write("Enter Patient ID to delete: ");
                        int deletePatientId = Convert.ToInt32(Console.ReadLine());

                        var deletePatientResponse = await http.DeleteAsync(
                            $"api/Patient/{deletePatientId}");

                        if (deletePatientResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Patient deleted successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to delete patient.");
                            Console.WriteLine(
                                await deletePatientResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 14:
                        Console.Write("Enter Doctor ID to delete: ");
                        int deleteDoctorId = Convert.ToInt32(Console.ReadLine());

                        var deleteDoctorResponse = await http.DeleteAsync(
                            $"api/Doctor/{deleteDoctorId}");

                        if (deleteDoctorResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine("Doctor deleted successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Failed to delete doctor.");
                            Console.WriteLine(
                                await deleteDoctorResponse.Content.ReadAsStringAsync());
                        }

                        break;

                    case 15:
                        Console.WriteLine("Thank you!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }

            } while (choice != 15);

            http.Dispose();
        }
    }
}