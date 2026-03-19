using System;
using System.Collections.Generic;

namespace Clinical.Models
{
    public class Stage
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime PlannedDate { get; set; }
        public DateTime? CompletedTime { get; set; }
        public bool IsActive { get; set; }
        public bool IsCompleted { get; set; }
        public int CompletionRate { get; set; }
        public List<OrderPackage> OrderPackages { get; set; } = new List<OrderPackage>();
    }
}