namespace EvEmlak
{
    public class PropertyManager
    {
        private static PropertyManager? _instance;
        private List<Property> _properties;
        private int _nextId;

        private PropertyManager()
        {
            _properties = new List<Property>();
            _nextId = 1;
            LoadSampleData();
        }

        public static PropertyManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new PropertyManager();
                }
                return _instance;
            }
        }

        private void LoadSampleData()
        {
            AddProperty(new Property
            {
                Title = "Luxury Apartment in City Center",
                Type = PropertyType.Apartment,
                Transaction = TransactionType.Sale,
                Price = 350000,
                Location = "Downtown, Istanbul",
                Area = 120,
                Rooms = 3,
                Bathrooms = 2,
                Description = "Modern apartment with sea view, close to all amenities",
                OwnerName = "Ahmet Yilmaz",
                OwnerPhone = "+90 555 123 4567"
            });

            AddProperty(new Property
            {
                Title = "Spacious Villa with Garden",
                Type = PropertyType.Villa,
                Transaction = TransactionType.Sale,
                Price = 850000,
                Location = "Zekeriyaköy, Istanbul",
                Area = 350,
                Rooms = 5,
                Bathrooms = 4,
                Description = "Detached villa with private garden and pool",
                OwnerName = "Mehmet Demir",
                OwnerPhone = "+90 555 234 5678"
            });

            AddProperty(new Property
            {
                Title = "Office Space for Rent",
                Type = PropertyType.Office,
                Transaction = TransactionType.Rent,
                Price = 5000,
                Location = "Levent, Istanbul",
                Area = 200,
                Rooms = 6,
                Bathrooms = 2,
                Description = "Modern office space in business district",
                OwnerName = "Ayşe Kaya",
                OwnerPhone = "+90 555 345 6789"
            });

            AddProperty(new Property
            {
                Title = "Cozy House Near Metro",
                Type = PropertyType.House,
                Transaction = TransactionType.Rent,
                Price = 3500,
                Location = "Kadıköy, Istanbul",
                Area = 150,
                Rooms = 4,
                Bathrooms = 2,
                Description = "Well-maintained house, 5 minutes walk to metro",
                OwnerName = "Fatma Şahin",
                OwnerPhone = "+90 555 456 7890"
            });

            AddProperty(new Property
            {
                Title = "Investment Land Plot",
                Type = PropertyType.Land,
                Transaction = TransactionType.Sale,
                Price = 500000,
                Location = "Çekmeköy, Istanbul",
                Area = 1000,
                Rooms = 0,
                Bathrooms = 0,
                Description = "Prime location land for development",
                OwnerName = "Ali Özdemir",
                OwnerPhone = "+90 555 567 8901"
            });
        }

        public List<Property> GetAllProperties()
        {
            return new List<Property>(_properties);
        }

        public Property? GetPropertyById(int id)
        {
            return _properties.FirstOrDefault(p => p.Id == id);
        }

        public void AddProperty(Property property)
        {
            property.Id = _nextId++;
            property.DateAdded = DateTime.Now;
            _properties.Add(property);
        }

        public void UpdateProperty(Property property)
        {
            var existingProperty = GetPropertyById(property.Id);
            if (existingProperty != null)
            {
                int index = _properties.IndexOf(existingProperty);
                _properties[index] = property;
            }
        }

        public void DeleteProperty(int id)
        {
            var property = GetPropertyById(id);
            if (property != null)
            {
                _properties.Remove(property);
            }
        }

        public List<Property> SearchProperties(string searchTerm, PropertyType? type = null, TransactionType? transaction = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var query = _properties.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(searchTerm) ||
                    p.Location.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm) ||
                    p.OwnerName.ToLower().Contains(searchTerm));
            }

            if (type.HasValue)
            {
                query = query.Where(p => p.Type == type.Value);
            }

            if (transaction.HasValue)
            {
                query = query.Where(p => p.Transaction == transaction.Value);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            return query.ToList();
        }
    }
}
