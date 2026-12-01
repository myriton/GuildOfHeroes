public class LoanRegistry {
    private readonly MovieCatalog _catalog;
    private readonly List<Loan> _loans = new List<Loan>();

    public LoanRegistry(MovieCatalog catalog) {
        _catalog = catalog;
    }

    public bool IsMovieBusy(Movies movie) {
        foreach (Loan loan in _loans) {
            if (loan.Status == LoanStatus.Active && loan.Movie == movie) {
                return true;
            }
        }
        return false;
    }

    public bool TryStart(int loanId, string movieName) {
        Movies? movie = _catalog.FindMovieByName(movieName);
        if (movie == null) {
            return false;
        }
        if (IsMovieBusy(movie)) {
            return false;
        }

        Loan loan = new Loan(loanId);
        if (!loan.TryStart(movie)) {
            return false;
        }
        _loans.Add(loan);
        return true;
    }

    public Loan? FindLoan(int loanId) {
        foreach (Loan loan in _loans) {
            if (loan.Id == loanId) {
                return loan;
            }
        }
        return null;
    }

    public bool TryCancel(int loanId) {
        Loan? loan = FindLoan(loanId);
        if (loan == null) {
            return false;
        }
        return loan.TryCancel();
    }
}