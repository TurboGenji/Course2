#include "Generate.h"
bool _stdcall equal(char* s, char* o) {
	bool check = true;
	for (int i = 0; i < strlen(s) && i < strlen(o) && check; i++)
		check = s[i] == o[i];
	if (strlen(s) != strlen(o)) return false;
	return check;
}

Generate::Generator::Generator(LT::LexTable& lexs, Polska::Polska& sent, TI::IdTable& ids, wchar_t out[]) {
	this->sentences = sent;
	this->lexs = lexs;
	this->ids = ids;
	int len = wcslen(out);
	int pos = 0;
	wchar_t* s = new wchar_t[len];
	for (; out[pos] != (wchar_t)'.'; pos++) s[pos] = out[pos];
	wchar_t tem[] = { L'.', L'a', L's', L'm' };
	for (int i = 0; i < 4; i++)
		s[pos++] = tem[i];
	s[pos] = '\0';
	this->output.open(s);
	if (!this->output.is_open())
		throw ERROR_THROW(611);
}

#define work(d) d == LEX_EQUAL || (d == LEX_RETURN && func) || d == LEX_PRINT
#define ID(d) (d.idtype == TI::L && d.iddatatype == TI::STR) || d.idtype == TI::V || d.idtype == TI::P

void Generate::Generator::generate() {
	this->output << START();
	if (this->lexs.table[0].lexema[0] == LEX_EXTERN) this->output << EXTERN();
	this->output << ".stack 4096\n";
	this->output << ".const\n";
	for (int i = 0; i < this->ids.size; i++) {
		if (this->ids.table[i].idtype == TI::L && this->ids.table[i].iddatatype == TI::STR) {
			std::stringstream s;
			s << "\"" << this->ids.table[i].value.vstr.str << "\", 0";
			this->output << DECLARE(this->ids.table[i].id, "byte", s.str());
		}
	}
	this->output << ".data\n";
	for (int i = 0; i < this->ids.size; i++) {
		if (this->ids.table[i].idtype == TI::V) {
			if (this->ids.table[i].iddatatype == TI::STR)
			{
				this->output << DECLARE(this->ids.table[i].id, "dword", '0');
				continue;
			}
			if (this->ids.table[i].iddatatype == TI::INT) {
				this->output << DECLARE(this->ids.table[i].id, "word", '0');
				continue;
			}
			this->output << DECLARE(this->ids.table[i].id, "byte", '0');
		}
	}
	this->output << ".code\n";
	TI::Entry* func = nullptr;
	std::stack<int> cyclePos;
	for (int i = 0; i < this->lexs.size; i++) {
		if (this->lexs.table[i].lexema[0] == LEX_ID || this->lexs.table[i].lexema[0] == LEX_MAIN) {
			if (this->lexs.table[i].idxTI != LT_TI_NULLIDX && 
				(this->ids.table[this->lexs.table[i].idxTI].idtype == TI::F && !this->ids.table[this->lexs.table[i].idxTI].value.vparms.externed))
			{

				this->output << FUNCPROC(this->ids.table[this->lexs.table[i].idxTI].id);
				func = &this->ids.table[this->lexs.table[i].idxTI];
				for (int d = this->lexs.table[i].idxTI + 1; this->ids.table[d].idtype == TI::P;) {
					std::string type = this->ids.table[d].iddatatype == TI::INT ? "word" : this->ids.table[d].iddatatype == TI::STR ? "db" :"byte";
					this->output << ARGUMENT(this->ids.table[d].id, type);
					if (this->ids.table[++d].idtype == TI::P)
						this->output << ", ";
				}
				this->output << '\n';
			}
			if (!func) this->output << MAIN();
				while (this->lexs.table[i++].lexema[0] != LEX_LEFTBRACE);
				int inFunc = 1;
				while (inFunc) {
					if (this->lexs.table[i].lexema[0] == LEX_LEFTBRACE) inFunc++;
					if (this->lexs.table[i].lexema[0] == LEX_RIGHTBRACE)
					{
						if (inFunc > 1) 
						{
							this->cycle(true, cyclePos.top());
							cyclePos.pop();
						}
						inFunc--;
					}
					if (work(this->lexs.table[i].lexema[0]))
					{
						this->sentenceDrop();
					}
					if (this->lexs.table[i].lexema[0] == LEX_EQUAL)
					{
						std::stringstream s;
						if (ID(this->ids.table[this->lexs.table[i - 1].idxTI]))
						{
							switch (this->ids.table[this->lexs.table[i - 1].idxTI].iddatatype) {
							case TI::INT:
								s << "ax";
								break;
							case TI::STR:
								s << "eax";
								break;
							default:
								s << "al";
								break;
							}
							this->output << EQUAL(this->ids.table[this->lexs.table[i - 1].idxTI].id, s.str());
						}
					}
					if (this->lexs.table[i].lexema[0] == LEX_CYCLE) {
						cyclePos.push(this->sentenceN);
						this->cycle(false);
					}
					if (this->lexs.table[i].lexema[0] == LEX_LISTEN)
						this->output << READ(this->ids.table[this->lexs.table[i + 1].idxTI].id);
					if (this->lexs.table[i].lexema[0] == LEX_RETURN)
					{
						if (func)
						{
							std::stringstream s;
							std::stringstream f;
							if (func) {
								if (ID(this->ids.table[this->lexs.table[i + 1].idxTI]))
									if (this->ids.table[this->lexs.table[i + 1].idxTI].iddatatype != TI::STR)
									{
										s << this->ids.table[this->lexs.table[i + 1].idxTI].id;
										f << "zx";
									}
									else
										s << "offset " << this->ids.table[this->lexs.table[i + 1].idxTI].id;
								else {
									f << "zx";
									switch (this->ids.table[this->lexs.table[i + 1].idxTI].iddatatype)
									{
									case TI::INT:
										if (this->ids.table[this->lexs.table[i + 1].idxTI].value.vint.type == TI::DEC) {
											char numb[255];
											_itoa_s(this->ids.table[this->lexs.table[i].idxTI].value.vint.value, numb, 10);
											s << numb;
										}
										else
											s << this->ids.table[this->lexs.table[i].idxTI].value.vint.str;
										break;
									case TI::BOOL:
										s << this->ids.table[this->lexs.table[i].idxTI].value.vbool ? "1" : "0";
										break;
									case TI::RUNE:
										s << '\'' << this->ids.table[this->lexs.table[i].idxTI].value.vchar << '\'';
										break;
									}
								}
							}
							if (s.str().size() == 0) s << "0";
							this->output << RETURN(f.str(), s.str());
						}
					}
					if (this->lexs.table[i].lexema[0] == LEX_PRINT) {
						this->output << PRINT();
					}
					i++;
				};
				if (func) this->output << FUNCEND(func->id);
				else this->output << MAINENPD();
				func = nullptr;
				this->cycleCount = 0;
		}
	}
	this->output << END();
}



