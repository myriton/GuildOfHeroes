//Probe.Run();

// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);
// Hero alexander = new Hero("   Александр   ", 150);
// Hero sergey = new Hero("Сергей", 110);

// alexander.TakeDamage(10);
// alexander.Heal(10);

// Guild guild = new Guild("Гильдия героев");


// guild.AddHero(yaroslav);
// guild.AddHero(anastasia);
// guild.AddHero(artem);
// guild.AddHero(alexander);
// guild.AddHero(sergey);


// Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
// Console.WriteLine();

// QuestBoard board = new QuestBoard(guild);

// board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
// board.TryAssign(101, "Сергей");
// board.TryComplete(101);

// board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
// board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
// board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

// Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
// Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
// Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
// Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
// Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
// Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
// Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

// Console.WriteLine();
// List<Quest> quests = board.GetQuests();
// foreach (Quest quest in quests) {
//     Console.WriteLine(quest.GetInfo());
// }

// Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, " + $"назначено: {board.CountByStatus(QuestStatus.Assigned)}, " + $"выполнено: {board.CountByStatus(QuestStatus.Completed)}, " + $"отменено: {board.CountByStatus(QuestStatus.Cancelled)}");

// Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
// if (yaroslavQuest != null) {
//     Console.WriteLine($"Ярослав сейчас: №{yaroslavQuest.Id} «{yaroslavQuest.Title}»");
// }

// Quest? sergeyQuest = board.FindActiveQuest("Сергей");
// if (sergeyQuest == null) {
//     Console.WriteLine("Сергей сейчас: свободен");
// }




// Console.WriteLine();
// Console.WriteLine(sergey.GetInfo());




// Hero? found = guild.FindHeroByName(" аРтЁм ");
// if (found != null) {
//     Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
// } else {
//     Console.WriteLine("По запросу « аРтЁм » никого нет.");
// }

// Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");

// Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
// Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

// Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");





















// Movies demolition = new Movies("Разрушение", "Драма", 2015, 7.0);
// Movies life = new Movies("Живое", "Ужасы", 2017, 6.6);
// Movies everest = new Movies("Эверест", "Приключения", 2015, 7.1);
// Movies prisoners = new Movies("Пленницы", "Триллер", 2013, 8.2);

// Console.WriteLine("Фильм 1");
// Console.WriteLine($"Название: {demolition.Name}");
// Console.WriteLine($"Жанр: {demolition.Genre}");
// Console.WriteLine($"Год: {demolition.Year}");
// Console.WriteLine($"Оценка: {demolition.Rating}");
// Console.WriteLine();

// Console.WriteLine("Фильм 2");
// Console.WriteLine($"Название: {life.Name}");
// Console.WriteLine($"Жанр: {life.Genre}");
// Console.WriteLine($"Год: {life.Year}");
// Console.WriteLine($"Оценка: {life.Rating}");
// Console.WriteLine();

// Console.WriteLine("Фильм 3");
// Console.WriteLine($"Название: {everest.Name}");
// Console.WriteLine($"Жанр: {everest.Genre}");
// Console.WriteLine($"Год: {everest.Year}");
// Console.WriteLine($"Оценка: {everest.Rating}");
// Console.WriteLine();

// Console.WriteLine("Фильм 4");
// Console.WriteLine($"Название: {prisoners.Name}");
// Console.WriteLine($"Жанр: {prisoners.Genre}");
// Console.WriteLine($"Год: {prisoners.Year}");
// Console.WriteLine($"Оценка: {prisoners.Rating}");
// Console.WriteLine();

// // пр 3
// Console.WriteLine($"Рейтинг до: {everest.Rating}");

// everest.AddScore(10);
// Console.WriteLine($"После допустимой оценки: {everest.Rating}");

// everest.AddScore(-2); 
// Console.WriteLine($"После недопустимой оценки: {everest.Rating}");

// // пр 4
// List<Movies> movieList = new List<Movies>();
// movieList.Add(demolition);
// movieList.Add(life);
// movieList.Add(everest);


// Console.WriteLine($"\n>>> Мой список фильмов <<<");
// Console.WriteLine($"Всего фильмов: {movieList.Count}");

// if (movieList.Count > 0) {
//     Console.WriteLine($"Первый фильм: {movieList[0].Name}");
//     Console.WriteLine($"Последний фильм: {movieList[movieList.Count - 1].Name}");
// }

// Console.WriteLine("\nСписок всех фильмов:");
// foreach (Movies movie in movieList) {
//     Console.WriteLine($"{movie.Name} ({movie.Year}) - Жанр: {movie.Genre}, Рейтинг: {movie.Rating}");
// }

// Movies plennici = new Movies("Пленницы", "Триллер", 2013, 8.2);
// movieList.Add(plennici);
// Console.WriteLine($"\nПосле добавления Пленниц: {movieList.Count} фильма(ов).");


