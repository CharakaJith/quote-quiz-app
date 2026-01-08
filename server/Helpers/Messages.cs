namespace server.Helpers
{
    public static class Messages
    {
        // database connection messages        
        public const string DbConnectionSuccess = "Database connection successful!";
        public const string DbConnectionFail = "Database connection failed!";
        public const string DbConnectionError = "Error connecting to database: {0}";

        // initial admin seed messages
        public const string AdminConfigMissing = "Initial admin {0} not found in config!";
        public const string AdminCreated = "Initial admin seeded successfully!";
        public const string AdminExists = "Admin already exists, skipping seeding!";

        // server error
        public const string ServerError = "Internal server error. Please try again.";
    }
}