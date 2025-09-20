
using StringLib;

using Xunit;

namespace StringLib.Tests;

public class TextUtilCountCyrillicWordsTest
{
    [Theory]
    [MemberData(nameof(CountCyrillicWordsParams))]
    public void Can_count_cyrillic_words(string input, int expected)
    {
        int result = TextUtil.CountCyrillicWords(input);
        Assert.Equal(expected, result);
    }

    public static TheoryData<string, int> CountCyrillicWordsParams()
    {
        return new TheoryData<string, int>
        {
            // Базовые случаи
            { "", 0 },
            { "   ", 0 },
            { "!@#$%^&*()", 0 },
            // Английский текст - 0 русских слов
            { "The quick brown fox jumps over the lazy dog", 0 },
            { "Hello world", 0 },
            { "can't do that", 0 },
            { "mother-in-law's house", 0 },
            // Русский текст
            { "Съешь же ещё этих мягких французских булок, да выпей чаю.", 10 },
            { "Привет мир", 2 },
            { "Здравствуйте", 1 },
            // Смешанный текст
            { "Что такое TDD?", 2 },
            { "English и русский", 2 },
            { "Hello мир world", 1 },
            { "123 русский текст", 2 },
            // Слова с дефисами
            { "Какой-нибудь текст", 2 },
            { "Что-то где-то когда-нибудь", 3 },
            { "Северо-западный ветер", 2 },
            // Числа и знаки препинания
            { "Выплачено 1 000,00 рублей в пользу ответчика", 5 },
            { "Цена: 100 руб., скидка 15%", 3 },
            { "Тест, запятая! Вопросик? Многоточие...", 4 },
            // Крайние случаи с дефисами
            { "слово-", 1 },
            { "-слово", 1 },
            { " - ", 0 },
            { "word-слово", 1 },
            { "слово-word", 1 },
            // Все буквы русского алфавита
            { "АаБбВвГгДдЕеЁёЖжЗзИиЙйКкЛлМмНнОоПпРрСсТтУуФфХхЦцЧчШшЩщЪъЫыЬьЭэЮюЯя", 1 },
            // Много пробелов
            { "   много   пробелов   между   словами   ", 4 },
            // Переносы строк
            { "первая\nстрока\nвторая", 3 },
            { "первая\r\nстрока", 2 },
            // Слова с апострофами (редко в русском, но на всякий случай)
            { "кто-то's текст", 2 },
            // Граничные значения
            { "а", 1 },
            { "я", 1 },
            { "ё", 1 },
            { "Ё", 1 },
        };
    }

    [Fact]
    public void Null_input_returns_zero()
    {
        int result = TextUtil.CountCyrillicWords(null);
        Assert.Equal(0, result);
    }
}