public class Loan {
    public int Id { get; private set; }
    public Movies? Movie { get; private set; }
    public LoanStatus Status { get; private set; }

    public Loan(int id) {
        Id = id;
        Movie = null;
        Status = LoanStatus.Open;
    }

    public bool TryStart(Movies movie) {
        if (Status != LoanStatus.Open) {
            return false;
        }
        if (Movie != null) {
            return false;
        }
        if (movie.Rating < 5.0) {
            return false;
        }

        Movie = movie;
        Status = LoanStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != LoanStatus.Active) {
            return false;
        }

        Movies? movie = Movie;
        if (movie == null) {
            return false;
        }

        movie.AddScore(10);
        Status = LoanStatus.Returned;
        return true;
    }

    public bool TryCancel() {
        if (Status != LoanStatus.Open && Status != LoanStatus.Active) {
            return false;
        }

        Status = LoanStatus.Cancelled;
        return true;
    }

    public string GetStatusText() {
        switch (Status) {
            case LoanStatus.Open:
                return "открыта";
            case LoanStatus.Active:
                return "активна";
            case LoanStatus.Returned:
                return "завершена";
            case LoanStatus.Cancelled:
                return "отменена";
            default:
                return "неизвестно";
        }
    }
}