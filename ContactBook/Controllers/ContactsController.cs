using Microsoft.AspNetCore.Mvc;
using ContactBook.Data;
using ContactBook.Models;

namespace ContactBook.Controllers
{
    public class ContactsController : Controller
    {
        private readonly AppDbContext _c;

        public ContactsController(AppDbContext context)
        {
            _c = context;
        }

        [HttpGet]
        public IActionResult Index(string? s)
        {
            IQueryable<Contact> q = _c.Contacts.AsQueryable();
            if (!string.IsNullOrWhiteSpace(s))
            {
                s = s.Trim();
                q = q.Where(c => c.firstName.Contains(s) || c.lastName.Contains(s) || c.phone.Contains(s));
            }

            ViewBag.Search = s;
            return View(q.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("firstName", "lastName", "phone")] Contact con)
        {
            if (!ModelState.IsValid)
            {
                return View(con);
            }

            con.Cr_at = DateTime.UtcNow;
            _c.Contacts.Add(con);
            _c.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var con = _c.Contacts.Find(id);
            if (con == null)
            {
                return NotFound();
            }

            return View(con);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("id","firstName","lastName","phone")] Contact con){
            if (!ModelState.IsValid)
            {
                return View(con);
            }

            var ex = _c.Contacts.Find(con.id);
            if (ex == null)
            {
                return NotFound();
            }

            ex.firstName = con.firstName;
            ex.lastName = con.lastName;
            ex.phone = con.phone;
            _c.SaveChanges();
            return RedirectToAction("Index");
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Del(int id)
        {
            var con = _c.Contacts.Find(id);
            if (con == null)
            {
                return NotFound();
            }

            _c.Contacts.Remove(con);
            _c.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
