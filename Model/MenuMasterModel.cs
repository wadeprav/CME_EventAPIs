using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CME.Model
{
    public class MenuMasterModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string MenuName { get; set; }
        public string SubMenuName { get; set; }
        public string Route{ get; set; }
        public int Sequence{ get; set; }
        public bool RoleAccessSuperAdmin{ get; set; }
        public bool RoleAccessAdmin{ get; set; }
        public bool RoleAccessUser{ get; set; }
        public bool RoleAccessSalesUser{ get; set; }
        public bool IsActive{ get; set; }
    }
}
