using Async;

Console.WriteLine("Task 1");

static async Task<List<User>> getUsersAsync()
{
    Console.WriteLine("Getting users...");
    await Task.Delay(2000);
    Console.WriteLine("Users retrieved.");
    return new List<User>();
}

static async Task<List<Product>> getProductsAsync()
{
    Console.WriteLine("Getting products...");
    await Task.Delay(3000);
    Console.WriteLine("Products retrieved.");
    return new List<Product>();
}

var tasks = new List<Task>
{
    getUsersAsync(),
    getProductsAsync()
};

await Task.WhenAll(tasks);

Console.WriteLine("Data retrieval complete.");


Console.WriteLine("Task 2");

static async Task<int> ReturnNumberAfterDelay(int number, int delay)
{
    Console.WriteLine($"Starting task for number {number} with delay {delay}ms...");
    await Task.Delay(delay);
    Console.WriteLine("Number returned: " + number);
    return number;
}

// get sum of numbers after delay

var tasks2 = new List<Task<int>>
{
    ReturnNumberAfterDelay(5, 2000),
    ReturnNumberAfterDelay(10, 3000),
    ReturnNumberAfterDelay(15, 1000)
};

var results = await Task.WhenAll(tasks2);

var sum = results.Sum();
Console.WriteLine("Sum of numbers: " + sum);


Console.WriteLine("Task 3");

var random = new Random();

static async Task throwSometimesError()
{
    await Task.Delay(1000);
    if (new Random().Next(2) == 0)
    {
        throw new Exception("Random error occurred!");
    }
    Console.WriteLine("No error occurred.");
}


try
{
    await throwSometimesError();
}
catch (Exception ex)
{
    Console.WriteLine("An error occured: " + ex.Message);
}