namespace question2.Models
{
   
        public class Item : IEntity
        {
            public int Id { get; set; }
            public String Name { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public int price { get; set; }
        }
    
}
