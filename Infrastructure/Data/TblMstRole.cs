using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OAuth2Demo.Infrastructure.Data;

[Table("tblMstRoles")]
[Index("RoleName", Name = "UQ__tblMstRo__8A2B61602ED9B050", IsUnique = true)]
public partial class TblMstRole
{
    [Key]
    public int RoleId { get; set; }

    [StringLength(100)]
    public string RoleName { get; set; } = null!;

    [StringLength(255)]
    public string? Description { get; set; }

    public DateTime CreatedOn { get; set; }

    [InverseProperty("Role")]
    public virtual ICollection<TblUserRolesAssoc> TblUserRolesAssocs { get; set; } = new List<TblUserRolesAssoc>();
}
