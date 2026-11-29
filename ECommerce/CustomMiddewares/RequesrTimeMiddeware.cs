using System.Diagnostics;
#region CustomMiddewares

//namespace ECommerce.CustomMiddewares
//{
//    public class RequesrTimeMiddeware
//    {
//        public RequestDelegate _next;
//        public RequesrTimeMiddeware(RequestDelegate next)
//        {

//          _next = next;
//        }
       
//      public async Task InvokeAsync(HttpContext context)
//        {
//            Stopwatch stopwatch = Stopwatch.StartNew();
//            stopwatch.Stop();
//            await _next(context);
//                stopwatch.Stop();
//            Console.WriteLine($"{context.Request.Path}--{stopwatch.ElapsedMilliseconds}");
           
//        }

//    }
//}
#endregion
