using System.Collections.Generic;

namespace Clinical.Models
{
    public class OrderPackage
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int OrderCount { get; set; }
        public bool IsSelected { get; set; }
        public bool IsExpanded { get; set; }
        public bool IsLocked { get; set; }
        public List<OrderItem> Orders { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsSelected { get; set; }
    }
}