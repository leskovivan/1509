using System;
using System.Collections.Generic;

namespace _1509.Models
{
    public class Publication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string SeoDescription { get; set; } = string.Empty;
        public string Keywords { get; set; } = string.Empty;
        public string FullImageName { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int TotalViews { get; set; } = 0;

        public List<Category> Categories { get; set; } = new();
    }
}
