//using Microsoft.AspNetCore.Mvc;
//using WebAPI2.Models;

//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace WebAPI2.Controllers
//{

//    [Route("api/[controller]")]
//    [ApiController]
//    public class StudentController : ControllerBase
//    {
//        EntityDbContext _context;
//        public StudentController(EntityDbContext context)
//        {
//            this._context = context;
//        }
//        // GET: api/<StudentController>
//        [HttpGet]
//        public ActionResult<IEnumerable<Student>> Get()
//        {
//            var students = _context.Students.ToList();

//            if (students == null || students.Count == 0)
//            {
//                return NotFound("No students found.");
//            }

//            return Ok(students);
//        }

//        // GET api/<StudentController>/5
//        [HttpGet("{id}")]
//        public ActionResult<IEnumerable<Student>> Get(int id)
//        {
//            if (id <= 0)
//            {
//                return BadRequest("ID must be a positive integer.");
//            }
//            var students = _context.Students.Where(s => s.Sid == id).ToList();

//            if (students == null || students.Count == 0)
//            {
//                return NotFound($"No student found with ID {id}.");
//            }

//            return Ok(students);
//        }


//        // POST api/<StudentController>
//        [HttpPost]
//        public IActionResult Post([FromBody] Student s)
//        {
//            if (s == null)
//            {
//                return BadRequest("Student data is null.");
//            }

//            if (s.Sid <= 0)
//            {
//                return BadRequest("Student ID must be a positive integer.");
//            }

//            if (s.Marks < 0 || s.Marks>255)
//            {
//                return BadRequest("Marks not valid");
//            }

//            _context.Students.Add(s);
//            _context.SaveChanges();
//            return Ok(_context.Students.ToList());
//        }

//        // PUT api/<StudentController>/5
//        [HttpPut("{id}")]
//        public IActionResult Put(int id, [FromBody] Student updatedStudent)
//        {
//            if (id == null)
//            {
//                return NotFound("Id shouldn't be null");
//            }
//            if (updatedStudent == null)
//            {
//                return BadRequest("Student data is null.");
//            }

//            if (id != updatedStudent.Sid)
//            {
//                return BadRequest("ID in URL and student ID in body must match.");
//            }

//            if (updatedStudent.Sid <= 0)
//            {
//                return BadRequest("Student ID must be a positive integer.");
//            }

//            if (updatedStudent.Marks < 0 || updatedStudent.Marks>255)
//            {
//                return BadRequest("Marks not valid");
//            }

//            Student student = _context.Students.Find(id);

//            if (student == null)
//            {
//                return NotFound($"Student with ID {id} not found.");
//            }

//            student.Sname = updatedStudent.Sname;
//            student.Marks = updatedStudent.Marks;

//            _context.SaveChanges();

//            return Ok(_context.Students.ToList());
//        }

//        // DELETE api/<StudentController>/5
//        [HttpDelete("{id}")]
//        public IActionResult Delete(int id)
//        {
//            Student student = _context.Students.Find(id);
//            if (student == null)
//            {
//                return NotFound($"Student with ID {id} not found.");
//            }
//            _context.Students.Remove(student);
//            _context.SaveChanges();
//            return Ok(_context.Students.ToList());
//        }
//    }
//}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI2.Models;

namespace WebAPI2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly EntityDbContext _context;

        public StudentController(EntityDbContext context)
        {
            _context = context;
        }

        // GET: api/Student
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> Get()
        {
            var students = await _context.Students.ToListAsync();

            if (students == null || students.Count == 0)
            {
                return NotFound("No students found.");
            }

            return Ok(students);
        }

        // GET: api/Student/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<Student>>> Get(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID must be a positive integer.");
            }

            var students = await _context.Students
                                         .Where(s => s.Sid == id)
                                         .ToListAsync();

            if (students == null || students.Count == 0)
            {
                return NotFound($"No student found with ID {id}.");
            }

            return Ok(students);
        }

        // POST: api/Student
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Student s)
        {
            if (s == null)
            {
                return BadRequest("Student data is null.");
            }

            if (s.Sid <= 0)
            {
                return BadRequest("Student ID must be a positive integer.");
            }

            if (s.Marks < 0 || s.Marks > 255)
            {
                return BadRequest("Marks not valid.");
            }

            _context.Students.Add(s);
            await _context.SaveChangesAsync();

            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // PUT: api/Student/5
        [HttpPut]
        public async Task<IActionResult> Put(int? id, [FromBody] Student updatedStudent)
        {
            if (id == null)
            {
                return BadRequest("ID should be provided");
            }
            if (updatedStudent == null)
            {
                return BadRequest("Student data is null.");
            }

            if (id != updatedStudent.Sid)
            {
                return BadRequest("ID in URL and student ID in body must match.");
            }

            if (updatedStudent.Sid <= 0)
            {
                return BadRequest("Student ID must be a positive integer.");
            }

            if (updatedStudent.Marks < 0 || updatedStudent.Marks > 255)
            {
                return BadRequest("Marks not valid.");
            }

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            student.Sname = updatedStudent.Sname;
            student.Marks = updatedStudent.Marks;

            await _context.SaveChangesAsync();

            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // DELETE: api/Student/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }
    }
}
