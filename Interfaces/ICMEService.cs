using CME.Model;
using System.Collections.Generic;

namespace CME.Interfaces
{
    public interface ICMEService
    {
        IEnumerable<Model.CMEModel> GetAllCME(string location);
        Model.CMEModel GetCMEByCmeId(string cmeId);
        bool AddCME(Model.CMEModel cmeEvent);
        bool UpdateCME(string id, Model.CMEModel cmeEvent);
        bool DeleteCME(string id);
    }
}
