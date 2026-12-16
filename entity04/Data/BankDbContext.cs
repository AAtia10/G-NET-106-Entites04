using c_entity04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace c_entity04.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }

        public DbSet<Manager> Managers { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        public DbSet<BankTransaction> Transactions { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.;Database=NationalBankDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Branch>()
                .HasKey(b => b.Code);

            modelBuilder.Entity<Branch>()
                .Property(b => b.Code)
                .HasMaxLength(20);

            modelBuilder.Entity<Branch>()
                .Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);


            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Manager>()
                .HasIndex(m => m.BranchCode)
                .IsUnique();


            modelBuilder.Entity<Manager>()
                .Property(m => m.FullName)
                .IsRequired()
                .HasMaxLength(100);


            modelBuilder.Entity<Account>()
                .HasKey(a => a.AccountNumber);

            modelBuilder.Entity<Account>()
                .Property(a => a.AccountNumber)
                .HasMaxLength(30);

            modelBuilder.Entity<Account>()
                .Property(a => a.CurrentBalance)
                .HasColumnType("decimal(18,2)");


            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Customer>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.NationalId)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Customer>()
                .Property(c => c.NationalId)
                .IsRequired()
                .HasMaxLength(20);

            modelBuilder.Entity<Customer>()
                .Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);


            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new
                {
                    ca.CustomerId,
                    ca.AccountNumber
                });

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<BankTransaction>()
                .HasKey(t => t.TransactionNumber);

            modelBuilder.Entity<BankTransaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");


            modelBuilder.Entity<BankTransaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Branch>().HasData(
                new Branch
                {
                    Code = "CAI-01",
                    Name = "Cairo Main Branch",
                    Address = "Cairo, Egypt",
                    PhoneNumber = "0223456789"
                },
                new Branch
                {
                    Code = "ALX-01",
                    Name = "Alexandria Branch",
                    Address = "Alexandria, Egypt",
                    PhoneNumber = "0345678901"
                }
            );


            modelBuilder.Entity<Manager>().HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed@bank.com",
                    PhoneNumber = "01011111111",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchCode = "CAI-01"
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Mohamed Hassan",
                    Email = "mohamed@bank.com",
                    PhoneNumber = "01022222222",
                    HireDate = new DateTime(2021, 1, 1),
                    BranchCode = "ALX-01"
                }
            );
        }
    }
}