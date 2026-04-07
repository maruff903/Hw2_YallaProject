using System.Net;
using Dapper;
using Domain.DTOS;
using Domain.Responces;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MenuService(ApplicationDbContext context) : IMenuService
{
    public async Task<Responce<MenuDto>> GetActiveMenuAsync()
    {
        using var connection = context.Connection();

        var menu = await connection.QueryFirstOrDefaultAsync<MenuDto>(
            "SELECT * FROM menus WHERE is_active = true LIMIT 1");

        if (menu == null)
            return new Responce<MenuDto>(HttpStatusCode.NotFound, "No active menu");

        var items = await connection.QueryAsync<MenuItemDto>(
            "SELECT * FROM menu_items WHERE menu_id = @Id",
            new { menu.Id });

        menu.Items = items.ToList();

        return new Responce<MenuDto>(HttpStatusCode.OK, "Success", menu);
    }

    public async Task<Responce<MenuDto>> GetMenuByDateAsync(DateTime date)
    {
        using var connection = context.Connection();

        var menu = await connection.QueryFirstOrDefaultAsync<MenuDto>(
            "SELECT * FROM menus WHERE menu_date = @Date",
            new { Date = date });

        if (menu == null)
            return new Responce<MenuDto>(HttpStatusCode.NotFound, "Menu not found");

        var items = await connection.QueryAsync<MenuItemDto>(
            "SELECT * FROM menu_items WHERE menu_id = @Id",
            new { menu.Id });

        menu.Items = items.ToList();

        return new Responce<MenuDto>(HttpStatusCode.OK, "Success", menu);
    }

    public async Task<Responce<int>> CreateMenuAsync(DateTime date)
    {
        using var connection = context.Connection();

        var sql = @"
            INSERT INTO menus(menu_date, is_active)
            VALUES (@Date, false)
            RETURNING id";

        var id = await connection.ExecuteScalarAsync<int>(sql, new { Date = date });

        return new Responce<int>(HttpStatusCode.OK, "Menu created", id);
    }

    public async Task<Responce<string>> AddMenuItemAsync(int menuId, MenuItemDto item)
    {
        using var connection = context.Connection();

        var sql = @"
            INSERT INTO menu_items(menu_id, name, description, price, category)
            VALUES (@MenuId, @Name, @Description, @Price, @Category)";

        var res = await connection.ExecuteAsync(sql, new
        {
            MenuId = menuId,
            item.Name,
            item.Description,
            item.Price,
            item.Category
        });

        return res == 0
            ? new Responce<string>(HttpStatusCode.InternalServerError, "Error")
            : new Responce<string>(HttpStatusCode.OK, "Item added");
    }

    public async Task<Responce<List<string>>> GetMenuCategoriesAsync()
    {
        using var connection = context.Connection();

        var sql = "SELECT DISTINCT category FROM menu_items";

        var categories = await connection.QueryAsync<string>(sql);

        return new Responce<List<string>>(
            HttpStatusCode.OK,
            "Categories list",
            categories.ToList());
    }
}

