using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Domain.Entities
{
    public class comment
    {
        [Column("id")]
        public int ID { get; set; }

        [DataType(DataType.MultilineText)]
        public string description { get; set; }

        public int eventID { get; set; }
        public aevent aevent { get; set; }

        public int userID { get; set; }
        public user user { get; set; }
    }
}
