using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;


namespace WebAPIProje.Model
{
    public class SeffaflikDbContext : DbContext
    {
        public SeffaflikDbContext(DbContextOptions<SeffaflikDbContext> options)
            : base(options)  // options'ı DbContext'e gönderiyoruz
        {

        }
        public DbSet<SeffaflikDto> Seffaflik { get; set; }
    }
}
