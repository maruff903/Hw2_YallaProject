namespace Infrastructure.Services;

using System.Net;

using Dapper;
using Domain.DTOS;
using Domain.Responces;
using Infrastructure.Data;
using Infrastructure.Interfaces;

public class CompanyService(ApplicationDbContext dbContext) : ICompanyService
{
    private readonly ApplicationDbContext context = dbContext;

    public async Task<Responce<string>> CreateCompanyAsync(CreateCompanyDto dto)
    {
        using var connection = context.Connection();
        var query = "insert into companies(name, address, phone, email) values(@name, @address, @phone, @email)";
        var res = await connection.ExecuteAsync(query, dto);
        return res == 0
        ? new Responce<string>(HttpStatusCode.InternalServerError, "Something went wrong!")
        : new Responce<string>(HttpStatusCode.OK, "Added new company successfully!");
    }

    public async Task<Responce<string>> DeleteCompanyAsync(int id)
    {
        using var connection = context.Connection();
        var sql = "delete from companies where id =@id";
        var res = await connection.ExecuteAsync(sql, new { id });
        return res == 0
       ? new Responce<string>(HttpStatusCode.NotFound, "Company not found")
       : new Responce<string>(HttpStatusCode.OK, "Company deleted successfully");
    }

    public async Task<Responce<List<CompanyDto>>> GetCompaniesAsync()
    {
        using var connection = context.Connection();
        var query = "select * from companies";
        var res = await connection.QueryAsync<CompanyDto>(query);
        return new Responce<List<CompanyDto>>(HttpStatusCode.OK, "List of companies", res.ToList());
    }

    public async Task<Responce<CompanyDto>> GetCompanyAsync(int id)
    {
        using var connection = context.Connection();

        var sql = "select * from companies where id = @id";
        var res = await connection.QueryFirstOrDefaultAsync<CompanyDto>(sql, new { id });

        if (res == null)
            return new Responce<CompanyDto>(HttpStatusCode.NotFound, "Company not found");

        return new Responce<CompanyDto>(HttpStatusCode.OK, "Success", res);
    }

    public async Task<Responce<string>> UpdateCompanyAsync(int id, UpdateCompanyDto dto)
    {
        using var connection = context.Connection();

        var sql = @"update companies set 
            name = @Name, address = @Address,phone = @Phone,email = @Email,
            updated_at = NOW()
            WHERE id = @Id";

        var res = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            dto.Name,
            dto.Address,
            dto.Phone,
            dto.Email
        });

        return res == 0
            ? new Responce<string>(HttpStatusCode.NotFound, "Company not found")
            : new Responce<string>(HttpStatusCode.OK, "Company updated successfully");
    }
}
