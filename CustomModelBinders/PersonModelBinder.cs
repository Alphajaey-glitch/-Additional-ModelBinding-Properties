using Microsoft.AspNetCore.Mvc.ModelBinding;
using ModelValidationsExample.Models;

namespace ModelValidationsExample.CustomModelBinders
{
    public class PersonModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            Person person = new();
            if(bindingContext.ValueProvider.GetValue("FirstName").Length > 0)
            {
                person.Name = bindingContext.ValueProvider.GetValue("FirstName").FirstValue;
            }
            if(bindingContext.ValueProvider.GetValue("LastName").Length > 0)
            {
                person.Name += " " + bindingContext.ValueProvider.GetValue("LastName").FirstValue;
            }
            if (bindingContext.ValueProvider.GetValue("Email").Length > 0)
            {
                person.Email = bindingContext.ValueProvider.GetValue("Email").FirstValue;
            }
            if (bindingContext.ValueProvider.GetValue("Phone").Length > 0)
            {
                person.Phone = bindingContext.ValueProvider.GetValue("Phone").FirstValue;
            }
            if (bindingContext.ValueProvider.GetValue("Password").Length > 0)
            {
                person.Password = bindingContext.ValueProvider.GetValue("Password").FirstValue;
            }
            if (bindingContext.ValueProvider.GetValue("ConfirmPassword").Length > 0)
            {
                person.ConfirmPassword = bindingContext.ValueProvider.GetValue("ConfirmPassword").FirstValue;
            }
            if (bindingContext.ValueProvider.GetValue("Price").Length > 0)
            {
                bool success = Decimal.TryParse(bindingContext.ValueProvider.GetValue("Price").FirstValue, out decimal price);
                person.Price = price;
            }
            if (bindingContext.ValueProvider.GetValue("DateofBirth").Length > 0)
            {
                bool success = DateTime.TryParse(bindingContext.ValueProvider.GetValue("DateOfBirth").FirstValue, out DateTime dateOfBirth);
                person.DateOfBirth = dateOfBirth;
            }

            bindingContext.Result = ModelBindingResult.Success(person);

            return Task.CompletedTask; 
        }
    }
}
