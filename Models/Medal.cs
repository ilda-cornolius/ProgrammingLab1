using System;

namespace LabAssignment1.Models
{
    /// <summary>
    /// Represents a medal awarded to a medalist
    /// </summary>
    public class Medal
    {
        /// <summary>
        /// The name of the medalist
        /// </summary>
        public string MedalistName { get; set; }

        /// <summary>
        /// The type of medal (Gold, Silver, Bronze)
        /// </summary>
        public string MedalType { get; set; }

        /// <summary>
        /// The event or sport the medal was awarded for
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// The year the medal was awarded
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Creates a new Medal instance
        /// </summary>
        /// <param name="medalistName">The name of the medalist</param>
        /// <param name="medalType">The type of medal</param>
        /// <param name="eventName">The event name</param>
        /// <param name="year">The year</param>
        public Medal(string medalistName, string medalType, string eventName, int year)
        {
            MedalistName = medalistName;
            MedalType = medalType;
            Event = eventName;
            Year = year;
        }

        /// <summary>
        /// Overrides ToString to provide a formatted representation of the medal
        /// </summary>
        /// <returns>A formatted string representation of the medal</returns>
        public override string ToString()
        {
            return $"{Year} - {MedalType} - {MedalistName} - {Event}";
        }
    }
}