#define operators(d) d != '<' && d != '=' && d != '!' && d != '>'

void Generate::Generator::cycle(bool end, int pos) {
	char numb[256];
	if (!end) {
		this->sentenceN++;
		_itoa_s(this->cycleCount, numb, 10);
		this->output << "cycle" << numb << ":\n";
		
	}
	else {
		this->output << "cmp ";
		int itters = 0;
		std::string s = this->sentences.results[pos].sequance.str();
		int i = 0;
		for (; i < s.size() && operators(s[i]);) {
			if (itters == 1) this->output << ", ";
			for (int d = 0; s[d + i] != ' '; d++) {
				numb[d] = s[d + i];
				numb[d + 1] = '\0';
			}
			if (equal(numb, (char*)"true")) {
				this->output << "1";
			}
			else if (equal(numb, (char*)"false")) {
				this->output << "0";
			}
			else this->output << numb;
			itters++;
			while (s[i++] != ' ');
		}
		this->output << "\nj";
		bool equal = false;
		for (; s[i] != ' '; i++)
			switch (s[i]) {
			case '<': this->output << 'l';
				break;
			case '>': this->output << 'g';
				break;
			case '=': if (!equal) this->output << 'e';
				break;
			case '!': this->output << 'n';
				break;
			}
		_itoa_s(this->cycleCount, numb, 10);
		this->output << " cycle" << numb << "\n";
	}
}

