using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Transactions
{
    public interface ITransactionManager
    {
        Task<ITransaction> BeginTransactionAsync(
            CancellationToken cancellationToken = default);
    }
}
