public class Loan {
    public int Id { get; private set; }
    public Movies? Movie { get; private set; }
    public bool IsFinished { get; private set; }

    public Loan(int id) {
        Id = id;
        Movie = null;
        IsFinished = false;
    }

    public bool TryStart(Movies movie) {
        if (IsFinished) {
            return false;
        }
        if (Movie != null) {
            return false;
        }
        if (movie.Rating < 5.0) {
            return false;
        }

        Movie = movie;
        return true;
    }

    public bool TryFinish() {
        if (IsFinished) {
            return false;
        }

        Movies? movie = Movie;
        if (movie == null) {
            return false;
        }

        movie.AddScore(10);
        IsFinished = true;
        return true;
    }
}