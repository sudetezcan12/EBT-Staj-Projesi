using System;
using System.Collections.Generic;
using System.Text;
using test.application;
using test.domain;

namespace test.persistence
{
    public class userRepository : IUserRepository
    {
        public User user = new User();

        public userRepository()
        {
            User U = new User();
            U.Id = 1;
            U.Name = "sude";
            U.email = "test@example.com";
            user = U;

        }

        public int creatuser(User u)
        {
           
            throw new NotImplementedException();
        }

        public List<User> Getall()
        {
            throw new NotImplementedException();
        }

        public User getuser(int id)
        {

            return user;
            
        }

        public bool updateuser(User u)
        {
            throw new NotImplementedException();
        }

        
    }
}

