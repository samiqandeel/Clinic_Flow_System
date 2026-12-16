using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Common
{
    public abstract class AuditableEntity : Entity
    {
        protected AuditableEntity()
        { }

        protected AuditableEntity(Guid id)
            : base(id)
        {
        }
        public DateTimeOffset CreaedAtUtc { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset LastModifiedAtUtc { get; set; }
        public string? LastModifiedBy { get; set; }


        
    }
}
