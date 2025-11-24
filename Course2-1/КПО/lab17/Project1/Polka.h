#include "Error.h"
#pragma once
#include "LT.h"
#include "IT.h"
#include <sstream>
#include <stack>

namespace Polska {
	enum TYPE { CYCLE, USUAL };
	struct oper {
		int value;
		char* op;
		oper(int x, char* y) { value = x; op = y; }
	};
	struct Sentence {
		TI::IDATATYPE sentType;
		int nstart;
		std::stack<oper> operations;
		std::stringstream sequance;
		TYPE type;
		Sentence();
		bool start(LT::LexTable& lexs, TI::IdTable& ids, char* text);
	};
	struct Polska {
		int size;
		char* text;
		LT::LexTable lexs;
		TI::IdTable ids;
		Sentence *results;
		Polska(LT::LexTable& plexs, TI::IdTable& pids, char* text);
		Polska();
		bool start();
	};
}