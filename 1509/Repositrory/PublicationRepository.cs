using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PublicationRepository : IPublication
{
    private readonly ApplicationContext _context;

    public PublicationRepository(ApplicationContext context)
    {
        _context = context;
    }

    public PagedList<Publication> GetAllPublicationsWithCategories(QueryOptions options)
    {
        return new PagedList<Publication>(_context.Publications.Include(e => e.Categories), options);
    }

    public async Task<Publication> GetPublicationWithCategoriesAsync(string id)
    {
        return await _context.Publications
            .Include(e => e.Categories)
            .FirstOrDefaultAsync(e => e.Id.ToString() == id);
    }

    public async Task<Publication> GetPublicationAsync(string id)
    {
        return await _context.Publications.FirstOrDefaultAsync(e => e.Id.ToString() == id);
    }

    public async Task AddPublicationAsync(Publication publication)
    {
        await _context.Publications.AddAsync(publication);
        await _context.SaveChangesAsync();
    }

    public async Task UpdatePublicationAsync(Publication publication)
    {
        _context.Publications.Update(publication);
        await _context.SaveChangesAsync();
    }

    public async Task DeletePublicationAsync(Publication publication)
    {
        _context.Publications.Remove(publication);
        await _context.SaveChangesAsync();
    }

    public async Task<PagedList<Publication>> GetAllPublicationsByCategoryWithCategories(QueryOptions options, string id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(e => e.Id.ToString() == id);
        if (category is not null)
        {
            return new PagedList<Publication>(
                _context.Publications.Include(e => e.Categories).Where(e => e.Categories.Contains(category)),
                options
            );
        }
        else
        {
            return new PagedList<Publication>(_context.Publications.Include(e => e.Categories), options);
        }
    }

    public async Task<IEnumerable<Publication>> GetFourRandomPublicationsAsync(string id)
    {
        return await _context.Publications
            .Where(e => e.Id.ToString() != id)
            .OrderBy(e => Guid.NewGuid())
            .Take(4)
            .ToListAsync();
    }

    public async Task UpdateViewsAsync(string id)
    {
        var publication = await _context.Publications.FirstOrDefaultAsync(e => e.Id.ToString() == id);
        if (publication != null)
        {
            publication.TotalViews++;
            _context.Publications.Update(publication);
            await _context.SaveChangesAsync();
        }
    }
}
