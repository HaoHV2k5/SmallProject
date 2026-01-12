using ManagementUser.Model;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Database;

namespace ManagementUser.Controller
{
    [ApiController]
    [Route("/api/user")]
    public class UserController: ControllerBase

    {
        private readonly ApplicationDbContext _context;
        public UserController(ApplicationDbContext context)
        {
              _context = context;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _context.Users.ToList();
            return Ok(users);
        }
        [HttpPost]
        public IActionResult Create(User user)
        {
            user.Id = Guid.NewGuid().ToString(); // tạo Id

            _context.Users.Add(user);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById),
                new { id = user.Id }, user);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }


    }
}
