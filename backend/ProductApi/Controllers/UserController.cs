using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;


namespace ProductApi.Controllers
{  
    [ApiController]
    [Route("api/[controller]")]
        public class UserController : ControllerBase
    {
        // เรียกใช้ IUserService (คุณต้องสร้าง Interface และ Class Service นี้เพิ่มด้วยนะครับ)
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        // GET: api/user
        [HttpGet]
        public ActionResult<IEnumerable<user>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/user/5
        [HttpGet("{id}")]
        public ActionResult<user> GetById(int id)
        {
            var user = _service.GetById(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        // POST: api/user
        [HttpPost]
        public ActionResult<user> Create(user newUser)
        {
            var created = _service.Create(newUser);
            // สังเกตตรงนี้: ใช้ created.user_id ให้ตรงกับชื่อ Property ใน Model ของคุณ
            return CreatedAtAction(nameof(GetById), new { id = created.user_id }, created);
        }

        // PUT: api/user/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, user updatedUser)
        {
            var success = _service.Update(id, updatedUser);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE: api/user/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _service.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

}
