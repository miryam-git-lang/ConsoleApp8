using System.Diagnostics.Metrics;
using static System.Net.Mime.MediaTypeNames;

class Courier
{
	private static int idCounter = 0;
	public int Id { get; set; }
    public string Name { get; set; }
    public string Adress { get; set; }
	public bool IsAvailable { get; set; }
	public Courier(string name)
	{
		idCounter++;
		Id = idCounter;
		Name = name;
		IsAvailable = true;
	}

	
	
	private static Courier[] couriers = [];
}
