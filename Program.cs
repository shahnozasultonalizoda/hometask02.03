using W4;
//task1
// Library library = new Library();

// Book book = new Book("title" , "anna" , 2010 , "mmm");
// Book book1 = new Book("titlel" , "annna" , 2011 , "fff");

// library.AddBook(book);
// library.AddBook(book1);
// System.Console.WriteLine(library.GetBoolCount());
//task2
Debt mortgage = new Debt(100000, 0.01);
mortgage.PrintBalance(); // Output: 100000

mortgage.WaitOneYear();
mortgage.PrintBalance(); // Output: 101000

mortgage.WaitOneYear();
mortgage.PrintBalance(); 


