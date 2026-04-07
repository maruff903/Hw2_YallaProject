using Domain.DTOS;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MenuController : ControllerBase
{
    private readonly IMenuService _service;

    public MenuController(IMenuService service)
    {
        _service = service;
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveMenuAsync()
    {
        var res = await _service.GetActiveMenuAsync();
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpGet("{date}")]
    public async Task<IActionResult> GetMenuByDateAsync(DateTime date)
    {
        var res = await _service.GetMenuByDateAsync(date);
        return StatusCode((int)res.StatusCode, res);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMenuAsync(DateTime date)
    {
        var res = await _service.CreateMenuAsync(date);
        return StatusCode((int)res.StatusCode, res);
    }


    [HttpPost("{menuId}/items")]
    public async Task<IActionResult> AddMenuItemAsync(int menuId,MenuItemDto item)
    {
        var res = await _service.AddMenuItemAsync(menuId, item);
        return StatusCode((int)res.StatusCode, res);
    }


    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var res = await _service.GetMenuCategoriesAsync();
        return StatusCode((int)res.StatusCode, res);
    }
}
