using System;

namespace Kanban
{
    public class AttendanceRecord
    {
        public string PersonName { get; set; }
        public int PersonId { get; set; }

        public AttendanceRecord(int id, string name)
        {
            PersonId = id;
            PersonName = name;
        }
    }
}
