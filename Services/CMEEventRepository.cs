using CME.Interfaces;
using CME.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CME.Services
{
    public class CMEEventRepository : ICMEEventRepository
    {
        private readonly List<CMEEvent> _events;

        public CMEEventRepository()
        {
            // Initialize an empty list of CMEEvents
            _events = new List<CMEEvent>();
        }

        public IEnumerable<CMEEvent> GetAllEvents()
        {
            return _events;
        }

        public CMEEvent GetEventById(int id)
        {
            return _events.FirstOrDefault(e => e.CMEId == id);
        }

        public void AddEvent(CMEEvent cmeEvent)
        {
            if (cmeEvent == null)
            {
                throw new ArgumentNullException(nameof(cmeEvent));
            }

            // Generate a unique ID (for demonstration purposes)
            cmeEvent.CMEId = _events.Count + 1;

            _events.Add(cmeEvent);
        }

        public void UpdateEvent(int id, CMEEvent cmeEvent)
        {
            var existingEvent = _events.FirstOrDefault(e => e.CMEId == id);
            if (existingEvent != null)
            {
                // Update the existing event with the new data
                existingEvent.CMEName = cmeEvent.CMEName;
                existingEvent.CMECity = cmeEvent.CMECity;
                // Update other properties as needed
            }
        }

        public void DeleteEvent(int id)
        {
            var eventToDelete = _events.FirstOrDefault(e => e.CMEId == id);
            if (eventToDelete != null)
            {
                _events.Remove(eventToDelete);
            }
        }
    }
}
