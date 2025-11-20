using AuthDemo.Models;
using System;
using System.Collections.Generic;

namespace PostgradConnect.Models
{
    public class ConsultantChecklistViewModel
    {
        public int ConsultantId { get; set; }          // optional if you use claims
        public int AssignedCount { get; set; }
        public int CompletedCount { get; set; }

       
        // lightweight list for rendering (you can swap for ServiceRequest if needed)
        public List<ServiceRequest> AssignedRequests { get; set; } = new();
    }
}

