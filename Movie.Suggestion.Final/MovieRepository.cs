using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

public class MovieRepository

{
    private readonly string filePath = "movies.xml";
    public List<Movie> Movies { get; private set; } = new List<Movie>();

    public MovieRepository()
    {
        Load();
    }

    public void Add(Movie movie)
    {
        Movies.Add(movie);
        Save();
    }

    public void Remove(Movie movie)
    {
        Movies.Remove(movie);
        Save();
    }

    public void Save()
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Movie>));
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        {
            serializer.Serialize(fs, Movies);
        }
    }

    public void Load()
    {
        if (!File.Exists(filePath))
        {
            Movies = new List<Movie>();
            return;
        }

        XmlSerializer serializer = new XmlSerializer(typeof(List<Movie>));
        using (FileStream fs = new FileStream(filePath, FileMode.Open))
        {
            Movies = (List<Movie>)serializer.Deserialize(fs);
        }
    }
}
