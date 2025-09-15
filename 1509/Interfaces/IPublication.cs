using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPublication
{

    PagedList<Publication> GetAllPublicationsWithCategories(QueryOptions options);

    Task<Publication> GetPublicationWithCategoriesAsync(string id);


    Task<Publication> GetPublicationAsync(string id);


    Task AddPublicationAsync(Publication publication);


    Task UpdatePublicationAsync(Publication publication);


    Task DeletePublicationAsync(Publication publication);

    Task<PagedList<Publication>> GetAllPublicationsByCategoryWithCategories(QueryOptions options, string id);


    Task<IEnumerable<Publication>> GetFourRandomPublicationsAsync(string id);


    Task UpdateViewsAsync(string id);
}
