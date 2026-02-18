using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class OrderItem
{
    [Key]
    [Column("ItemID")]
    public int ItemId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [Column("BouquetID")]
    public int BouquetId { get; set; }

    public int Qty { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey("BouquetId")]
    [InverseProperty("OrderItems")]
    public virtual Bouquet Bouquet { get; set; } = null!;

    [ForeignKey("OrderId")]
    [InverseProperty("OrderItems")]
    public virtual Order Order { get; set; } = null!;
}
