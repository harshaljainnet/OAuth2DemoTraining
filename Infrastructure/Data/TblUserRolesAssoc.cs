using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OAuth2Demo.Infrastructure.Data;

[Table("tblUserRolesAssoc")]
[Index("UserId", "RoleId", Name = "UQ_User_Role", IsUnique = true)]
public partial class TblUserRolesAssoc
{
    [Key]
    public int UserRoleId { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public DateTime AssignedOn { get; set; }

    [ForeignKey("RoleId")]
    [InverseProperty("TblUserRolesAssocs")]
    public virtual TblMstRole Role { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("TblUserRolesAssocs")]
    public virtual TblMstUser User { get; set; } = null!;
}
