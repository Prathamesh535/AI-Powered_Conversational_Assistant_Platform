using C360.AI.Bot.Filters;
using Microsoft.AspNetCore.Mvc;

namespace C360.AI.Bot.Attributes
{
    public class C360UserAuthorizeAttribute : TypeFilterAttribute
    {
        public C360UserAuthorizeAttribute() : base(typeof(C360UserAuthorizeFilter))
        {
        }
    }
}
