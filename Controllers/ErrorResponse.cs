using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GestionEvents.Controllers
{
    internal class ErrorResponse : ModelStateDictionary
    {
        public ErrorMessage ErrorMessage { get; set; }
    }
}