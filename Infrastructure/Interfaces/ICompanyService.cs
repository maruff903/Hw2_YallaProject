using Domain.DTOS;
using Domain.Responces;

namespace Infrastructure.Interfaces;

public interface ICompanyService
{
    Task<Responce<string>> CreateCompanyAsync(CreateCompanyDto dto);
    Task<Responce<List<CompanyDto>>> GetCompaniesAsync();
    Task<Responce<CompanyDto>> GetCompanyAsync(int id);
    Task<Responce<string>> UpdateCompanyAsync(int id, UpdateCompanyDto dto);
    Task<Responce<string>> DeleteCompanyAsync(int id);
}
