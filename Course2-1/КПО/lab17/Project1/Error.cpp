#include "stdafx.h"
#include "Error.h"
namespace Error
{
	ERROR errors[ERROR_MAX_ENTRY] = // таблица ошибок
	{
		ERROR_ENTRY(0, "Недопустимый код ошибки"),
		ERROR_ENTRY(1, "Системный сбой"),
		ERROR_ENTRY(2, "Слишком много файлов для компиляции"), ERROR_ENTRY_NODEF(3), ERROR_ENTRY_NODEF(4), ERROR_ENTRY_NODEF(5),
		ERROR_ENTRY_NODEF(6), ERROR_ENTRY_NODEF(7), ERROR_ENTRY_NODEF(8), ERROR_ENTRY_NODEF(9),
		ERROR_ENTRY_NODEF10(10), ERROR_ENTRY_NODEF10(20),ERROR_ENTRY_NODEF10(30), ERROR_ENTRY_NODEF10(40), ERROR_ENTRY_NODEF10(50),
		ERROR_ENTRY_NODEF10(70), ERROR_ENTRY_NODEF10(80), ERROR_ENTRY_NODEF10(90), ERROR_ENTRY_NODEF10(100),
		ERROR_ENTRY(110, "Параметр -in должен быть задан"),
		ERROR_ENTRY_NODEF(101), ERROR_ENTRY_NODEF(102), ERROR_ENTRY_NODEF(103),
		ERROR_ENTRY(104, "Превышина длина входного параметра"),
		ERROR_ENTRY(105, "Объявление нескольких гланвых функций"), ERROR_ENTRY_NODEF(106), ERROR_ENTRY_NODEF(107),
		ERROR_ENTRY(108, "При попытке прочесть литерал произошла ошибка"), 
		ERROR_ENTRY(109, "Нельзя объявить идентификаторы с одним и тем же именем"),
		ERROR_ENTRY(100, "Ошибка при открытии файла с исходным кодом (-in)"),
		ERROR_ENTRY(111, "Недопустимый символ в исходном файле (-in)"),
		ERROR_ENTRY_NODEF(112),
		ERROR_ENTRY(113, "Превышена длина ввода"),
		ERROR_ENTRY(114, "Не найдена инструкция"), 
		ERROR_ENTRY_NODEF(115),
		ERROR_ENTRY(116, "Слишком длинное имя переменной"), 
		ERROR_ENTRY(117, "Некорректный строковый литерал"), 
		ERROR_ENTRY(118, "Неизвестный тип переменной"), 
		ERROR_ENTRY(119, "Неизвестный тип данных"),
		ERROR_ENTRY(120, "Недопустимо создание одноименных переменных в однодоступных областях"),
		ERROR_ENTRY(121, "Необработанный литерал"), 
		ERROR_ENTRY(122, "Некорректно объявленная переменная"), 
		ERROR_ENTRY(123, "Попытка добавить ещё одну стандартную библиотеку"), 
		ERROR_ENTRY(124, "Стандартная библиотека должна объявлятся самой первой"), 
		ERROR_ENTRY(125, "Нельзя объявить отрицательные числа"),
		ERROR_ENTRY_NODEF(126), ERROR_ENTRY_NODEF(127), ERROR_ENTRY_NODEF(128), ERROR_ENTRY_NODEF(129), ERROR_ENTRY_NODEF10(130),ERROR_ENTRY_NODEF10(140), ERROR_ENTRY_NODEF10(150),
		ERROR_ENTRY_NODEF10(160), ERROR_ENTRY_NODEF10(170),ERROR_ENTRY_NODEF10(180), ERROR_ENTRY_NODEF10(190),
		ERROR_ENTRY_NODEF100(200), ERROR_ENTRY_NODEF100(300),ERROR_ENTRY_NODEF100(400), ERROR_ENTRY_NODEF100(500),
		ERROR_ENTRY_NODEF(600), 
		ERROR_ENTRY(601, "Ошибочный оператор"), 
		ERROR_ENTRY(602, "Ошибка в выражении"), 
		ERROR_ENTRY_NODEF(603), 
		ERROR_ENTRY_NODEF(604),
		ERROR_ENTRY(605, "Неверная операция"), 
		ERROR_ENTRY(606, "Некорректный тип переменной"), 
		ERROR_ENTRY(607, "Некорректный тип литерала"), 
		ERROR_ENTRY(608, "Не найдена операция"), 
		ERROR_ENTRY(609, "Неверный передаваемый тип данных"), 
		ERROR_ENTRY(610, "Функция получает не все аргументы"), 
		ERROR_ENTRY(611, "Не удалось создать объектный файл"), 
		ERROR_ENTRY(612, "Невозможно переопределить функцию или литерал"), 
		ERROR_ENTRY_NODEF(613),
		ERROR_ENTRY(614, "Нельзя определять несколько условий"), 
		ERROR_ENTRY(615, "Не найдено условие"), 
		ERROR_ENTRY(616, "Нельзя делать операции над строками")
	};
	ERROR geterror(int id)
	{
		ERROR check;
		if ((id < 0) || (id > ERROR_MAX_ENTRY)) {
			check = errors[0];
		}
		else {
			check = errors[id];
		}
		return check;
	}
	ERROR geterrorin(int id, int line = -1, int col = -1)
	{
		ERROR check;
		if ((id < 0) || (id > ERROR_MAX_ENTRY)) {
			check = errors[0];
		}
		else {
			check = errors[id];
		}
		check.inext.line = line;
		check.inext.col = col;
		return check;
	}
};
