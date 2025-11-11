namespace MunicipalServices.Classes
{
    public class EventRepository
    {
        private static readonly List<EventClass> _events = new List<EventClass>
        {
            //==========================================================================================================================================================//

            new EventClass("Community Clean-up", "Community", new DateTime(2025, 10, 15), "Join local volunteers to clean up parks and streets to improve our community."),
            new EventClass("Music Festival", "Music", new DateTime(2025, 10, 20), "Enjoy live performances by popular bands and local artists at the annual music festival."),
            new EventClass("Football Match", "Sports", new DateTime(2025, 11, 5), "Cheer for your favorite local football teams in an exciting competitive match."),
            new EventClass("Health Awareness Talk", "Health", new DateTime(2025, 11, 10), "Attend an informative session about maintaining a healthy lifestyle and wellbeing."),
            new EventClass("Town Hall Meeting", "Politics", new DateTime(2025, 11, 15), "Local leaders discuss community issues and future development plans."),
            new EventClass("Blood Donation Drive", "Health", new DateTime(2025, 11, 25), "Give blood to help save lives and support local hospitals in need."),
            new EventClass("Cultural Parade", "Culture", new DateTime(2025, 12, 1), "Experience a vibrant display of local traditions, costumes, and performances."),
            new EventClass("Art Exhibition", "Culture", new DateTime(2024, 12, 12), "Explore contemporary art pieces created by talented local and international artists."),
            new EventClass("Tech Conference", "Technology", new DateTime(2025, 1, 18), "Discover the latest innovations and trends in technology from industry experts."),
            new EventClass("Marathon Run", "Sports", new DateTime(2025, 2, 23), "Participate in a city-wide marathon for fitness, charity, and community spirit."),
            new EventClass("Charity Gala", "Community", new DateTime(2025, 3, 5), "Support local causes while enjoying an elegant evening of dinner and entertainment."),
            new EventClass("Jazz Night", "Music", new DateTime(2025, 4, 14), "Relax to the smooth sounds of jazz performed by renowned musicians."),
            new EventClass("Environmental Workshop", "Health", new DateTime(2025, 5, 19), "Learn about eco-friendly practices and ways to reduce your environmental footprint."),
            new EventClass("Political Debate", "Politics", new DateTime(2025, 6, 9), "Watch local political candidates debate key issues affecting the community."),
            new EventClass("Food Festival", "Culture", new DateTime(2025, 7, 22), "Taste delicious foods from around the world and discover new culinary delights."),
            new EventClass("Science Fair", "Education", new DateTime(2025, 8, 11), "See innovative projects and experiments created by students and researchers."),
            new EventClass("Yoga Retreat", "Health", new DateTime(2025, 9, 28), "Participate in yoga sessions and meditation to rejuvenate mind and body."),
            new EventClass("Film Screening", "Culture", new DateTime(2026, 1, 7), "Watch acclaimed films and discuss them with filmmakers and fellow enthusiasts."),
            new EventClass("Coding Bootcamp", "Technology", new DateTime(2026, 2, 15), "Learn programming skills and build projects with guidance from expert mentors."),
            new EventClass("Basketball Tournament", "Sports", new DateTime(2026, 3, 21), "Compete or watch local basketball teams battle for the championship title."),
            new EventClass("Volunteer Day", "Community", new DateTime(2026, 4, 18), "Join a day of volunteering activities to give back to the local community."),
            new EventClass("Classical Concert", "Music", new DateTime(2026, 5, 30), "Enjoy a night of classical music performed by professional orchestras."),
            new EventClass("Nutrition Seminar", "Health", new DateTime(2026, 6, 25), "Learn about healthy eating habits and nutritional tips from experts."),
            new EventClass("Local Elections Forum", "Politics", new DateTime(2026, 7, 12), "Engage with candidates and learn about upcoming local elections."),
            new EventClass("Cultural Dance Show", "Culture", new DateTime(2026, 8, 3), "Watch performances showcasing traditional and modern dance from various cultures."),
            new EventClass("Community Workshop", "Community", new DateTime(2024, 11, 5), "Participate in interactive sessions aimed at building community skills and knowledge."),
            new EventClass("Rock Concert", "Music", new DateTime(2024, 12, 18), "Rock out to live performances by popular rock bands."),
            new EventClass("Soccer Championship", "Sports", new DateTime(2025, 1, 9), "Witness top local soccer teams compete for the championship title."),
            new EventClass("Wellness Retreat", "Health", new DateTime(2025, 2, 14), "Relax and rejuvenate with health-focused activities and wellness programs."),
            new EventClass("Town Council Meeting", "Politics", new DateTime(2025, 3, 22), "Community leaders discuss policies, budgets, and development plans."),
            new EventClass("Blood Drive", "Health", new DateTime(2025, 4, 11), "Donate blood to help save lives and support local medical needs."),
            new EventClass("Cultural Festival", "Culture", new DateTime(2025, 5, 30), "Celebrate local heritage, music, dance, and food at the festival."),
            new EventClass("Startup Pitch Event", "Technology", new DateTime(2025, 6, 19), "Watch entrepreneurs pitch innovative ideas to investors and mentors."),
            new EventClass("Charity Run", "Community", new DateTime(2025, 7, 25), "Participate in a fun run that raises funds for charitable causes."),
            new EventClass("Indie Music Night", "Music", new DateTime(2025, 8, 13), "Enjoy live indie music performances by emerging artists."),
            new EventClass("Basketball Finals", "Sports", new DateTime(2025, 9, 7), "Watch top teams compete in the final matches of the basketball season."),
            new EventClass("Nutrition Workshop", "Health", new DateTime(2025, 10, 21), "Learn practical tips for healthy eating and lifestyle choices.")
        };

        //==============================================================================================================================================================//
        /// <summary>
        /// Returns a copy of all events
        /// </summary>
        public static List<EventClass> GetAllEvents()
        {
            return new List<EventClass>(_events);
        }
    }
}
//---------------------------------------------------------------------------------------------------------------------------------------------------------------------//