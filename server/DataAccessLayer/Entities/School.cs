using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace SchoolBook.DataAccessLayer.Entities
{
    public class School
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string Website { get; set; }

        public int? Type { get; set; }

        public int? ArcGisObjectId { get; set; }

        public Point Location { get; set; }
        
        public ICollection<Class> Classes { get; set; }
    }
}
