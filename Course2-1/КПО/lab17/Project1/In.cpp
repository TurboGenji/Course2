#include "stdafx.h"
#include "In.h"
#include "Error.h"
#include "Out.h"
#include "Graibach.h"
#include "LT.h"
#include "Generate.h"
#include "Graphs.h"
#include "IT.h"
#include "Polka.h"
#include <iomanip>
using namespace std;

enum { F = 0, R = 1, N = 2 };

struct shorten {
	AUTO::FST word;
	char symbol;
	short name;
	shorten(AUTO::FST a, char sym, short i = F) {
		word = a;
		symbol = sym;
		name = i;
	}
};
#define ENDOFLINE '\0'
#define SPACE ' '
#define TABULATION '\t'
#define operators(d) d != '=' && d != '+' && d != '-' && d != '*' && d != '/' && d != '(' && d != ')' && d != LEX_SEMICOLON && d != ',' && d!= SPACE && d != ENDOFLINE && d != '{' && d != '}' && d != '<' && d != '>' && d != '!'
#define numberOfWords 30
#define declarable(d) d == LEX_DECLARE || d == LEX_FUNCTION || d == LEX_RETURN || d == LEX_EQUAL || d == LEX_PRINT || d == LEX_CYCLE


shorten lexema[numberOfWords] = {
	shorten(lets, LEX_DECLARE, F),
	shorten(sidestory, LEX_FUNCTION, R),
	shorten(number, LEX_INTEGER, R),
	shorten(boolean, LEX_BOOL, R),
	shorten(rune, LEX_RUNE, R),
	shorten(str, LEX_STRING, R),
	shorten(Plus, LEX_PLUS, N),
	shorten(Minus, LEX_MINUS, N),
	shorten(multiply, LEX_STAR, N),
	shorten(lefthesis, LEX_LEFTHESIS, N),
	shorten(righthesis, LEX_RIGHTHESIS, F),
	shorten(ret, LEX_RETURN, N),
	shorten(print, LEX_PRINT, N),
	shorten(divide, LEX_DIRSLASH, N),
	shorten(Remdivide, LEX_REMDIVIDE, N),
	shorten(semicolon, LEX_SEMICOLON, F),
	shorten(leftbrace,LEX_LEFTBRACE, F),
	shorten(rightbrace, LEX_RIGHTBRACE, F),
	shorten(comma, LEX_COMMA, N),
	shorten(mainstory, LEX_MAIN),
	shorten(repeat, LEX_CYCLE, N),
	shorten(read, LEX_LISTEN, F),
	shorten(Moreqaul, LEX_MOREEQUAL, N),
	shorten(more, LEX_MORE, N),
	shorten(lessequal, LEX_LESSEQUAL, N),
	shorten(Less, LEX_LESS, N),
	shorten(Equal , LEX_EQUALS, N),
	shorten(notequal, LEX_NOTEQUAL, N),
	shorten(give, LEX_EQUAL, N),
	shorten(homebrew, LEX_EXTERN, N)
};

