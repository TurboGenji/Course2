#include "stdafx.h"
#include <iostream>
#include <cwchar>
#include <time.h>

using namespace std;


int _tmain(int argc, _TCHAR* argv[])
{
	setlocale(LC_ALL, "ru");

	Parm::PARM tparm;
	In::IN in;
	Out::OUT result;
	result.text = new char[IN_MAX_LEN_TEXT];
	result.text[0] = '\0';
	try
	{
		Parm::PARM parm = Parm::getparm(argc, argv);
		tparm = parm;
		In::getin(parm.in, result, in, parm.out);
		cout << "Всего символов: " << in.size << endl;
		cout << "Всего строк: " << in.lines << endl;
		cout << "Пропущено: " << in.ignor << endl;
		Out::out(parm.out, result);
	}
	catch (Error::ERROR e)
	{
		result.result = false;
		std::cout << std::endl;
		Out::out(tparm.out, result);
		cout << "Ошибка " << e.id << ": " << e.message << endl;
		cout << "Cтрока " << e.inext.line << " позиция " << e.inext.col << "\n\n";
	}

	Log::LOG log = Log::INITLOG;

	try
	{
		Parm::PARM parm = Parm::getparm(argc, argv);
		log = Log::getlog(parm.log);
		Log::WriteLog(log);
		Log::WriteParm(log, parm);
		Log::WriteIn(log, in);
		Log::Close(log);
	}
	catch (Error::ERROR e)
	{
		std::cout << std::endl;
		Log::WriteError(log, e);
	};

	return 0;
}
