namespace CME.Utilities
{
    using CME.Model;
    using MongoDB.Driver;
    using System.Collections.Generic;

    public static class MongoIndexes
    {
        public static void CreateUserIndexes(IMongoCollection<User> users)
        {
            var indexes = new List<CreateIndexModel<User>>
            {
                // 1️⃣ Unique Email Index (Login / Identity)
                new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.Email),
                    new CreateIndexOptions
                    {
                        Unique = true,
                        Name = "IX_User_Email_Unique"
                    }
                ),

                // 3️⃣ Phone Number Index (Optional / Login / OTP)
                new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.Mobile),
                    new CreateIndexOptions
                    {
                        Unique = true,
                        Sparse = true,
                        Name = "IX_User_PhoneNumber_Unique"
                    }
                ),

                // 4️⃣ Role Index (Admin / User / Manager filtering)
                new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.UserRole),
                    new CreateIndexOptions
                    {
                        Name = "IX_User_Role"
                    }
                ),

                // 5️⃣ IsActive Index (Soft delete / filtering)
                new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Ascending(u => u.IsActive),
                    new CreateIndexOptions
                    {
                        Name = "IX_User_IsActive"
                    }
                ),

               
                // 7️⃣ Compound Index (Email + IsActive)
                new CreateIndexModel<User>(
                    Builders<User>.IndexKeys
                        .Ascending(u => u.Email)
                        .Ascending(u => u.IsActive),
                    new CreateIndexOptions
                    {
                        Name = "IX_User_Email_IsActive"
                    }
                ),

                 // 6️⃣ CreatedAt Index (Sorting / Reports)
                new CreateIndexModel<User>(
                    Builders<User>.IndexKeys.Descending(u => u.CreatedAt),
                    new CreateIndexOptions
                    {
                        Name = "IX_User_CreatedAt"
                    }
                ),
               
        // CreatedBy (admin / system audits)
        new CreateIndexModel<User>(
            Builders<User>.IndexKeys.Ascending(u => u.CreatedBy),
            new CreateIndexOptions { Name = "IX_User_CreatedBy" }
        ),

        // UpdatedAt (recent changes)
        new CreateIndexModel<User>(
            Builders<User>.IndexKeys.Descending(u => u.UpdatedAt),
            new CreateIndexOptions { Name = "IX_User_UpdatedAt" }
        ),

        // UpdatedBy (tracking modifications)
        new CreateIndexModel<User>(
            Builders<User>.IndexKeys.Ascending(u => u.UpdatedBy),
            new CreateIndexOptions { Name = "IX_User_UpdatedBy" }
        ),

        // Compound: Active users ordered by creation
        new CreateIndexModel<User>(
            Builders<User>.IndexKeys
                .Ascending(u => u.IsActive)
                .Descending(u => u.CreatedAt),
            new CreateIndexOptions { Name = "IX_User_IsActive_CreatedAt" }
        )
    };

            users.Indexes.CreateMany(indexes);
        }
    }
}
