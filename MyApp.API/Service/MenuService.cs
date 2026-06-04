
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.API.DTOs;
using MyApp.API.Interfaces;
using MyApp.DATA.Context;
using MyApp.DATA.Entities;
namespace MyApp.API.Service
{
    public class MenuService : IMenuService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public MenuService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto)
        {
            var entity = _mapper.Map<MenuItem>(dto);
            entity.IsAvailable = true;

            _context.MenuItems.Add(entity);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(entity.Id);
        }

        public async Task<MenuItemDto> UpdateAsync(UpdateMenuItemDto dto)
        {
            var item = await _context.MenuItems.FindAsync(dto.Id);
            if (item == null) return null;

            _mapper.Map(dto, item);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(item.Id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return false;

            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MenuItemDto>> GetAllAsync()
        {
            var items = await _context.MenuItems.Include(x => x.Category).ToListAsync();
            return _mapper.Map<IEnumerable<MenuItemDto>>(items);
        }

        public async Task<MenuItemDto> GetByIdAsync(int id)
        {
            var item = await _context.MenuItems
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            return _mapper.Map<MenuItemDto>(item);
        }

        public async Task<IEnumerable<MenuItemDto>> GetByCategoryAsync(int categoryId)
        {
            var items = await _context.MenuItems
                .Include(x => x.Category)
                .Where(x => x.CategoryId == categoryId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<MenuItemDto>>(items);
        }

        public async Task<bool> SetAvailabilityAsync(int id, bool isAvailable)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return false;

            item.IsAvailable = isAvailable;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
