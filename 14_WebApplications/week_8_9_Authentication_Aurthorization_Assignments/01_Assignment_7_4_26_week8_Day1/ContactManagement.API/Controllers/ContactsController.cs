using ContactManagement.API.Exceptions;
using ContactManagement.DAL.Models;
using ContactManagement.DAL.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // All endpoints require authentication
    public class ContactsController : ControllerBase
    {
        private readonly IContactRepository _contactRepo;
        private readonly ILogger<ContactsController> _logger;

        public ContactsController(IContactRepository contactRepo, ILogger<ContactsController> logger)
        {
            _contactRepo = contactRepo;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contacts = await _contactRepo.GetAllContactsAsync();
            return Ok(contacts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contact = await _contactRepo.GetContactByIdAsync(id);
            if (contact == null)
            {
                throw new ContactNotFoundException(id);
            }
            return Ok(contact);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ContactInfo contact)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _contactRepo.AddContactAsync(contact);
            _logger.LogInformation($"Contact ID {contact.ContactId} ('{contact.FirstName} {contact.LastName}') was created.");

            // To avoid circular reference in JSON when returning ContactInfo directly with including navigation properties
            // we should probably use a DTO. But for this exercise, we keep it simple or return 201 with only ID.
            return CreatedAtAction(nameof(GetById), new { id = contact.ContactId }, new { message = "Contact created successfully", contactId = contact.ContactId });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] ContactInfo contact)
        {
             if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var existingContact = await _contactRepo.GetContactByIdAsync(id);
            if (existingContact == null)
            {
                throw new ContactNotFoundException(id);
            }

            // Map values (Manually for simplicity)
            existingContact.FirstName = contact.FirstName;
            existingContact.LastName = contact.LastName;
            existingContact.EmailId = contact.EmailId;
            existingContact.MobileNo = contact.MobileNo;
            existingContact.Designation = contact.Designation;
            existingContact.CompanyId = contact.CompanyId;
            existingContact.DepartmentId = contact.DepartmentId;

            await _contactRepo.UpdateContactAsync(existingContact);
            _logger.LogInformation($"Contact ID {id} was updated.");

            return Ok(new { message = "Contact updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingContact = await _contactRepo.GetContactByIdAsync(id);
            if (existingContact == null)
            {
                throw new ContactNotFoundException(id);
            }

            await _contactRepo.DeleteContactAsync(id);
            _logger.LogInformation($"Contact ID {id} was deleted.");

            return Ok(new { message = "Contact deleted successfully" });
        }
    }
}
