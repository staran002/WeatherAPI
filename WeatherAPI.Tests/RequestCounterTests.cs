using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherAPI.Helpers;

namespace WeatherAPI.Tests
{
    public class RequestCounterTests
    {
        [Fact]
        public void IncrementAndGet_IncrementsCorrectly()
        {
            var counter = new RequestCounter();

            int first = counter.IncrementAndGet();
            int second = counter.IncrementAndGet();

            Assert.Equal(1, first);
            Assert.Equal(2, second);
        }
    }
}
