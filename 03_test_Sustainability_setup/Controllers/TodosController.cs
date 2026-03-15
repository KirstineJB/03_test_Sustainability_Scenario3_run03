using _03_test_Sustainability_setup.Data;
using Microsoft.AspNetCore.Mvc;

namespace _03_test_Sustainability_setup.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll() => Ok(TodoMockData.Items);
    }
}
