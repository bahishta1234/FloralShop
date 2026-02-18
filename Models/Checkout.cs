using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class Checkout
{
    [Key]
    [Column("CheckoutID")]
    public int CheckoutId { get; set; }

    [Column("CustID")]
    public int CustId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? TotalAmount { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? ShippingCharges { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? DiscountAmount { get; set; }

    [Column(TypeName = "decimal(12, 2)")]
    public decimal? FinalAmount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CheckoutDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CheckoutStatus { get; set; }

    [ForeignKey("CustId")]
    [InverseProperty("Checkouts")]
    public virtual Customer Cust { get; set; } = null!;
}
