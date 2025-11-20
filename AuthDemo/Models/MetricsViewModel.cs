using System;
using System.Collections.Generic;

namespace PostgradConnect.Models
{
    public class MetricDetail
    {
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string RightText { get; set; } = "";
    }

    public class MetricsViewModel
    {
        // Totals
        public int TotalRequests { get; set; }
        public int Pending { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }

        // KPIs
        public double AvgTurnaroundDays { get; set; } // days between created and completed
        public double AvgSatisfaction { get; set; }   // e.g., 0-5 scale

        // Details list (rows shown below)
        public List<MetricDetail> Details { get; set; } = new();

        // Raw list (optional) used by view to render table rows if you prefer
        public List<object> RawDetails { get; set; } = new(); // change to a typed model if you want
    }
}

