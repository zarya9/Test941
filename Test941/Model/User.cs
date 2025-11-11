using System.ComponentModel.DataAnnotations;

namespace Test941.Model
{
    public class User
    {
        [Key]
        public int ID_User { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
