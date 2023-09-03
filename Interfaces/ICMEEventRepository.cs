using CME.Model;
using System.Collections.Generic;

namespace CME.Interfaces
{
    public interface ICMEEventRepository
    {
        IEnumerable<CMEEvent> GetAllEvents();
        CMEEvent GetEventById(int id);
        void AddEvent(CMEEvent cmeEvent);
        void UpdateEvent(int id, CMEEvent cmeEvent);
        void DeleteEvent(int id);
    }
}
