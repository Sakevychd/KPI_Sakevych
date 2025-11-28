using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    public class ManufacturersController : Controller
    {
        private readonly IManufacturerRepository _repository;

        public ManufacturersController(IManufacturerRepository repository)
        {
            _repository = repository;
        }

        // GET: /Manufacturers
        public IActionResult Index()
        {
            var manufacturers = _repository.GetAll();
            return View(manufacturers);
        }

        // GET: /Manufacturers/Details/5
        public IActionResult Details(int id)
        {
            var manufacturer = _repository.GetById(id);
            if (manufacturer == null) return NotFound();
            return View(manufacturer);
        }

        // GET: /Manufacturers/Create
        public IActionResult Create()
        {
            return View(new Manufacturer());
        }

        // POST: /Manufacturers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Manufacturer manufacturer)
        {
            if (!ModelState.IsValid)
            {
                return View(manufacturer);
            }

            _repository.Add(manufacturer);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Manufacturers/Edit/5
        public IActionResult Edit(int id)
        {
            var manufacturer = _repository.GetById(id);
            if (manufacturer == null) return NotFound();
            return View(manufacturer);
        }

        // POST: /Manufacturers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Manufacturer manufacturer)
        {
            if (id != manufacturer.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(manufacturer);
            }

            _repository.Update(manufacturer);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Manufacturers/Delete/5
        public IActionResult Delete(int id)
        {
            var manufacturer = _repository.GetById(id);
            if (manufacturer == null) return NotFound();
            return View(manufacturer);
        }

        // POST: /Manufacturers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
public IActionResult DeleteAll()
{
    _repository.DeleteAllManufacturers();
    return RedirectToAction(nameof(Index));
}

    }
}
