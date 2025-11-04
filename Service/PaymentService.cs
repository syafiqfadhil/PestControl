using PestControl.Data; // sesuaikan nama project
using PestControl.Model; // sesuaikan nama project
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PestControl.Service
{
    public class PaymentService
    {
        AppDbContext _db;
        public PaymentService(AppDbContext db)
        { // ubah jadi nama model transactional, contoh PaymentService, TicketService, dll
            _db = db;
        }

        public async Task<Payment?> findById(int id) // ubah jadi nama model transactional, contoh Payment, Ticket, dll
        {
            return await _db.Payments
                .Include(p => p.Client)
                .Include(p => p.Package)
                .FirstOrDefaultAsync(x => x.Id == id); // ubah jadi nama model transactional + 's', contoh Payments, Tickets, dll
        }

        public async Task<List<Payment>> GetAllPayments() // ubah jadi nama model transactional, contoh Payment, Ticket, dll
                                                          // ubah memberId menjadi clientId, customerId, dll
        {
            return await _db.Payments // ubah jadi nama model transactional + 's', contoh Payments, Tickets, dll
                .Include(p => p.Client)
                .Include(p => p.Package)
                .ToListAsync();
        }

        public async Task saveOrUpdate(Client client, Package package, string transactionCode, string price, // ubah Member jadi nama model master, contoh Client, Account, dll
            string amount, string total // sesuaikan parameter
            )
        {
            double priceValue = double.Parse(price);
            int amountValue = int.Parse(amount);
            double totalValue = priceValue * amountValue;// definisikan sendiri perhitungannya

            Payment p = new Payment // // ubah Loan jadi nama model transactional, contoh Payment , Ticket, dll
            { // sesuaikan property
                TransactionCode = transactionCode,
                ClientId = client.Id,
                PackageId = package.Id,
                Price = priceValue,
                Amount = amountValue,
                Total = totalValue,
                PaymentDate = DateTime.Now
            };
            _db.Payments.Add(p);
            await _db.SaveChangesAsync();
        }
    }
}
