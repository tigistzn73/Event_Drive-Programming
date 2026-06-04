using MyApp.DATA.Entities;

namespace MyApp.API.DTOs
{
    public class CreateCategoryDto
    {
        public string Name { get; set; }
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class UpdateCategoryDto
    {
        public string Name { get; set; }
    }
}
