using System;
using System.Collections.Generic;

namespace _1509.Models
{
    public class Category
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;

        public List<Publication> Publications { get; set; } = new();
    }
}
