using System;
using System.Collections.Generic;
using System.Text;

namespace SingletonPattern.Services
{
    internal class logger
    {
        public class Logger
        {
            private static Logger instance;

            private Logger() { }

            public static Logger GetInstance()
            {
                if (instance == null)
                {
                    instance = new Logger();
                }

                return instance;
            }

            public void Log(string message)
            {
                Console.WriteLine($"[LOG] {message}");
            }
        }
    }
}
