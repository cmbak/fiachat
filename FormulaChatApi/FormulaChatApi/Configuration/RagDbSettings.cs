namespace FormulaChatApi.Configuration;

public class RagDbSettings
{
    public string ConnectionString { get; set; }
    public string DatabaseName { get; set; }
    public string VectorCollectionName { get; set; }
    public string QueryHistoryCollectionName { get; set; }
}