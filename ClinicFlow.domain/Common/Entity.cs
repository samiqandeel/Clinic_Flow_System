using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicFlow.domain.Common
{
    public class Entity
    {
        public  Guid Id { get; set; }
        private readonly List<DomainEvent> _domainevent = [];
        public IReadOnlyList<DomainEvent> domainEvents => _domainevent.AsReadOnly(); // Needed from Dispatcher (in Dbcontext) => ifrastracther layer 

        protected Entity() { }
        protected Entity(Guid id)
        {
             Id = id == Guid.Empty ? Guid.NewGuid() : id;   
        }

    
        public void AddDomainEvent (DomainEvent domainEvent)
        {
            _domainevent.Add(domainEvent);
        }
        public void RemoveDomainEvent (DomainEvent domainEvent)
        {
            _domainevent.Remove(domainEvent);
        }
        public void ClearDomainEvents ()
        {
            _domainevent.Clear();
        }
    }
}
