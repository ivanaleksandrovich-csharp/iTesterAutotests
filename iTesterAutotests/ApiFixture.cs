namespace iTesterAutotests
{
    public class ApiFixture : IDisposable
    {
        public ApiClient Client { get; }

        public ApiFixture()
        {
            Client = new ApiClient();
        }

        public void Dispose()
        {
            Client.Dispose();
        }
    }

    [CollectionDefinition("API")] // коллекция тестов с именем "API"
    public class ApiCollection : ICollectionFixture<ApiFixture> { }
}