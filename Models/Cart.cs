using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class Cart
{
    [Key]
    [Column("CartID")]
    public int CartId { get; set; }

    [Column("CustID")]
    public int CustId { get; set; }

    [Column("BouquetID")]
    public int BouquetId { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("BouquetId")]
    [InverseProperty("Carts")]
    public virtual Bouquet Bouquet { get; set; } = null!;

    [ForeignKey("CustId")]
    [InverseProperty("Carts")]
    public virtual Customer Cust { get; set; } = null!;
}
