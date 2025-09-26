using Assignment.AirlineDbContext;
using Assignment.Models;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var EgyptAir = new Airline
            //{
            //    Name = "EgyptAir",
            //    ContactPerson = "Ahmed Ali",
            //    Phone = 0123456789,
            //    Address = "Cairo"
            //};

            //dBContext.Set<Airline>().Add(EgyptAir);
            //dBContext.SaveChanges();
            #endregion
            #region Q02
            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var EgyptAir = dBContext.Set<Airline>().FirstOrDefault(A => A.Name == "EgyptAir");
            //if (EgyptAir is null)
            //{
            //    Console.WriteLine("EgyptAir Is null");
            //    return; 
            //}

            //var model01 = new AirCraft
            //{
            //    Name = "Model01",
            //    Capacity = 180,
            //    AirlineId = EgyptAir.Id
            //};

            //dBContext.Set<AirCraft>().Add(model01);
            //dBContext.SaveChanges();
            #endregion
            #region Q03
            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var model02 = dBContext.Set<Airline>().FirstOrDefault(A => A.Name == "EgyptAir");

            //if (model02 is null)
            //{
            //    Console.WriteLine("EgyptAir Is null");
            //    return;
            //}

            //var trans = new Transaction
            //{
            //    Description = "Tickets",
            //    Amount = 50000,
            //    AirlineId = model02.Id
            //};

            //dBContext.Set<Transaction>().Add(trans);
            //dBContext.SaveChanges();
            #endregion
            #region Q04

            //using AirlineDBContext dBContext = new AirlineDBContext();

            //var Emp = dBContext.Set<Airline>().FirstOrDefault(A => A.Name == "EgyptAir");

            //if (Emp is null )
            //{
            //    Console.WriteLine("EgyptAir Is null");
            //    return;
            //}

            //var employees = dBContext.Set<Employee>().Where(E => E.AirlineId == 1 ).ToList();

            //if (employees.Count == 0)
            //{
            //    Console.WriteLine("No Employees found for EgyptAir.");
            //    return;
            //}
            //foreach (var emp in employees)
            //{
            //    Console.WriteLine($"Employee ID: {emp.Id}, Name: {emp.Name}");
            //}
            #endregion
            #region Q05
            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var trans01 = dBContext.Set<Airline>().FirstOrDefault(A => A.Name == "EgyptAir");

            //if (trans01 is null)
            //{
            //    Console.WriteLine("EgyptAir Is null");
            //    return;
            //}
            //var transaction = dBContext.Set<Transaction>().Where(T => T.AirlineId == trans01.Id).ToList();

            //if (transaction.Count == 0)
            //{
            //    Console.WriteLine("No Transactions found for EgyptAir.");
            //    return;
            //}
            //foreach (var T in transaction)
            //{
            //    Console.WriteLine($"Transaction ID: {T.Id}, Description: {T.Description}, Amount: {T.Amount}");
            //}
            #endregion
            #region Q06
            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var num = dBContext.Set<Airline>().Select(A => new
            //{
            //  AirName = A.Name,
            //  EmpCount = A.employees.Count()
            //});

            //if (num is null )
            //{
            //    Console.WriteLine("No Airlines found.");
            //    return;
            //}

            //foreach (var n in num)
            //{
            //    Console.WriteLine($"Airline Name: {n.AirName}, Employee Count: {n.EmpCount}");
            //}
            #endregion
            #region Q07

            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var model01 = dBContext.Set<AirCraft>().FirstOrDefault(A => A.Name == "Model01");
            //if (model01 is null)
            //{
            //    Console.WriteLine("Model01 Is null");
            //    return;
            //}

            //model01.Capacity = 200;
            //dBContext.SaveChanges();
            #endregion
            #region Q08
            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var trans = dBContext.Set<Transaction>().Where(T => T.Date.Year < 2020).ToList();

            //dBContext.Set<Transaction>().RemoveRange(trans);

            //dBContext.SaveChanges();
            //if (trans is null)
            //{
            //    Console.WriteLine("is null");
            //    return;
            //}
            #endregion
            #region Q09

            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var Route = new Route
            //{ 
            // Classification = "International",
            //    Distance = 2400,
            //    Orgin= "Cairo",
            //    Destination = "Dubai"
            //};

            //dBContext.Set<Route>().Add(Route);
            //dBContext.SaveChanges();
            #endregion
            #region Q10

            //using AirlineDBContext dBContext = new AirlineDBContext();
            //var AirRoute = dBContext.Set<AirCraft>().FirstOrDefault(A => A.Name == "Model01");
            //var Route = dBContext.Set<Route>().FirstOrDefault(R => R.Orgin == "Cairo" && R.Destination == "Dubai");
            //if (AirRoute is null || Route is null)
            //{
            //    Console.WriteLine("is null");
            //    return;
            //}

            //var AirvraftRoute = new AircraftRoute
            //{
            //    AircraftId = AirRoute.Id,
            //    RouteId = Route.Id,
            //    Durtion = 4 ,
            //    Price = 3000,
            //    Arrival = "Dubai",
            //    Depature = "Cairo",
            //};

            #endregion
        }
    }
}
