﻿using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

var db = new DataContext();

bool menu = true;

//Console Menu
Console.WriteLine("Blog Program");
Console.WriteLine("------------\n");

while (menu)
{
  Console.WriteLine("1. Display all blogs");
  Console.WriteLine("2. Add Blog");
  Console.WriteLine("3. Create Post");
  Console.WriteLine("4. Display Posts");
  Console.WriteLine("Anything else to end.");

  string? menuChoice = Console.ReadLine();
  if (menuChoice == "1")
  {
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.Name);

    Console.WriteLine("All blogs in the database:");
    foreach (var item in query)
    {
      Console.WriteLine(item.Name);
    }
  }
  else if (menuChoice == "2")
  {
    // Create and save a new Blog
    Console.Write("Enter a name for a new Blog: ");
    var name = Console.ReadLine();

    var blog = new Blog { Name = name };


    db.AddBlog(blog);
    logger.Info("Blog added - {name}", name);
  }
  else
  {
    menu = false;
  }
}

logger.Info("Program ended");