
int totalExercises = 8;

for (int number = totalExercises; number >= 1; number--) {
    Console.WriteLine($"Упражнение {number}");
}

Console.WriteLine("Домашнее задание готово");

for (int room = 5; room <= 50; room += 5) {
    Console.WriteLine($"Кабинет {room}");
}

int totalWeeks = 3;

for (int week = 1; week <= totalWeeks; week++) {
        for (int day = 1; day <= 5; day++) {
            Console.WriteLine($"Неделя {week}, день {day}");
        }
}

int skipped = 0;
for (int ticket = 1; ticket <= 30; ticket++) {
    if (ticket == 4 || ticket == 12 || ticket == 19) {
        skipped++;
        continue;
    }

    Console.WriteLine($"Первый доступный билет: {ticket}");
    Console.WriteLine($"Пропущено билетов: {skipped}");
    break;
}


for (; ; ) {
    Console.Write("Введите код группы (для выхода — «выход»): ");
    string? groupCode = Console.ReadLine();

    if (groupCode == "выход") {
            break;
        }

        Console.WriteLine($"Записан код группы: {groupCode}");
    }

Console.WriteLine("Работа с журналом завершена");


// A
int n = 20;
for (int i = 1; i <= n; i += 2) {
        Console.WriteLine(i);
    }


// Б
for (int i = 100; i >= 0; i -= 10) {
        Console.WriteLine(i);
    }


Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname))
{
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// №2
int sa = 50;
int ma = 5;

for (int i = sa; i >= 0; i -= ma)
{
    Console.WriteLine(i);
}

// №6 
for (int i = 1; i <= 30; i++)
{
    if (i % 4 == 0)
    {
        continue;
    }

    Console.WriteLine(i);
}
