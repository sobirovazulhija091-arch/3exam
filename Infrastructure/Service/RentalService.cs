using Npgsql;

public class RentalService:IRentalService
{
    private string connString="Host=localhost;Port=5432;Database=exam3;Username=postgres;Password=1234";

    public void AddRental(Rental rental)
    {
        var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure = @"insert into rentals(rentdate,totalprice,returndate) values(@RentDate,@TotalPrice,@ReturnDate)";
      using var cmd = new NpgsqlCommand(qure,conn);
      cmd.Parameters.AddWithValue("@RentDate",rental.RentDate);
      cmd.Parameters.AddWithValue("@TotalPrice",rental.TotalPrice);
      cmd.Parameters.AddWithValue("@ReturnDate",rental.ReturnDate); 
           cmd.ExecuteNonQuery();
    }
    public string Delete(int rentalid)
    {
          var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"delete from rentals where id={rentalid}";
      using var cmd= new NpgsqlCommand(qure,conn);
      var delete = cmd.ExecuteNonQuery();
      return delete==0? "Can not delete" : "Deleted!";
    }
    public void GetAll()
    {
           var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"select r.*,c.brand as car_brand from rental join cars c on  c.id=r.carId  where extrac(year from returndate)>2000";
      using var cmd= new NpgsqlCommand(qure,conn);
       var show = cmd.ExecuteReader();
        while (show.Read())
        {
             Console.WriteLine($"{show["returndate"]},'{show["car_brand"]}'");
        }
    }
   public string Update(int rentalid, decimal newtotaleprice)
    {
         var conn = new NpgsqlConnection(connString);
          conn.Open();
          string qure = $@"update rentals set totalPrice={newtotaleprice} where id={rentalid}";
          using var cmd = new NpgsqlCommand(qure,conn);
        var update = cmd.ExecuteNonQuery();
        return update==0? "Can not update" : "Updated!";

    }
   
}
