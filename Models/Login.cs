using System;
using System.ComponentModel.DataAnnotations;

namespace Ims.Models;

public class Login
{
    [Required]
    public string Username{get;set;}
    [Required]
    public string Password{get;set;}

}
