using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IManufacturerRepository
    {
        IEnumerable<Manufacturer> GetAll();
        Manufacturer? GetById(int id);
        void Add(Manufacturer manufacturer);
        void Update(Manufacturer manufacturer);
        void Delete(int id);
        void DeleteAllManufacturers();
    }
}
