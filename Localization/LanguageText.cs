namespace MicMonitorToggle;

internal static class LanguageText
{
    private static readonly Dictionary<string, string[]> Text = new()
    {
        ["live"] = ["Live audio", "Élő hang", "Мониторинг аудио", "Моніторинг аудіо", "Monitorowanie dźwięku", "Živý zvuk"],
        ["input"] = ["INPUT DEVICE", "BEMENETI ESZKÖZ", "УСТРОЙСТВО ВВОДА", "ПРИСТРІЙ ВВОДУ", "URZĄDZENIE WEJŚCIOWE", "VSTUPNÍ ZAŘÍZENÍ"],
        ["checking"] = ["Checking Windows setting…", "Windows-beállítás ellenőrzése…", "Проверка настройки Windows…", "Перевірка параметра Windows…", "Sprawdzanie ustawień Windows…", "Kontrola nastavení Windows…"],
        ["pgupHint"] = ["Press PgUp anywhere to switch", "A PgUp bárhol átkapcsolja", "Нажмите PgUp, чтобы переключить", "Натисніть PgUp, щоб перемкнути", "Naciśnij PgUp, aby przełączyć", "Stisknutím PgUp přepnete"],
        ["pgupActive"] = ["PgUp hotkey is active", "A PgUp gyorsbillentyű aktív", "Горячая клавиша PgUp активна", "Гаряча клавіша PgUp активна", "Skrót PgUp jest aktywny", "Klávesová zkratka PgUp je aktivní"],
        ["supportCreator"] = ["Support creator ↗", "Támogasd a készítőt ↗", "Поддержать автора ↗", "Підтримати автора ↗", "Wesprzyj autora ↗", "Podpořit autora ↗"],
        ["toggleOn"] = ["Turn monitoring on", "Monitorozás bekapcsolása", "Включить мониторинг", "Увімкнути моніторинг", "Włącz monitorowanie", "Zapnout monitorování"],
        ["toggleOff"] = ["Turn monitoring off", "Monitorozás kikapcsolása", "Выключить мониторинг", "Вимкнути моніторинг", "Wyłącz monitorowanie", "Vypnout monitorování"],
        ["noDevice"] = ["No active input device", "Nincs aktív bemeneti eszköz", "Нет активного устройства ввода", "Немає активного пристрою введення", "Brak aktywnego urządzenia wejściowego", "Není aktivní vstupní zařízení"],
        ["connectMic"] = ["Connect a microphone to begin", "Csatlakoztass mikrofont a kezdéshez", "Подключите микрофон, чтобы начать", "Під’єднайте мікрофон, щоб почати", "Podłącz mikrofon, aby rozpocząć", "Připojte mikrofon"],
        ["settingUnavailable"] = ["Windows setting is unavailable", "A Windows-beállítás nem érhető el", "Настройка Windows недоступна", "Параметр Windows недоступний", "Ustawienie Windows jest niedostępne", "Nastavení Windows není dostupné"],
        ["monitorOn"] = ["Monitoring is on", "A monitorozás be van kapcsolva", "Мониторинг включён", "Моніторинг увімкнено", "Monitorowanie jest włączone", "Monitorování je zapnuté"],
        ["monitorOff"] = ["Monitoring is off", "A monitorozás ki van kapcsolva", "Мониторинг выключен", "Моніторинг вимкнено", "Monitorowanie jest wyłączone", "Monitorování je vypnuté"],
        ["readError"] = ["Could not read Windows audio setting", "Nem sikerült beolvasni a Windows hangbeállítását", "Не удалось прочитать настройку звука Windows", "Не вдалося прочитати параметр звуку Windows", "Nie można odczytać ustawień dźwięku Windows", "Nelze načíst nastavení zvuku Windows"],
        ["switchError"] = ["Could not switch monitoring", "Nem sikerült átkapcsolni a monitorozást", "Не удалось переключить мониторинг", "Не вдалося перемкнути моніторинг", "Nie można przełączyć monitorowania", "Monitorování se nepodařilo přepnout"],
        ["updateError"] = ["Could not update Windows setting", "Nem sikerült módosítani a Windows-beállítást", "Не удалось изменить настройку Windows", "Не вдалося змінити параметр Windows", "Nie można zmienić ustawienia Windows", "Nastavení Windows se nepodařilo změnit"],
        ["cueError"] = ["Setting changed · cue unavailable", "Beállítás módosítva · a hangjelzés nem érhető el", "Настройка изменена · звук недоступен", "Параметр змінено · звук недоступний", "Ustawienie zmieniono · dźwięk niedostępny", "Nastavení změněno · zvuk není dostupný"],
        ["trayOpen"] = ["Open Mic Monitor", "Mic Monitor megnyitása", "Открыть Mic Monitor", "Відкрити Mic Monitor", "Otwórz Mic Monitor", "Otevřít Mic Monitor"],
        ["trayExit"] = ["Exit", "Kilépés", "Выход", "Вийти", "Zamknij", "Ukončit"],
        ["settings"] = ["SETTINGS", "BEÁLLÍTÁSOK", "НАСТРОЙКИ", "НАЛАШТУВАННЯ", "USTAWIENIA", "NASTAVENÍ"],
        ["language"] = ["LANGUAGE", "NYELV", "ЯЗЫК", "МОВА", "JĘZYK", "JAZYK"],
        ["microphone"] = ["MICROPHONE", "MIKROFON", "МИКРОФОН", "МІКРОФОН", "MIKROFON", "MIKROFON"],
        ["switchSound"] = ["SWITCH SOUND", "VÁLTÁSI HANG", "ЗВУК ПЕРЕКЛЮЧЕНИЯ", "ЗВУК ПЕРЕМИКАННЯ", "DŹWIĘK PRZEŁĄCZANIA", "ZVUK PŘEPÍNÁNÍ"],
        ["glassCue"] = ["Soft glass chime", "Lágy üvegcsengő", "Мягкий стеклянный сигнал", "М’який скляний сигнал", "Delikatny szklany dźwięk", "Jemný skleněný tón"],
        ["noSound"] = ["No sound", "Néma", "Без звука", "Без звуку", "Bez dźwięku", "Bez zvuku"],
        ["customCue"] = ["Custom audio file", "Egyéni hangfájl", "Свой аудиофайл", "Власний аудіофайл", "Własny plik audio", "Vlastní zvukový soubor"],
        ["browse"] = ["Browse…", "Tallózás…", "Обзор…", "Огляд…", "Przeglądaj…", "Procházet…"],
        ["save"] = ["Save settings", "Beállítások mentése", "Сохранить настройки", "Зберегти налаштування", "Zapisz ustawienia", "Uložit nastavení"],
        ["selectMic"] = ["Select an active microphone.", "Válassz egy aktív mikrofont.", "Выберите активный микрофон.", "Виберіть активний мікрофон.", "Wybierz aktywny mikrofon.", "Vyberte aktivní mikrofon."],
        ["chooseFile"] = ["Choose an existing WAV or MP3 file.", "Válassz egy létező WAV- vagy MP3-fájlt.", "Выберите существующий файл WAV или MP3.", "Виберіть наявний файл WAV або MP3.", "Wybierz istniejący plik WAV lub MP3.", "Vyberte existující soubor WAV nebo MP3."],
        ["about"] = ["About Mic Monitor", "A Mic Monitor névjegye", "О программе Mic Monitor", "Про Mic Monitor", "O Mic Monitor", "O aplikaci Mic Monitor"],
        ["aboutDesc"] = ["A small utility for Windows microphone monitoring.", "Kis segédprogram a Windows mikrofonmonitorozásához.", "Небольшая утилита для мониторинга микрофона в Windows.", "Невелика утиліта для моніторингу мікрофона у Windows.", "Małe narzędzie do monitorowania mikrofonu w Windows.", "Malý nástroj pro monitorování mikrofonu ve Windows."],
        ["createdBy"] = ["Created by", "Készítette", "Автор", "Автор", "Autor", "Autor"],
        ["done"] = ["Done", "Kész", "Готово", "Готово", "Gotowe", "Hotovo"]
    };

    public static string Get(string key, string? language = null)
    {
        int index = (language ?? Program.Settings.Language).ToLowerInvariant() switch { "hu" => 1, "ru" => 2, "uk" => 3, "pl" => 4, "cs" => 5, _ => 0 };
        return Text[key][index];
    }
}
