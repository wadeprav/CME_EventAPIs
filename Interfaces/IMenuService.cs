using CME.Model;
using CME.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CME.Interface
{
    public interface IMenuService
    {
        Task<IEnumerable<MenuMasterModel>> GetAllMenusOrderedBySequence();
        Task<bool> DeleteById(string id);
        Task Create(MenuMasterModel menuModel);
    }
}
