using System.Collections.Generic;
using System.Linq;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class InMemoryManufacturerRepository : IManufacturerRepository
    {
        private readonly List<Manufacturer> _manufacturers;
        private int _nextId;

        public InMemoryManufacturerRepository()
        {
            _manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Id = 1, Name = "Boeing",    Country = "USA",         YearFounded = 1916 },
                new Manufacturer { Id = 2, Name = "Airbus",    Country = "EU",          YearFounded = 1970 },
                new Manufacturer { Id = 3, Name = "Embraer",   Country = "Brazil",      YearFounded = 1969 },
                new Manufacturer { Id = 4, Name = "Sukhoi",    Country = "Russia",      YearFounded = 1939 },
                new Manufacturer { Id = 5, Name = "Bombardier",Country = "Canada",      YearFounded = 1942 }
            };
            _nextId = 6;
        }

        public IEnumerable<Manufacturer> GetAll() => _manufacturers;

        public Manufacturer? GetById(int id) =>
            _manufacturers.FirstOrDefault(m => m.Id == id);

        public void Add(Manufacturer manufacturer)
        {
            manufacturer.Id = _nextId++;
            _manufacturers.Add(manufacturer);
        }

        public void Update(Manufacturer manufacturer)
        {
            var existing = GetById(manufacturer.Id);
            if (existing == null) return;

            existing.Name = manufacturer.Name;
            existing.Country = manufacturer.Country;
            existing.YearFounded = manufacturer.YearFounded;
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null)
            {
                _manufacturers.Remove(existing);
            }
        }
        public void DeleteAllManufacturers()
    {
        _manufacturers.Clear();
        _nextId = 1; // щоб Id знову йшли з 1
    }
    }
}
