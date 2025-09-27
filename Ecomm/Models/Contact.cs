namespace Ecomm.Models
{
    public class Contact
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        //public string Subject { get; set; } when we use subject in dbcontext then avoid this
        public  required Subject Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAd { get; set; } = DateTime.Now;
    }

}
