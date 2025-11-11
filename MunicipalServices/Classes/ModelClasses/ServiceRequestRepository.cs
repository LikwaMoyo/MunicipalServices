namespace MunicipalServices.Classes.ModelClasses
{
    public class ServiceRequest : IComparable<ServiceRequest>
    {
        /// <summary>
        /// Store the unique ID of the service request
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Store the date the request was submitted
        /// </summary>
        public DateTime DateSubmitted { get; set; }

        /// <summary>
        /// Store the current status of the request
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Store a brief description of the service request
        /// </summary>
        public string Description { get; set; }

        ///---------------------------------------------------------------------//
        /// <summary>
        /// Default ServiceRequest constructor
        /// </summary>
        public ServiceRequest() 
        { 
        
        }

        ///---------------------------------------------------------------------//
        /// <summary>
        /// ServiceRequest constructor to initialize properties
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dateSubmitted"></param>
        /// <param name="status"></param>
        /// <param name="description"></param>
        public ServiceRequest(int id, DateTime dateSubmitted, string status, string description)
        {
            ID = id;
            DateSubmitted = dateSubmitted;
            Status = status;
            Description = description;
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>        
        public int CompareTo(ServiceRequest? other)
        {
            if (other == null) return 1;
            return this.ID.CompareTo(other.ID);
        }
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------//
    public static class ServiceRequestRepository
    {
        /// <summary>
        /// Static list of sample service requests
        /// </summary>
        private static readonly List<ServiceRequest> _requests = new List<ServiceRequest>
        {
            new ServiceRequest(1001, new DateTime(2024, 4, 1), "Completed", "Park cleanup and maintenance"),
            new ServiceRequest(1002, new DateTime(2024, 4, 3), "In Progress", "Traffic light repair at 5th Avenue"),
            new ServiceRequest(1003, new DateTime(2024, 4, 14), "Pending", "Tree trimming near Gak Street"),
            new ServiceRequest(1004, new DateTime(2024, 4, 10), "Pending", "Pothole repair on Elm Road"),
            new ServiceRequest(1005, new DateTime(2024, 4, 5), "Completed", "Storm drain cleaning in downtown area"),
            new ServiceRequest(1006, new DateTime(2024, 5, 2), "In Progress", "Broken streetlight repair at Oak Street"),
            new ServiceRequest(1007, new DateTime(2024, 5, 8), "Pending", "Graffiti removal on Main Bridge"),
            new ServiceRequest(1008, new DateTime(2024, 5, 11), "Completed", "Garbage collection schedule update"),
            new ServiceRequest(1009, new DateTime(2024, 5, 19), "Completed", "Road resurfacing at Pine Avenue"),
            new ServiceRequest(1010, new DateTime(2024, 6, 4), "In Progress", "Water leakage repair at Central Park"),
            new ServiceRequest(1011, new DateTime(2024, 6, 9), "Pending", "Fence installation at public playground"),
            new ServiceRequest(1012, new DateTime(2024, 6, 18), "Completed", "Stormwater drainage improvement on 10th Street"),
            new ServiceRequest(1013, new DateTime(2024, 7, 3), "In Progress", "Sidewalk reconstruction near City Library"),
            new ServiceRequest(1014, new DateTime(2024, 7, 16), "Pending", "Noise complaint investigation at Hilltop Area"),
            new ServiceRequest(1015, new DateTime(2024, 7, 22), "Completed", "Public restroom maintenance at Riverside Park"),
            new ServiceRequest(1016, new DateTime(2024, 8, 2), "In Progress", "Traffic sign replacement at Victoria Road"),
            new ServiceRequest(1017, new DateTime(2024, 8, 9), "Pending", "Tree planting program in West End"),
            new ServiceRequest(1018, new DateTime(2024, 8, 20), "Completed", "Bridge inspection and safety report update"),
            new ServiceRequest(1019, new DateTime(2024, 9, 1), "In Progress", "Flood damage repair in Lakeside Area"),
            new ServiceRequest(1020, new DateTime(2024, 9, 15), "Pending", "Speed bump installation at School Zone"),
            new ServiceRequest(1021, new DateTime(2025, 1, 10), "Pending", "Streetlight installation at new residential area"),
            new ServiceRequest(1022, new DateTime(2025, 1, 20), "Completed", "Winter storm debris removal at Oakwood Park"),
            new ServiceRequest(1023, new DateTime(2025, 2, 3), "In Progress", "Road line repainting on Highway 7"),
            new ServiceRequest(1024, new DateTime(2025, 2, 14), "Pending", "Park bench replacement in Central Park"),
            new ServiceRequest(1025, new DateTime(2025, 3, 5), "Completed", "Drainage system upgrade at Industrial Zone"),
            new ServiceRequest(1026, new DateTime(2025, 3, 21), "In Progress", "Sidewalk expansion project at Greenview Street"),
            new ServiceRequest(1027, new DateTime(2025, 4, 7), "Pending", "Noise level inspection near Airport Road"),
            new ServiceRequest(1028, new DateTime(2025, 4, 22), "Completed", "Playground equipment maintenance at Sunnyvale Park"),
            new ServiceRequest(1029, new DateTime(2025, 5, 10), "In Progress", "Recycling station installation in East District"),
            new ServiceRequest(1030, new DateTime(2025, 5, 25), "Pending", "Bus stop shelter repair at Main Street"),
            new ServiceRequest(1031, new DateTime(2025, 6, 3), "Completed", "Public library exterior painting"),
            new ServiceRequest(1032, new DateTime(2025, 6, 17), "In Progress", "Community center HVAC maintenance"),
            new ServiceRequest(1033, new DateTime(2025, 7, 6), "Pending", "CCTV camera installation at City Square"),
            new ServiceRequest(1034, new DateTime(2025, 7, 19), "Completed", "Floodgate inspection in West River District"),
            new ServiceRequest(1035, new DateTime(2025, 8, 11), "In Progress", "Underground cable replacement at Market Avenue"),
            new ServiceRequest(1036, new DateTime(2025, 8, 25), "Pending", "Road sign cleaning campaign across downtown"),
            new ServiceRequest(1037, new DateTime(2025, 9, 8), "Completed", "New park landscaping at Harmony Estate"),
            new ServiceRequest(1038, new DateTime(2025, 9, 20), "In Progress", "Sewer inspection and maintenance project"),
            new ServiceRequest(1039, new DateTime(2025, 10, 5), "Pending", "Tree pruning after spring storms"),
            new ServiceRequest(1040, new DateTime(2025, 10, 21), "Completed", "Public art mural restoration at City Hall")
        };

        //---------------------------------------------------------------------//
        /// <summary>
        /// Method to retrieve all service requests
        /// </summary>
        /// <returns></returns>
        public static List<ServiceRequest> GetAllRequests()
        {
            return new List<ServiceRequest>(_requests);
        }
    }
}
//---------------------------------------------[...]---------------------------------------------//