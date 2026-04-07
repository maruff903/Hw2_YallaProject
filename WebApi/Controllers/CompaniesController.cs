using Domain.DTOS;
using Domain.Responces;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CompaniesController(ICompanyService companyService) : ControllerBase
{
    private readonly ICompanyService service = companyService;


    [HttpPost]
    public async Task<Responce<string>> CreateCompanyAsync(CreateCompanyDto dto)
    {
        return await service.CreateCompanyAsync(dto);
    }

    [HttpGet]
    public async Task<Responce<List<CompanyDto>>> GetCompaniesAsync()
    {
        return await service.GetCompaniesAsync();
    }

    [HttpDelete]

    public async Task<Responce<string>> DeleteCompanyAsync(int id)
    {
        return await service.DeleteCompanyAsync(id);
    }
    [HttpGet("{id}")]
    public async Task<Responce<CompanyDto>> GetCompanyAsync(int id)
    {
        return await service.GetCompanyAsync(id);
    }
    [HttpPut]
    public async Task<Responce<string>> UpdateCompanyAsync(int id, UpdateCompanyDto dto)
    {
        return await service.UpdateCompanyAsync(id, dto);
    }
}
