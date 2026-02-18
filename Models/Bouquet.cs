using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class Bouquet
{
    [Key]
    [Column("BouquetID")]
    public int BouquetId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    [Column("OccID")]
    public int? OccId { get; set; }

    [Column("Image_Path")]
    [StringLength(255)]
    [Unicode(false)]
    public string? ImagePath { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Description { get; set; }

    [InverseProperty("Bouquet")]
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    [ForeignKey("OccId")]
    [InverseProperty("Bouquets")]
    public virtual OccasionsMaster? Occ { get; set; }

    [InverseProperty("Bouquet")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
