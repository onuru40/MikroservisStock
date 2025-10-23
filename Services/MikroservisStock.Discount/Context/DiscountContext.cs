using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MikroservisStock.Discount.Entities;
using System.Data;

namespace MikroservisStock.Discount.Context
{
    public class DiscountContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DiscountContext(string connectionString)
        {
            _connectionString = connectionString;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=ONUR\\SQLEXPRESS;initial catalog=MikroservisDiscountDb;integrated security=true;TrustServerCertificate=True;");
        //}

        public DbSet<DiscountCoupon> DiscountCoupons { get; set; }
        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
