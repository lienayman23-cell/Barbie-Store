namespace Barbie_Store.Models
{
   
        public class orders
        {
            public int Id { get; set; }
            public string custname { get; set; }
            public DateTime orderdate { get; set; }
            public int? total { get; set; }
        }
    }
