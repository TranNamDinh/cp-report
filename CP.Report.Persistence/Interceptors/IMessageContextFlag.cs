using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Persistence.Interceptors;
public interface IMessageContextFlag
{
    bool IsManualAuditContext { get; }
    void SetManualAuditContext(bool value);
}

public class MessageContextFlag : IMessageContextFlag
{
    private static readonly AsyncLocal<bool> _flag = new();

    public bool IsManualAuditContext => _flag.Value;

    public void SetManualAuditContext(bool value)
    {
        _flag.Value = value;
    }
}
