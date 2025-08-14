using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
namespace Quran.Filter
{
    public class ExecutionTime : IActionFilter
    {
        private Stopwatch _stopwatch;

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
            var elapsed = _stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"[Filter] Action executed in {elapsed} ms.");
        }
    }
}
