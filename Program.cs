﻿using Microsoft.IdentityModel.Tokens;
using NLog;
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
    int counter = 0;
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.Name);

    Console.WriteLine("\nAll blogs in the database:");
    foreach (var item in query)
    {
      counter++;
      Console.WriteLine($"{counter}) {item.Name}");
    }
    Console.WriteLine("");
  }
  else if (menuChoice == "2")
  {
    // Create and save a new Blog
    string? name = "";

    while (name.IsNullOrEmpty())
    {
      Console.Write("\nEnter a name for a new Blog: ");
      name = Console.ReadLine();
      if (name.IsNullOrEmpty())
      {
        Console.WriteLine($"\nInvalid Blog name {name}");
      }

    }

    var blog = new Blog { Name = name };

    db.AddBlog(blog);
    logger.Info("Blog added - {name}", name);
  }
  else if (menuChoice == "3")
  {
    int blogChoice = -1;
    string? selection;
    while (!db.Blogs.Any(c => c.BlogId == blogChoice))
    {
      Console.WriteLine("\nEnter blog Id:");
      selection = Console.ReadLine();

      if (int.TryParse(selection, out blogChoice))
      {
        blogChoice = Convert.ToInt32(selection);
      } else
      {
        Console.WriteLine("\nPlease enter an integer to continue");
      }


      if (!db.Blogs.Any(c => c.BlogId == blogChoice))
      {
        Console.WriteLine("\nBlog does not exist");
      }
    }

    var selectedBlog = db.Blogs.First(c => c.BlogId == blogChoice);

    var post = new Post { BlogId = selectedBlog.BlogId, Blog = selectedBlog };

    while (post.Title.IsNullOrEmpty())
    {
      Console.WriteLine("\nEnter post title: ");
      post.Title = Console.ReadLine();
      if (post.Title.IsNullOrEmpty())
      {
        Console.WriteLine("\nInvalid title");
      }
    }

    while (post.Content.IsNullOrEmpty())
    {
      Console.WriteLine("\nEnter post content: ");
      post.Content = Console.ReadLine();
      if (post.Content.IsNullOrEmpty())
      {
        Console.WriteLine("\nInvalid content");
      }
    }

    db.AddPost(post);
    logger.Info($"Post added {post.Title}");
  }
  else
  {
    menu = false;
  }
}

logger.Info("Program ended");