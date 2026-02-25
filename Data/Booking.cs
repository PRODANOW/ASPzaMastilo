namespace ASPzaMastilo.Data
{
    public class Booking
    {
        public int ID { get; set; }

        public string Notes { get; set; }
        public string CilentID { get; set; }
        public Client Clients { get; set; }
        
        public int TattooModelID { get; set; }
        public TattooModel TattooModels { get; set; }
        public DateTime TimeBooking { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
