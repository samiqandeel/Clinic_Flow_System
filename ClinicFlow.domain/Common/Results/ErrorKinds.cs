using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Common.Results
{
    public enum  ErrorKind
    {
        Failuer ,
        Notfound ,
        UnExpected ,
        Validation ,
        Conflict ,
        Autherization,
        Forbidden
    }
}
