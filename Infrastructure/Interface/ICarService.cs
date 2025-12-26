public interface ICarService
{
    public void AddCar(Car car);
    public string Update(int carid,decimal newprice);
    public string Delete(int carid);
    public void GetAll();

}