using Microsoft.AspNetCore.Mvc;
using SmartCRM.Api.Models;
using SmartCRM.Api.DtoModels;
using SmartCRM.Api.Services;
using SmartCRM.Api.Helper;
using Microsoft.AspNetCore.Authorization;
namespace SmartCRM.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LeadController : ControllerBase
    {
        private readonly LeadService _leadService;

        public LeadController(LeadService leadService)
        {
            _leadService = leadService;
        }
        
        [HttpPost]
        public async Task<ApiResponse<Lead>> CreateLead([FromBody] Lead dto)
        {
            var response = await _leadService.CreateLead(dto);
            return response;
        }
    }
}