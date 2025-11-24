#include <string>
#include <sstream>
#include "IT.h"
#include "LT.h"
#define operators(d) d != '=' && d != '+' && d != '-' && d != '*' && d != '/' && d != '(' && d != ')' && d != LEX_SEMICOLON && d!=' ' && d != ',' && d != '{' && d != '}' && d != '<' && d != '>' && d != '!' && d!= '\0'


using namespace TI;


TI::IdTable TI::Create(int i) {
	IdTable t;
	t.maxsize = i;
	t.size = 0;
	t.table = new Entry[i];
	return t;
}
int TI::Entry::idSize() {
	int i = 0;
	while (this->id[i++] != '_');
	return --i;
}
void TI::Add(IdTable& table, Entry entry) {
	table.table[table.size++] = entry;
}

TI::Entry TI::GetEntry(IdTable& table, int n) {
	if (n < table.size) return table.table[n];
	else table.table[table.size - 1];
}

bool equal(char* s, char* o, bool stern = false) {
	bool check = true;
	if (strlen(s) == 0) return false;
	if (stern) {
		int i = 0;
		for (; i < strlen(s) && o[i] != '_' && check; i++)
			check = s[i] == o[i];
		return o[i] == '_'? check : false;
	}
	for (int i = 0; i < strlen(s) && i < strlen(o) && check; i++)
		check = (s[i] == o[i]);
	return check;
}

int TI::IsId(IdTable& table, char* id, int func, bool find) {
	std::stringstream s;
	std::string sres;
	char numb[5];
	_itoa_s(func, numb, 10);
	char temp[TI_MAXSIZE];
	temp[0] = '\0';
	for (int i = 0; operators(id[i]); i++) 
	{
		temp[i] = id[i];
		temp[i + 1] = '\0';
	}
	s << temp << '_';
	for (int i = 3 - strlen(numb); i > 0; i--) s << '0';
	s << numb;
	sres = s.str();
	do
	{
		for (int i = 0; i < table.size; i++)
			if ((equal((char*)sres.c_str(), table.table[i].id, table.table[i].idtype == F) && table.table[i].idtype != L)) 
				return i + 1;
		func == 0 ? func-- : func;
		func % 100 == 0?func = 0: func--;
		s.str("");
		s.clear();
		s << temp << '_';
		_itoa_s(func, numb, 10);
		for (int i = 3 - strlen(numb); i > 0; i--) s << '0';
		s << numb;
		sres = s.str();
	} while (func % 100 >= 0);
	return 0;
}

int TI::IsId(IdTable& table, char* id) {
	bool check = false;
	for (int i = 0; i < table.size && !check; i++) {
		if (equal(id, table.table[i].id)) return i + 1;
	}
	return 0;
}

TI::IDTYPE TI::IdType(int wall, In::IN in) {
	int result= 0; 
	//1 - declare (d), 2 - function (f), 3 - string | integer (t)
	//0 = литерал, 4 = переменная, 3/5 = функция, 6 + 3*n = параметр
	for (int i = in.position; i < wall; i++) {
		switch ((in.text)[i]) {
		case LEX_DECLARE: result += 1;
			break;
		case LEX_FUNCTION: result += 2;
			break;
		case LEX_INTEGER: result += 3;
			break;
		}
		
	}
	switch (result) {
	case 0: return L;
	case 4: return V;
		break;
	case 6: return F;
	case 5: return F;
	}
	if (result % 3 == 0 || (result - 5) % 3 == 0) return P;
	throw ERROR_THROW_IN(118, in.col, in.lines);
}

int pars(char* s) {
	int i = 0;
	int res = 0;
	do {
		if (s[0] == '-') throw ERROR_THROW(125);
		if (s[i] >= '0' && s[i] <= '9' || operators(s[i])) i++;
		else return 0;
	} while (operators(s[i]));
	i--;
	int power = 0;
	do {
		res += (int(s[i]) - 48) * pow(10, power);
		i--;
		power++;
	} while (i >= 0);
	return res;
}

