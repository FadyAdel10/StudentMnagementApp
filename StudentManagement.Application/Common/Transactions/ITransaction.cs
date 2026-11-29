using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Transactions
{
    public interface ITransaction : IAsyncDisposable
    {
        Task CommitAsync(
            CancellationToken cancellationToken = default);
    }
}
