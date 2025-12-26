public interface ICustomerService
{
    public void AddCustomers(Customers customer);
    public string Update(int customerid,int newphone);
    public string Delete(int customerid);
    public void GetAll();
}