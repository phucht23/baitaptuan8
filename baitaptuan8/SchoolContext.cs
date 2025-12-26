using baitaptuan8.Model;
using System.Data.Entity;

using System.Data.Entity;

namespace baitaptuan8 // Tên project của bạn
{
    public class SchoolContext : DbContext
    {
        // Sửa lại thành "Student" để khớp với App.config của bạn
        public SchoolContext() : base("name=Student") { }

        public DbSet<Student> Students { get; set; }
    }
}

