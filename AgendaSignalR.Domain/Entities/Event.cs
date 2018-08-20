using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AgendaSignalR.Resources;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgendaSignalR.Domain.Entities
{

    public partial class aevent
    {
        [Column("id")]
        public int ID { get; set; }

        [Display(Name = "eventTitle", ResourceType = typeof(Events))]
        [Required(ErrorMessageResourceName = "eventTitleRequiredMsg", ErrorMessageResourceType = typeof(Events))]
        [StringLength(50, ErrorMessageResourceName = "eventTitleMaxLengthMsg", ErrorMessageResourceType = typeof(Events))]
        public string title { get; set; }

        [Display(Name = "eventDescription", ResourceType = typeof(Events))]
        [DataType(DataType.MultilineText)]
        [StringLength(200, ErrorMessageResourceName = "eventDescriptionMaxLengthMsg", ErrorMessageResourceType = typeof(Events))]
        public string description { get; set; }

        [Display(Name = "eventUser", ResourceType = typeof(Events))]
        [Range(1, int.MaxValue, ErrorMessageResourceName = "eventUserRange", ErrorMessageResourceType = typeof(Events))]
        public int userID { get; set; }
        public user user { get; set; }

        [Display(Name = "eventLocation", ResourceType = typeof(Events))]
        [UIHint("LocationAutocomplete")]
        [Range(1, int.MaxValue, ErrorMessageResourceName = "eventLocationRange", ErrorMessageResourceType = typeof(Events))]
        public int locationID { get; set; }
        public location location { get; set; }

        [Display(Name = "eventStartTime", ResourceType = typeof(Events))]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessageResourceName = "eventStartTimeRequiredMsg", ErrorMessageResourceType = typeof(Events))]
        [Remote("IsStartDateValid", "Events", AdditionalFields = "endTime, id")]
        public DateTime startTime { get; set; }

        [Display(Name = "eventEndTime", ResourceType = typeof(Events))]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}", ApplyFormatInEditMode = true)]
        [Remote("IsEndDateValid", "Events", AdditionalFields = "startTime, id")]
        public Nullable<DateTime> endTime { get; set; }

        [Display(Name = "eventUrl", ResourceType = typeof(Events))]
        [UIHint("Url")]
        [StringLength(200, ErrorMessageResourceName = "eventUrlMaxLengthMsg", ErrorMessageResourceType = typeof(Events))]
        [RegularExpression(@"(https?://)?([\da-z.-]+)\.([a-z.]{2,6})([/\w .-]*)*/?", ErrorMessageResourceName = "eventUrlInvalidMsg", ErrorMessageResourceType = typeof(Events))]
        public string url { get; set; }

        [Display(Name = "eventComments", ResourceType = typeof(Events))]
        public List<comment> comments { get; set; }

        public void CopyFrom(aevent aevent)
        {
            title = aevent.title;
            description = aevent.description;
            userID = aevent.userID;
            locationID = aevent.locationID;
            startTime = aevent.startTime;
            endTime = aevent.endTime;
            url = aevent.url;
        }

    }


}
