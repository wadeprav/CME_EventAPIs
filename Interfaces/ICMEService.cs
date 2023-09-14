using CME.Model;
using System.Collections.Generic;

namespace CME.Interfaces
{
    public interface ICMEService
    {
        IEnumerable<Model.CMEModel> GetAllCME(string location);
        Model.CMEModel GetCMEByCmeId(string cmeId);
        void AddCME(Model.CMEModel cmeEvent);
        void UpdateCME(string id, Model.CMEModel cmeEvent);
        void DeleteCME(string id);
    }
}
