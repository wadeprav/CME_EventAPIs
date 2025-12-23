using CME.Model;
using System;
using System.Collections.Generic;

namespace CME.Interfaces
{
    public interface ICMEService
    {
        IEnumerable<CMEModel> GetAllCME(
            string title,
            string speciality,
            string cmeCategories,
            DateTime? startDateFrom,
            DateTime? startDateTo,
            int? creditsMin,
            int? creditsMax,
            string address,
            string city,
            string state,
            string country,
            string zipCode,
            bool? isRegistered,
            string speakerNames,
            string speakerSpecialities,
            bool? isKeySpeaker,
            string organizerName,
            string organizerEmail
        );
        Model.CMEModel GetCMEByCmeId(string cmeId);
        bool AddCME(Model.CMEModel cmeEvent);
        bool UpdateCME(string cmeId, CMEUpdateDTO cmeUpdate);
        bool DeleteCME(string cmeId, out string deletedTitle);
        bool DeleteAllCMEs(out long deletedCount);
    }
}
