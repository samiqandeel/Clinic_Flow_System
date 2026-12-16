using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Common.Results
{
    public readonly record struct  Error
    {
        private Error(string code, string discription, ErrorKind type)
        {
            Code = code;
            Discription = discription;
            Type = type;
        }

        public string Code { get; }
        public string Discription { get; }
        public ErrorKind Type { get; }

        public readonly static Error None = new(String.Empty , String.Empty , ErrorKind.Failuer);


        // Factory method 
        public static Error Failuer(string code = nameof(Failuer), string discription = "Failuer Error")
            => new(code, discription, ErrorKind.Failuer);

        public static Error Notfound(string code = nameof(Notfound), string discription = "Notfound Error")
            => new(code, discription, ErrorKind.Notfound);

        public static Error UnExpected(string code = nameof(UnExpected), string discription = "UnExpected Error")
            => new(code, discription, ErrorKind.UnExpected);

        public static Error Validation(string code = nameof(Validation), string discription = "Validation Error")
            => new(code, discription, ErrorKind.Validation);

        public static Error Conflict(string code = nameof(Conflict), string discription = "Conflict Error")
            => new(code, discription, ErrorKind.Conflict);

        public static Error Autherization(string code = nameof(Autherization), string discription = "Autherization Error")
            => new(code, discription, ErrorKind.Autherization);

        public static Error Forbidden(string code = nameof(Forbidden), string discription = "Forbidden Error")
            => new(code, discription, ErrorKind.Forbidden);
    }
}
