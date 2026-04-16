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
    // Display all Blogs from the database
    var query = db.Blogs.OrderBy(b => b.BlogId);

    if (!query.Any())
    {
      Console.WriteLine("\nNo Blogs in database");
    }
    else
    {

      Console.WriteLine("\nAll blogs in the database:");
      foreach (var item in query)
      {
        Console.WriteLine($"{item.BlogId}) {item.Name}");
      }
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
        logger.Error("Blog name null or empty");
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

    var query = db.Blogs.OrderBy(b => b.BlogId);

    Console.WriteLine("\nBlog Options: ");
    foreach (var item in query)
    {
      Console.WriteLine($"{item.BlogId}) {item.Name}");
    }
    Console.WriteLine("");


    while (!db.Blogs.Any(c => c.BlogId == blogChoice))
    {
      Console.WriteLine("\nEnter blog Id:");
      selection = Console.ReadLine();

      if (int.TryParse(selection, out blogChoice))
      {
        blogChoice = Convert.ToInt32(selection);
      }
      else
      {
        logger.Error("BlogId not an integer");
        Console.WriteLine("\nPlease enter an integer to continue");
      }


      if (!db.Blogs.Any(c => c.BlogId == blogChoice))
      {
        logger.Error("BlogId not valid");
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
        logger.Error("Post title null or empty");
        Console.WriteLine("\nInvalid title");
      }
    }

    Console.WriteLine("\nEnter post content: ");
    post.Content = Console.ReadLine();

    db.AddPost(post);
    logger.Info($"Post added {post.Title}");
  }
  else if (menuChoice == "4")
  {
    var query = db.Blogs.OrderBy(b => b.BlogId);

    Console.WriteLine("\n0)All posts in the database");
    foreach (var item in query)
    {
      Console.WriteLine($"{item.BlogId}) {item.Name}");
    }
    Console.WriteLine("");

    int blogChoice = -1;
    string? selection;
    while (blogChoice != 0 && !db.Blogs.Any(c => c.BlogId == blogChoice))
    {
      Console.WriteLine("\nEnter blog Id:");
      selection = Console.ReadLine();

      if (int.TryParse(selection, out blogChoice))
      {
        blogChoice = Convert.ToInt32(selection);
      }
      else
      {
        logger.Error("Value entered is not an integer");
        Console.WriteLine("\nPlease enter an integer to continue");
      }


      if (blogChoice != 0 && !db.Blogs.Any(c => c.BlogId == blogChoice))
      {
        logger.Error("BlogId does not exist");
        Console.WriteLine("\nBlog does not exist");
      }
    }

    if (blogChoice == 0)
    {
      var posts = db.Posts.OrderBy(c => c.Title);

      foreach (var post in posts)
      {
        if (post.Blog != null && !string.IsNullOrEmpty(post.Blog.Name))
        {
          Console.WriteLine($"Blog: {post.Blog.Name}");
        }
        Console.WriteLine($"Title: {post.Title}");
        Console.WriteLine($"Content: {post.Content}");
        Console.WriteLine();
      }
    }
    else
    {
      var blog = db.Blogs.First(c => c.BlogId == blogChoice);
      var posts = db.Posts.Where(c => c.BlogId == blogChoice).OrderBy(c => c.Title);

      Console.WriteLine($"\nBlog: {blog.Name}");

      foreach (var post in posts)
      {
        Console.WriteLine($"\nTitle: {post.Title}");
        Console.WriteLine($"Content: {post.Content}");
      }
      Console.WriteLine("");
    }


  }
  else
  {
    menu = false;
  }
}

logger.Info("Program ended");