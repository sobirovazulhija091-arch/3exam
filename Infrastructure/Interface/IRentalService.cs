public interface IRentalService
{
    public void AddRental(Rental rental);
    public string Update(int rentalid,decimal newtotaleprice);
    public string Delete(int rentalid);
    public void GetAll();
}