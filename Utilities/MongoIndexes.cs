namespace CME.Utilities
{
    using MongoDB.Driver;
    using CME.Model;

    public static class MongoIndexes
    {
        public static void CreateUserIndexes(IMongoCollection<User> users)
        {
            var emailIndex = new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.Email),
                new CreateIndexOptions
                {
                    Unique = true,
                    Name = "IX_User_Email_Unique"
                }
            );

            users.Indexes.CreateOne(emailIndex);
        }
    }

}
