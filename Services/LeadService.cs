using SmartCRM.Api.Data;
using SmartCRM.Api.DtoModels;
using SmartCRM.Api.Models;
using SmartCRM.Api.Helper;
namespace SmartCRM.Api.Services
{
    public class LeadService
    {
        private readonly AppDbContext _context;

        public LeadService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<Lead>> CreateLead(Lead lead)
        {
            var newLead = new Lead
            {
                Name = lead.Name,
                Email = lead.Email,
                Phone = lead.Phone,
                Status = 0,
                CreatedAt = DateTime.Now
            };

            _context.Leads.Add(lead);
            await _context.SaveChangesAsync();

            return new ApiResponse<Lead>(true, "Lead Saved", lead);
        }
    }
}