class CargoOrder
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int CourierId { get; set; }

    public int Sum { get; set; }
    
    public Status OrderStatus { get; set; }

    public DateTime CreatedAt { get; set; }


    public void UptadeStatus(Status status)
    {

    }
}