// int modernMoviesCount = 0;
// foreach (Movies movie in movieList) {
//     if (movie.Year >= 2015) {
//         modernMoviesCount++;
//     }
// }
// Console.WriteLine($"Фильмов, выпущенных в 2015 году или позже: {modernMoviesCount}");

// Console.WriteLine($"\nРейтинг Эвереста до изменения: {everest.Rating}");
// everest.AddScore(9.0); 
// Console.WriteLine($"Рейтинг Эвереста после изменения: {everest.Rating}");

// foreach (Movies movie in movieList) {
//     if (movie.Name == "Эверест") {
//         Console.WriteLine($"Рейтинг Эвереста, прочитанный из списка: {movie.Rating}");
//     }
// }
// пр 5
// Console.WriteLine("\n--- Каталог фильмов ---");

// Movies demolition = new Movies("Разрушение", "Драма", 2015, 7.0);
// Movies life = new Movies("Живое", "Ужасы", 2017, 6.6);
// Movies everest = new Movies("Эверест", "Приключения", 2015, 7.1);
// Movies everestTwin = new Movies("  ЭВЕРЕСТ ", "Приключения", 2015, 7.1); // дубликат

// MovieCatalog catalog = new MovieCatalog();

// Console.WriteLine($"Добавление Разрушения: {catalog.AddMovie(demolition)}");
// Console.WriteLine($"Добавление Живого: {catalog.AddMovie(life)}");
// Console.WriteLine($"Добавление Эвереста: {catalog.AddMovie(everest)}");

// Console.WriteLine($"Добавление дубликата Эвереста: {catalog.AddMovie(everestTwin)}");

// Console.WriteLine($"Фильмов в каталоге: {catalog.MovieCount}"); 

// Movies? found = catalog.FindMovieByName("  эверест  ");
// if (found != null) {
//     Console.WriteLine($"Найден по запросу « эверест »: {found.Name}");
// }

// Movies? notFound = catalog.FindMovieByName("Титаник");
// if (notFound == null) {
//     Console.WriteLine("Фильм «Титаник» в каталоге не найден (вернулся null).");
// }

// Console.WriteLine($"Удаление Живого: {catalog.RemoveMovie("Живое")}");
// Console.WriteLine($"Удаление Титаника: {catalog.RemoveMovie("Титаник")}"); 

// Console.WriteLine($"Фильмов в каталоге после удаления: {catalog.MovieCount}"); 

// Console.WriteLine($"Фильмов с рейтингом от 7.0: {catalog.CountHighlyRated(7.0)}");

//пр 6
// Console.WriteLine();
// Console.WriteLine(">>> Личный проект: прокат фильма <<<");

// Movies everest = new Movies("Эверест", "Приключения", 2015, 7.1);
// Movies life = new Movies("Живое", "Ужасы", 2017, 3.0);

// MovieCatalog catalog = new MovieCatalog();
// catalog.AddMovie(everest);
// catalog.AddMovie(life);

// Console.WriteLine($"Рейтинг «Эвереста» до операции: {everest.Rating}");

// Loan everestLoan = new Loan(1);
// Console.WriteLine($"Старт по «Эвересту»: {everestLoan.TryStart(everest)}");
// Console.WriteLine($"Старт по «Живому» (рейтинг ниже 5): {new Loan(2).TryStart(life)}");

// Console.WriteLine($"Завершение: {everestLoan.TryFinish()}");
// Console.WriteLine($"Повторное завершение: {everestLoan.TryFinish()}");

// Console.WriteLine($"Рейтинг «Эвереста» после операции: {everest.Rating}");

// Movies? found = catalog.FindMovieByName("Эверест");
// if (found != null) {
//     Console.WriteLine($"Рейтинг из каталога: {found.Rating}");
// }

//пр 7
Console.WriteLine();
Console.WriteLine(">>> Личный проект: прокат фильма <<<");

Movies everest = new Movies("Эверест", "Приключения", 2015, 7.1);
Movies life = new Movies("Живое", "Ужасы", 2017, 3.0);

MovieCatalog catalog = new MovieCatalog();
catalog.AddMovie(everest);
catalog.AddMovie(life);

LoanRegistry registry = new LoanRegistry(catalog);

Console.WriteLine($"Первый старт по «Эвересту»: {registry.TryStart(1, "Эверест")}");
Console.WriteLine($"Второй старт по «Эвересту»: {registry.TryStart(2, "Эверест")}");
Console.WriteLine($"Отмена первой операции: {registry.TryCancel(1)}");
Console.WriteLine($"Старт по «Эвересту» после отмены: {registry.TryStart(3, "Эверест")}");
Console.WriteLine($"Старт по «Живому» (рейтинг ниже 5): {registry.TryStart(4, "Живое")}");

Loan? everestLoan = registry.FindLoan(3);
if (everestLoan != null) {
    Console.WriteLine($"Статус операции №3: {everestLoan.GetStatusText()}");
}