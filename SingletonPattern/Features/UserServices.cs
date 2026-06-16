using System;
using System.Collections.Generic;
using System.Text;
using static SingletonPattern.Services.logger;

namespace SingletonPattern.Features
{
    public class UserServices
    {
        private Logger logger = Logger.GetInstance();

        public void CreateUser()
        {
            logger.Log("User Created");
        }
    }
}
