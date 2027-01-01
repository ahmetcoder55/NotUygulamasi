using Microsoft.EntityFrameworkCore;
using NotUygulamasi.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotUygulamasi.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Note> Notes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=notes.db");
        }
    }
}
