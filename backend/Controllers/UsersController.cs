using backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace backend.Controllers;
[ApiController]
[Authorize(Roles="Chief")]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db=db;
    [HttpGet("engineers")]
    public async Task<IActionResult> GetEngineers() =>
        Ok(await _db.Users.AsNoTracking().Where(u=>u.Role=="Engineer")
            .OrderBy(u=>u.FullName).Select(u=>new { id=u.Id, fullName=u.FullName, email=u.Email }).ToListAsync());
}