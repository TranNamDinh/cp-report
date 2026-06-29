using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Service.Common.Models;

public class ValidationErrorModel
{
    //[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public string Field { get; }

    public string Message { get; }

    public ValidationErrorModel(string field, string message)
    {
        Field = field != string.Empty ? field.Replace("model.", "") : null;
        Message = message;
    }
}