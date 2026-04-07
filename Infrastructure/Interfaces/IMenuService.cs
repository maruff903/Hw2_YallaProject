using Domain.DTOS;
using Domain.Responces;

namespace Infrastructure.Interfaces;

public interface IMenuService
{
   Task<Responce<MenuDto>> GetActiveMenuAsync();
   Task<Responce<MenuDto>> GetMenuByDateAsync(DateTime date);
   Task<Responce<int>> CreateMenuAsync(DateTime date);
   Task<Responce<string>> AddMenuItemAsync(int menuId, MenuItemDto item);
   Task<Responce<List<string>>> GetMenuCategoriesAsync();

}
