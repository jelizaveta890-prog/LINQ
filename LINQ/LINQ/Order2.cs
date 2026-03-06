namespace LINQ
{
    public class Order2
    {
        public static readonly List<Order> Order = new List<Order>
        {
          new Order()
          {
             Id =1,
             ClientId = 1,
             ProductId = 8,
             Amount = 2,
          },
          new Order()
          {
             Id =2,
             ClientId = 2,
             ProductId = 10,
             Amount = 4,
          },
          new Order()
          {
             Id =3,
             ClientId = 3,
             ProductId = 7,
             Amount = 1,
          },
          new Order()
          {
             Id =4,
             ClientId = 4,
             ProductId = 6,
             Amount = 3,          
          },
          new Order()
          {
             Id =5,
             ClientId = 5,
             ProductId = 5,
             Amount = 7,
          },
        };

    }
}
