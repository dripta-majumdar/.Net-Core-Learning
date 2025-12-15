using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIS140GPS
{
    public class ApiResponse
    {
        public int code { get; set; }
        public string msg { get; set; }
        public string status { get; set; }
        public List<Model> data { get; set; }
    }

    public class Model
    {
        public int? Speed { get; set; }
        public int? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool? Ignition { get; set; }
        public long? TotalGpsDuration { get; set; }
        public double? TotalGpsOdometer { get; set; }
        public string? VehicleNo { get; set; }
        public long? TimeStamp { get; set; }
        public string? alias { get; set; }
        public string? Iemi { get; set; }

    }
}