void Generate::Generator::sentenceDrop() {
	std::string sent = this->sentences.results[this->sentenceN++].sequance.str();
	int len = sent.size();
	bool operLast = false;
	char numb[255];
	_itoa_s(sentenceN, numb, 10);
	int s;
	bool divided = false;
	for (int i = 0; i < len;) {
		char whatToDo[255];
		for (int d = 0; sent[i + d] != ' '; d++) 
		{
			whatToDo[d] = sent[i + d];
			whatToDo[d + 1] = '\0';
		}
		int id;
		if (id = TI::IsId(this->ids, whatToDo)) 
		{
			if (this->ids.table[id - 1].iddatatype == TI::STR && this->ids.table[id - 1].idtype == TI::L)
				this->output << PUSHSTR(whatToDo);
			else 
				if (this->ids.table[id - 1].iddatatype == TI::STR)
					this->output << PUSH(whatToDo);
				else {
					this->output << MOV(whatToDo);
					this->output << PUSH("eax");
				}
			while (sent[i++] != ' ');
			operLast = false;
			continue;
		}
		else {
			switch (sent[i]) {
			case '+': 
				if (!operLast) this->output << ADD(TAKEOUT);
				else this->output << ADD(TAKEOUTREV);
				while (sent[i++] != ' ');
				operLast = true;
				continue;
			case '-': 
				if (!operLast) this->output << SUB(TAKEOUT);
				else this->output << SUB(TAKEOUTREV);
				while (sent[i++] != ' ');
				operLast = true;
				continue;
			case '*': 
				if (!operLast) this->output << MUL(TAKEOUT);
				else this->output << SUB(TAKEOUTREV);
				while (sent[i++] != ' ');
				operLast = true;
				continue;
			case '/': 
				divided = true;
				if (!operLast) this->output << DIV(TAKEOUT, numb);
				else this->output << DIV(TAKEOUTREV, numb);
				while (sent[i++] != ' ');
				operLast = true;
				continue;
			case '@': 
				for (int i = 0; i < strlen(whatToDo); i++) whatToDo[i] = whatToDo[i + 1];
				s = atoi(whatToDo);
				for (int d = 0; d < s; d++) {
					while (sent[i++] != ' ');
					for (int d = 0; sent[d + i] != ' '; d++)
					{
						whatToDo[d] = sent[i + d];
						whatToDo[d + 1] = '\0';
					}
					id = TI::IsId(this->ids, whatToDo);
					if (id && this->ids.table[id - 1].iddatatype == TI::STR)
					{
						this->output << PUSHSTR(whatToDo);
						continue;
					}
					this->output << PUSH(whatToDo);
				}
				while (sent[i++] != ' ');
				for (int d = 0; sent[d + i] != ' '; d++)
				{
					whatToDo[d] = sent[i + d];
					whatToDo[d + 1] = '\0';
				}
				this->output << CALL(whatToDo);
				this->output << PUSH("eax");
				while (sent[i++] != ' ');
				continue;
			case '%':
				divided = true;
				if (!operLast)this->output << REMDIV(TAKEOUT, numb);
				else this->output << REMDIV(TAKEOUTREV, numb);
				while (sent[i++] != ' ');
				operLast = true;
				continue;
			}
		}
		if (equal(whatToDo, (char*)"true")) this->output << PUSH("1");
		else if (equal(whatToDo, (char*)"false")) this->output << PUSH("0");
		else this->output << PUSH(whatToDo);
		operLast = false;
		while (sent[i++] != ' ');
	}
	this->output << SENTENCEEND();
	if (divided)this->output << "dividebyzero" << numb << ":\n";
}