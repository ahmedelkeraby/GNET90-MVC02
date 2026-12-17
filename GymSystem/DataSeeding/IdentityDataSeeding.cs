using Microsoft.AspNetCore.Identity;


namespace GymSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        
        public static async Task IdentitySeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
               await roleManager.CreateAsync(new IdentityRole("superAdmin"));
               await roleManager.CreateAsync(new IdentityRole("Admin"));
               await roleManager.CreateAsync(new IdentityRole("Test"));
            }
              
            if(!userManager.Users.Any())
            {
                var SuperAdmin = new ApplicationUser()
                { 
                   FirstName = "Gym",
                   LastName = "Admin",
                   UserName = "GymAdmin",
                   Email = "admin@gym.com",
                   PhoneNumber = "012345789"
                };

               var  result = await  userManager.CreateAsync(SuperAdmin, "P@ssw0rd");
                if(result.Succeeded) await userManager.AddToRoleAsync(SuperAdmin, "superAdmin");
                
                
                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "Desk@gym.com",
                    PhoneNumber = "012345789"
                };
                 result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
                
                var Test = new ApplicationUser()
                {
                    FirstName = "Ahmed",
                    LastName = "Elkeraby",
                    UserName = "FrontDesk2",
                    Email = "AhmedElkeraby000@gmail.com",
                    PhoneNumber = "01092288821"
                };
                result = await userManager.CreateAsync(Test, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(Test, "Test");

            }

        } 
       
    }
}
