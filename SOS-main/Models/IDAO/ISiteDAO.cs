using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface ISiteDAO
    {
        Task<Site> AddSiteAsync(Site site);
        Task<bool> DeleteSiteAsync(Guid siteId);
        Task<List<Site>> GetAllSitesAsync();
        Task<Site?> GetSiteByIdAsync(Guid siteId);
        Task<Site> UpdateSiteAsync(Site site);
        Task<bool> SiteExistsAsync(Guid siteId);
        Task<List<Site>> FindByClientNameAsync(string clientName);
        Task<List<Site>> FindByLocationAsync(string location);
        Task<List<Site>> FindBySiteNameAsync(string siteName);
        Task<List<Site>> GetSitesWithActiveContractsAsync();
        Task<int> GetTotalSitesCountAsync();
    }
}
