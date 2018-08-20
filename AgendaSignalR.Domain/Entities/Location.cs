using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AgendaSignalR.Resources;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgendaSignalR.Domain.Entities
{

    public partial class location
    {
        [Column("id")]
        public int ID { get; set; }

        [Display(Name = "locationDescription", ResourceType = typeof(Locations))]
        [Required(ErrorMessageResourceName = "locationDescriptionRequiredMsg", ErrorMessageResourceType = typeof(Locations))]
        public string description { get; set; }

        [Display(Name = "locationAddress", ResourceType = typeof(Locations))]
        [Remote("IsCityCountryAvailable", "Locations", AdditionalFields = "city, country, userID, ID")]
        public string address { get; set; }

        [Display(Name = "locationPostalcode", ResourceType = typeof(Locations))]
        public string postalcode { get; set; }

        [Display(Name = "locationCity", ResourceType = typeof(Locations))]
        [Required(ErrorMessageResourceName = "locationCityRequiredMsg", ErrorMessageResourceType = typeof(Locations))]
        [StringLength(20, ErrorMessageResourceName = "locationCityMaxLengthMsg", ErrorMessageResourceType = typeof(Locations))]
        [Remote("IsCityCountryAvailable", "Locations", AdditionalFields = "address, country, userID, ID")]
        public string city { get; set; }

        [Display(Name = "locationCountry", ResourceType = typeof(Locations))]
        [Required(ErrorMessageResourceName = "locationCountryRequiredMsg", ErrorMessageResourceType = typeof(Locations))]
        [StringLength(20, ErrorMessageResourceName = "locationCountryMaxLengthMsg", ErrorMessageResourceType = typeof(Locations))]
        [Remote("IsCityCountryAvailable", "Locations", AdditionalFields = "address, city, userID, ID")]
        public string country { get; set; }

        [Display(Name = "locationTimezone", ResourceType = typeof(Locations))]
        [UIHint("Timezone")]
        [Required(ErrorMessageResourceName = "locationTimezoneRequiredMsg", ErrorMessageResourceType = typeof(Locations))]
        [Range(-12, 12, ErrorMessageResourceName = "locationTimezoneRangeMsg", ErrorMessageResourceType = typeof(Locations))]
        public int timezone { get; set; }

        public List<aevent> aevents { get; set; }

        public int userID { get; set; }

        public user user { get; set; }

        public void CopyFrom(location location)
        {
            description = location.description;
            address = location.address;
            postalcode = location.postalcode;
            city = location.city;
            country = location.country;
            timezone = location.timezone;
        }

        public string label
        {
            get
            {
                return (String.IsNullOrEmpty(description) ? String.Empty : (description + " - ")) + fullAddress;
            }
        }

        public string shortLabel
        {
            get
            {
                return String.IsNullOrEmpty(description) ? city : description;
            }
        }

        public string fullAddress
        {
            get
            {
                return (String.IsNullOrEmpty(address) ? String.Empty : (address + ", ")) + (String.IsNullOrEmpty(postalcode) ? String.Empty : (postalcode + " - ")) + city + " (" + country + ")";
            }
        }

    }
}
