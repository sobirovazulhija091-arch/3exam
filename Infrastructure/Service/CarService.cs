using Npgsql;

public class CarService:ICarService
{
    private string connString="Host=localhost;Port=5432;Database=exam3;Username=postgres;Password=1234";

    public void AddCar(Car car)
    {
       var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"insert into cars(brand,model,year,dailyPrice) values('{car.Brand}','{car.Model}',
                    {car.Year},{car.DailyPrice})";
      using var cmd= new NpgsqlCommand(qure,conn);
      cmd.ExecuteNonQuery();
    }
   public string Delete(int carid)
    {
         var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"delete from cars where id={carid}";
      using var cmd= new NpgsqlCommand(qure,conn);
      var delete = cmd.ExecuteNonQuery();
      return delete==0? "Can not delete" : "Deleted!";
    }
   public void GetAll()
    {
             var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"select * from cars";
      using var cmd= new NpgsqlCommand(qure,conn);
       var show = cmd.ExecuteReader();
       while (show.Read())
       {
         Console.WriteLine($"{show["brand"]},{show["model"]},{show["dailyPrice"]},{show["isAvailable"]},{show["year"]}");
       }
    }
   public void GetCoutCars()
    {
           var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"select count(*) from cars";
       using var cmd= new NpgsqlCommand(qure,conn);
       int count = Convert.ToInt32(cmd.ExecuteScalar());
       Console.WriteLine($"Numbers of cars: {count}");
    }
   public string Update(int carid, decimal newprice)
    {
          var conn = new NpgsqlConnection(connString);
          conn.Open();
          string qure = $@"update cars set dailyPrice={newprice} where id={carid}";
          using var cmd = new NpgsqlCommand(qure,conn);
        var update = cmd.ExecuteNonQuery();
        return update==0? "Can not update" : "Updated!";

    }
     public void Availablecar()
    {
        var conn = new NpgsqlConnection(connString);
        conn.Open();
        string qure = $@"select c.isAvailable  from cars c join rentals r on r.carId=c.id where  c.isAvailable = true";
        using var cmd = new NpgsqlCommand(qure,conn);
        var result = Convert.ToBoolean(cmd.ExecuteScalar());

    if (result)
        Console.WriteLine("Car is available");
    else
        Console.WriteLine("Car is not available");
    }
 public void Cost()
    {
        var conn = new NpgsqlConnection(connString);
        conn.Open();
        string qure = $@"select avg(dailyPrice) from  cars limit 2";
        using var cmd = new NpgsqlCommand(qure,conn);
        int avg =Convert.ToInt32(cmd.ExecuteScalar());
        Console.WriteLine($"Total price: {avg}");
    }
}