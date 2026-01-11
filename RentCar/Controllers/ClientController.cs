using Microsoft.AspNetCore.Mvc;
using RentCar.DTOs;
using RentCar.Models;
using RentCar.Repositories;

namespace RentCar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly IClientRespository _clientRespo;

        public ClientController(IClientRespository clientRepo)
        {
            _clientRespo = clientRepo;
        }

        // GET: api/Client
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClients()
        {
            var clients = await _clientRespo.GetAllAsync();
            var clientDTOs = clients.Select(c => new ClientDTO
            {
                Id = c.IdClient,
                Nom = c.Nom,
                Prenom = c.Prenom,
                Telephone = c.Telephone,
                Email = c.Email,
                CIN = c.CIN,
                Adresse = c.Adresse,
                DateInscription = c.DateInscription
            }).ToList();

            return Ok(clientDTOs);
        }

        // GET: api/Client/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDTO>> GetClient(int id)
        {
            var client = await _clientRespo.GetByIdAsync(id);
            if (client == null)
                return NotFound(new { message = "Client non trouvé" });

            var dto = new ClientDTO
            {
                Id = client.IdClient,
                Nom = client.Nom,
                Prenom = client.Prenom,
                Telephone = client.Telephone,
                Email = client.Email,
                CIN = client.CIN,
                Adresse = client.Adresse,
                DateInscription = client.DateInscription
            };
            return Ok(dto);
        }

        // POST: api/Client
        [HttpPost]
        public async Task<ActionResult<ClientDTO>> PostClient(CreateClientDto createDto)
        {
            var client = new Client
            {
                Nom = createDto.Nom,
                Prenom = createDto.Prenom,
                Telephone = createDto.Telephone,
                Email = createDto.Email,
                CIN = createDto.Cin,
                Adresse = createDto.Adresse,
                DateInscription = DateTime.Now
            };

            await _clientRespo.AddAsync(client);

            var dto = new ClientDTO
            {
                Id = client.IdClient,
                Nom = client.Nom,
                Prenom = client.Prenom,
                Telephone = client.Telephone,
                Email = client.Email,
                CIN = client.CIN,
                Adresse = client.Adresse,
                DateInscription = client.DateInscription
            };

            return CreatedAtAction(nameof(GetClient), new { id = client.IdClient }, dto);
        }

        // PUT: api/Client/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutClient(int id, UpdateClientDto updateDto)
        {
            var client = await _clientRespo.GetByIdAsync(id);
            if (client == null)
                return NotFound(new { message = "Client non trouvé" });

            client.Nom = updateDto.Nom ?? client.Nom;
            client.Prenom = updateDto.Prenom ?? client.Prenom;
            client.Telephone = updateDto.Telephone ?? client.Telephone;
            client.Email = updateDto.Email ?? client.Email;
            client.CIN = updateDto.CIN ?? client.CIN;
            client.Adresse = updateDto.Adresse ?? client.Adresse;

            await _clientRespo.UpdateAsync(client);
            return NoContent();
        }

        // DELETE: api/Client/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var client = await _clientRespo.GetByIdAsync(id);
            if (client == null)
                return NotFound(new { message = "Client non trouvé" });

            await _clientRespo.DeleteAsync(client);
            return NoContent();
        }
    }
}
