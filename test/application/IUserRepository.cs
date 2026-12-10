using System;
using System.Collections.Generic;
using System.Text;
using test.domain;

namespace test.application
{
    public interface IUserRepository
    {
        List<User> Getall();

        bool updateuser(User u);

        int creatuser(User u);

        User getuser(int id);
    }
}
