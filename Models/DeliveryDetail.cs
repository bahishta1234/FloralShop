using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class DeliveryDetail
{
    [Key]
    [Column("DeliveryID")]
    public int DeliveryId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RecipientName { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? RecipientAddress { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RecipientPhone { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? FinalMessage { get; set; }

    public DateOnly? ExpectedDeliveryDate { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("DeliveryDetails")]
    public virtual Order Order { get; set; } = null!;
}
