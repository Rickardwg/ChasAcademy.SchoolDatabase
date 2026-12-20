using System.ComponentModel.DataAnnotations;

namespace SchoolDatabase.Models;

internal enum StudentSortKey
{
    [Display(Name = "First name")]
    FirstName,

    [Display(Name = "Last name")]
    LastName
}
