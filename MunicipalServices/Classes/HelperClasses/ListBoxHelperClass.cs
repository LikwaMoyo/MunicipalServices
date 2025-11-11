namespace MunicipalServices.Classes
{
    public class ListBoxHelperClass
    {
        /// <summary>
        /// Stores the Event associated with this ListBox item
        /// </summary>
        public EventClass Event { get; set; }

        /// <summary>
        /// Stores the display text for the ListBox item
        /// </summary>
        public string DisplayText { get; set; }

        /// <summary>
        /// Store the category for filtering
        /// </summary>
        /// <returns></returns>
        public override string ToString() => DisplayText; // ensures the ListBox shows this
    }
}
//---------------------------------------------[...]---------------------------------------------//