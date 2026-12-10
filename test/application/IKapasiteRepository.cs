using System;
using System.Collections.Generic;
using System.Text;
using test.domain;

namespace test.application
{
    public interface IKapasiteRepository
    {
        List<Kapasite>  GetAll();

        bool addvalue(Kapasite K);



    }
}
