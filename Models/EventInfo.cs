using System;

namespace MunicipalServicesApp.Models
{
    public class EventInfo
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"{Date.ToShortDateString()} - {Title} ({Category})";
        }
    }
}