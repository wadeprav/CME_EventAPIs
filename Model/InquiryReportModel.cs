using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CME.Model
{
    public class InquiryReportModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string LeadDate{ get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string NameOfCompany { get; set; }
        public string Designation { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public string CommentsBySales{ get; set; }
        public string ReportId{ get; set; }
        public string InquiryType{ get; set; } //General Inquiry or request for sample
    }
}
