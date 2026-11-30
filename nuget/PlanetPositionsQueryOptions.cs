using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.PlanetPositions
{
    /// <summary>
    /// Query options for the Planet Positions API
    /// </summary>
    public class PlanetPositionsQueryOptions
    {
        /// <summary>
        /// The date to get planetary position data for (MM-DD-YYYY). An ISO date-time such as 2026-11-17T20:00:00 is also accepted and supplies the time; with Z or an offset it is read as that exact instant
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// The time of day for the calculation (HH:mm, 24-hour; HH:mm:ss and 12-hour times such as 9:00 PM are also accepted, seconds are ignored), read as UTC unless timezone is given. Defaults to 00:00 if not provided
        /// </summary>
        [JsonProperty("time")]
        public string Time { get; set; }

        /// <summary>
        /// IANA timezone to read the date and time in, such as America/Los_Angeles. Defaults to UTC
        /// </summary>
        [JsonProperty("timezone")]
        public string Timezone { get; set; }

        /// <summary>
        /// The latitude of the observer
        /// </summary>
        [JsonProperty("lat")]
        public double Lat { get; set; }

        /// <summary>
        /// The longitude of the observer
        /// </summary>
        [JsonProperty("lon")]
        public double Lon { get; set; }

        /// <summary>
        /// The altitude of the observer in meters
        /// </summary>
        [JsonProperty("alt")]
        public double? Alt { get; set; }

        /// <summary>
        /// The planet to get position data for
        /// </summary>
        [JsonProperty("planet")]
        public string Planet { get; set; }
    }
}
