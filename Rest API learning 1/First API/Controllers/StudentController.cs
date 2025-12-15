using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using First_API.Models;
using System.Collections.Generic;
using System.Linq;

namespace First_API.Controllers
{
    //Below commands are very important and must be included otherwise the apis won't work.
    [Route("api/[controller]")]


    [ApiController]

    public class StudentController : ControllerBase
    {
        // Using the below process we can just get all the objects one by one all at a time.
        [HttpGet]
        [Route("All", Name = "GetAllStudents")] //Or this can also be written like, [HttpGet("All", Name="GetAllStudents")]
        public ActionResult<IEnumerable<Student>> GetStudents() // IEnumerable is used to return a collection of objects.
        {
            return Ok(StudentRepository.Students);
        }

        [HttpGet("dto", Name = "GetStudentDTO")]
        public ActionResult<IEnumerable<StudentDTO>> GetStudentDTO()
        {
            var students = new List<StudentDTO>();
            foreach (var i in StudentRepository.Students)
            {
                students.Add(new StudentDTO
                {
                    Id = i.Id,
                    Name = i.Name,
                    Address = i.Address,
                    College = i.College
                });
            }

            return Ok(students);
        }


        //Using the below process we can get the specific objects on the basis of a certain unique element, like here its id.
        [HttpGet("{id:int}", Name = "GetStudentById")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]

        public ActionResult<Student> GetStudent(int id)
        {
            if (id <= 0) return BadRequest();
            var s = StudentRepository.Students.Where(n => n.Id == id); // BadRequest()-400

            if (id == null) return NotFound($"The Student with {id} not found"); // NotFound()-404

            //return StudentRepository.Students.Where(n => n.Id == id).FirstOrDefault();
            return Ok(s); //Ok()-200
        }

        [HttpDelete("{id:int}", Name = "DeleteStudentsById")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public ActionResult<bool> DeleteStudent(int id)
        {
            if (id <= 0) return BadRequest();
            var std = StudentRepository.Students.Where(n => n.Id == id).FirstOrDefault();
            if (std == null) return NotFound(std);
            StudentRepository.Students.Remove(std);
            return Ok(true);
        }

        [HttpGet("{name}", Name = "GetStudentByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Student> GetStudentByName([FromQuery] string name) // We write FromQuery where we want to get the data from query string and FromQuery is only used in GET method.
        {
            if (string.IsNullOrEmpty(name)) return BadRequest();
            var s = StudentRepository.Students.Where(n => n.Name == name).FirstOrDefault();
            if (s == null) return NotFound();
            return Ok(s);
        }

        [HttpPost("{id:int}", Name = "CreateStudent")]
        //the route will be like   "api/Student/id".
        public ActionResult<Student> createStudent([FromBody] Student student) // We write FromBody where we want to get the data from request body and FromBody is only used in POST and PUT methods.
        {
            student.Id = StudentRepository.Students.Count + 1;
            StudentRepository.Students.Add(student);
            return CreatedAtAction(nameof(GetStudents), new { id = student.Id }, student); //Here we use nameof(GetStudents) becuse CreatedAtAction() needs to know which GET method can return the newly created object.
            // Also CreatedAtAction() asks for 3 arguments and returns "201 Created" response and Location header /api/student/5.

        }

        [HttpPut("{id:int}", Name = "UpdateStudent")]
        public ActionResult<Student> updateStudent([FromBody] Student updatedStudent, int id)
        {
            var std = StudentRepository.Students.Find(n => n.Id == id);
            if (std == null) return NotFound();
            std.Name = updatedStudent.Name;
            std.College = updatedStudent.College;
            std.Address = updatedStudent.Address;
            return NoContent();
        }



    }
}




//using First_API.Models;
//using FirstAPI.Models;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace First_API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class StudentController : ControllerBase
//    {
//        private readonly AppDbContext _context;

//        public StudentController(AppDbContext context)
//        {
//            _context = context;
//        }

//        // GET: api/Student/All
//        [HttpGet("All", Name = "GetAllStudents")]
//        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
//        {
//            var students = await _context.Students.ToListAsync();
//            return Ok(students);
//        }

//        // GET: api/Student/dto
//        [HttpGet("dto", Name = "GetStudentDTO")]
//        public async Task<ActionResult<IEnumerable<StudentDTO>>> GetStudentDTO()
//        {
//            var students = await _context.Students
//                .Select(i => new StudentDTO
//                {
//                    Id = i.Id,
//                    Name = i.Name,
//                    Address = i.Address,
//                    College = i.College
//                })
//                .ToListAsync();

//            return Ok(students);
//        }

//        // GET: api/Student/{id}
//        [HttpGet("{id:int}", Name = "GetStudentById")]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public async Task<ActionResult<Student>> GetStudent(int id)
//        {
//            if (id <= 0) return BadRequest();

//            var student = await _context.Students.FindAsync(id);
//            if (student == null) return NotFound($"Student with id {id} not found.");

//            return Ok(student);
//        }

//        // DELETE: api/Student/{id}
//        [HttpDelete("{id:int}", Name = "DeleteStudentsById")]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public async Task<ActionResult<bool>> DeleteStudent(int id)
//        {
//            if (id <= 0) return BadRequest();

//            var std = await _context.Students.FindAsync(id);
//            if (std == null) return NotFound();

//            _context.Students.Remove(std);
//            await _context.SaveChangesAsync();

//            return Ok(true);
//        }

//        // GET: api/Student/byname?name=abc
//        [HttpGet("byname", Name = "GetStudentByName")]
//        [ProducesResponseType(StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        public async Task<ActionResult<Student>> GetStudentByName([FromQuery] string name)
//        {
//            if (string.IsNullOrWhiteSpace(name)) return BadRequest();

//            var s = await _context.Students
//                .FirstOrDefaultAsync(n => n.Name == name);

//            if (s == null) return NotFound();
//            return Ok(s);
//        }

//        // POST: api/Student
//        [HttpPost(Name = "CreateStudent")]
//        public async Task<ActionResult<Student>> CreateStudent([FromBody] Student student)
//        {
//            if (student == null) return BadRequest();

//            // If Id is DB-generated (identity), don't set Id manually.
//            _context.Students.Add(student);
//            await _context.SaveChangesAsync();

//            // Return 201 Created with link to GET by id
//            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
//        }

//        // PUT: api/Student/{id}
//        [HttpPut("{id:int}", Name = "UpdateStudent")]
//        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student updatedStudent)
//        {
//            if (updatedStudent == null || id != updatedStudent.Id) return BadRequest();

//            var existing = await _context.Students.FindAsync(id);
//            if (existing == null) return NotFound();

//            existing.Name = updatedStudent.Name;
//            existing.College = updatedStudent.College;
//            existing.Address = updatedStudent.Address;

//            _context.Students.Update(existing);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }
//    }
//}
