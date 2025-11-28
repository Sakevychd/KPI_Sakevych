using System.Collections.Generic;
using System.Linq;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class InMemoryAirlineRepository : IAirlineRepository
    {
        private readonly List<Manufacturer> _manufacturers = new();
        private readonly List<Plane> _planes = new();
        private int _manufacturerNextId = 1;
        private int _planeNextId = 1;

        public InMemoryAirlineRepository()
        {
            // Початкові дані
            var boeing = new Manufacturer
            {
                Id = _manufacturerNextId++,
                Name = "Boeing",
                Country = "USA",
                YearFounded = 1916
            };

            var airbus = new Manufacturer
            {
                Id = _manufacturerNextId++,
                Name = "Airbus",
                Country = "EU",
                YearFounded = 1970
            };

            _manufacturers.Add(boeing);
            _manufacturers.Add(airbus);

            _planes.Add(new Plane
            {
                Id = _planeNextId++,
                Model = "737 MAX",
                Capacity = 180,
                Fuel = 5000,
                Distance = 3500,
                ManufacturerId = boeing.Id,
                Manufacturer = boeing
            });

            _planes.Add(new Plane
            {
                Id = _planeNextId++,
                Model = "A320",
                Capacity = 160,
                Fuel = 4500,
                Distance = 3200,
                ManufacturerId = airbus.Id,
                Manufacturer = airbus
            });
        }

        // ========== MANUFACTURERS ==========

        public List<Manufacturer> GetManufacturers()
        {
            return _manufacturers.ToList();
        }

        public Manufacturer? GetManufacturerById(int id)
        {
            return _manufacturers.FirstOrDefault(m => m.Id == id);
        }

        public void AddManufacturer(Manufacturer manufacturer)
        {
            manufacturer.Id = _manufacturerNextId++;
            _manufacturers.Add(manufacturer);
        }

        public void UpdateManufacturer(Manufacturer manufacturer)
        {
            var existing = GetManufacturerById(manufacturer.Id);
            if (existing == null) return;

            existing.Name = manufacturer.Name;
            existing.Country = manufacturer.Country;
            existing.YearFounded = manufacturer.YearFounded;
        }

        public void DeleteManufacturer(int id)
        {
            var existing = GetManufacturerById(id);
            if (existing == null) return;

            // видаляємо всі літаки цього виробника
            _planes.RemoveAll(p => p.ManufacturerId == id);
            _manufacturers.Remove(existing);
        }

        // ========== PLANES ==========

        public List<Plane> GetPlanes()
        {
            foreach (var plane in _planes)
            {
                plane.Manufacturer = _manufacturers.FirstOrDefault(m => m.Id == plane.ManufacturerId);
            }

            return _planes.ToList();
        }

        public Plane? GetPlaneById(int id)
        {
            var plane = _planes.FirstOrDefault(p => p.Id == id);
            if (plane != null)
            {
                plane.Manufacturer = _manufacturers.FirstOrDefault(m => m.Id == plane.ManufacturerId);
            }
            return plane;
        }

        public void AddPlane(Plane plane)
        {
            plane.Id = _planeNextId++;

            // якщо ManufacturerId некоректний – просто залишимо Manufacturer = null,
            // щоб не впав NullReferenceException
            plane.Manufacturer = _manufacturers.FirstOrDefault(m => m.Id == plane.ManufacturerId);

            _planes.Add(plane);
        }

        public void UpdatePlane(Plane plane)
        {
            var existing = _planes.FirstOrDefault(p => p.Id == plane.Id);
            if (existing == null) return;

            existing.Model = plane.Model;
            existing.Capacity = plane.Capacity;
            existing.Fuel = plane.Fuel;
            existing.Distance = plane.Distance;
            existing.ManufacturerId = plane.ManufacturerId;
            existing.Manufacturer = _manufacturers.FirstOrDefault(m => m.Id == plane.ManufacturerId);
        }

        public void DeletePlane(int id)
        {
            var existing = _planes.FirstOrDefault(p => p.Id == id);
            if (existing != null)
            {
                _planes.Remove(existing);
            }
        }

        public void DeleteAllPlanes()
        {
            _planes.Clear();
        }
    }
}
