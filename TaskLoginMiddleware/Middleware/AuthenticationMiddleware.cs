using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using System.Threading.Tasks;

namespace TaskLoginMiddleware.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
    private    string? Email { get; set; }
       private string? password {get;set;}
        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            StreamReader reader=new StreamReader(httpContext.Request.Body);
            string body=await reader.ReadToEndAsync(); 
            Dictionary<string ,StringValues>keyValues=QueryHelpers.ParseQuery(body);

            switch (httpContext.Request.Method)
            {
                case "GET":
                httpContext.Response.StatusCode = 200;
            await httpContext.Response.WriteAsync("No respone");
                   break;

                    case "POST":
                    if (keyValues.Count == 0 || keyValues == null)
                    {
                        httpContext.Response.StatusCode = 400;
                        await httpContext.Response.WriteAsync("Invaild Input For Email \n" +
                            "Invaild Input For Password");


                    }
                    if (keyValues.ContainsKey("Email") && keyValues.ContainsKey("Password"))
                    {
                        Email = keyValues["Email"];
                        password = keyValues["Password"];

                        if (!string.IsNullOrEmpty(Email) &&!string.IsNullOrEmpty(password))

                          
                        if (CheckTheEmailAndPassword(Email,password))
                        {
                            httpContext.Response.StatusCode = 200;
                            await httpContext.Response.WriteAsync("Success Login");
                        }
                        else
                        {

                            httpContext.Response.StatusCode = 400;
                            await httpContext.Response.WriteAsync("Invaild Login");
                        }

                        httpContext.Response.StatusCode = 400;

                        await httpContext.Response.WriteAsync("Invaild Input For Password");

                    }

                    break;
        }


            await _next(httpContext);
        }


        private bool CheckTheEmailAndPassword(string email, string password)
        {

            return Email == "admin@example.com" && password == "admin1234";
        }
    }



    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class AuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseAuthenticationMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthenticationMiddleware>();
        }
    }
}
