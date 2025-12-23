using CME.Model;
using System;
using System.Collections.Generic;

namespace CME.Interfaces
{
    public interface ICMEService
    {
        IEnumerable<CMEModel> GetAllCME(
     string speciality,
     DateTime? startDate,
     string address,
     string city,
     string state,
     string country,
     string zipCode,
     bool? isRegistered
 );
        Model.CMEModel GetCMEByCmeId(string cmeId);
        bool AddCME(Model.CMEModel cmeEvent);
        bool UpdateCME(string cmeId, CMEUpdateDTO cmeUpdate);
        bool DeleteCME(string cmeId, out string deletedTitle);
    }
}
