namespace MunicipalServices.Classes
{
    public class EventClass
    {
        /// <summary>
        /// Stores the Name of the event
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Stores the Category of the event
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Stores the Date of the event
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Stores the Description of the event
        /// </summary>
        public string Description { get; set; }

        //----------------------------------------------------//
        /// <summary>
        /// Default Constructor
        /// </summary>
        /// <param name="name"></param>
        /// <param name="category"></param>
        /// <param name="date"></param>
        public EventClass(string name, string category, DateTime date, string description)
        {
            Name = name;
            Category = category;
            Date = date;
            Description = description;
        }
    }
}
//---------------------------------------------[...]---------------------------------------------//