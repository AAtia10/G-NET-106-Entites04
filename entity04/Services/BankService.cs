using c_entity04.Data;
using c_entity04.Enums;
using c_entity04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_entity04.Services
{
    public class BankService
    {
        // 1. Add Customer

        public void AddCustomer()
        {
            using var db = new BankDbContext();

            Console.WriteLine("\n--- Add New Customer ---");

            string fullName = ReadText("Full Name: ");
            string nationalId = ReadText("National ID: ");

            if (db.Customers.Any(c => c.NationalId == nationalId))
            {
                Console.WriteLine("National ID already exists.");
                return;
            }

            DateTime dateOfBirth = ReadDate("Date of Birth (yyyy-MM-dd): ");

            string email = ReadText("Email: ");

            if (!email.Contains('@'))
            {
                Console.WriteLine("Invalid email.");
                return;
            }

            string phone = ReadText("Phone: ");
            string address = ReadText("Address: ");

            Console.WriteLine("Customer Type:");
            Console.WriteLine("1) Individual");
            Console.WriteLine("2) Business");

            int choice = ReadChoice(1, 2);

            CustomerType customerType = (CustomerType)choice;

            Customer customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            Console.WriteLine(
                $"\nCustomer created successfully. CustomerId = {customer.Id}");
        }


        // 2. Open Account

        public void OpenAccount()
        {
            using var db = new BankDbContext();

            Console.WriteLine("\n--- Open New Account ---");

            string accountNumber = ReadText("Account Number: ");

            if (db.Accounts.Any(a => a.AccountNumber == accountNumber))
            {
                Console.WriteLine("Account number already exists.");
                return;
            }

            Console.WriteLine("Account Type:");
            Console.WriteLine("1) Savings");
            Console.WriteLine("2) Current");
            Console.WriteLine("3) Business");

            int accountChoice = ReadChoice(1, 3);

            AccountType accountType = (AccountType)accountChoice;

            string branchCode = ReadText("Branch Code: ");

            int customerId = ReadInt("Customer Id: ");

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("1) Primary");
            Console.WriteLine("2) CoHolder");

            int ownershipChoice = ReadChoice(1, 2);

            OwnershipType ownershipType =
                (OwnershipType)ownershipChoice;

            // Validate Branch

            var branch = db.Branches.FirstOrDefault(
                b => b.Code == branchCode);

            if (branch == null)
            {
                Console.WriteLine("Branch does not exist.");
                return;
            }

            // Validate Customer

            var customer = db.Customers.FirstOrDefault(
                c => c.Id == customerId);

            if (customer == null)
            {
                Console.WriteLine("Customer does not exist.");
                return;
            }

            // Validate Primary Ownership

            if (ownershipType == OwnershipType.Primary)
            {
                bool hasPrimary = db.CustomerAccounts
                    .Any(ca => ca.AccountNumber == accountNumber
                            && ca.OwnershipType == OwnershipType.Primary);

                if (hasPrimary)
                {
                    Console.WriteLine("Account already has a primary owner.");
                    return;
                }
            }

            // Create Account

            Account account = new Account
            {
                AccountNumber = accountNumber,
                CurrentBalance = 0,
                AccountType = accountType,
                OpeningDate = DateTime.Now,
                AccountStatus = AccountStatus.Active,
                BranchCode = branchCode
            };

            CustomerAccount customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Now
            };

            db.Accounts.Add(account);
            db.CustomerAccounts.Add(customerAccount);

            db.SaveChanges();

            Console.WriteLine(
                $"\nAccount '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
        }


        // 3. Update Account Status

        public void UpdateAccountStatus()
        {
            using var db = new BankDbContext();

            Console.WriteLine("\n--- Update Account Status ---");

            string accountNumber = ReadText("Account Number: ");

            int customerId = ReadInt("Customer Id: ");

            var customerAccount = db.CustomerAccounts
                .Include(ca => ca.Account)
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine("Account or customer relationship not found.");
                return;
            }

            Account account = customerAccount.Account;

            account.AccountStatus =
                account.AccountStatus == AccountStatus.Active
                ? AccountStatus.Closed
                : AccountStatus.Active;

            db.SaveChanges();

            Console.WriteLine(
                $"Status updated to {account.AccountStatus}.");
        }


        // 4. Remove Account From Customer
        public void RemoveAccountFromCustomer()
        {
            using var db = new BankDbContext();

            Console.WriteLine("\n--- Remove Account From Customer ---");

            string accountNumber = ReadText("Account Number: ");

            int customerId = ReadInt("Customer Id: ");

            var customerAccount = db.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine("Customer account relationship not found.");
                return;
            }

            db.CustomerAccounts.Remove(customerAccount);

            db.SaveChanges();

            Console.WriteLine("Ownership link deleted.");

            // Check if this was the last owner

            bool hasOtherOwners = db.CustomerAccounts
                .Any(ca => ca.AccountNumber == accountNumber);

            if (!hasOtherOwners)
            {
                var account = db.Accounts
                    .FirstOrDefault(a => a.AccountNumber == accountNumber);

                if (account != null)
                {
                    bool hasTransactions = db.Transactions
                        .Any(t => t.AccountNumber == accountNumber);

                    if (hasTransactions)
                    {
                        Console.WriteLine(
                            "Account has transactions and cannot be deleted.");
                        return;
                    }

                    db.Accounts.Remove(account);
                    db.SaveChanges();

                    Console.WriteLine(
                        $"That was the last owner - account '{accountNumber}' was also removed.");
                }
            }
        }


        // 5. List All Customers With Accounts (Eager Loading)

        public void ListAllCustomers()
        {
            using var db = new BankDbContext();

            Console.WriteLine("\n--- All Customers ---\n");

            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine(
                    $"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (!customer.CustomerAccounts.Any())
                {
                    Console.WriteLine("   (no accounts)");
                }

                foreach (var customerAccount in customer.CustomerAccounts)
                {
                    var account = customerAccount.Account;

                    Console.WriteLine(
                        $"   {account.AccountNumber}  " +
                        $"{account.AccountType}  " +
                        $"Balance: {account.CurrentBalance:N2}  " +
                        $"{customerAccount.OwnershipType}  " +
                        $"{account.AccountStatus}  " +
                        $"@ {account.Branch.Name}");
                }

                Console.WriteLine();
            }
        }


        // Helper Methods

        private string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);

                string value = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(value))
                    return value;

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        private DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (DateTime.TryParse(
                    Console.ReadLine(),
                    out DateTime date) && date.Date < DateTime.Today)
                {
                    return date;
                }

                Console.WriteLine("Enter a valid past date.");
            }
        }


        private int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid positive number.");
            }
        }


        private int ReadChoice(int min, int max)
        {
            while (true)
            {
                Console.Write("Choice: ");

                if (int.TryParse(Console.ReadLine(), out int choice)
                    && choice >= min && choice <= max)
                {
                    return choice;
                }

                Console.WriteLine(
                    $"Invalid choice. Enter a number from {min} to {max}.");
            }
        }

    }
}