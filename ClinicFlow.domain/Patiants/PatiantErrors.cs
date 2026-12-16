using ClinicFlow.domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Patiants
{
    public static class CustomerErrors
    {
        public static Error NameRequired =>
            Error.Validation("Customer_Name_Required", "Customer name is required");

        public static Error PhoneNumberRequired =>
            Error.Validation("Customer_Number_Required", "Phone number is required");



        public static Error PatientExists =>
            Error.Conflict("Customer_Email_Exists", "A customer with this email already exists.");

        public static readonly Error InvalidPhoneNumber =
            Error.Conflict("Customer.InvalidPhoneNumber", "Phone number must be 7–15 digits and may start with '+'.");
    }
}