namespace In
{
	bool equal(char* str1, char* str2) {
		bool check = true;
		if (strlen(str1) < strlen(str2)) return false;
		for (int i = 0; i < strlen(str2) && i < strlen(str1) && check; i++)
			check = str1[i] == str2[i];
		return check;
	}
	void getin(wchar_t infile[], Out::OUT& whereto, IN& in, wchar_t outfile[])
	{
		in.text = new char [IN_MAX_LEN_TEXT];
		in.size = 0; in.lines = 1; in.ignor = 0;
		int SeeArea = 0;
		bool inFunc = false;
		int func = 0;
		int deep = 0;
		int extra;
		std::stack<int> funcNumber;
		funcNumber.push(func);
		int position = 0;
		short name = 0;
		bool occsymbol = false;
		char endCheck = ENDOFLINE;
		bool symbolMode = false;
		bool declared = false;
		bool infunc = false;
		bool externed = false;
		bool main = false;
		char symbolModeChar = ENDOFLINE;
		TI::Entry::val::parms* function = nullptr;
		struct remLiteral {
			int ValuePos;
			int index;
			remLiteral(int x, int y) {
				ValuePos = x;
				index = y;
			}
		};
		std::stack<remLiteral> ValuePos;

		LT::LexTable lexs = LT::Create(LT_MAXSIZE);
		TI::IdTable ids = TI::Create(TI_MAXSIZE);

		char c[2048];

		ifstream fin(infile);
		ofstream fout(outfile);
		if (!fin.is_open())
			throw ERROR_THROW_IN(110, in.lines,in.col);
		while (in.size < IN_MAX_LEN_TEXT && !fin.eof())
		{
			if (symbolMode)
			{
				if (!declared || strlen(c) == 0)
				{
					std::cout << endCheck;
					whereto.text[whereto.position++] = endCheck;
				}
				while (symbolMode) {
					fin.get(symbolModeChar);
					if (symbolModeChar == char(34))
					{
						symbolMode = false;
					}
					in.size++;
					in.col++;
					whereto.text[whereto.position++] = symbolModeChar;
					whereto.text[whereto.position] = ENDOFLINE;
					std::cout << symbolModeChar;
				}
				occsymbol = false;
				in.size++;
			}
			do {
				if (!occsymbol)
				fin.get(endCheck);
				if (endCheck == LEX_SEMICOLON) break;
				in.col++;
				if (endCheck == IN_CODE_ENDL)
				{
					in.col = 0;
					in.lines++;
				}
				if (endCheck == char(34))
				{
					in.text[position++] = LEX_LITERAL;
					ValuePos.push(remLiteral(whereto.position, ids.size));
					TI::Add(ids, TI::CreateEntry(in.size, (char*)"", TI::STR, TI::L, (char*)"0", func * 100 + deep, ids, in));
					LT::Add(lexs, LT::Entry(LEX_LITERAL, in.size, ids.size - 1));
					symbolMode = true;
					c[0] = ENDOFLINE;
				}
				if (fin.eof()) break;
			} while (endCheck == SPACE || endCheck == IN_CODE_ENDL || endCheck == TABULATION && !occsymbol);
			if (operators(endCheck) && !symbolMode)
			{
				fin >> c;
				if (strlen(c) == 0) break;
				if (endCheck != LEX_SEMICOLON) {
					for (int i = strlen(c); i >= 0; i--)
						c[i + 1] = c[i];
					c[0] = endCheck;
				}
				occsymbol = false;
			}
			else if (!symbolMode) {
				c[0] = endCheck;
				fin.get(endCheck);
				c[1] = endCheck == LEX_SEMICOLON ? endCheck : ENDOFLINE;
				c[2] = ENDOFLINE;
				occsymbol = endCheck != SPACE && endCheck != IN_CODE_ENDL && endCheck != LEX_SEMICOLON;
			}
			in.col--;
			bool check = true;
			for (int i = 0; i < strlen(c) && !symbolMode; i++) {
				unsigned char x = c[i];

				switch (in.code[x])
				{
				case in.T:
					whereto.text[whereto.position++] = x;
					whereto.text[whereto.position] = ENDOFLINE;
					in.col++;
					std::cout << x;
					break;
				case in.I:
					in.ignor++;
					in.col++;
					break;
				case in.F:
					check = false;
					std::cout << std::endl;
					whereto.text[whereto.position] = ENDOFLINE;
					whereto.line = in.lines;
					whereto.col = in.col;
					whereto.size = in.size;
					throw ERROR_THROW_IN(111, in.lines, in.col);
					break;
				default:
					std::cout << x;
					whereto.text[whereto.position++] = in.code[x];
					in.col++;
					break;
				}

			}
			if (fin.eof())
			{
				whereto.text[whereto.position] = ENDOFLINE;
			}
			if (endCheck == IN_CODE_ENDL && !symbolMode)
			{
				in.lines++;
				in.col = 1;
			}
			if (check) {
				int checked = 0;
				while (checked != strlen(c))
				{
					bool unfound = false;
					for (int i = 0; i < numberOfWords; i++) {
						if (AUTO::execute(whereto.text + in.size, lexema[i].word)) {
							unfound = true;
							in.text[position++] = lexema[i].symbol;
							name = lexema[i].name;
							if (lexema[i].symbol == LEX_EXTERN) {
								if (externed) throw ERROR_THROW_IN(123, in.lines, in.col);
								if (lexs.size != 0) throw ERROR_THROW_IN(124, in.lines, in.col);
								TI::Entry externFuncs = TI::CreateEntry(0, (char*)"lexequal", TI::BOOL, TI::F, (char*)"0", 0, ids, in);
								externFuncs.value.vparms.amount = 2;
								externFuncs.value.vparms.args[0] = TI::STR;
								externFuncs.value.vparms.externed = true;
								externFuncs.value.vparms.args[1] = TI::STR;
								TI::Add(ids, externFuncs);
								externFuncs = TI::CreateEntry(0, (char*)"random", TI::INT, TI::F, (char*)"0", 0, ids, in);
								externFuncs.value.vparms.externed = true;
								TI::Add(ids, externFuncs);
								externed = !externed;
							}
							LT::Add(lexs, LT::Entry(lexema[i].symbol, in.size, LT_TI_NULLIDX));
							if (in.text[position - 1] == LEX_MAIN && main) throw ERROR_THROW_IN(105, in.lines, in.col);
							if (in.text[position - 1] == LEX_MAIN) main = true;
							if (declarable(in.text[position - 1])) declared = true;
							if (inFunc) {
								switch (in.text[position - 1]) {
								case LEX_LEFTHESIS:
									func = funcNumber.top();
									extra = func;
									funcNumber.push(++func);
									funcNumber.push(deep);
									deep = 0;
									break;
								case LEX_RIGHTHESIS:
									deep = funcNumber.top();
									funcNumber.pop();
									func = extra;
									function = nullptr;
									break;
								case LEX_SEMICOLON: inFunc = false;
									break;
								}
							}
							switch (in.text[position - 1]) {
							case LEX_LEFTBRACE: 
								func == funcNumber.top() ? deep++ : func++;
								inFunc = false;
								break;
							case LEX_RIGHTBRACE:
								deep == 0 ? func = 0 : deep--;
								break;
							case LEX_FUNCTION:
								inFunc = true;
								extra = func;
								break;
							case LEX_MAIN:
								inFunc = true;
								func = funcNumber.top();
								extra = func;
								funcNumber.push(func + 1);
								break;
							}
							checked += lexema[i].word.nstates;
							in.size += lexema[i].word.nstates;
							break;
						}
					}
					int IdPlace = TI::IsId(ids, c + checked, func * 100 + deep);
					if (IdPlace && !declared)
					{
						unfound = true;
						in.text[position++] = LEX_ID;
						checked += ids.table[IdPlace - 1].idSize();
						LT::Add(lexs, LT::Entry(LEX_ID, in.size, IdPlace - 1));
						in.size += ids.table[IdPlace - 1].idSize();
						if (infunc = ids.table[IdPlace - 1].iddatatype == F) name = 2;
					}
					if (declared && checked != strlen(c)) {
						bool found = false;
						for (int i = 0; i < numberOfWords && !found; i++)
							found = AUTO::execute(whereto.text + in.size, lexema[i].word);
						if (found) continue;
						if (name == R)
						{
							unfound = true;
							in.text[position++] = LEX_ID;
							TI::Add(ids, TI::CreateEntry(in.size, c + checked, TI::DataType(lexs.table[lexs.size - 1].sn, lexs.table[lexs.size - 2].sn, whereto.text, in),
								TI::IdType(position, in), (char*)"0", func * 100 + deep, ids, in));
							LT::Add(lexs, LT::Entry(LEX_ID, in.size, ids.size - 1));
							if (function != nullptr) 
								function->args[function->amount++] = ids.table[ids.size - 1].iddatatype;
							if (inFunc && function == nullptr) 
								function = &ids.table[ids.size - 1].value.vparms;
							checked += ids.table[ids.size - 1].idSize();
							in.size += ids.table[ids.size - 1].idSize();
							name = 0;
						}
						if (name == N)
						{
							unfound = true;
							int IsId = TI::IsId(ids, c + checked, func * 100 + deep);
							if (IsId)
							{
								in.text[position++] = LEX_ID;
								LT::Add(lexs, LT::Entry(LEX_ID, in.size, IsId - 1));
							}
							else
							{
								in.text[position++] = LEX_LITERAL;
								symbolMode = *(c + checked) == char(34);
								if (!symbolMode)
								{
									TI::Add(ids, TI::CreateEntry(in.size, (char*)"", TI::DataType(c + checked, in), TI::L, c + checked, func*100 + deep, ids, in));
									LT::Add(lexs, LT::Entry(LEX_LITERAL, in.size, ids.size - 1));
								}
								else
								{
									ValuePos.push(remLiteral(whereto.position - (strlen(c) - checked), ids.size));
									TI::Add(ids, TI::CreateEntry(in.size, (char*)"", TI::DataType(c + checked, in), TI::L, (char*)"0", func * 100 + deep, ids, in));
									LT::Add(lexs, LT::Entry(LEX_LITERAL, in.size, ids.size - 1));
								}
							}
							if (!infunc) name = 0;
							for (; operators(c[checked]);)
							{
								in.size++;
								if (symbolMode && c[checked] == char(34)) 
								{
									symbolMode = !symbolMode;
								}
								checked++;
							}
						}
					}
					if (!unfound)
					{
						whereto.text[whereto.position] = ENDOFLINE;
						whereto.line = in.lines;
						whereto.col = in.col;
						whereto.size = strlen(whereto.text);
						throw ERROR_THROW_IN(114, in.lines, in.col);
					}
#undef operators
				}
			}
			if (in.text[position - 1] == LEX_RIGHTBRACE || in.text[position - 1] == LEX_SEMICOLON || in.text[position - 1] == LEX_LEFTBRACE)
			{
				if (ValuePos.size() != 0 && ids.table[ValuePos.top().index].idtype == TI::L)
				{
					while (!ValuePos.empty()) {
						TI::AddValue(ids, &ids.table[ValuePos.top().index], whereto.text + ValuePos.top().ValuePos, func, in.lines, in.col);
						ValuePos.pop();
					}
				}
				whereto.text[whereto.position++] = IN_CODE_ENDL;
				in.size = whereto.position;
				in.position = position;
				std::cout << std::endl;
				if (func % 100 != 0) std::cout << TABULATION;
				for (int i = (func / 100); i > 0; i--) std::cout << TABULATION;
				declared = false;
				infunc = false;
				continue;
			}
			if (!symbolMode && !occsymbol) {
				whereto.text[whereto.position++] = SPACE;
				std::cout << SPACE;
				in.size++;
			}
		}	
		if (!fin.eof())
		{
			throw ERROR_THROW_IN(113, in.lines,in.col);
		}
		std::cout << "Лексический анализ завершен без ошибок\n";
		whereto.text[whereto.position] = ENDOFLINE;
		fout << whereto.text << IN_CODE_ENDL;
		in.text[position] = ENDOFLINE;
		fout << in.text << std::endl << std::endl;
		fout << std::left << setw(20) << "Лексема";
		fout << std::left << setw(20) << "Положение";
		fout << std::left << setw(20) << "Индекс идентификатора\n";
		for (int i = 0; i < lexs.size; i++) {
			fout << std::left << setw(20) << lexs.table[i].lexema;
			fout << std::left << setw(20) << lexs.table[i].sn;
			fout << std::left << setw(20) << lexs.table[i].idxTI;
			fout << std::left << IN_CODE_ENDL;
		}
		fout << "Идентификаторы\n";
		fout << std::left << setw(15) << "Имя";
		fout << std::left << setw(15) << "Тип";
		fout << std::left << setw(15) << "Данные";
		fout << std::left << "Значение\n";
		for (int i = 0; i < ids.size; i++) {
			std::string s;
			char numb[255];
			fout << setw(15) << ids.table[i].id;
			switch (ids.table[i].idtype) {
			case TI::F:
				fout << std::left << setw(15) << "функция";
				break;
			case TI::L:
				fout << std::left << setw(15) << "литерал";
				break;
			case TI::P:
				fout << std::left << setw(15) << "параметр";
				break;
			case TI::V:
				fout << std::left << setw(15) << "переменная";
				break;
			}
			switch (ids.table[i].iddatatype) {
			case TI::STR:
				fout << std::left << setw(15) << "string";
				break;
			case TI::BOOL:
				fout << std::left << setw(15) << "boolean";
				break;
			case TI::RUNE:
				fout << std::left << setw(15) << "rune";
				break;
			case TI::INT:
				fout << std::left << setw(15) << "number";
				break;
			}
			if (ids.table[i].idtype != TI::F)
			{
				switch (ids.table[i].iddatatype) {
				case TI::STR:
					fout << std::left << '\"' << ids.table[i].value.vstr.str << '\"';
					break;
				case TI::INT:
					if (ids.table[i].value.vint.type == TI::DEC)
					{
						_itoa_s(ids.table[i].value.vint.value, numb, 10);
						fout << std::left << numb;
					}
					else fout << std::left << ids.table[i].value.vint.str;
					break;
				case TI::BOOL:
					s = ids.table[i].value.vbool ? "true" : "false";
					fout << std::left << s;
					break;
				case TI::RUNE:
					fout << std::left << '\'' << ids.table[i].value.vchar << '\'';
					break;
				}
			}
			fout << IN_CODE_ENDL;
		}
		MFST::MFST automat = MFST::MFST(lexs, GRB::Greibach(GRB::NS('S'), GRB::TS('$'), 7,
			GRB::Rule(GRB::NS('S'), GRB_ERROR_SERIES + 0,
				4,
				GRB::Rule::Chain(2, GRB::TS('e'), GRB::NS('S')),
				GRB::Rule::Chain(4, GRB::TS('m'), GRB::TS('{'), GRB::NS('N'), GRB::TS('}')),
				GRB::Rule::Chain(14, GRB::TS('f'), GRB::TS('t'), GRB::TS('i'), GRB::TS('('), GRB::NS('F'), GRB::TS(')'), GRB::TS('{'), GRB::NS('N'), GRB::TS('r'), GRB::NS('E'), GRB::TS(';'), GRB::TS('}'), GRB::TS(';'), GRB::NS('S')),
				GRB::Rule::Chain(13, GRB::TS('f'), GRB::TS('t'), GRB::TS('i'), GRB::TS('('), GRB::NS('F'), GRB::TS(')'), GRB::TS('{'), GRB::NS('N'), GRB::TS('r'), GRB::NS('E'), GRB::TS(';'), GRB::TS('}'), GRB::TS(';'))
			),
			GRB::Rule(GRB::NS('N'), GRB_ERROR_SERIES + 1,
				10, 
				GRB::Rule::Chain(4, GRB::TS('d'), GRB::TS('t'), GRB::TS('i'), GRB::TS(';')),
				GRB::Rule::Chain(4, GRB::TS('i'), GRB::TS('='), GRB::NS('E'), GRB::TS(';')),
				GRB::Rule::Chain(5, GRB::TS('d'), GRB::TS('t'), GRB::TS('i'), GRB::TS(';'), GRB::NS('N')),
				GRB::Rule::Chain(5, GRB::TS('i'), GRB::TS('='), GRB::NS('E'), GRB::TS(';'), GRB::NS('N')),
				GRB::Rule::Chain(3, GRB::TS('p'), GRB::NS('E'), GRB::TS(';')),
				GRB::Rule::Chain(4, GRB::TS('p'), GRB::NS('E'), GRB::TS(';'), GRB::NS('N')),
				GRB::Rule::Chain(6, GRB::TS('k'), GRB::NS('L'), GRB::TS('{'), GRB::NS('N'), GRB::TS('}'), GRB::TS(';')),
				GRB::Rule::Chain(7, GRB::TS('k'), GRB::NS('L'), GRB::TS('{'), GRB::NS('N'), GRB::TS('}'), GRB::TS(';'), GRB::NS('N')),
				GRB::Rule::Chain(3, GRB::TS('b'), GRB::TS('i'), GRB::TS(';')),
				GRB::Rule::Chain(4, GRB::TS('b'), GRB::TS('i'), GRB::TS(';'), GRB::NS('N'))
			),
			GRB::Rule(GRB::NS('E'), GRB_ERROR_SERIES + 2,
				8, 
				GRB::Rule::Chain(1, GRB::TS('i')),
				GRB::Rule::Chain(4, GRB::TS('i'), GRB::TS('('), GRB::NS('W'), GRB::TS(')')),
				GRB::Rule::Chain(2, GRB::TS('i'), GRB::NS('M')),
				GRB::Rule::Chain(4, GRB::TS('('), GRB::NS('E'), GRB::TS(')'), GRB::NS('M')),
				GRB::Rule::Chain(5, GRB::TS('i'), GRB::TS('('), GRB::NS('W'), GRB::TS(')'), GRB::NS('M')),
				GRB::Rule::Chain(0, GRB::TS(';')),
				GRB::Rule::Chain(1, GRB::TS('l')),
				GRB::Rule::Chain(2, GRB::TS('l'), GRB::NS('M'))
			),
			GRB::Rule(GRB::NS('F'), GRB_ERROR_SERIES + 3,
				3, 
				GRB::Rule::Chain(2, GRB::TS('t'), GRB::TS('i')),
				GRB::Rule::Chain(4, GRB::TS('t'), GRB::TS('i'), GRB::TS(','), GRB::NS('F')),
				GRB::Rule::Chain(0, GRB::TS(')'))
			),
			GRB::Rule(GRB::NS('W'), GRB_ERROR_SERIES + 4,
				4,
				GRB::Rule::Chain(1, GRB::TS('i')),
				GRB::Rule::Chain(1, GRB::TS('l')),
				GRB::Rule::Chain(3, GRB::TS('i'), GRB::TS(','), GRB::NS('W')),
				GRB::Rule::Chain(3, GRB::TS('l'), GRB::TS(','), GRB::NS('W'))
			),
			GRB::Rule(GRB::NS('M'), GRB_ERROR_SERIES + 5,
				1, 
				GRB::Rule::Chain(2, GRB::TS('v'), GRB::NS('E'))),
			GRB::Rule(GRB::NS('L'), GRB_ERROR_SERIES + 7,
				6,
				GRB::Rule::Chain(3, GRB::TS('i'), GRB::TS('h'), GRB::TS('i')),
				GRB::Rule::Chain(3, GRB::TS('l'), GRB::TS('h'), GRB::TS('l')),
				GRB::Rule::Chain(3, GRB::TS('i'), GRB::TS('h'), GRB::TS('l')),
				GRB::Rule::Chain(3, GRB::TS('l'), GRB::TS('h'), GRB::TS('l'))
				)
		)
			);
		if (automat.start())
			std::cout << "\nСинтаксический разбор завершен без ошибок\n";
		else {
			std::cout << "Ошибка синтаксиса\n";
			int pos;
			std::cout << "Ошибочная строка:\n";
			for (pos = automat.max_position - 1; lexs.table[pos].lexema[0] != ';'; pos--);
			pos++;
			pos = lexs.table[pos].sn;
			for (; whereto.text[pos] != ';'; pos++) std::cout << whereto.text[pos];
			std::cout << whereto.text[pos] << std::endl << std::endl;
			exit(0);
		}
		Polska::Polska semantic = Polska::Polska(lexs, ids, whereto.text);
		if (semantic.start()) std::cout << "Семантический анализ успешно завершен\n";
		Generate::Generator lastOne = Generate::Generator(lexs, semantic, ids, infile);
		lastOne.generate();
		return;
	}
}