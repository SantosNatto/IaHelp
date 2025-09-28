using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IaHelp.Infrastructure.Data;
using IaHelp.Web.ViewModels;
using IaHelp.Core.Entities;

namespace IaHelp.Web.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly IaHelpDbContext _db;

        public TicketsController(IaHelpDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var tickets = _db.Tickets.OrderByDescending(t => t.CreatedAt).ToList();
            return View(tickets);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new TicketCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TicketCreateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                Title = vm.Title,
                Description = vm.Description,
                Priority = vm.Priority,
                CreatedAt = DateTime.UtcNow,
                RequesterId = Guid.NewGuid() // depois trocar pelo usuário logado
            };

            _db.Tickets.Add(ticket);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
