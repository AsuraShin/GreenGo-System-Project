using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenGoBackend.Data;
using GreenGoBackend.Models;

namespace GreenGoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Transactions?userId=1
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions(
            [FromQuery] int? userId = null,
            [FromQuery] string? status = null)
        {
            var query = _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Destination)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Reservation)
                .Include(t => t.Receipt)
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(t => t.UserId == userId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(t => t.Status == status);
            }

            var transactions = await query.OrderByDescending(t => t.TransactionDate).ToListAsync();
            return Ok(transactions);
        }

        // GET: api/Transactions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Destination)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Reservation)
                .Include(t => t.Receipt)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (transaction == null)
            {
                return NotFound(new { message = "Transaction not found" });
            }

            return transaction;
        }

        // POST: api/Transactions
        [HttpPost]
        public async Task<ActionResult<Transaction>> CreateTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            // Auto-generate receipt if transaction is completed
            if (transaction.Status == "completed")
            {
                await GenerateReceipt(transaction.TransactionId);
            }

            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.TransactionId }, transaction);
        }

        // PUT: api/Transactions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, Transaction transaction)
        {
            if (id != transaction.TransactionId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            _context.Entry(transaction).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();

                // Generate receipt if status changed to completed
                if (transaction.Status == "completed")
                {
                    var existingReceipt = await _context.Receipts
                        .AnyAsync(r => r.TransactionId == transaction.TransactionId);

                    if (!existingReceipt)
                    {
                        await GenerateReceipt(transaction.TransactionId);
                    }
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransactionExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Transactions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound(new { message = "Transaction not found" });
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.TransactionId == id);
        }

        private async Task GenerateReceipt(int transactionId)
        {
            var transaction = await _context.Transactions
                .Include(t => t.PaymentMethod)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            if (transaction == null) return;

            var receipt = new Receipt
            {
                TransactionId = transactionId,
                ReceiptNumber = $"RCP-{DateTime.Now:yyyyMMdd}-{transactionId:D6}",
                Subtotal = transaction.Amount,
                Tax = 0, // Add tax calculation if needed
                ProcessingFee = transaction.PaymentMethod?.ProcessingFee ?? 0,
                TotalAmount = transaction.Amount + (transaction.PaymentMethod?.ProcessingFee ?? 0),
                PaymentMethod = transaction.PaymentMethod?.MethodName ?? "Unknown",
                PaymentStatus = "paid"
            };

            _context.Receipts.Add(receipt);
            await _context.SaveChangesAsync();
        }
    }
}