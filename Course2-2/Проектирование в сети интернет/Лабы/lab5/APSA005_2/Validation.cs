using DAL004;

namespace Validation
{
    public class PhotoExistsFilter : IEndpointFilter
    {
        public static Repository? repository = null;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            Celebrity celebrity;
            try
            {
                celebrity = context.GetArgument<Celebrity>(0);
            }
            catch
            {
                celebrity = context.GetArgument<Celebrity>(1);
            }
            if (celebrity == null) throw new NullException("/Celebrity error, celebrity == null");
            var result = await next(context);
            if (!File.Exists(celebrity.PhotoPath))
            {
                context.HttpContext.Response.Headers.Append("X-Celebrity", $"NotFound = {celebrity.PhotoPath}");
            };
            return result;
        }
    }

    public class SurnameFilter: IEndpointFilter
    {
        public static Repository? repository = null;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            Celebrity celebrity;
            try
            {
                celebrity = context.GetArgument<Celebrity>(0);
            }
            catch
            {
                celebrity = context.GetArgument<Celebrity>(1);
            }
            if (celebrity == null) throw new NullException("/Celebrity error, celebrity == null");
            if (celebrity.Surname == null || celebrity.Surname.Length < 2) throw new FilterException("/Celebrity error, Surname is wrong");
            foreach (Celebrity s in repository.GetAllCelebrities())
            {
                if (s.Surname == celebrity.Surname) throw new FilterException("/Celebrity error, Surname is doubled");
            }
            return await next(context);
        }
    }
    public class ExistFilter : IEndpointFilter
    {
        public static Repository? repository = null;
        public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var index = context.GetArgument<int>(0);
            var check = false;
            foreach (Celebrity c in repository.GetAllCelebrities())
            {
                if (c.Id == index) check = true;
            }
            if (!check) throw new DeleteCelebrityException("Unable to find");
            return await next(context);
        }
    }
}
