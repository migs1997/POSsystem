using MongoDB.Driver;

namespace POS
{
    public static class MongoDBConnection
    {
        private static readonly string connectionString =
            "mongodb+srv://MobApp:admin123@cluster0.k28aler.mongodb.net/mobapp?retryWrites=true&w=majority&appName=Cluster0";

        private static readonly MongoClient client = new MongoClient(connectionString);

        public static IMongoDatabase Database { get; } = client.GetDatabase("mobapp");
    }
}
