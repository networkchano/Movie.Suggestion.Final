public class MovieRepositoryBase
{

    public void Remove(Movie movie)
    {
        Movies.Remove(movie);
        Save();
    }
}