using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Common
{
    public abstract class DomainEvent : INotification; // =>  (MediatR Backage)
    
}
