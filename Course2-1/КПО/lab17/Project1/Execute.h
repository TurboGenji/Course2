#pragma once
#include <iostream>
#include "In.h"

namespace AUTO {
	struct RELATION
	{
		char part;
		short nnode;
		RELATION();
		RELATION(char c, short ns);
		bool isEmpty();
	};
	struct NODE {
		short n_relation;
		RELATION* relations;
		NODE();
		NODE(short n, RELATION rel, ...);
	};
	struct FST {
		short nstates;
		NODE* nodes;
		FST(short ns, NODE n, ...);
		FST() {}
	};
	bool execute(char* string, FST& fst);
}