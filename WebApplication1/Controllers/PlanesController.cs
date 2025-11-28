using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class PlanesController : Controller
    {
        private readonly IAirlineRepository _repo;

        public PlanesController(IAirlineRepository repo)
        {
            _repo = repo;
        }

        // GET: /Planes
        public IActionResult Index()
        {
            var planes = _repo.GetPlanes();
            return View(planes);
        }

        // GET: /Planes/Details/5
        public IActionResult Details(int id)
        {
            var plane = _repo.GetPlaneById(id);
            if (plane == null) return NotFound();
            return View(plane);
        }

        // GET: /Planes/Create
        public IActionResult Create()
        {
            ViewBag.Manufacturers = _repo.GetManufacturers();
            return View();
        }

        // POST: /Planes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Plane plane)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Manufacturers = _repo.GetManufacturers();
                return View(plane);
            }

            _repo.AddPlane(plane);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Planes/Edit/5
        public IActionResult Edit(int id)
        {
            var plane = _repo.GetPlaneById(id);
            if (plane == null) return NotFound();

            ViewBag.Manufacturers = _repo.GetManufacturers();
            return View(plane);
        }

        // POST: /Planes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Plane plane)
        {
            if (id != plane.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.Manufacturers = _repo.GetManufacturers();
                return View(plane);
            }

            _repo.UpdatePlane(plane);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Planes/Delete/5
        public IActionResult Delete(int id)
        {
            var plane = _repo.GetPlaneById(id);
            if (plane == null) return NotFound();
            return View(plane);
        }

        // POST: /Planes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.DeletePlane(id);
            return RedirectToAction(nameof(Index));
        }

        // DELETE ALL planes
        [HttpPost]
        public IActionResult DeleteAll()
        {
            _repo.DeleteAllPlanes();
            return RedirectToAction(nameof(Index));
        }
    }
}