TI::Entry TI::CreateEntry(int position, char* name, IDATATYPE type, IDTYPE ttype, char* value, int func, TI::IdTable table, In::IN in) {
	TI::Entry temp;
	std::stringstream s;
	char stemp[5];
	std::string sres;
	temp.iddatatype = type;
	temp.idtype = ttype;
	temp.idxfirstLE = position;
	temp.id[0] = '\0';
	int i = 0;
	if (temp.idtype != TI::L && !((*name >= 'a' && *name <= 'z') || (*name >= 'A' && *name <= 'Z'))) throw ERROR_THROW_IN(122, in.lines, in.col);
	for (; i < ID_MAXSIZE && operators(name[i]); i++)
	{
		if (!(name[i] >= '0' && name[i] <= '9' || name[i] >= 'a' && name[i] <= 'z' || name[i] >= 'A' && name[i] <= 'Z')) throw ERROR_THROW_IN(122, in.lines, in.col);
		temp.id[i] = name[i];
		temp.id[i + 1] = '\0';
	}
	if (i == ID_MAXSIZE) throw ERROR_THROW_IN(116, in.lines, in.col);
	if (IsId(table, temp.id, func, false) && temp.idtype != L) throw ERROR_THROW_IN(120, in.lines, in.col);
	if (temp.idtype == TI::L)
	{
		s << "_CONST";
		_itoa_s(table.size, stemp, 10);
		s << stemp;
	}
	s << temp.id << '_';
	_itoa_s(func, stemp, 10);
	for (int i = 3 - strlen(stemp); i > 0; i--) s << '0';
	s << stemp;
	sres = s.str();
	for (int i = 0; i < sres.size() + 1; i++) temp.id[i] = sres[i];
	bool simpleNumb = true;
	if (temp.idtype != F)
		switch (temp.iddatatype) {
		case INT:
			for (int i = 0; operators(value[i]) && simpleNumb; i++)
				simpleNumb = value[i] >= '0' && value[i] <= '9';
			if (!simpleNumb)
			{
				while (*value != 'b' && *value != 'x') value++;
				switch (*value) {
				case 'x':
					value++;
					for (int i = 0; operators(*value); i++, value++)
						if ((*value >= '0' && *value <= '9') || (*value >= 'A' && *value <= 'F'))
						{
							temp.value.vint.str[i] = *value;
							temp.value.vint.str[i + 1] = 'h';
							temp.value.vint.str[i + 2] = '\0';
						}
						else throw ERROR_THROW_IN(121, in.lines, in.col);
					temp.value.vint.type = SIX;
					break;
				case 'b':
					value++;
					for (int i = 0; operators(*value); i++, value++)
						if (*value == '0' || *value == '1')
						{
							temp.value.vint.str[i] = *value;
							temp.value.vint.str[i + 1] = 'b';
							temp.value.vint.str[i + 2] = '\0';
						}
						else throw ERROR_THROW_IN(121, in.lines, in.col);
					temp.value.vint.type = BIT;
					break;
				default: throw ERROR_THROW_IN(121, in.lines, in.col);
				}
			}
			if (simpleNumb)
			{
				temp.value.vint.value = pars(value);
				temp.value.vint.type = DEC;
			}
			break;
		case STR:
			for (int i = 0; value[i] != '\0'; i++) {
				temp.value.vstr.str[i] = value[i];
				temp.value.vstr.str[i + 1] = '\0';
			}
			temp.value.vstr.len = strlen(temp.value.vstr.str);
			break;
		case BOOL:
			temp.value.vbool = *value == 't';
			break;
		case RUNE:
			if (*value == '\'') value++;
			temp.value.vchar = *value;
			break;
		}
	else {
		temp.value.vparms.externed = false;
		temp.value.vparms.amount = 0;
	}
	return temp;
}

TI::IDATATYPE TI::DataType(int place1, int place2, char* line, In::IN in) {
#define typecheck(s) equal((line + place1), (char*)s) || equal((line + place2), (char*)s)
	if (typecheck("number")) return INT;
	if (typecheck("string")) return STR;
	if (typecheck("boolean")) return BOOL;
	if (typecheck("rune")) return RUNE;
	throw ERROR_THROW_IN(119, in.col, in.lines);
}

TI::IDATATYPE TI::DataType(char* line, In::IN in) {
	if (*line == char(34)) return STR;
	bool check = true;
	for (int i = 0; i < strlen(line) && operators(line[i]) && check; i++)
		check = line[i] >= '0' && line[i] <= '9' || (line[i] == 'b' && i == 1) || (line[i] == 'x' && i == 1) || (line[i] >= 'A' && line[i] <= 'F' && i > 1);
	if (check) return INT;
	if (equal(line, (char*)"false") || equal(line, (char*)"true")) return BOOL;
	if (*line == char(39)) return RUNE;
	throw ERROR_THROW_IN(108, in.lines, in.col);
}

TI::IDATATYPE TI::DataType(char* line) {
	if (equal((line), (char*)"number")) return INT;
	if (equal((line), (char*)"rune")) return RUNE;
	if (equal((line), (char*)"boolean")) return BOOL;
	if (equal((line), (char*)"string")) return STR;
}

void TI::AddValue(TI::IdTable ti,TI::Entry* entry, char* value, int func, int lines, int col) {
	if (entry == nullptr) return;
	int buff = 0;
	int rem;
	int position = 0;
	bool simpleNumb = true;
	switch (entry->iddatatype) {		
	case STR:
		while (*value == ' ') value++;
		if (*value == char(34))
		{
			value++;
			for (int i = 0; value[i] != char(34) && i < TI_STR_MAXSIZE - 2; i++)
			{
				entry->value.vstr.str[i] = value[i];
				entry->value.vstr.str[i + 1] = '\0';
			}
			entry->value.vstr.len = strlen(entry->value.vstr.str);
			return;
		}
		for (int i = 0; value[i] != ';' && i < TI_STR_MAXSIZE - 2; i++) {
			entry->value.vstr.str[i] = value[i];
			entry->value.vstr.str[i + 1] = '\0';
		}
		entry->value.vstr.len = strlen(entry->value.vstr.str);
		return;
	case BOOL:
		if (*value == 'f') entry->value.vbool = false;
		else entry->value.vbool = true;
		return;
	case RUNE:
		if (*value == char(39)) value++;
		entry->value.vchar = *value;
		return;
	}
}
