namespace WeatherAPI.Helpers
{

    public class RequestCounter : IRequestCounter
    {
        private int _count = 0;

        public int IncrementAndGet()
        {
            return Interlocked.Increment(ref _count);
        }
    }

    public interface IRequestCounter
    {
        int IncrementAndGet();
    }
}
