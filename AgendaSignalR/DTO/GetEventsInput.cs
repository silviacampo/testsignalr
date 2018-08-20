using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.DTO
{
    public class GetEventsInput
    {
        public int page { get; set; } = 0;
        public string token { get; set; }
    }
}
