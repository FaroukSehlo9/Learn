namespace Learn.Api.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;

        private static int _counter = 0;
        private static DateTime _lastRequsestDate = DateTime.Now;


        public RateLimitingMiddleware(RequestDelegate next)
        {
            _next = next;

            
        }

        public async Task Invoke(HttpContext context)
        {
            _counter++;
            if (DateTime.Now.Subtract(_lastRequsestDate).Seconds > 10)
            {
                _counter = 1;
                _lastRequsestDate = DateTime.Now;
                await _next(context);

            }
            else
            {
                if (_counter > 5)
                {
                    _lastRequsestDate = DateTime.Now;
                    await context.Response.WriteAsync("Rate limit exceeded");

                }
                else
                {
                    _lastRequsestDate = DateTime.Now;
                    await _next(context);
                }
            }

        }
}
}
