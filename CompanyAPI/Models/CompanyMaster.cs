using System;
using System.Collections.Generic;

namespace CompanyAPI.Models;

public partial class CompanyMaster
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string CompanyOwnerName { get; set; } = null!;

    public string CompanyEmail { get; set; } = null!;

    public string? CompanyPhone { get; set; }

    public string? CompanyAddress { get; set; }

    public string? CompanyCountry { get; set; }

    public string? CompanyType { get; set; }

    public string? CompanyWebsite { get; set; }

    public string? GstNo { get; set; }

    public string? PanNo { get; set; }

    public string? TanNo { get; set; }

    public string? CompanyStatus { get; set; }

    public DateTime? CreatedAt { get; set; }
}
