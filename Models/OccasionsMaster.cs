using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class OccasionsMaster
{
    [Key]
    [Column("OccID")]
    public int OccId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string OccName { get; set; } = null!;

    [Column("Occ_Image")]
    [StringLength(255)]
    [Unicode(false)]
    public string? OccImage { get; set; }

    [InverseProperty("Occ")]
    public virtual ICollection<Bouquet> Bouquets { get; set; } = new List<Bouquet>();

    [InverseProperty("Occ")]
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
