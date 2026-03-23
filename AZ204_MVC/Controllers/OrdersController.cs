using AZ204_MVC.Data;
using AZ204_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AZ204_MVC.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        public OrdersController(AppDbContext context, IConfiguration configuration, HttpClient httpClient)
        {
            _context = context;
            _configuration = configuration;
            _httpClient = httpClient;
        }

        #region CourseOrders

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDateUTC)
                .ToListAsync();
            var orders2 = new List<Order>();
            foreach (var o in orders)
            {
                Order no = new Order
                {
                    Amount = o.Amount,
                    Course = o.Course,
                    Customer = o.Customer,
                    Email = o.Email,
                    OrderDateUTC = o.OrderDateUTC,
                    OrderId = o.OrderId,
                };
                if(string.IsNullOrEmpty(o.Notes))
                {
                    no.Notes = "N/A";
                }
            }
            string? bannerMessage = _configuration["Orders:Banner"];
            ViewBag.BannerMessage = bannerMessage;
            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,Customer,Email,Course,Amount,OrderDateUTC")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,Customer,Email,Course,Amount,OrderDateUTC")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
        #endregion

        #region "Customer Orders"
        public async Task<IActionResult> GetCustomerOrders()
        {
            try
            {
                string url = "https://iph-funcapp-01.azurewebsites.net/api/GetCourseOrders";

                var resp = await _httpClient.GetAsync(url);

                if(resp.IsSuccessStatusCode)
                {
                    var stream = await resp.Content.ReadAsStreamAsync();

                    var orders = JsonSerializer.Deserialize<List<CustomerOrder>>(stream, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return View(orders);
                }
                await Response.WriteAsync("HTTP response is not successfull");
                return BadRequest();
            }
            catch (Exception exp)
            {
                await Response.WriteAsync(exp.Message);
                return BadRequest();
            }
        }
        #endregion
    }
}
