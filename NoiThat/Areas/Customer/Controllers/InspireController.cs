using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace NoiThat.Areas.Customer.Controllers
{
    [Area("Customer")]

    public class InspireController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public InspireController (IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
