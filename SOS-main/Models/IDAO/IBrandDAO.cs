using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IBrandDAO
    {
        Task<Brand> AddBrandAsync(Brand brand);
        Task<bool> DeleteBrandAsync(Guid brandId);
        Task<List<Brand>> GetAllBrandsAsync();
        Task<Brand?> GetBrandByIdAsync(Guid brandId);
        Task<Brand?> GetBrandByNameAsync(string name);
        Task<Brand> UpdateBrandAsync(Brand brand);
        Task<bool> BrandExistsAsync(Guid brandId);
        Task<bool> BrandNameExistsAsync(string name);
        Task<List<Brand>> GetActiveBrandsAsync();
        Task<List<Brand>> GetBrandsByCategoryAsync(string category);
    }
}
