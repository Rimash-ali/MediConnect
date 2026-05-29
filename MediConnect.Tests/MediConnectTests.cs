using MediConnect.Models;
using MediConnect.Services;
using NUnit.Framework;

namespace MediConnect.Tests;

[TestFixture]
public class MediConnectTests
{
    [Test]
    public void AddDoctorRecord_WithValidData_AddsDoctorSuccessfully()
    {
        ClinicSystem clinic = new();

        OperationResult result = clinic.AddDoctor("D1", "Dr Smith", "L002", "Neurology");

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True);
            Assert.That(clinic.Doctors, Has.Count.EqualTo(1));
            Assert.That(clinic.Doctors[0].Specialization, Is.EqualTo("Neurology"));
        });
    }

    [Test]
    public void RegisterPatient_WithValidData_CreatesPatientRecord()
    {
        ClinicSystem clinic = new();

        OperationResult result = clinic.RegisterPatient("P1", "Ahmed", "0779876543");

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True);
            Assert.That(clinic.Patients, Has.Count.EqualTo(1));
            Assert.That(clinic.Patients[0].Name, Is.EqualTo("Ahmed"));
        });
    }

    [Test]
    public void AssignDoctorToWard_WithValidIds_AssignsDoctorSuccessfully()
    {
        ClinicSystem clinic = new();
        clinic.AddDoctor("D1", "Dr Smith", "L002", "Neurology");
        clinic.AddICU("W2", "Critical Care ICU", 8, 4);

        OperationResult result = clinic.AssignDoctorToWard("D1", "W2");

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True);
            Assert.That(clinic.FindWard("W2")!.AssignedDoctor!.DoctorID, Is.EqualTo("D1"));
        });
    }

    [Test]
    public void ScheduleAppointment_WithDoctorAssigned_SchedulesSuccessfully()
    {
        ClinicSystem clinic = new();
        clinic.AddDoctor("D1", "Dr Smith", "L002", "Neurology");
        clinic.AddICU("W2", "Critical Care ICU", 8, 4);
        clinic.AssignDoctorToWard("D1", "W2");
        clinic.RegisterPatient("P1", "Ahmed", "0779876543");

        OperationResult result = clinic.ScheduleAppointment("P1", "W2", "2026-06-10");

        Assert.Multiple(() =>
        {
            Assert.That(result.Success, Is.True);
            Assert.That(clinic.Appointments, Has.Count.EqualTo(1));
            Assert.That(clinic.Appointments[0].AppointmentID, Is.EqualTo("A01"));
            Assert.That(clinic.Appointments[0].Date, Is.EqualTo("2026-06-10"));
        });
    }

    [Test]
    public void GetAppointmentDetails_AfterScheduling_DisplaysCorrectInformation()
    {
        ClinicSystem clinic = new();
        clinic.AddDoctor("D1", "Dr Smith", "L002", "Neurology");
        clinic.AddICU("W2", "Critical Care ICU", 8, 4);
        clinic.AssignDoctorToWard("D1", "W2");
        clinic.RegisterPatient("P1", "Ahmed", "0779876543");
        clinic.ScheduleAppointment("P1", "W2", "2026-06-10");

        string details = clinic.GetAppointmentDetails().Single();

        Assert.Multiple(() =>
        {
            Assert.That(details, Does.Contain("A01"));
            Assert.That(details, Does.Contain("Ahmed"));
            Assert.That(details, Does.Contain("Critical Care ICU"));
            Assert.That(details, Does.Contain("Dr Smith"));
        });
    }
}
