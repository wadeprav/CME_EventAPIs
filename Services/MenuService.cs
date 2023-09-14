using CME.Interface;
using CME.Model;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using CME.Model;

namespace CME.Services
{
    public class MenuService : IMenuService
    {
        private readonly IMongoCollection<MenuMasterModel> _Menu;
        public MenuService(IMongoClient client, string databaseName)
        {
            var database = client.GetDatabase(databaseName);
            _Menu = database.GetCollection<MenuMasterModel>("MenuMaster");
        }
        public async Task<IEnumerable<MenuMasterModel>> GetAllMenusOrderedBySequence()
        {
            var filter = Builders<MenuMasterModel>.Filter.Empty;
            var sort = Builders<MenuMasterModel>.Sort.Ascending(menu => menu.Sequence);

            return await _Menu.Find(filter).Sort(sort).ToListAsync();
        }
        public async Task Create(MenuMasterModel menuMasterModel)
        {
            try
            {
                await _Menu.InsertOneAsync(menuMasterModel);
            }
            catch (System.Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteById(string id)
        {
            var filter = Builders<MenuMasterModel>.Filter.Eq("_id", ObjectId.Parse(id));
            var result = await _Menu.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }
    }
}
