using System.Collections.Generic;
using _1509.Models; 

namespace _1509.ViewModels
{
    public class ContentViewModel
    {
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public PagedList<Publication> Publications { get; set; } = new PagedList<Publication>(new List<Publication>().AsQueryable(), new QueryOptions());
    }
}
