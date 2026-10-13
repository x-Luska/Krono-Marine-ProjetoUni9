using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PulsoCia.Areas.Admin.Controllers;

[Authorize(Roles = "Admin,Vendedor")]
public abstract class AdminController : Controller { }
