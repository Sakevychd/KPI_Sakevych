using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public interface IAirlineRepository
    {
        // Manufacturers
        List<Manufacturer> GetManufacturers();
        Manufacturer? GetManufacturerById(int id);
        void AddManufacturer(Manufacturer manufacturer);
        void UpdateManufacturer(Manufacturer manufacturer);
        void DeleteManufacturer(int id);

        // Planes
        List<Plane> GetPlanes();
        Plane? GetPlaneById(int id);
        void AddPlane(Plane plane);
        void UpdatePlane(Plane plane);
        void DeletePlane(int id);
        void DeleteAllPlanes();
    }
}
