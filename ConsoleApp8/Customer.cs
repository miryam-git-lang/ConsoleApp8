class Customer : ICargoService
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Adress { get; set; }

    private static Customer[] customers = [];
    public override void AddCustomer(Customer customer)
    {
        foreach (Customer customers in Customer[])
        {

        }
    }
}