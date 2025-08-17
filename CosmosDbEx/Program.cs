using CosmosDbEx;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;

var connstr = "AccountEndpoint=https://cosmosexacc.documents.azure.com:443/;AccountKey=zhorDui4i8NHJyoRl86jCSH5gt9GGFeyP2B5YWvkcaYa6lFTIPURn1ZNwFDd5uom0Hm95UPWm8g7ACDbn1n3QQ==;";
var cosmosClient = new CosmosClient(connstr);
var res = await cosmosClient.CreateDatabaseIfNotExistsAsync("mydb");
var db = res.Database;
var contRes = await db.CreateContainerIfNotExistsAsync("items", "/category");
var container = contRes.Container;
for(var i = 0; i < 10; i++)
{
    var item = new Item
    {
        id = Guid.NewGuid().ToString(),
        category = i % 2 == 0 ? "bob" : "tom"
    };
    await container.CreateItemAsync(item);
}

Console.WriteLine("Bobs:");
await foreach(var item in Iterate("bob"))
{
    Console.WriteLine(item);
}

Console.WriteLine("Toms:");
await foreach (var item in Iterate("tom"))
{
    Console.WriteLine(item);
}


async IAsyncEnumerable<Item> Iterate(string partitionKey)
{
    var feedIterator = container.GetItemLinqQueryable<Item>(requestOptions: new QueryRequestOptions
    {
        PartitionKey = new PartitionKey(partitionKey)
    }).ToFeedIterator();
    foreach (Item item in await feedIterator.ReadNextAsync())
    {
        yield return item;
    }
}