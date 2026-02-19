internal class CustomExceptions : Exception
{
	public CustomExceptions(string message): base(message)
	{

	}
}

public class OrderStatusChangeException : Exception
{
	public OrderStatusChangeException(string message) : base(message) { }
}

public class CustomerNotFound : Exception
{
	public CustomerNotFound(string message) : base(message) { }
}

public class CourierNotFound : Exception
{
	public CourierNotFound(string message) : base(message) { }
}
