using AuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;

namespace AuthDemo.Areas.Identity.Pages
{
    [Authorize]
    public class UserModel : PageModel
    {
        private readonly UserManager<Microsoft.AspNetCore.Identity.IdentityUser> userManager;

        public Microsoft.AspNetCore.Identity.IdentityUser? appUser;

        public UserModel(UserManager<Microsoft.AspNetCore.Identity.IdentityUser> userManager)
        {
            this.userManager = userManager;
        }
        public void OnGet()
        {
            var task = userManager.GetUserAsync(User);
            task.Wait();
            appUser = task.Result;       
        }
    }
}
