using StudentSkillManagement.Application.Common.Transactions;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Infrastructure.Persistence.Transactions
{
    public sealed class TransactionManager : ITransactionManager
    {
        private readonly ApplicationDbContext _context;

        public TransactionManager(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ITransaction> BeginTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            return new EfCoreTransaction(transaction);
        }
    }
}
