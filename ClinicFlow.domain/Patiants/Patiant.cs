using ClinicFlow.domain.Common;
using ClinicFlow.domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace ClinicFlow.domain.Patiants
{
    public sealed class Patient : AuditableEntity
    {
        public string? Name { get; private set; }
        public string? PhoneNumber { get; private set; }


        private Patient()
        { }

        private Patient(Guid id, string name, string phoneNumber)
            : base(id)
        {
            Name = name;
            PhoneNumber = phoneNumber;
          
        }

        public static Result<Patient> Create(Guid id, string name, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return CustomerErrors.NameRequired;
            }

            if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
            {
                return CustomerErrors.InvalidPhoneNumber;
            }


            return new Patient(id, name, phoneNumber);
        }

        public Result<Updated> Update(string name, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return CustomerErrors.NameRequired;
            }


            if (string.IsNullOrWhiteSpace(phoneNumber) || !Regex.IsMatch(phoneNumber, @"^\+?\d{7,15}$"))
            {
                return CustomerErrors.InvalidPhoneNumber;
            }

            Name = name;
            PhoneNumber = phoneNumber;

            return Result.Updated;
        }

    }
}
