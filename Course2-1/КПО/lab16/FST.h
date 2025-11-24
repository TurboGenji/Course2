#pragma once
#include <iostream>

namespace AUTO {
	struct RELATION
	{
		char* part;
		short nnode;
		RELATION();
		RELATION(char* c, short ns);
		bool isEmpty();
	};
	struct NODE {
		short n_relation;
		RELATION* relations;
		NODE();
		NODE(short n, RELATION rel, ...);
	};
	struct FST {
		char* string;
		short position;
		short nstates;
		int max;
		NODE* nodes;
		FST(char* s, short ns, NODE n, ...);
		void sout();
	};
	bool check(AUTO::FST fst, AUTO::RELATION& rel);
	bool execute(FST& fst);
}