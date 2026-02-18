using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FloralShop.Models;

[Index("UserId", Name = "UQ__Customer__1788CCAD4BE73619", IsUnique = true)]
public partial class Customer
{
    [Key]
    [Column("CustID")]
    public int CustId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column("F_Name")]
    [StringLength(100)]
    [Unicode(false)]
    public string? FName { get; set; }

    [Column("L_Name")]
    [StringLength(100)]
    [Unicode(false)]
    public string? LName { get; set; }

    [Column("DOB")]
    public DateOnly? Dob { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [Column("P_No")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PNo { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? Address { get; set; }

    [Column("Profile_Image")]
    [StringLength(255)]
    [Unicode(false)]
    public string? ProfileImage { get; set; }

    [Column("Created_At", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("Cust")]
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    [InverseProperty("Cust")]
    public virtual ICollection<Checkout> Checkouts { get; set; } = new List<Checkout>();

    [InverseProperty("Cust")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("UserId")]
    [InverseProperty("Customer")]
    public virtual User User { get; set; } = null!;
}
