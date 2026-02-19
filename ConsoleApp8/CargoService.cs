using System.Diagnostics.Metrics;

class CargoService : ICargoService
{
	private static Customer[] customers = [];
	private static Courier[] couriers = [];
	private static CargoOrder[] orders = [];

	public void AddCustomer(Customer customer)
	{
		Array.Resize(ref customers, customers.Length + 1);
		customers[customers.Length - 1] = customer;
	}
	public void AddCourier(Courier courier)
	{
		Array.Resize(ref couriers, couriers.Length + 1);
		couriers[customers.Length - 1] = courier;
	}
	public void CreateOrder(CargoOrder order)
	{
		Customer foundCustomer1 = null;

		for(int i = 0; i< customers.Length; i++)
		{
			if (customers[i] != null && customers[i].Id == order.CustomerId)
			{
				foundCustomer1 = customers[i];
				break;
			}
			
		}

		if (foundCustomer1 == null)
		throw new CustomerNotFound("Customer is not found");

		Customer foundCustomer2 = null;
		for (int i = 0; i < couriers.Length; i++)
		{
			if (couriers[i] != null && couriers[i].Id == order.CourierId)
			{
				foundCustomer2 = customers[i];
				break;
			}

		}

		if (foundCustomer1 == null)
			throw new CourierNotFound("Courier is not found");

		for (int i = 0; i < customers.Length; i++)
		{

			if (couriers[i].IsAvailable == true)
			{
				foundCustomer1 = customers[i];
				break;
			}

		}

		if (foundCustomer1 == null)
			throw new CourierNotFound("Courier is not found");
	}
	public void CompleteOrder(int id)
	{

	}
}