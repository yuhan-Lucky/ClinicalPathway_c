using System;

namespace Clinical.Models
{
    public class Patient
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string MainDiagnosis { get; set; }
        public DateTime AdmissionDate { get; set; }
        public DateTime PlannedSurgeryDate { get; set; }
        public string PathwayId { get; set; }
    }
}