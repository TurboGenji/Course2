#include "Polka.h"
#include <sstream>

Polska::Polska::Polska(LT::LexTable& plexs, TI::IdTable& pids, char* text) {
	struct state {
		int position;
		TYPE ttype;
		TI::IDATATYPE type;
		state(int i, TYPE ttype, TI::IDATATYPE y) { this->position = i; this->ttype = ttype; this->type = y; }
		state() {};
	};
	std::stack<state> temp;
	state forFunc;
	bool inFunc = false;
	this->lexs = plexs;
	this->ids = pids;
	this->text = text;
	for (int i = 0; i < this->lexs.size; i++)
	{
		if (this->lexs.table[i].lexema[0] == LEX_LISTEN) 
		{
			if (this->ids.table[this->lexs.table[i + 1].idxTI].iddatatype != TI::STR) throw ERROR_THROW(606);
			if (this->ids.table[this->lexs.table[i + 1].idxTI].idtype == TI::L) throw ERROR_THROW(612);
		}
		if (this->lexs.table[i].lexema[0] == LEX_PRINT) temp.push(state(i + 1, USUAL, TI::STR));
		if (this->lexs.table[i].lexema[0] == LEX_EQUAL)
			if (this->ids.table[this->lexs.table[i - 1].idxTI].idtype == TI::V
				|| this->ids.table[this->lexs.table[i - 1].idxTI].idtype == TI::P)
				temp.push(state(i + 1, USUAL, this->ids.table[this->lexs.table[i - 1].idxTI].iddatatype));
			else throw ERROR_THROW(612);
		if (this->lexs.table[i].lexema[0] == LEX_FUNCTION && !inFunc)
		{
			forFunc.type = this->ids.table[this->lexs.table[i + 2].idxTI].iddatatype;
			forFunc.ttype = USUAL;
			inFunc = true;
		}
		if (this->lexs.table[i].lexema[0] == LEX_RETURN && inFunc)
		{
			forFunc.position = i + 1;
			temp.push(forFunc);
			inFunc = false;
		}
		if (this->lexs.table[i].lexema[0] == LEX_CYCLE)
			temp.push(state(i + 1, CYCLE, TI::BOOL));
	}
	this->size = temp.size();
	this->results = new Sentence[this->size];
	for (int i = this->size - 1; i >= 0; i--)
	{
		this->results[i].nstart = temp.top().position;
		this->results[i].sentType = temp.top().type;
		this->results[i].type = temp.top().ttype;
		temp.pop();
	}
}

Polska::Sentence::Sentence() {
	this->nstart = 0;
}

bool Polska::Polska::start() {
	for (int i = 0; i < this->size; i++)
		if (!this->results[i].start(this->lexs, this->ids, this->text)) return false;
	return true;
}

#define operation(d) d == LEX_EQUAL || d == LEX_PLUS 
bool equal(char* s, char* o) {
	int i = 0;
	bool check = true;
	for (; i < strlen(o) && i < strlen(s) && check; i++)
		check = s[i] == o[i];
	if (strlen(o) != i) return false;
	return check;
}

