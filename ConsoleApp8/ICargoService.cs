internal interface ICargoService
{
	public void AddCustomer(Customer customer);
    public void AddCourier(Courier couriers);
    public void CreateOrder(CargoOrder orders);
    public void CompleteOrder(int id);

}
