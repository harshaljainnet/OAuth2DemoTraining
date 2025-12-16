using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OAuth2Demo.Infrastructure.Data;

[Table("tblMstUsers")]
public partial class TblMstUser
{
    [Key]
    public int UserId { get; set; }

    public Guid PrincipalId { get; set; }

    [StringLength(200)]
    public string? DisplayName { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<TblUserRolesAssoc> TblUserRolesAssocs { get; set; } = new List<TblUserRolesAssoc>();
}
