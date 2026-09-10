using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Xml;
using Azure.Data.Tables;

namespace TableStorage
{
    public static class StoreData
    {
        [FunctionName("StoreData")]

        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req, ILogger log)
        {
            log.LogInformation("Store data in Azure.");
            string partitionKey = req.Query["partitionKey"];
            string rowKey = req.Query["rowKey"];
            string name = req.Query["name"];
            string description = req.Query["description"];

            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey) ||
                string.IsNullOrEmpty(name) || string.IsNullOrEmpty(description))
            {
                return new BadRequestObjectResult("Please pass a name in the query string or in the request body for a personalized response.");
            }
            var data = new Myentity
            {
                PartitionKey = partitionKey,
                RowKey = rowKey,
                Name = name,
                Description = description
            };
            string connectionnString = FunctionStorageSettings.Require("AzureWebJobsStorage");
            var serviceClient = new TableServiceClient(connectionnString);
            var tableClient = serviceClient.GetTableClient(FunctionStorageSettings.Require("TableName"));
            await tableClient.CreateIfNotExistsAsync();
            await tableClient.AddEntityAsync(data);
            return new OkObjectResult("Data input successful");
        }

    }
}