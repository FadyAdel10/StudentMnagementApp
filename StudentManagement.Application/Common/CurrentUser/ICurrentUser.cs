using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.CurrentUser
{
    public interface ICurrentUser
    {
        Guid? UserId { get; }
    }
}