bool Polska::Sentence::start(LT::LexTable& lexs, TI::IdTable& ids, char* text) {
	char LNumb[10];
	if (this->type == USUAL) {
		oper rise[7] = { oper(0, (char*)"+"), oper(0, (char*)"-"), oper(1, (char*)"*"), oper(1, (char*)"/"), oper(2, (char*)"("), oper(2, (char*)")"), oper(1, (char*)"%")};
		TI::Entry* func = nullptr;
		int start = this->nstart;
		while (lexs.table[this->nstart].lexema[0] != LEX_SEMICOLON) {
			if (lexs.table[this->nstart].lexema[0] == LEX_ID || lexs.table[this->nstart].lexema[0] == LEX_LITERAL)
			{
				if (ids.table[lexs.table[this->nstart].idxTI].idtype == TI::F)
					func = &ids.table[lexs.table[this->nstart].idxTI];
				else if (ids.table[lexs.table[this->nstart].idxTI].iddatatype == this->sentType)
					if (ids.table[lexs.table[this->nstart].idxTI].idtype != TI::L)
						this->sequance << ids.table[lexs.table[this->nstart].idxTI].id << ' ';
					else
						switch (ids.table[lexs.table[this->nstart].idxTI].iddatatype) {
						case TI::STR:
							this->sequance << ids.table[lexs.table[this->nstart].idxTI].id << ' ';
							break;
						case TI::INT:
							if (ids.table[lexs.table[this->nstart].idxTI].value.vint.type == TI::DEC)
							{
								_itoa_s(ids.table[lexs.table[this->nstart].idxTI].value.vint.value, LNumb, 10);
								this->sequance << LNumb << ' ';
							}
							else
								this->sequance << ids.table[lexs.table[this->nstart].idxTI].value.vint.str << ' ';
							break;
						case TI::BOOL:
							if (ids.table[lexs.table[this->nstart].idxTI].value.vbool) this->sequance << "true ";
							else this->sequance << "false ";
							break;
						case TI::RUNE:
							this->sequance << '\'' << ids.table[lexs.table[this->nstart].idxTI].value.vchar << '\'' << ' ';
							break;
						}
				else throw ERROR_THROW(lexs.table[this->nstart].lexema[0] == LEX_ID ? 606 : 607);

				this->nstart++;
				continue;
			}
			if (func == nullptr)
			{
				if (this->sentType == TI::STR) throw ERROR_THROW(616);
				int findOp = 0;
				while (text[lexs.table[this->nstart].sn] != rise[findOp].op[0])
					if (++findOp < 7) continue;
					else throw ERROR_THROW(608);
				if (this->operations.size() != 0 && this->operations.top().value < rise[findOp].value
					&& rise[findOp].op[0] != LEX_LEFTHESIS
					&& rise[findOp].op[0] != LEX_RIGHTHESIS)
				{
					this->operations.push(rise[findOp]);
					this->nstart++;
					continue;
				}
				else if (this->operations.size() != 0 && this->operations.top().value >= rise[findOp].value
					&& this->operations.top().op[0] != LEX_LEFTHESIS)
				{
					this->sequance << this->operations.top().op << ' ';
					this->operations.pop();
					this->operations.push(rise[findOp]);
					this->nstart++;
					continue;
				}
				if (rise[findOp].op[0] != LEX_RIGHTHESIS)
					this->operations.push(rise[findOp]);
				else
				{
					while (this->operations.top().op[0] != LEX_LEFTHESIS)
					{
						this->sequance << this->operations.top().op << ' ';
						this->operations.pop();
					}
					this->operations.pop();
				}
			}
			else {
				int countArgs = 0;
				_itoa_s(func->value.vparms.amount, LNumb, 10);
				this->sequance << "@" << LNumb << " ";
				while (lexs.table[this->nstart].lexema[0] != LEX_RIGHTHESIS)
				{
					if (lexs.table[this->nstart].idxTI != LT_TI_NULLIDX)
					{
						if (func->value.vparms.args[countArgs] == ids.table[lexs.table[this->nstart].idxTI].iddatatype)
							if (ids.table[lexs.table[this->nstart].idxTI].idtype != TI::L)
								this->sequance << ids.table[lexs.table[this->nstart].idxTI].id << ' ';
							else {
								if (ids.table[lexs.table[this->nstart].idxTI].iddatatype == TI::STR)
									this->sequance << ids.table[lexs.table[this->nstart].idxTI].id << ' ';
								else
								{
									std::string s;
									switch (ids.table[lexs.table[this->nstart].idxTI].iddatatype) {
									case TI::INT:
										_itoa_s(ids.table[lexs.table[this->nstart].idxTI].value.vint.value, LNumb, 10);
										this->sequance << LNumb << ' ';
										break;
									case TI::BOOL:
										s = ids.table[lexs.table[this->nstart].idxTI].value.vbool ? "1" : "0";
										this->sequance << s << ' ';
										break;
									case TI::RUNE:
										this->sequance << '\'' << ids.table[lexs.table[this->nstart].idxTI].value.vchar << '\'' << ' ';
										break;
									}
									
								}
							}
						else throw ERROR_THROW(609);
						countArgs++;
					}
					this->nstart++;
				}
				if (countArgs != func->value.vparms.amount) throw ERROR_THROW(610);
				if (func->iddatatype != this->sentType) throw ERROR_THROW(606);
				if (!func->value.vparms.externed) this->sequance << func->id << ' ';
				else
				{
					for (int i = 0; func->id[i] != '_'; i++) this->sequance << func->id[i];
					this->sequance << ' ';
				}
				func = nullptr;
			}
			this->nstart++;
			continue;
		}
		while (this->operations.size() > 0) {
			this->sequance << this->operations.top().op << ' ';
			this->operations.pop();
		}
		for (int i = start; lexs.table[i].lexema[0] != LEX_SEMICOLON; i++) {
			std::cout << lexs.table[i].lexema[0];
		}
		std::cout << std::endl;
		std::cout << this->sequance.str() << std::endl << std::endl;
		return true;
	}
	if (this->type == CYCLE) {
		TI::IDATATYPE IDtypes;
		bool check = false;
		oper operations[6] = { oper(0, (char*)"<"), oper(0, (char*)">"), oper(0, (char*)"=="), oper(0, (char*)"!="), oper(0, (char*)"<="), oper(0, (char*)">=") };
		IDtypes = ids.table[lexs.table[this->nstart].idxTI].iddatatype;
		while (lexs.table[this->nstart].lexema[0] != '{') {
			if (lexs.table[this->nstart].idxTI != LT_TI_NULLIDX) 
			{
				if (ids.table[lexs.table[this->nstart].idxTI].idtype != TI::L)
					this->sequance << ids.table[lexs.table[this->nstart].idxTI].id << ' ';
				else
					switch (ids.table[lexs.table[this->nstart].idxTI].iddatatype) {
					case TI::STR:
						this->sequance << ids.table[lexs.table[this->nstart].idxTI].id << ' ';
						break;
					case TI::INT:
						if (ids.table[lexs.table[this->nstart].idxTI].value.vint.type == TI::DEC)
						{
							_itoa_s(ids.table[lexs.table[this->nstart].idxTI].value.vint.value, LNumb, 10);
							this->sequance << LNumb << ' ';
						}
						else
							this->sequance << ids.table[lexs.table[this->nstart].idxTI].value.vint.str << ' ';
						break;
					case TI::BOOL:

						if (ids.table[lexs.table[this->nstart].idxTI].value.vbool) this->sequance << "true ";
						else this->sequance << "false ";
						break;
					case TI::RUNE:
						this->sequance << '\'' << ids.table[lexs.table[this->nstart].idxTI].value.vchar << '\'';
						break;
					}
				this->nstart++;
				continue;
			}
			int Find = 0;
			while (!equal(text + lexs.table[this->nstart].sn, operations[Find].op))
				if (++Find < 6) continue;
				else throw ERROR_THROW(608);
			if (this->operations.size() > 0) throw ERROR_THROW(614);
			check = true;
			this->operations.push(operations[Find]);
			this->nstart++;
		}
		this->sequance << this->operations.top().op << ' ';
		if (!check) throw ERROR_THROW(615);
		return true;
	}
}

Polska::Polska::Polska() {}