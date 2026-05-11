using G_NET_33_EFCore04.Context;
using G_NET_33_EFCore04.Enums;
using G_NET_33_EFCore04.Models;
using Microsoft.EntityFrameworkCore;

namespace G_NET_33_EFCore04
{
    internal class Program
    {
        static async Task Main(string[] args)

        {

           
            const string connectionString =
                "server=localhost\\SQLEXPRESS01; database=BankSystem;trusted_Connection=true;trustServerCertificate=true";

            var options = new DbContextOptionsBuilder<BankContext>()
                .UseSqlServer(connectionString)
                .Options;

            await using var db = new BankContext(options);

          
            if (!await db.Managers.AnyAsync())
            {
              

                var manager = new Manager
                {
                    FullName = "Ahmed Hassan",
                    Email = "ahmed.hassan@nationalbank.com",
                    PhoneNumber = "0103949494594",
                    HireDate = new DateTime(2018, 3, 15)
                };
                db.Managers.Add(manager);
                await db.SaveChangesAsync();

               
                var branch = new Branch
                {
                    Name = "Cairo Main Branch",
                    BranchCode = "CAI-001",
                    Address = "26 Tahrir Square, Cairo",
                    PhoneNumber = "010596969696996",
                    ManagerId = manager.Id
                };
                db.Branches.Add(branch);
                await db.SaveChangesAsync();

               
                var individualCustomer = new Customer
                {
                    Name = "Sara Mohamed",
                    DateOfBirth = new DateTime(1990, 6, 20),
                    NationalId = "29006201234567",
                    Email = "sara.mohamed@email.com",
                    PhoneNumber = "+20-111-000-0001",
                    Address = "12 Nile Street, Giza",
                    CustomerType = CustomerType.Individual
                };
                db.Customers.Add(individualCustomer);
                await db.SaveChangesAsync();

               

                var businessCustomer = new Customer
                {
                    Name = "Nile Trading Co.",
                    Email = "info@niletrading.com",
                    PhoneNumber = "+20-2-000-0099",
                    Address = "55 Industrial Zone, Cairo",
                    CustomerType = CustomerType.business
                };
                db.Customers.Add(businessCustomer);
                await db.SaveChangesAsync();

              

                var account = new Account
                {
                    AccountNumber = "SAV-CAI-001-2025",
                    AccountType = AccountType.Saving,
                    OpeningDate = DateOnly.FromDateTime(DateTime.Today),
                    BranchId = branch.Id
                };
                db.Accounts.Add(account);
                await db.SaveChangesAsync();

                db.CustomerAccounts.AddRange(
                    new CustomerAccount
                    {
                        AccountId = account.Id,
                        CustomerId = individualCustomer.Id,
                        OwnershipStartDate = DateOnly.FromDateTime(DateTime.Today),
                        OwnershipType = OwnerShipType.Primary,
                        Status = OwnerShipStatus.Active
                    },
                    new CustomerAccount
                    {
                        AccountId = account.Id,
                        CustomerId = businessCustomer.Id,
                        OwnershipStartDate = DateOnly.FromDateTime(DateTime.Today),
                        OwnershipType = OwnerShipType.Coholder,
                        Status = OwnerShipStatus.Active
                    });
                await db.SaveChangesAsync();

                
                
                await using var dbTx = await db.Database.BeginTransactionAsync();

                var deposit = new Transaction
                {
                    TransactionNumber = Guid.NewGuid().ToString("N").ToUpper()[..16],
                    TransactionDate = DateTime.UtcNow,
                    Amount = 10_000m,
                    TransactionType = TransactionType.deposit,
                    Description = "Initial deposit",
                    AccountId = account.Id
                };
                db.Transactions.Add(deposit);
              
                await db.SaveChangesAsync();


                var withdrawal = new Transaction
                {
                    TransactionNumber = Guid.NewGuid().ToString("N").ToUpper()[..16],
                    TransactionDate = DateTime.UtcNow,
                    Amount = 2_500m,
                    TransactionType = TransactionType.withdrawal,
                    Description = "ATM withdrawal",
                    AccountId = account.Id
                };
                db.Transactions.Add(withdrawal);
               
                await db.SaveChangesAsync();

                await dbTx.CommitAsync();

                Console.WriteLine("Seed complete.");
            }

            
            Console.WriteLine("National Bank Group — Summary \n");

            var branches = await db.Branches
                .Include(b => b.Manager)
                .Include(b => b.Accounts)
                    .ThenInclude(a => a.CustomerAccounts)
                        .ThenInclude(o => o.Customer)
                .Include(b => b.Accounts)
                    .ThenInclude(a => a.Transactions)
                .ToListAsync();

            foreach (var branch in branches)
            {
                Console.WriteLine($"Branch   : {branch.Name} [{branch.BranchCode}]");
                Console.WriteLine($"Manager  : {branch.Manager.FullName}");
                Console.WriteLine($"Accounts : {branch.Accounts.Count}");

                foreach (var acc in branch.Accounts)
                {
                    Console.WriteLine($"Account  : {acc.AccountNumber} ({acc.AccountType})");
                    Console.WriteLine($"Balance  : {acc.CurrentBalance:1}");
               

                    foreach (var o in acc.CustomerAccounts)
                        Console.WriteLine($"{o.Customer.Name} [{o.OwnershipType}] — {o.Status}");

                    Console.WriteLine($"Transactions ({acc.Transactions.Count}):");
                    foreach (var t in acc.Transactions.OrderBy(t => t.TransactionDate))
                        Console.WriteLine($"        {t.TransactionDate:yyyy-MM-dd HH:mm}  {t.TransactionType,12} {t.Amount,10:C}  {t.Description}");
                }
            }

            

        }
    }
}
