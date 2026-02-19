using System.Xml.Linq;

class CargoOrder 
{
	private static int idCounter = 0;
	public int Id { get; set; }
	public int CustomerId { get; set; }
    public int CourierId { get; set; }
    public int TotalAmont { get; set; }
    public Status OrderStatus { get; set; }
    public DateTime CreatedAt { get; set; }
	public CargoOrder()
	{
		OrderStatus = Status.Created;
		idCounter++;
		Id = idCounter;
		CreatedAt = DateTime.Now;
	}

	public void UpdateStatus(Status newStatus)
	{
		if(OrderStatus == Status.Delivered || OrderStatus == Status.Cancelled)
		{
			throw new OrderStatusChangeException("You cant change status");
		}
	}
}
