
using RetroCollectionService.DataModels;

namespace RetroCollectionService.Web;

public class ComputersApiClient(HttpClient httpClient)
{
    public async Task<List<Computer>> GetComputersAsync(int maxItems = 10, CancellationToken cancellationToken = default)
    {
        var computers = new List<Computer>();

        await foreach (var computer in httpClient.GetFromJsonAsAsyncEnumerable<Computer>("/api/v1/computer", cancellationToken))
        {
            if (computers.Count >= maxItems)
            {
                break;
            }

            if (computer is not null)
            {
                computers.Add(computer);
            }
        }

        return computers;
    }

    public async Task<Computer?> GetComputer(Guid id, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<Computer>($"/api/v1/computer/{id}", cancellationToken);
    }

    public async Task<HttpResponseMessage> CreateComputerAsync(Computer computer)
    {
        return await httpClient.PostAsJsonAsync<Computer>("/api/v1/computer", computer);
    }

    public async Task CreateComputerAsync(MultipartFormDataContent content)
    {
        //var response1 = await httpClient.PostAsync("/api/v1/computer/photo", content);
        //var newUploadResults = await response1.Content.ReadAsStringAsync();


        var computer =
            new Computer()
            {
                Manufacturer = "Apple",
                Model = "PowerBook 1400c",
                Type = ComputerTypes.Laptop,
                Cpu = new Cpu()
                {
                     Speed = 100,
                     SpeedType = SpeedTypes.MHz,
                     Bits = 32,
                },
                // Ram = new List<Ram>
                // {
                //     new Ram { RamPackageTypes = RamPackageTypes.Onbaord, Size = 40, SizeType = SizeTypes.MB }
                // },
                
                Maintenance = new Maintenance() { IsWorking = false }
            };

        var response = await httpClient.PostAsJsonAsync<Computer>("/api/v1/computer", computer);

        var foo = await response.Content.ReadAsStringAsync();
    }
}