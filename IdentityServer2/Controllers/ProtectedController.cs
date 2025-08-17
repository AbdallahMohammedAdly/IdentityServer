using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class ProtectedController : ControllerBase
{
    [HttpGet] // <-- Add this attribute
    [Authorize]
    public IActionResult GetProtectedData()
    {
        // يمكنك هنا الوصول إلى معلومات المستخدم المصادق عليه
        // على سبيل المثال: User.Identity.Name
        return Ok(new { message = "هذه البيانات محمية بواسطة JWT!" });
    }
}