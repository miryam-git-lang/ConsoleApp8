class Customer 
{
	private static int idCounter = 0;
	public int Id { get; set; }
    public string Name { get; set; }
    public string Adress { get; set; }

    public Customer(string name, string adress)
    {
        idCounter++;
        Id = idCounter;
		Name = name;
        Adress = adress;
    }
   

}