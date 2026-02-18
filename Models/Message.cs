using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

public partial class Message
{
    [Key]
    [Column("MessageID")]
    public int MessageId { get; set; }

    [Column("OccID")]
    public int? OccId { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? MessageText { get; set; }

    [ForeignKey("OccId")]
    [InverseProperty("Messages")]
    public virtual OccasionsMaster? Occ { get; set; }
}
