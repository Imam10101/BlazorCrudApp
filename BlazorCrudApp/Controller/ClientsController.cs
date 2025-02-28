using BlazorCrudApp.Models;
using BlazorCrudApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Linq;
using System.Net;
using System.Numerics;

namespace BlazorCrudApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly BlazorCrudContext _context;

        public ClientsController(BlazorCrudContext crudContext)
        {
            this._context = crudContext;
        }

        [HttpGet]
        public List<Client> GetClients()
        {
            return _context.clients.OrderByDescending(c => c.Id).ToList();
        }

        [HttpGet("{id}")]
        public IActionResult GetClient(int id)
        {
            var client = _context.clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }
            return Ok(client);
        }

        [HttpPost]
        public IActionResult CreateClient(ClientDto clientDto)
        {
            var otherCLient = _context.clients.FirstOrDefault(c => c.Email == clientDto.Email);
            if (otherCLient != null)
            {
                ModelState.AddModelError("Email", " The Email is already Used");
                var validation = new ValidationProblemDetails(ModelState);
                return BadRequest(validation);
            }
            var client = new Client
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Email = clientDto.Email,
                Phone = clientDto.Phone ?? "",
                Address = clientDto.Address ?? "",
                Status = clientDto.Status,
                CreatedAt = DateTime.Now
            };
            _context.clients.Add(client);
            _context.SaveChanges();

            return Ok(client);

        }

        [HttpPut("{id}")]
        public IActionResult UpdateClient(int id, ClientDto clientDto)
        {
            var otherCLient = _context.clients.FirstOrDefault(c => c.Id !=id && c.Email == clientDto.Email);
            if (otherCLient != null)
            {
                ModelState.AddModelError("Email", " The Email is already Used");
                var validation = new ValidationProblemDetails(ModelState);
                return BadRequest(validation);
            }
            var client = _context.clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }

            client.FirstName = clientDto.FirstName;
            client.LastName = clientDto.LastName;
            client.Email = clientDto.Email;
            client.Phone = clientDto.Phone ?? "";
            client.Address = clientDto.Address ?? "";
            client.Status = clientDto.Status;
            _context.SaveChanges();
            return Ok(client);

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteClient(int id)
        {
            var client = _context.clients.Find(id);
            if(client == null)
            {
                return NotFound();
            }
            _context.Remove(client);
            _context.SaveChanges();
            return Ok();
        }
    }
}
