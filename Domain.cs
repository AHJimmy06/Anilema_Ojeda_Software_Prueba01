using System;

namespace Añilema_Ojeda_Software_P01
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }

    public enum AppointmentStatus
    {
        Scheduled = 1,
        Cancelled = 2,
        Completed = 3
    }

    public record Email
    {
        public string Value { get; }

        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new BusinessRuleException($"{nameof(email)} es requerido");
            }

            if (!email.Contains("@"))
            {
                throw new BusinessRuleException($"{nameof(email)} no es válido");
            }

            Value = email;
        }
    }

    public class Patient
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public Email Email { get; private set; }

        public Patient(string name, Email email)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"{nameof(name)} es requerido");
            }

            if (email is null)
            {
                throw new BusinessRuleException($"{nameof(email)} es requerido");
            }

            Name = name;
            Email = email;
            Id = Guid.CreateVersion7();
        }
    }

    public class Dentist
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public Email Email { get; private set; }

        public Dentist(string name, Email email)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException($"{nameof(name)} es requerido");
            }

            if (email is null)
            {
                throw new BusinessRuleException($"{nameof(email)} es requerido");
            }

            Name = name;
            Email = email;
            Id = Guid.CreateVersion7();
        }
    }

    public class Appointment
    {
        public Guid Id { get; private set; }
        public Guid PatientId { get; private set; }
        public Guid DentistId { get; private set; }
        public AppointmentStatus Status { get; private set; }

        public Appointment(Guid patientId, Guid dentistId)
        {
            Id = Guid.CreateVersion7();
            PatientId = patientId;
            DentistId = dentistId;
            Status = AppointmentStatus.Scheduled;
        }

        public void Cancel()
        {
            if (Status == AppointmentStatus.Completed)
            {
                throw new BusinessRuleException("No se puede cancelar una cita completada");
            }

            if (Status == AppointmentStatus.Cancelled)
            {
                throw new BusinessRuleException("La cita ya se encuentra cancelada");
            }

            Status = AppointmentStatus.Cancelled;
        }
        
        public void Complete()
        {
            if (Status == AppointmentStatus.Cancelled)
            {
                throw new BusinessRuleException("No se puede completar una cita cancelada");
            }

            Status = AppointmentStatus.Completed;
        }
    }
}
