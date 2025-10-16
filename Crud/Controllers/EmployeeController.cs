using Microsoft.AspNetCore.Mvc;
using Crud.DAL;
using Crud.Models;

namespace Crud.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDAL _dal;

        public EmployeeController(IConfiguration configuration)
        {
            _dal = new EmployeeDAL(configuration);
        }

        [HttpGet]
        public IActionResult Index()
        {
            var list = _dal.GetAll();
            return View(list);
        }

        [HttpPost]
        public IActionResult Index(int id)
        {
            if (id > 0)
            {
                var emp = _dal.GetById(id);
                var list = new List<Employee>();
                if (emp != null && emp.Id != 0)
                {
                    list.Add(emp);
                }
                return View(list);
            }
            else
            {
                var list = _dal.GetAll();
                return View(list);
            }
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _dal.Add(emp);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var emp = _dal.GetById(id);
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            _dal.Update(emp);
            return RedirectToAction("Index");
        }
        
        public IActionResult Delete(int id)
        {
            _dal.Delete(id);
            return RedirectToAction("Index"); 
        }
        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Search(int id)
        {
            var emp = _dal.GetById(id);
            return View("SearchResult", emp);
        }

    }
}
