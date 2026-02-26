namespace PhoneDataGridApp.Models
{
    public class Phone
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int CompanyId { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }  
        public string ImagePath { get; set; }     

        
        public Company Company { get; set; }
    }
}
