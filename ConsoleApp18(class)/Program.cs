namespace ConsoleApp18_class_
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // task 1
            await ServeCustomerAsync("Anna", 3);
            await ServeCustomerAsync("Ivan", 2);
            await ServeCustomerAsync("Olena", 4);

            Console.WriteLine("\nAll customers have been served.");
        }

        static async Task ServeCustomerAsync(string name, int seconds)
        {
            Console.WriteLine($"Serving customer: {name}");

            await Task.Delay(seconds * 1000);

            Console.WriteLine($"{name} has been served.");

            // task 2
            try
            {
                await WriteLogAsync("Program started");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.WriteLine("Program finished.");
        }

        static async Task WriteLogAsync(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                throw new ArgumentNullException(nameof(message), "Message cannot be empty.");
            }

            Console.WriteLine("Writing log...");
            await Task.Delay(1000);
            Console.WriteLine("Log saved: " + message);
        }
    }
    }
}
