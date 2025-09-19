using Microsoft.EntityFrameworkCore;
using Notification.Entities;
using System.Collections.Generic;

namespace Notification.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<person> Persons { get; set; }
    }
}
