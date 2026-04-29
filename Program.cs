using System;
using System.Threading.Tasks;
class Program
{
	static async Task Main(string[] args)
	{
		var task = DownloadDataAsync();
		Console.WriteLine("Fetching data from server...");
		string result = await task; 
		Console.WriteLine(result);
	}

	public static async Task<string> DownloadDataAsync()
	{
		await Task.Delay(2000); 
		return "Data from server";
	}
}