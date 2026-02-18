using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class ReturnRequest
{
    [Key]
    [Column("ReturnID")]
    public int ReturnId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Reason { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Status { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("ReturnRequests")]
    public virtual Order Order { get; set; } = null!;
}
