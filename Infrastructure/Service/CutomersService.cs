using Npgsql;

public class CustomersService:ICustomerService
{
    private string connString="Host=localhost;Port=5432;Database=exam3;Username=postgres;Password=1234";
    public void AddCustomers(Customers customer)
    {
       var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure = $@"insert into customers(fullname,phone,driverlicensenumber) values('{customer.FullName}','{customer.Phone}',
                    '{customer.DriverLicenseNumber}')";
      using var cmd = new NpgsqlCommand(qure,conn);
      cmd.ExecuteNonQuery();
    }
    public string Delete(int customerid)
    {
          var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"delete from customers where id={customerid}";
      using var cmd= new NpgsqlCommand(qure,conn);
      var delete = cmd.ExecuteNonQuery();
      return delete==0? "Can not delete" : "Deleted!";
    }
    public void GetAll()
    {      var conn = new NpgsqlConnection(connString);
       conn.Open();
       string qure =$@"select * from customers";
      using var cmd= new NpgsqlCommand(qure,conn);
       var show = cmd.ExecuteReader();
         while (show.Read())
         {
             Console.WriteLine($"{show["fullname"]},{show["phone"]},{show["driverlicensenumber"]},{show["isActive"]}");
         }
    }
    public string Update(int customerid, int newphone)
    {
          var conn = new NpgsqlConnection(connString);
          conn.Open();
          string qure = $@"update customers set dailyPrice={newphone} where id={customerid}";
          using var cmd = new NpgsqlCommand(qure,conn);
          var update = cmd.ExecuteNonQuery();
          return update==0? "Can not update" : "Updated!";
    }
    public  string Active()
    {
        var conn = new NpgsqlConnection(connString);
        conn.Open();
        string qure = $@"select count(r.customerId) from customers c join rentals r on r.customerId=c.id ";
        using var cmd = new NpgsqlCommand(qure,conn);
        int count = Convert.ToInt32(cmd.ExecuteScalar());
        if(count>2){return "Active";}
        else {return"Not active";}
    }
}


