using Application.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Fruitables.Controllers
{
    public class ShopController : Controller
    {
        private readonly IRepository<Product> repository;
        public ShopController(IRepository<Product> repository)
        {
            this.repository = repository;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var response = repository.GetAllAsync().Result;
            return View();
        }
    }
}
