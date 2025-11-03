using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SwaggerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        List<string> values = new List<string> { "value1", "value2", "value3", "value4", "value5" };
        // GET: api/<ValuesController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return values;
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (id <= values.Count && id > 0)
            {
                return Ok(values[id - 1]);
            }
            else
            {
                return NotFound("Data Not Found");
            }
        }

        // POST api/<ValuesController>
        [HttpPost]
        public ActionResult<List<string>> Post([FromBody] string value)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return BadRequest("Value not passed");
            }
            values.Add(value);
            return values;
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public ActionResult<List<string>> Put(int id, [FromBody] string value)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return BadRequest("Value not passed");
            }
            if (id > values.Count || id <= 0)
            {
                return NotFound("Invalid ID");
            }
            values[id - 1] = value;
            return values;
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public ActionResult<List<string>> Delete(int id)
        {
            if (id > values.Count || id <= 0)
            {
                return NotFound("Invalid ID");
            }
            values.RemoveAt(id - 1);
            return values;
        }
    }
}