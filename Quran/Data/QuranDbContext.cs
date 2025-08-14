using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Quran.Entities;

namespace Quran.Data
{
    public class QuranDbContext : DbContext
    {
        public QuranDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users{ get; set; }
        public DbSet<Role> Roles{get; set; }  
    }
}