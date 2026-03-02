//task1
Account account = new Account("name", 100.0);
account.Deposit(20.0);
account.PrintBalance();
//task2
Account HeikkisAccount = new Account("Heikki's account balance:",1000.0);

Account PersonalAccount = new Account("Personal account:" , 0.0);

HeikkisAccount.Withdraw(100.0);
PersonalAccount.Deposit(100.0);

System.Console.WriteLine(HeikkisAccount.ToString());
System.Console.WriteLine(PersonalAccount.ToString());

//task3

Dog dog = new Dog("Rex" , "German Shepherd" , 10);
Dog dog1 = new Dog("Luna" , "Labrador Retriever" , 15);

System.Console.WriteLine(dog.ToString());
System.Console.WriteLine(dog1.ToString());
//task4

Product product = new Product("Banana" , 1.1 , 13);
product.PrintProduct();

//task5
Counter counter = new Counter(20);
counter.Decrement();
counter.PrintValue();
counter.Reset();
counter.PrintValue();