using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Appointments
{
    public enum Status
    {
        Scheduled = 0,
        InProgress = 1,
        Completed = 2,
        Cancelled = 3,
        NoShow = 4 ,
    }
}
