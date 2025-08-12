using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace BaseLibrary.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //Relationship : One to Many
        [JsonIgnore]
        public List<Employee> Employees { get; set; }
    }
}
