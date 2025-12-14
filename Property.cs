namespace EvEmlak
{
    public enum PropertyType
    {
        Apartment,
        House,
        Villa,
        Office,
        Land,
        Commercial
    }

    public enum TransactionType
    {
        Sale,
        Rent
    }

    public class Property
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public PropertyType Type { get; set; }
        public TransactionType Transaction { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; }
        public int Area { get; set; } // in square meters
        public int Rooms { get; set; }
        public int Bathrooms { get; set; }
        public string Description { get; set; }
        public DateTime DateAdded { get; set; }
        public string OwnerName { get; set; }
        public string OwnerPhone { get; set; }

        public Property()
        {
            Title = string.Empty;
            Location = string.Empty;
            Description = string.Empty;
            OwnerName = string.Empty;
            OwnerPhone = string.Empty;
            DateAdded = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Title} - {Type} - {Transaction} - ${Price:N0}";
        }
    }
}
