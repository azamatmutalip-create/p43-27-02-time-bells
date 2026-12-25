class Program
{
    // 1) Время "ЧЧ:ММ" → сколько минут прошло с полуночи: "10:47" → 647, "8:05" → 485.
    //    Split и int.Parse использовать можно; TimeOnly, TimeSpan и DateTime — нельзя.
    static int ToMinutes(string time)
    {
        string[] parts = time.Split(':');
        int hours = int.Parse(parts[0]);
        int minutes = int.Parse(parts[1]);
        return hours * 60 + minutes;
    }

    // 2) Минуты с полуночи → время "ЧЧ:ММ", у часов и минут всегда две цифры:
    //    647 → "10:47", 485 → "08:05", 0 → "00:00".
    static string ToTime(int minutes)
    {
        int hours = minutes / 60;
        int rest = minutes % 60;
        return hours.ToString().PadLeft(2, '0') + ":" + rest.ToString().PadLeft(2, '0');
    }

    // 3) Что сейчас по звонкам из Bells.cs. Пара номер i + 1 идёт, если Bells.Start[i] <= время < Bells.End[i].
    //    Верните одну из строк (число N — минуты):
    //    - раньше начала первой пары:      "до начала занятий N мин"
    //    - идёт пара:                       "идёт 2 пара, до конца N мин"
    //    - между парами:                    "перемена, до 3 пары N мин"
    //    - с конца последней пары и позже:  "занятия закончились"
    // Пример: WhatNow("10:47") → "идёт 2 пара, до конца 53 мин"
    static string WhatNow(string time)
    {
        int now = ToMinutes(time);

        int firstStart = ToMinutes(Bells.Start[0]);
        if (now < firstStart)
            return "до начала занятий " + (firstStart - now) + " мин";

        for (int i = 0; i < Bells.Start.Length; i++)
        {
            int start = ToMinutes(Bells.Start[i]);
            int end = ToMinutes(Bells.End[i]);

            if (start <= now && now < end)
                return "идёт " + (i + 1) + " пара, до конца " + (end - now) + " мин";

            if (i + 1 < Bells.Start.Length)
            {
                int nextStart = ToMinutes(Bells.Start[i + 1]);
                if (end <= now && now < nextStart)
                    return "перемена, до " + (i + 2) + " пары " + (nextStart - now) + " мин";
            }
        }

        return "занятия закончились";
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Запуск в текущее время: dotnet run -- now   (или в любое время: dotnet run -- 10:47)
        if (args.Length > 0)
        {
            if (args[0] == "now")
                Console.WriteLine($"Сейчас {DateTime.Now:dd.MM.yyyy HH:mm}: {WhatNow(DateTime.Now.ToString("HH:mm"))}");
            else
                Console.WriteLine($"{args[0]}: {WhatNow(args[0])}");
            return;
        }

        Check("ToMinutes(\"10:47\")", ToMinutes("10:47"), 647);
        Check("ToMinutes(\"08:30\")", ToMinutes("08:30"), 510);
        Check("ToMinutes(\"8:05\")", ToMinutes("8:05"), 485);
        Check("ToMinutes(\"00:00\")", ToMinutes("00:00"), 0);
        Check("ToMinutes(\"23:59\")", ToMinutes("23:59"), 1439);

        Check("ToTime(647)", ToTime(647), "10:47");
        Check("ToTime(485)", ToTime(485), "08:05");
        Check("ToTime(60)", ToTime(60), "01:00");
        Check("ToTime(0)", ToTime(0), "00:00");
        Check("ToTime(1439)", ToTime(1439), "23:59");

        Check("WhatNow(\"07:45\")", WhatNow("07:45"), "до начала занятий 45 мин");
        Check("WhatNow(\"0:15\")", WhatNow("0:15"), "до начала занятий 495 мин");
        Check("WhatNow(\"08:30\")", WhatNow("08:30"), "идёт 1 пара, до конца 90 мин");
        Check("WhatNow(\"10:05\")", WhatNow("10:05"), "перемена, до 2 пары 5 мин");
        Check("WhatNow(\"10:47\")", WhatNow("10:47"), "идёт 2 пара, до конца 53 мин");
        Check("WhatNow(\"11:40\")", WhatNow("11:40"), "перемена, до 3 пары 30 мин");
        Check("WhatNow(\"13:50\")", WhatNow("13:50"), "идёт 4 пара, до конца 90 мин");
        Check("WhatNow(\"15:30\")", WhatNow("15:30"), "перемена, до 5 пары 10 мин");
        Check("WhatNow(\"18:49\")", WhatNow("18:49"), "идёт 6 пара, до конца 1 мин");
        Check("WhatNow(\"18:50\")", WhatNow("18:50"), "занятия закончились");
        Check("WhatNow(\"23:00\")", WhatNow("23:00"), "занятия закончились");

        Console.WriteLine();
        Console.WriteLine("Звонки:");
        int onPairs = 0, onBreaks = 0;
        for (int i = 0; i < Bells.Start.Length; i++)
        {
            int length = ToMinutes(Bells.End[i]) - ToMinutes(Bells.Start[i]);
            onPairs += length;
            Console.WriteLine($"{i + 1} пара: {Bells.Start[i]}–{Bells.End[i]}, {length} мин");
            if (i + 1 < Bells.Start.Length)
            {
                int pause = ToMinutes(Bells.Start[i + 1]) - ToMinutes(Bells.End[i]);
                onBreaks += pause;
                Console.WriteLine($"   перемена {pause} мин");
            }
        }
        Console.WriteLine($"На парах {onPairs} мин, на переменах {onBreaks} мин");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}