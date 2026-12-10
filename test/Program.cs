using test.domain;
using test.persistence;

var repo= new userRepository();

User model = new User();

model.Name = "Sude";
model.email = "test@example.com";

//int ID = repo.creatuser(model);

var A = repo.getuser(1);
Console.WriteLine(A.Name);
Console.ReadLine();

 
//var kapa = new kapasiteRepository();

//var B = kapa.GetAll();

//Kapasite newkapasite = new Kapasite();

//newkapasite.Value = 50000;

//kapa.addvalue(newkapasite);






